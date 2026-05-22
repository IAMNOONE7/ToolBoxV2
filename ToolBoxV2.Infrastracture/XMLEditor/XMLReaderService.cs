using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ToolBoxV2.Application.Common;
using ToolBoxV2.Application.XMLEditor;
using ToolBoxV2.Domain.XMLEditor;

namespace ToolBoxV2.Infrastracture.XMLEditor
{
    // Reads XML files and converts them into domain tree models used by the app
    public class XMLReaderService : IXMLReaderService
    {
        private readonly IDiagnosticLogger _logger;
        public XMLReaderService(IDiagnosticLogger logger)
        {
            _logger = logger;
        }   
        
        public XMLNodeModel LoadXmlAsTree(string filePath)
        {
            if (!File.Exists(filePath))
            {
                _logger.Error("XML File does not exist.");
                return null;
            }

            // preserve original whitespace for HMI XML files
            var doc = XDocument.Load(filePath, LoadOptions.PreserveWhitespace);
            if (doc.Root is null)
            {
                _logger.Error("XML has no root element.");
                return null;  
            }

            var root = doc.Root;

            return ConvertToModel(root, "");
        }      
        
        public XMLBlock GetBlockById(string filePath, string nodeId)
        {
            if (!File.Exists(filePath))
                _logger.Error("XML File does not exist.");
           
            var doc = XDocument.Load(filePath, LoadOptions.PreserveWhitespace);
            if (doc.Root is null)
            {
                _logger.Error("XML has no root element.");
                return null;   
            }

            var root = doc.Root;

            var element = FindByGeneratedId(root, nodeId, "");
            if (element == null)
                _logger.Error($"Node with id '{nodeId}' not found in XML.");
                        
            return new XMLBlock
            {
                NodeId = nodeId,
                RawXml = element.ToString(SaveOptions.DisableFormatting)
            };
        }
        // Convert XElement tree into XMLNodeModel tree
        private XMLNodeModel ConvertToModel(XElement element, string parentPath)
        {            
            var index = GetIndexAmongSameNamedSiblings(element);
            var currentPath = $"{parentPath}/{element.Name.LocalName}[{index}]";

            var model = new XMLNodeModel
            {
                Id = currentPath,
                Name = element.Name.LocalName,
            };
           
            foreach (var attr in element.Attributes())
            {                
                model.Attributes[attr.Name.LocalName] = attr.Value;
            }
           
            var hasElementChildren = element.Elements().Any();
            if (!hasElementChildren)
            {                
                var text = element.Value?.Trim();
                if (!string.IsNullOrEmpty(text))
                    model.TextContent = text;
            }

            // children (in order!)
            foreach (var child in element.Elements())
            {
                var childModel = ConvertToModel(child, currentPath);
                model.Children.Add(childModel);
            }

            return model;
        }

        // Find XML element by generated path id

        private XElement? FindByGeneratedId(XElement element, string targetId, string parentPath)
        {
            var index = GetIndexAmongSameNamedSiblings(element);
            var currentPath = $"{parentPath}/{element.Name.LocalName}[{index}]";

            if (currentPath == targetId)
                return element;

            foreach (var child in element.Elements())
            {
                var found = FindByGeneratedId(child, targetId, currentPath);
                if (found != null)
                    return found;
            }

            return null;
        }
        // Get index among siblings with the same element name
        private int GetIndexAmongSameNamedSiblings(XElement element)
        {
            if (element.Parent == null)
                return 0;

            var sameNameSiblings = element.Parent
                .Elements(element.Name)
                .ToList();

            return sameNameSiblings.IndexOf(element);
        }
    }
}
