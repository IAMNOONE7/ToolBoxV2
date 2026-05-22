using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ToolBoxV2.Domain.XMLEditor;
using static ToolBoxV2.Application.XMLEditor.IXMLNodeEditService;

namespace ToolBoxV2.Application.XMLEditor
{
    // Applies Excel row data to XML by generating new nodes or updating existing ones
    // uses template placeholders and path-based XML node selection
    public class XMLNodeEditService : IXMLNodeEditService
    {
        private readonly IXMLTemplateService _templateService;      
        public XMLNodeEditService(IXMLTemplateService templateService)
        {
            _templateService = templateService;
        }
     
        public XDocument Apply(
            XDocument sourceDocument,
            string selectedNodeId,
            string templateXml,
            IEnumerable<IDictionary<string, string>> excelRows,
            XMLEditMode mode,
            XMLKeyDefinition keyDef = null)
        {
            var root = sourceDocument.Root ?? throw new InvalidOperationException("XML has no root.");

            // 1) find the selected element in the original doc
            var selectedElement = FindByGeneratedId(root, selectedNodeId, "");
            if (selectedElement == null)
                throw new InvalidOperationException("Selected element not found.");

            switch (mode)
            {
                case XMLEditMode.Generate:
                    return ApplyGenerateMode(sourceDocument, selectedElement, templateXml, excelRows);

                case XMLEditMode.Update:
                    if (keyDef == null)
                        throw new ArgumentNullException(nameof(keyDef), "Key definition is required for update mode.");
                    return ApplyUpdateMode(sourceDocument, selectedElement, templateXml, excelRows, keyDef);

                default:
                    throw new NotSupportedException($"Mode {mode} is not supported.");
            }
        }

        // Generate new nodes from template and replace selected element
        private XDocument ApplyGenerateMode(
            XDocument doc,
            XElement originalElem,
            string templateXml,
            IEnumerable<IDictionary<string, string>> excelRows)
        {
            var replacementNodes = new List<object>();

            foreach (var row in excelRows)
            {
                var filled = _templateService.ApplyPlaceholders(templateXml, row);
                var newElem = XElement.Parse(filled, LoadOptions.PreserveWhitespace);

                // keep generated nodes separated in the output XML
                replacementNodes.Add(new XText(Environment.NewLine + "  "));
                replacementNodes.Add(newElem);
            }

            // Trailing newline padding for nicer diffs
            replacementNodes.Add(new XText(Environment.NewLine + "  "));

            originalElem.ReplaceWith(replacementNodes.ToArray());
            return doc;
        }

        // Update existing elements matched by key definition
        private XDocument ApplyUpdateMode(
            XDocument doc,
            XElement selectedElem,
            string templateXml,
            IEnumerable<IDictionary<string, string>> excelRows,
            XMLKeyDefinition keyDef)
        {            
            var parent = selectedElem.Parent ?? throw new InvalidOperationException("Selected element has no parent.");

            // Search only siblings with the configured element name
            var candidates = parent.Elements()
                       .Where(e => e.Name.LocalName.Equals(keyDef.ElementName, StringComparison.Ordinal))
                       .ToList();

            foreach (var row in excelRows)
            {
                if (!row.TryGetValue(keyDef.KeyColumnName, out var excelKey) || string.IsNullOrWhiteSpace(excelKey))
                    continue;

                var match = candidates.FirstOrDefault(e =>
                {
                    var attr = e.Attribute(keyDef.AttributeName);
                    return attr != null && attr.Value.Equals(excelKey, StringComparison.OrdinalIgnoreCase);
                });

                if (match == null) continue;

                var filled = _templateService.ApplyPlaceholders(templateXml, row);
                var newElem = XElement.Parse(filled, LoadOptions.PreserveWhitespace);
                match.ReplaceWith(new XText(Environment.NewLine + "  "), newElem);
            }

            return doc;
        }

        // Find element by generated path id used by the UI tree
        private XElement? FindByGeneratedId(XElement element, string targetId, string parentPath)
        {
            var index = 0;
            if (element.Parent != null)
            {
                var same = element.Parent.Elements(element.Name).ToList();
                index = same.IndexOf(element);
            }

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

    }
}
