using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ToolBoxV2.Domain.XMLEditor;

namespace ToolBoxV2.Application.XMLEditor
{        
    // Implemented by:
    // Infrastructure service (XMLReaderService) that performs actual XML parsing    
    
    public interface IXMLReaderService
    {        
        XMLNodeModel LoadXmlAsTree(string filePath);
        
        XMLBlock GetBlockById(string filePath, string nodeId);
    
    }
}
