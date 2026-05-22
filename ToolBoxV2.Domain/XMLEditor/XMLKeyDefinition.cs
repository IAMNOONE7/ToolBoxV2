using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolBoxV2.Domain.XMLEditor
{
    public class XMLKeyDefinition
    {
        // "group" – the element type repeating/updating
        public string ElementName { get; set; }

        // "name" – the attribute that will have [key] in the template
        public string AttributeName { get; set; }

        public string KeyColumnName { get; init; } = "Key";
    }
}
