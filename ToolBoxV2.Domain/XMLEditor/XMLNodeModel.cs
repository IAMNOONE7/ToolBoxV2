using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolBoxV2.Domain.XMLEditor
{
    // tree model used to display and reference XML nodes in the app
    public class XMLNodeModel
    {        
        public string Id { get; set; } = string.Empty;         // generated id so UI can refer to it
        public string Name { get; set; } = string.Empty;        // element name (Screen, Group, Tag)
       
        public Dictionary<string, string> Attributes { get; set; } = new();  // XML attributes for this element
        public List<XMLNodeModel> Children { get; set; } = new();  // Child elements in original XML order

        // optional small text for UI
        public string? TextContent { get; set; }             
              
        public bool HasChildren => Children.Count > 0;
    }
}
