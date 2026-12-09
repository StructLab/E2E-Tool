using GeoModel.Geometry;
using VDS.RDF;
using INode = VDS.RDF.INode;


namespace TTLtoRailModel.ElementsExtractorHelpers
{
    internal static class Helper
    {
        public static List<IUriNode> GetSubjectsStartingWith(
    IGraph graph,
    string prefix)
        {
            return graph.Triples
                .Select(t => t.Subject)
                .OfType<IUriNode>()
                .Where(s => s.Uri.ToString().StartsWith(
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .ToList();
        }
        public static IUriNode? GetSubject(IGraph graph, string uri)
        {
            var subject = graph.CreateUriNode(new Uri(uri));

            var triple = graph
                .GetTriplesWithSubject(subject)
                .FirstOrDefault();

            return triple != null ? subject : null;
        }
        public static INode? GetPredicateValue(
       IGraph graph,
       string subjectUri,
       string predicateName)
        {
            var subject = GetSubject(graph, subjectUri);

            if (subject == null)
                return null;

            var predicate = graph.CreateUriNode(
                new Uri($"{predicateName}"));

            return graph
                .GetTriplesWithSubjectPredicate(subject, predicate)
                .FirstOrDefault()
                ?.Object;
        }
        public static List<INode> GetPredicateListValues(
    IGraph graph,
    string subjectUri,
    string predicateName)
        {
            var subject = GetSubject(graph, subjectUri);

            if (subject == null)
                return [];

            var predicate = graph.CreateUriNode(
                new Uri($"{predicateName}"));

            var listNode = graph
                .GetTriplesWithSubjectPredicate(subject, predicate)
                .FirstOrDefault()
                ?.Object;

            if (listNode == null)
                return [];

            return graph.GetListItems(listNode).ToList();
        }

        public static List<INode> GetPredicateValues(
    IGraph graph,
    string subjectUri,
    string predicateName)
        {
            var subject = GetSubject(graph, subjectUri);

            if (subject == null)
                return [];

            var predicate = graph.CreateUriNode(
                new Uri($"{predicateName}"));

            return graph
                .GetTriplesWithSubjectPredicate(subject, predicate)
                .Select(t => t.Object)
                .ToList();
        }
      
       
        public static IEnumerable<IUriNode> GetPredicateValue(IGraph graph,string predicateUri)
        {
            var predicate = graph.CreateUriNode(new Uri(predicateUri));

            var elements = graph
            .GetTriplesWithPredicate(predicate)
            .SelectMany(t => t.Object is IUriNode uri
                ? new[] { uri }
                : Array.Empty<IUriNode>())
            .Distinct();

            return elements;
        }
        public static IEnumerable<Point3d> GetCoordinates(this IUriNode uriNode, IGraph graph)
        {

            const string coordinatesUri = "http://data.europa.eu/949/coordinates";

            var coordinates = Helper
                .GetPredicateListValues(graph, uriNode.Uri.AbsoluteUri.Replace("linearElementGeometry", "linearElementProjection"), coordinatesUri)
                .Select(x=>((IUriNode)x).GetCoordinate(graph));
           

            return coordinates;
        }
        public static Point3d GetCoordinate(this IUriNode uriNode, IGraph graph)
        {

      
            const string x = "http://data.europa.eu/949/x";
            const string y = "http://data.europa.eu/949/y";
            const string z = "http://data.europa.eu/949/z";

            var xValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, x).GetDoubleValue();
            var yValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, y).GetDoubleValue();
            var zValue = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri, z).GetDoubleValue();

            return new Point3d(xValue ?? 0,yValue ?? 0, zValue ?? 0);
        }

    }
}
