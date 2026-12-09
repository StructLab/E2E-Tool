using GeoModel.Geometry;
using GeoModel.Rail;
using Model.Helpers;
using VDS.RDF;


namespace TTLtoRailModel.ElementsExtractorHelpers
{
    internal class TracksExtractor (IGraph graph)
    {
        private string ERAuri = "http://data.europa.eu/949/";

        private List<IUriNode> Infrastructures()
        {
            const string subjectUri = "http://data.europa.eu/949/infrastructure";
            var infrastructure = Helper.GetSubjectsStartingWith(graph, subjectUri).ToList();
            return infrastructure;
        }
        private List<IUriNode> FunctionalElementProjections()
        {
            const string subjectUri = "http://data.europa.eu/949/functionalElementProjection";
            var functionalElementProjections = Helper.GetSubjectsStartingWith(graph, subjectUri).ToList();
            return functionalElementProjections;
        }
        public List<Track> Tracks()
        {
            var allPolys = new List<Track>();

            var infrastructures = Infrastructures();
            const string predicateUri = "http://data.europa.eu/949/geometryAreas";
            foreach (var infrastructure in infrastructures)
            {
                var geometryAreas = Helper.GetPredicateValues(graph, infrastructure.Uri.AbsoluteUri, predicateUri);

                const string linearElementGeometriesUri = "http://data.europa.eu/949/linearElementGeometries";
                foreach (var area in geometryAreas)
                {
                    var polylines = Helper
                         .GetPredicateValues(graph, ((IUriNode)area).Uri.AbsoluteUri, linearElementGeometriesUri).
                         Select(x => LinearElementGeometry((IUriNode)x))
                         .Select(x=>new Track(string.Empty,x,string.Empty)) ;
                    allPolys.AddRange(polylines);
                }
            }
            return allPolys;
        }
        //public List<RailObjectData> Switches()
        //{
        //    var functionalElementProjections = FunctionalElementProjections()
        //        .Select(x=>(x,Helper.GetPredicateValue(graph,x.Uri.AbsoluteUri, "http://data.europa.eu/949/elementRef")))
        //        .Where(x=> Helper.GetPredicateValue(graph, ((IUriNode)x.Item2).Uri.AbsoluteUri, "http://data.europa.eu/949/switch")!=null);

        //    var switches = functionalElementProjections.Select(x => (((IUriNode)x.x).Uri.AbsoluteUri.Split("/").Last(),x.x.GetCoordinate(graph)));

        //    return switches.Select(x => new RailObjectData()
        //    {
        //        Type = typeof(Switch),
        //        Position = x.Item2
        //    }).ToList();

        //}
        private PolyLine3D LinearElementGeometry(IUriNode uriNode)
        {

            List<Curve3D> segments = new List<Curve3D>();

            const string predicateUri = "http://data.europa.eu/949/horizontalAlignments";
           
            var linearElementGeometries = Helper.GetPredicateListValues(graph, uriNode.Uri.AbsoluteUri, predicateUri);
            var coordinates = Helper.GetSubjectsStartingWith(graph, uriNode.Uri.AbsoluteUri.Replace("linearElementGeometry","linearElementProjection"))
                .FirstOrDefault()?
                .GetCoordinates(graph)
                .GetPairsWithOverlap(1);


            for (int i = 0; i < linearElementGeometries.Count; i++)
            {
                var item = linearElementGeometries[i];
                const string lineUri = "http://data.europa.eu/949/horizontalSegmentLine";
                const string arcUri = "http://data.europa.eu/949/horizontalSegmentArc";

                var predicateLineValue = Helper.GetPredicateValue(graph, ((IUriNode)item).Uri.AbsoluteUri, lineUri);
                var predicateArcValue = Helper.GetPredicateValue(graph, ((IUriNode)item).Uri.AbsoluteUri, arcUri);

                if (predicateLineValue != null)
                {
                    segments.Add(Line((IUriNode)predicateLineValue, coordinates[i]));
                }
                else if (predicateArcValue != null)
                {
                    segments.Add(Arc((IUriNode)predicateArcValue, coordinates[i]));
                }
            }

            PolyLine3D poly = new PolyLine3D(segments);

            return poly;
        }

        private Curve3D Line(IUriNode uriNode, (Point3d start, Point3d end) startEnd)
        {
            const string azimuthUri = "http://data.europa.eu/949/azimuth";
            const string elementGeometryPosUri = "http://data.europa.eu/949/elementGeometryPos";

            var azimuthValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, azimuthUri).GetDoubleValue();
            var elementGeometryValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, elementGeometryPosUri).GetDoubleValue();
            var start = startEnd.start;
            var end = startEnd.end;

            Line3D line = new Line3D(start,end);

            return line;
        }
        private Curve3D Arc(IUriNode uriNode, (Point3d start, Point3d end) startEnd)
        {
            const string azimuthUri = "http://data.europa.eu/949/azimuth";
            const string elementGeometryPosUri = "http://data.europa.eu/949/elementGeometryPos";
            const string radiusUri = "http://data.europa.eu/949/radius";

            var azimuthValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, azimuthUri).GetDoubleValue();
            var elementGeometryValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, elementGeometryPosUri).GetDoubleValue();
            var radiusValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, radiusUri).GetDoubleValue() ?? 0;
            var start = startEnd.start;
            var end = startEnd.end;

            Arc3D arc = new Arc3D(start, end, radiusValue);

            return arc;
        }
        public RailModel RailModel()
        {
            var tracks = Tracks();
            //var switchesObject = Switches();

            var railmodel =  new RailModel();

            tracks.ForEach(x=>railmodel.AddTrack(x));

            return railmodel;
        }
    }
}
