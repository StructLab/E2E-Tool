using ModelToTtl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDS.RDF;

namespace Model.ModelToTtl.ObjectsToTtl
{
    public class Switch(TTLGraph tTLGraph, string name, IUriNode leftBranch, IUriNode rightBranch)
    {
        private TTLGraph TTLGraph { get; set; } = tTLGraph;

        public IUriNode RegisterToGraph()
        {
            var id = name;
            var ID = $"era:{this.GetType().Name.UriNameToLower()}/{id}";
            var g = TTLGraph.G;
            var subject = g.CreateUriNode(ID);

            //props
            g.AddType(subject, id, this.GetType().Name);

            g.AddProperty(subject, "reversalTime", 10u);

            g.AddProperty(subject, "leftBranch", leftBranch);

            g.AddProperty(subject, "rightBranch", rightBranch);

            g.AddProperty(subject, "name", name);

            return subject;
        }
    }
}
