using NetXMLProject;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;


Employee mikky = new()
{
    Name = "Mikky",
    BirthDate = new DateTime(2001, 11, 20),
    Salary = 120000
};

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

XmlSerializer serializer = new XmlSerializer(typeof(Employee));

string fileName = "mikky.xml";
using(FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate))
{
    serializer.Serialize(fs, mikky);
}

XmlSerializer listSerializer = new XmlSerializer(typeof(List<Employee>));
using(FileStream fs = File.OpenWrite("employees_ser.xml"))
{
    listSerializer.Serialize(fs, employees);
}