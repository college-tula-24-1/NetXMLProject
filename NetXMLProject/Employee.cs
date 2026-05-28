using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace NetXMLProject
{
    //[Serializable]
    public class Employee
    {
        public string Name { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public decimal Salary { get; set; }
    }
}
