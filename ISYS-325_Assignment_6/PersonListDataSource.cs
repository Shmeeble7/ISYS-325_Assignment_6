using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISYS_325_Assignment_6
{
    public class PersonListDataSource : IPersonDataSource
    {
        private List<Person> personList;

        public PersonListDataSource()
        {
            personList = new List<Person>();
            for(int i = 0; i < 3; i++)
            {
                personList.Add(new Person
                {
                    Name = $"Person {i + 1}",
                    Phone = "304573xxxx"
                });
            }
        }

        public IEnumerable<Person> GetPerson()
        {
            return personList.ToList();
        }
        public IEnumerable<Person> GetPerson(string filter)
        {
            return personList.Where(p => p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public void SaveChanges()
        {
            //This absence violates the SOLID principle of Dependency Inversion since it forces
            //a reliance on a higher level module rather than abstracting it away
        }
    }
}
