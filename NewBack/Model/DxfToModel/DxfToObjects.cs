using GeoModel.Geometry;
using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using Model.Rail.TrackObjects;
using netDxf.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DxfToModel
{
    public static class DxfToObjects
    {
        public static AxleCounter ToAxleCounter(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X,insert.Position.Y,0);
            return new AxleCounter(string.Empty, location, insert.Rotation, railModel);
        }
        public static Signal ToSignal(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new Signal(string.Empty, location, insert.Rotation, railModel);
        }
        public static BaliseGroup ToBaliseGroup(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new BaliseGroup(string.Empty, location, insert.Rotation, railModel);
        }
        public static Switch ToSwitch(this Insert insert, RailModel railModel)
        {
            var location = new Point3d(insert.Position.X, insert.Position.Y, 0);
            return new Switch(location, railModel);
        }
    }
}
