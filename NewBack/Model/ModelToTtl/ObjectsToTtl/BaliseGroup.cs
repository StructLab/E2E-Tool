using ModelToTtl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDS.RDF;

namespace Model.ModelToTtl.ObjectsToTtl
{
    public class BaliseGroup(TTLGraph tTLGraph, uint nid_bg, uint nid_c, List<IUriNode>? balises, string bgFunction, string linkOrientationDirection)
    {
        private TTLGraph TTLGraph { get; set; } = tTLGraph;

        public IUriNode RegisterToGraph()
        {
            var id = Guid.NewGuid().ToString();
            var ID = $"era:{this.GetType().Name.UriNameToLower()}/{id}";
            var g = TTLGraph.G;
            var subject = g.CreateUriNode(ID);

            //props
            g.AddType(subject, ID, this.GetType().Name);

            g.AddProperty(subject, "nid_bg", nid_bg);
            g.AddProperty(subject, "nid_c", nid_c);
            g.AddPropertyList(subject, "balises", balises ?? new List<IUriNode>());
            g.AddProperty(subject, "bgFunction", g.CreateUriNode($"concepts:balise-group-function/{bgFunction}"));
            g.AddProperty(subject, "linkOrientationDirection", g.CreateUriNode($"concepts:orientations/{linkOrientationDirection}"));

            return subject;

        }
    }
    
}
