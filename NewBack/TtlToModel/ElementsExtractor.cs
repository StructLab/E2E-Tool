using GeoModel.Rail;
using TTLtoRailModel.ElementsExtractorHelpers;
using VDS.RDF;

namespace TTLtoRailModel
{
    internal class ElementsExtractor (IGraph graph)
    {
        public RailModel Extract ()
        {
            TracksExtractor tracksExtractor = new TracksExtractor(graph);
    
            return tracksExtractor.RailModel();
     
        }
    }
}
