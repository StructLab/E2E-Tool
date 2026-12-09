using GeoModel.Rail;
using ModelToTtl;
using VDS.RDF.Parsing;

namespace TTLtoRailModel
{
    public class TTLreader
    {
        public  TTLGraph Graph { get; set; } = new TTLGraph(string.Empty);
        public RailModel Read(string filePath)
        {
            FileLoader.Load(Graph.G, filePath);

            ElementsExtractor elementsExtractor = new ElementsExtractor(Graph.G);
            
            return elementsExtractor.Extract();
        }
    }
}
