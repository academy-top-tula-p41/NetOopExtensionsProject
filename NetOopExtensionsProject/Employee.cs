using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetOopExtensionsProject
{
    public partial class Employee
    {
        public string Name { get; set; } = null!;
        public int Age { get; set; }

        public partial void Print();
        
    }
}
