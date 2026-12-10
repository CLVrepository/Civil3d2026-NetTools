using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace CLV_CivilTools.Gis
{
    internal static partial class GisSewerPreparation
    {
        private static Curve RequireSupportedSewerCurve(Entity entity)
        {
            if (entity is Line line)
            {
                RequirePlanarLine(line);
                return line;
            }

            bool planar = entity switch
            {
                Arc arc => arc.Normal == Vector3d.ZAxis && arc.Thickness == 0,
                Polyline polyline => !polyline.Closed && polyline.NumberOfVertices >= 2 &&
                    polyline.Normal == Vector3d.ZAxis && polyline.Thickness == 0 &&
                    Enumerable.Range(0, polyline.NumberOfVertices).All(i =>
                        Finite(polyline.GetPoint3dAt(i)) && double.IsFinite(polyline.GetBulgeAt(i)) &&
                        polyline.GetStartWidthAt(i) == 0 && polyline.GetEndWidthAt(i) == 0),
                _ => false
            };
            if (!planar || entity is not Curve curve || !Finite(curve.StartPoint) || !Finite(curve.EndPoint) ||
                !double.IsFinite(curve.EndParam) || !double.IsFinite(curve.StartParam) ||
                !UsableCurveInterval(curve, curve.StartParam, curve.EndParam) ||
                curve.StartPoint.DistanceTo(curve.EndPoint) <= Tolerance)
                throw new InvalidOperationException($"Unsupported sewer pipe geometry ({entity.GetType().Name}). Expected a horizontal LINE, ARC or open, zero-width lightweight polyline.");
            return curve;
        }

        private static bool UsableCurveInterval(Curve curve, double from, double to)
        {
            if (from >= to) return false;
            double length = curve.GetDistanceAtParameter(to) - curve.GetDistanceAtParameter(from);
            return double.IsFinite(length) && length > Tolerance;
        }

        private static Curve StageLine(Segment segment, List<Curve> staged)
        {
            var line = new Line(segment.Start, segment.End);
            staged.Add(line);
            return line;
        }

        private static (double Start, double End) CurveClipInterval(Curve curve, SewerCircle? start, SewerCircle? end)
        {
            if (start != null && end != null &&
                new Point2d(start.X, start.Y).GetDistanceTo(new Point2d(end.X, end.Y)) <= start.Radius + end.Radius + Tolerance)
                throw new InvalidOperationException("Connected outer circles overlap or touch.");

            double from = start == null ? curve.StartParam : CurveTerminalCut(curve, start, true);
            double to = end == null ? curve.EndParam : CurveTerminalCut(curve, end, false);
            if (!UsableCurveInterval(curve, from, to))
                throw new InvalidOperationException("The terminal cuts leave no usable pipe curve.");
            return (from, to);
        }

        private static double CurveTerminalCut(Curve curve, SewerCircle boundary, bool atStart)
        {
            Point3d terminal = atStart ? curve.StartPoint : curve.EndPoint;
            var center = new Point3d(boundary.X, boundary.Y, terminal.Z);
            Point3d opposite = atStart ? curve.EndPoint : curve.StartPoint;
            if (terminal.DistanceTo(center) > boundary.Radius + Tolerance ||
                opposite.DistanceTo(center) <= boundary.Radius + Tolerance)
                throw new InvalidOperationException($"Curve endpoints do not establish an exit from {boundary.Id}.");

            using var circle = new Circle(center, Vector3d.ZAxis, boundary.Radius);
            var intersections = new Point3dCollection();
            curve.IntersectWith(circle, Intersect.OnBothOperands, intersections, IntPtr.Zero, IntPtr.Zero);
            var crossings = new List<Point3d>();
            foreach (Point3d point in intersections)
                if (!crossings.Any(existing => existing.DistanceTo(point) <= Tolerance))
                    crossings.Add(point);
            bool alreadyOnWall = Math.Abs(terminal.DistanceTo(center) - boundary.Radius) <= Tolerance;
            if (alreadyOnWall && !crossings.Any(point => point.DistanceTo(terminal) <= Tolerance))
                crossings.Add(terminal);

            if (crossings.Count != 1)
                throw new InvalidOperationException($"Curve requires one unambiguous crossing of {boundary.Id}; found {crossings.Count}.");

            double cut = alreadyOnWall ? (atStart ? curve.StartParam : curve.EndParam)
                : curve.GetParameterAtPoint(curve.GetClosestPointTo(crossings[0], false));
            Point3d cutPoint = curve.GetPointAtParameter(cut);
            double outsideParameter = (cut + (atStart ? curve.EndParam : curve.StartParam)) / 2.0;
            if (Math.Abs(cutPoint.DistanceTo(center) - boundary.Radius) > Tolerance ||
                curve.GetPointAtParameter(outsideParameter).DistanceTo(center) <= boundary.Radius + Tolerance)
                throw new InvalidOperationException($"Curve crossing of {boundary.Id} did not verify.");
            return cut;
        }

        private static Curve StageClippedCurve(Curve source, SewerCircle? start, SewerCircle? end, List<Curve> staged)
        {
            var (from, to) = CurveClipInterval(source, start, end);
            if (from == source.StartParam && to == source.EndParam)
            {
                var clone = (Curve)source.Clone();
                staged.Add(clone);
                return clone;
            }

            var cuts = new DoubleCollection();
            if (from > source.StartParam) cuts.Add(from);
            if (to < source.EndParam) cuts.Add(to);
            using DBObjectCollection pieces = source.GetSplitCurves(cuts);
            Point3d first = source.GetPointAtParameter(from), last = source.GetPointAtParameter(to);
            var matches = new List<Curve>();
            foreach (DBObject item in pieces)
            {
                if (item is Curve piece) staged.Add(piece);
                else item.Dispose();
            }
            foreach (Curve piece in pieces.OfType<Curve>())
            {
                if (piece.StartPoint.DistanceTo(first) <= Tolerance && piece.EndPoint.DistanceTo(last) <= Tolerance)
                    matches.Add(piece);
            }
            if (matches.Count != 1 || matches[0].GetType() != source.GetType())
                throw new InvalidOperationException("Native split did not return a unique clipped curve of the original type and direction.");
            return RequireSupportedSewerCurve(matches[0]);
        }

        private static Curve StageCurveWall(Curve source, double shift, SewerCircle? start, SewerCircle? end, List<Curve> staged)
        {
            using DBObjectCollection offsets = source.GetOffsetCurves(shift);
            foreach (DBObject item in offsets)
                if (item is Curve curve) staged.Add(curve);
                else item.Dispose();
            if (offsets.Count != 1 || offsets[0] is not Curve wall)
                throw new InvalidOperationException("Native offset must produce one continuous pipe wall per side.");
            RequireSupportedSewerCurve(wall);
            if (Math.Abs(wall.StartPoint.DistanceTo(source.StartPoint) - Math.Abs(shift)) > Tolerance ||
                Math.Abs(wall.EndPoint.DistanceTo(source.EndPoint) - Math.Abs(shift)) > Tolerance)
                throw new InvalidOperationException("Native wall offset did not preserve source direction and terminal offset distance.");
            return StageClippedCurve(wall, start, end, staged);
        }

        private static void ApplyPipeGeometry(Curve source, Curve plan)
        {
            switch (source, plan)
            {
                case (Line line, Line target):
                    line.StartPoint = target.StartPoint;
                    line.EndPoint = target.EndPoint;
                    break;
                case (Arc arc, Arc target):
                    arc.StartAngle = target.StartAngle;
                    arc.EndAngle = target.EndAngle;
                    break;
                case (Polyline polyline, Polyline target):
                    while (polyline.NumberOfVertices > target.NumberOfVertices)
                        polyline.RemoveVertexAt(polyline.NumberOfVertices - 1);
                    for (int i = 0; i < target.NumberOfVertices; i++)
                    {
                        if (i >= polyline.NumberOfVertices)
                            polyline.AddVertexAt(i, target.GetPoint2dAt(i), target.GetBulgeAt(i), 0, 0);
                        else
                        {
                            polyline.SetPointAt(i, target.GetPoint2dAt(i));
                            polyline.SetBulgeAt(i, target.GetBulgeAt(i));
                        }
                    }
                    break;
                default:
                    throw new InvalidOperationException("Planned pipe geometry does not match the source type.");
            }
            VerifyPipeGeometry(source, plan);
        }

        private static void VerifyPipeGeometry(Curve actual, Curve expected)
        {
            if (actual.GetType() != expected.GetType() ||
                actual.StartPoint.DistanceTo(expected.StartPoint) > Tolerance ||
                actual.EndPoint.DistanceTo(expected.EndPoint) > Tolerance ||
                actual is Line line && expected is Line plannedLine &&
                    (line.StartPoint != plannedLine.StartPoint || line.EndPoint != plannedLine.EndPoint) ||
                actual is Arc arc && expected is Arc plannedArc &&
                    (arc.Center.DistanceTo(plannedArc.Center) > Tolerance || Math.Abs(arc.Radius - plannedArc.Radius) > Tolerance ||
                     Math.Abs(arc.TotalAngle - plannedArc.TotalAngle) > Tolerance) ||
                actual is Polyline polyline && expected is Polyline plannedPolyline &&
                    (polyline.NumberOfVertices != plannedPolyline.NumberOfVertices ||
                     Enumerable.Range(0, polyline.NumberOfVertices).Any(i =>
                         polyline.GetPoint3dAt(i).DistanceTo(plannedPolyline.GetPoint3dAt(i)) > Tolerance ||
                         Math.Abs(polyline.GetBulgeAt(i) - plannedPolyline.GetBulgeAt(i)) > Tolerance)))
                throw new InvalidOperationException("Pipe geometry did not retain the planned shape.");
        }
    }
}
