using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ToolBoxV2.Infrastracture.Common;

namespace ToolBoxV2.Application.XMLEditor
{
    public class XMLExportService : IXMLExportService
    {
        public void Save(XDocument document, string targetDirectory, string baseName)
        {
            if (!Directory.Exists(targetDirectory))
                Directory.CreateDirectory(targetDirectory);

            var filePath = Path.Combine(targetDirectory, baseName + ".xml");

            // preserve or create declaration
            if (document.Declaration == null)
                document.Declaration = new XDeclaration("1.0", "utf-8", null);
         
            using var sw = new StringWriterWithEncoding(Encoding.UTF8);            
            document.Save(sw, SaveOptions.DisableFormatting);
            File.WriteAllText(filePath, sw.ToString(), new UTF8Encoding(false));
        }
    }
}
