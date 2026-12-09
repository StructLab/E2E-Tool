using GeoModel.Geometry;
using netDxf.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Model.DxfToModel
{
    public static class DxfToGeometry
    {

        public static PolyLine3D ToPolyLine3D(this Polyline2D poly)
        {
            List<Curve3D> curves = poly.Explode()
                .OfType<EntityObject>()
                .Where(x => x is Line || x is Arc)
                .Select(x => x switch
                {
                    Line l => (Curve3D)l.ToLine3D(),
                    Arc a => a.ToArc3D(),
                    _ => throw new InvalidOperationException()
                }).ToList();

            var polyline = new PolyLine3D();
            curves.ForEach(x => polyline.Add(x));
            polyline.Chain();

            return polyline;
        }

        public static Line3D ToLine3D(this Line line)
        {
            var start = new Point3d(line.StartPoint.X, line.StartPoint.Y, line.StartPoint.Z);
            var end = new Point3d(line.EndPoint.X, line.EndPoint.Y, line.EndPoint.Z);

            return new Line3D(start, end);
        }

        public static Arc3D ToArc3D(this Arc arc)
        {
            var poly = arc.ToPolyline2D(2).PolygonalVertexes(2);
            var startVertex = poly.First();
            var endVetrex = poly.Last();

            var start = new Point3d(startVertex.X, startVertex.Y, 0);
            var end = new Point3d(endVetrex.X, endVetrex.Y, 0);

            return new Arc3D(start, end,arc.Radius);
        }
    }
}
