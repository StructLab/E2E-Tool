using GeoModel.Geometry;
using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using Model.Rail.TrackObjects;
using netDxf.Entities;

namespace Model.DxfToModel.DxfToGeometry
{
    public static class DxfToModelObject
    {
        public static Switch ToSwitch(this Insert insert,RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new Switch(string.Empty,location, railModel);
        }
        public static Signal ToSignal(this Insert insert, RailModel railModel)
        {
            var name = insert.Attributes.First(x => x.Tag.ToLower().Equals("name")).Value;
            var rotation = Math.PI / 2 - insert.Rotation;

            if (insert.Scale.X < 0)
                rotation += Math.PI;

            rotation = (rotation % (2 * Math.PI) + 2 * Math.PI) % (2 * Math.PI);
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new Signal(string.Empty, name, location, rotation, railModel);
        }
        public static AxleCounter ToAxleCounter(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new AxleCounter(string.Empty, string.Empty, location, insert.Rotation, railModel);
        }
        public static BaliseGroup ToBaliseGroup(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new BaliseGroup(string.Empty, string.Empty, location, insert.Rotation, railModel);
        }
        public static BufferStop ToBufferStop(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new BufferStop(string.Empty,string.Empty, location, insert.Rotation, railModel);
        }
    }
}
