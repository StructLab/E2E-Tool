

using GeoModel.Rail;
using Model.ModelToTtl.GeometryToTtl;
using ModelToTtl;
using VDS.RDF;

namespace Model.ModelToTtl
{
    public class ModelToTtlConverter(RailModel railModel, TTLGraph tTLGraph)
    {
        Dictionary<Rail.TrackObjects.Switch, (IUriNode leftBranch, IUriNode rightBranch)> SwitchLeftRight { get; set; } = new();
        public void ToTtl()
        {
            var areaId = Guid.NewGuid().ToString();

            var linearElementsIds = LinearElements();
            var netRelationsIds = NetRelations();

            var topoAreaId = TopoArea(areaId, linearElements: linearElementsIds, netRelations: netRelationsIds);

            var linearElementGeometries = LinearElementGeometrys();
            var geometryId = GeometryArea(areaId, linearElementGeometries: linearElementGeometries);

            //var sampleGeometryArea = SampleGeometryArea(areaId);
        }
        private List<IUriNode> LinearElements()
        {
            return railModel.Tracks.Select(t =>
            {
                LinearElement TTLtrack = new LinearElement(tTLGraph, t.Id, t.Geometry.Length);

                return TTLtrack.RegisterToGraph();
            }).ToList();
        }
        private List<IUriNode> NetRelations()
        {
            var switches = railModel.Tracks.SelectMany(x=>x.Objects.OfType<Rail.TrackObjects.Switch>().ToList()).ToList();

            return switches.SelectMany(s =>
            {
                var (_main, left, right) = (s.MainTrack, s.LeftTrack, s.RightTrack);

                var mainStart = _main.GetDistance(s.Location) < 0.1 ? true : false;
                var leftStart = left.GetDistance(s.Location) < 0.1 ? true : false;
                var rightStart = right.GetDistance(s.Location) < 0.1 ? true : false;

                var nameA = $"{_main.Id}-{left.Id}";
                var nameB = $"{_main.Id}-{right.Id}";

                NetRelation netRelationA = new NetRelation(tTLGraph, nameA, _main.Id, left.Id, mainStart, leftStart);
                NetRelation netRelationB = new NetRelation(tTLGraph, nameB, _main.Id, right.Id, mainStart, rightStart);

                var idA = netRelationA.RegisterToGraph();
                var idB = netRelationB.RegisterToGraph();
                SwitchLeftRight.Add(s, (idA, idB));
                return new List<IUriNode>() { idA, idB };
            }).ToList();
        }

        private IUriNode TopoArea(string id, List<IUriNode>? linearElements = null, List<IUriNode>? netRelations = null)
        {
            TopoArea topoArea = new(tTLGraph, id, linearElements: linearElements, netRelations: netRelations);
            return topoArea.RegisterToGraph();
        }
        private List<IUriNode> LinearElementGeometrys()
        {
            //return railModel.Tracks.Select(t =>
            //{
            //    TrackToTtl trackToTtl = new TrackToTtl(tTLGraph,t);
            //    trackToTtl.ToTtl();
            //    LinearElementGeometry linearElementGeometry = new LinearElementGeometry(tTLGraph, t.Id, Hsegments, Vsegments);
            //    return linearElementGeometry.RegisterToGraph();
            //}).ToList();
            return new List<IUriNode>() { };
        }

        private IUriNode GeometryArea(string id, List<IUriNode>? linearElementGeometries = null)
        {
            GeometryArea geometryArea = new(tTLGraph, id, linearElementGeometries: linearElementGeometries);
            return geometryArea.RegisterToGraph();
        }

        //private IUriNode SampleGeometryArea(string id)
        //{
        //    return new SampledGeometryArea(tTLGraph, id, SampledLinearElementGeometrys()).RegisterToGraph();
        //}
    }
}
