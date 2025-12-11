using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISYS_325_Assignment_6
{
    public interface IPersonDataSource
    {
        public IEnumerable<Person> GetPerson();
        public IEnumerable<Person> GetPerson(string filter);
        public void SaveChanges();

    }
}
