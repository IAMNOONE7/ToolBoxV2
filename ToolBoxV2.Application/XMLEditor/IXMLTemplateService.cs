using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolBoxV2.Application.XMLEditor
{
    // Replaces XML template placeholders with values from a data source
    // Implemented by:
    // Infrastructure service (XMLTemplateService) that handles
    // actual string manipulation 
    public interface IXMLTemplateService
    {         
        string ApplyPlaceholders(string templateXml, IDictionary<string, string> values);
    }
}
