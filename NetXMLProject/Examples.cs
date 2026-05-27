using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NetXMLProject
{
    static class Examples
    {
        public static void XmlDocWelcomeExample()
        {
            XmlDocument document = new XmlDocument();
            document.Load("data.xml");

            var root = document.DocumentElement;

            if (root is null) return;

            foreach (XmlNode node in root)
            {
                Console.WriteLine(node.Name);
                var attrs = node.Attributes;
                foreach (XmlAttribute attr in attrs)
                    Console.WriteLine($"\t{attr.Name} {attr.Value}");
                foreach (XmlNode child in node.ChildNodes)
                    //if(child.Name.ToLower() == "salary")
                    Console.WriteLine($"\t\t{child.Name}: {child.InnerText}");
            }
        }
    }
}
