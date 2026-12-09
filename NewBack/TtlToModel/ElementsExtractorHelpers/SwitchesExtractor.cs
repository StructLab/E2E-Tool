using VDS.RDF;

namespace TTLtoRailModel.ElementsExtractorHelpers
{
    internal class SwitchesExtractor (VDS.RDF.Graph graph)
    {
        const string eraUri = "http://data.europa.eu/949/";
        public void Switchs()
        {
            const string predicateUri = "http://data.europa.eu/949/switch";
            var switches = Helper.GetSubjectsStartingWith(graph, predicateUri);
            foreach (IUriNode item in switches)
            {
                Switch(item);
            }
        }
        private void Switch(IUriNode uriNode)
        {
            var name = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri,$"{eraUri}name");
            var leftBranch = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri,$"{eraUri}leftBranch");
            var rightBranch = Helper.GetPredicateValue(graph, uriNode.Uri.AbsoluteUri,$"{eraUri}rightBranch");

            var elementALeft = Helper.GetPredicateValue(graph, ((IUriNode)leftBranch).Uri.AbsoluteUri, $"{eraUri}elementA");
            var elementBLeft = Helper.GetPredicateValue(graph, ((IUriNode)leftBranch).Uri.AbsoluteUri, $"{eraUri}elementB");
            var isOnOriginOfElementALeft = Helper.GetPredicateValue(graph, ((IUriNode)leftBranch).Uri.AbsoluteUri, $"{eraUri}isOnOriginOfElementA").GetBoolValue();
            var isOnOriginOfElementBLeft = Helper.GetPredicateValue(graph, ((IUriNode)leftBranch).Uri.AbsoluteUri, $"{eraUri}isOnOriginOfElementB").GetBoolValue();


            var elementARight = Helper.GetPredicateValue(graph, ((IUriNode)rightBranch).Uri.AbsoluteUri, $"{eraUri}elementA");
            var elementBRight = Helper.GetPredicateValue(graph, ((IUriNode)rightBranch).Uri.AbsoluteUri, $"{eraUri}elementB");
            var isOnOriginOfElementARight = Helper.GetPredicateValue(graph, ((IUriNode)rightBranch).Uri.AbsoluteUri, $"{eraUri}isOnOriginOfElementA").GetBoolValue();
            var isOnOriginOfElementBRight = Helper.GetPredicateValue(graph, ((IUriNode)rightBranch).Uri.AbsoluteUri, $"{eraUri}isOnOriginOfElementB").GetBoolValue();
        }
    }
}
