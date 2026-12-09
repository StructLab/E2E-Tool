using GeoModel.Geometry;
using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Rail.TrackObjects
{
    public class MultiTrackObject : TrackObject
    {
        public MultiTrackObject(string id, string name, Point3d location) : base(id, name, location, 0)
        {
        }
    }
}
