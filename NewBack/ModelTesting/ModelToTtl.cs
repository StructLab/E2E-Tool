using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using Model.DxfToModel;
using Model.ModelToTtl.GeometryToTtl;
using Model.ModelToTtl.ObjectsToTtl;
using Model.Rail.TrackObjects;
using ModelToTtl;

namespace DxfToModel
{
    public class ModelToTtl
    {
        private static RailModel? _rail;

        public ModelToTtl()
        {
            if (_rail == null)
            {
                var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "Sample.dxf");

                DxfToModelConverter converter = new DxfToModelConverter(filePath);
                converter.Convert();

                _rail = converter.RailModel;
            }
        }
        [Fact]
        public void ModelToTtlTest()
        {
            TTLGraph tTLGraph = new TTLGraph(Directory.GetCurrentDirectory());
            var tracks = _rail?.Tracks;
            var signals = _rail?.Object<Signal>().ToList();
            var axleCounters = _rail?.Object<AxleCounter>().ToList();
            var baliseGroups = _rail?.Object<Model.Rail.TrackObjects.BaliseGroup>().ToList();
            var switches = _rail?.Object<Model.Rail.TrackObjects.Switch>().Distinct().ToList();

            tracks?.ForEach(x => new TrackToTtl(tTLGraph,x).ToTtl());
            signals?.ForEach(x => new SignalToTtl(tTLGraph,x).ToTtl());
            switches?.ForEach(x => new SwitchToTtl(tTLGraph,x).ToTtl());
            baliseGroups?.ForEach(x => new BaliseGroupToTtl(tTLGraph,x).ToTtl());


            tTLGraph.Write("trial");

            Assert.Equal(4,tracks?.Count??double.NaN);
        }
       
    }
}