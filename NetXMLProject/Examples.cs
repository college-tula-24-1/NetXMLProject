using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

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

        public static void XmlEditDocumentExample()
        {
            //XmlNode node;
            //XmlDocument doc;
            //XmlElement element;
            //XmlAttribute attribute;
            //XmlText text;

            List<Employee> employees = new()
            {
                new()
                {
                    Name = "Mikky",
                    BirthDate = new DateTime(2001, 11, 20),
                    Salary = 120000
                },

                new()
                {
                    Name = "Poppy",
                    BirthDate = new DateTime(1999, 4, 12),
                    Salary = 130000
                },
            };

            XmlDocument document = new XmlDocument();
            XmlElement root = document.CreateElement("employees");
            document.AppendChild(root);

            foreach (Employee employee in employees)
            {
                var xmlEmployee = document.CreateElement(employee.GetType().Name.ToLower());

                var xmlPosition = document.CreateAttribute("position");
                var xmlPositionValue = document.CreateTextNode("manager");
                xmlPosition.AppendChild(xmlPositionValue);

                xmlEmployee.Attributes.Append(xmlPosition);

                var xmlName = document.CreateElement(nameof(employee.Name).ToLower());
                var xmlNameValue = document.CreateTextNode(employee.Name);
                xmlName.AppendChild(xmlNameValue);

                var xmlDate = document.CreateElement(nameof(employee.BirthDate).ToLower());
                var xmlDateValue = document.CreateTextNode(employee.BirthDate.ToShortDateString());
                xmlDate.AppendChild(xmlDateValue);

                var xmlSalary = document.CreateElement(nameof(employee.Salary).ToLower());
                var xmlSalaryValue = document.CreateTextNode(employee.Salary.ToString());
                xmlSalary.AppendChild(xmlSalaryValue);

                xmlEmployee.AppendChild(xmlName);
                xmlEmployee.AppendChild(xmlDate);
                xmlEmployee.AppendChild(xmlSalary);

                root.AppendChild(xmlEmployee);
            }

            document.Save("employees.xml");
        }

        public static void XmlLinqExample()
        {
            List<Employee> employees = new()
            {
                new()
                {
                    Name = "Mikky",
                    BirthDate = new DateTime(2001, 11, 20),
                    Salary = 120000
                },

                new()
                {
                    Name = "Poppy",
                    BirthDate = new DateTime(1999, 4, 12),
                    Salary = 130000
                },
            };

            string fileName = "employees_linq.xml";

            XDocument document = new XDocument();
            XElement root = new XElement("employees");
            document.Add(root);

            //foreach(Employee employee in employees)
            //{
            //    XElement xEmployee = new XElement(employee.GetType().Name.ToLower());
            //    XAttribute xPosition = new XAttribute("position", "manager");
            //    xEmployee.Add(xPosition);

            //    XElement xName = new(nameof(employee.Name).ToLower(), employee.Name);
            //    XElement xDate = new(nameof(employee.BirthDate).ToLower(), employee.BirthDate.ToShortDateString());
            //    XElement xSalary = new(nameof(employee.Salary).ToLower(), employee.Salary);
            //    xEmployee.Add(xName);
            //    xEmployee.Add(xDate);
            //    xEmployee.Add(xSalary);

            //    root.Add(xEmployee);
            //}

            foreach (Employee employee in employees)
            {
                XElement xEmployee = new XElement(employee.GetType().Name.ToLower(),
                    new XAttribute("position", "manager"),
                    new XElement(nameof(employee.Name).ToLower(), employee.Name),
                    new XElement(nameof(employee.BirthDate).ToLower(), employee.BirthDate.ToShortDateString()),
                    new XElement(nameof(employee.Salary).ToLower(), employee.Salary)
                    );
                root.Add(xEmployee);
            }

            document.Save(fileName);
        }

        public static void XmlXPathExample()
        {
            string fileName = "employees_linq.xml";

            XmlDocument doc = new XmlDocument();
            doc.Load(fileName);
            XmlElement? root = doc.DocumentElement;

            var childNodes = root?.SelectNodes("*");
            foreach (XmlNode node in childNodes)
            {
                Console.WriteLine(node.OuterXml);
                Console.WriteLine(node.SelectSingleNode("@position")?.Value);

                var childs = node.SelectNodes("*");
                foreach (XmlNode n in childs)
                {
                    Console.WriteLine($"\t{n.Name}: {n.InnerText}");
                }

                Console.WriteLine();
            }
        }
    }
}
