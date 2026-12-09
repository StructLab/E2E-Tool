using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using netDxf.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.DxfToModel
{
    public class DxfToModel (string filePath)
    {
        public RailModel ToModel()
        {
            var data = netDxf.DxfDocument.Load(filePath);

            var tracks = data.Entities.Polylines2D.Where(x => x.Layer.Name.ToLower().StartsWith("tracks"));
            var axlesaxles = data.Entities.Inserts.Where(x => x.Block.Name.ToLower().StartsWith("axlecounter"));
            var signals = data.Entities.Inserts.Where(x => x.Block.Name.ToLower().StartsWith("signal-"));
            var baliseGroups = data.Entities.Inserts.Where(x => x.Block.Name.ToLower().StartsWith("datapoint"));
            var switches = data.Entities.Inserts.Where(x => x.Block.Name.ToLower().StartsWith("switch"));

            var railTracks = tracks.OfType<Polyline2D>().Select(x => x.ToPolyLine3D()).Select(x => new Track(string.Empty,x)).ToList();
           

            RailModel railModel = new RailModel();
            railModel.Tracks = railTracks;

            var railAxles = axlesaxles.OfType<Insert>().Select(x => x.ToAxleCounter(railModel)).ToList();
            var railSignal = signals.OfType<Insert>().Select(x => x.ToSignal(railModel)).ToList();
            var railBalise = baliseGroups.OfType<Insert>().Select(x => x.ToBaliseGroup(railModel)).ToList();
            var railSwitch = switches.OfType<Insert>().Select(x => x.ToSwitch(railModel)).ToList();

            return railModel;
        }
    }
}
