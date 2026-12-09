
using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using ModelToTtl;
using VDS.RDF;

namespace Model.ModelToTtl.ObjectsToTtl
{
    public class SwitchToTtl(TTLGraph tTLGraph, Model.Rail.TrackObjects.Switch @switch)
    {
        public void ToTtl()
        {
            var left = @switch.LeftTrack;
            var right = @switch.RightTrack;

            var uriLeft = new Uri($"http://data.europa.eu/949/linearElement/{left.Id}");
            var uriRight = new Uri($"http://data.europa.eu/949/linearElement/{right.Id}");

            IUriNode nodeLeft = tTLGraph.G.GetUriNode(uriLeft);
            IUriNode nodeRight = tTLGraph.G.GetUriNode(uriRight);

            Switch switchTTL = new Switch(tTLGraph, @switch.Name, nodeLeft, nodeRight);

           switchTTL.RegisterToGraph();
        }
    }
}
