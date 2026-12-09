using ModelToTtl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDS.RDF;

namespace Model.ModelToTtl.ObjectsToTtl
{
    public class Balise(TTLGraph tTLGraph, IUriNode topologicalCoordinate)
    {
        private TTLGraph TTLGraph { get; set; } = tTLGraph;

        public IUriNode RegisterToGraph()
        {
            var id = Guid.NewGuid().ToString();
            var ID = $"era:{this.GetType().Name.UriNameToLower()}/{id}";
            var g = TTLGraph.G;
            var subject = g.CreateUriNode(ID);

            //props
            g.AddType(subject, id, this.GetType().Name);

            g.AddProperty(subject, "topologicalCoordinate", topologicalCoordinate);

            return subject;
        }
    }
}
