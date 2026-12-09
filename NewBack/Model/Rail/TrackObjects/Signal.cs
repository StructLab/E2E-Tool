using GeoModel.Geometry;

namespace GeoModel.Rail.TrackObjects
{
    public class Signal : TrackObject
    {
        public Signal(
            string id,
            string name,
            Track track,
            double distance)
            : base(id,name, track, distance)
        {
        }

        public Signal(
          string id,
          string name,
          Point3d location,
          double rotation,
          RailModel railModel)
          : base(id,name, location, rotation)
        {
            railModel.AttachTrackObject(this);
        }
    }
}
