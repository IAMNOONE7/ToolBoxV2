using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolBoxV2.Application.XMLEditor
{
    // Replaces XML template placeholders with values from Excel row data
    public class XMLTemplateService : IXMLTemplateService
    {        
        public string ApplyPlaceholders(string templateXml, IDictionary<string, string> values)
        {
            var output = templateXml;
            foreach (var kvp in values)
            {
                var placeholder = $"[{kvp.Key}]";
                output = output.Replace(placeholder, kvp.Value ?? string.Empty);
            }
            return output;
        }
    }
}
