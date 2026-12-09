using GeoModel.Geometry;

namespace GeoModel.Rail.TrackObjects
{
    public class BufferStop : TrackObject
    {
        public BufferStop(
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
