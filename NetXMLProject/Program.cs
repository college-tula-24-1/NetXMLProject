using NetXMLProject;
using System.Xml;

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

foreach(Employee employee in employees)
{
    var xmlEmployee = document.CreateElement(employee.GetType().Name.ToLower());
    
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