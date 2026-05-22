using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ToolBoxV2.Domain.XMLEditor;

namespace ToolBoxV2.Application.XMLEditor
{
    public interface IXMLNodeEditService
    {
        // Defines how Excel data should be applied to the XML document.
        public enum XMLEditMode
        {
            Generate,   //create new nodes
            Update      //update existing nodes by key
        }

        XDocument Apply(
            XDocument sourceDocument,
            string selectedNodeId,
            string templateXml,
            IEnumerable<IDictionary<string, string>> excelRows,
            XMLEditMode mode,
            XMLKeyDefinition keyDef = null);
    }
}
