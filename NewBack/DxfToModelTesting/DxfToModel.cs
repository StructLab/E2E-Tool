using GeoModel.Rail;
using GeoModel.Rail.TrackObjects;
using Model.DxfToModel;
using Model.Rail.TrackObjects;

namespace DxfToModel
{
    public class DxfToModel
    {
        private static RailModel? _rail;

        public DxfToModel()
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
        public void TracksCount()
        {
            var tracks = _rail?.Tracks;
            Assert.Equal(4,tracks?.Count??double.NaN);
        }
        [Fact]
        public void BaliseGroupsCount()
        {
            var objects = _rail?.Object<BaliseGroup>();
            Assert.Equal(2, objects?.Count() ?? double.NaN);
        }
        [Fact]
        public void SwitchesCount()
        {
            var objects = _rail?.Object<Switch>().Distinct();
            Assert.Equal(2, objects?.Count() ?? double.NaN);
        }
        [Fact]
        public void SignalsCount()
        {
            var objects = _rail?.Object<Signal>();
            Assert.Equal(3, objects?.Count() ?? double.NaN);
        }
        [Fact]
        public void AxleCountersCount()
        {
            var objects = _rail?.Object<AxleCounter>();
            Assert.Equal(6, objects?.Count() ?? double.NaN);
        }
        [Fact]
        public void SignalADirection()
        {
            var obj = _rail?.Object<Signal>().FirstOrDefault(x=>x.Name.Equals("A"));
            Assert.True(!obj?.IsSameDirection??false);
        }
        [Fact]
        public void SignalBDirection()
        {
            var obj = _rail?.Object<Signal>().FirstOrDefault(x => x.Name.Equals("B"));
            Assert.True(obj?.IsSameDirection ?? false);
        }
        [Fact]
        public void SignalCDirection()
        {
            var obj = _rail?.Object<Signal>().FirstOrDefault(x => x.Name.Equals("C"));
            Assert.True(!obj?.IsSameDirection ?? false);
        }
        [Fact]
        public void SignalASide()
        {
            var obj = _rail?.Object<Signal>().FirstOrDefault(x => x.Name.Equals("A"));
            Assert.True(!obj?.ToTheRight() ?? false);
        }
        [Fact]
        public void SignalBSide()
        {
            var obj = _rail?.Object<Signal>().FirstOrDefault(x => x.Name.Equals("B"));
            Assert.True(obj?.ToTheRight() ?? false);
        }
        [Fact]
        public void SignalCSide()
        {
            var obj = _rail?.Object<Signal>().FirstOrDefault(x => x.Name.Equals("C"));
            Assert.True(!obj?.ToTheRight() ?? false);
        }
    }
}