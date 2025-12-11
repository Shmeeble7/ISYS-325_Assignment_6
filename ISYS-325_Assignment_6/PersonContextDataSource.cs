using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISYS_325_Assignment_6
{
    public class PersonContextDataSource : IPersonDataSource
    {
        private PersonContext dbContext;

        public PersonContextDataSource(PersonContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IEnumerable<Person> GetPerson()
        {
            return dbContext.People.Local.ToBindingList();
        }
        public IEnumerable<Person> GetPerson(string filter)
        {
            if (filter == null)
            {
                return GetPerson();
            }
            else
            {
                return dbContext.People.Local.Where(p => p.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            
        }

        public void SaveChanges()
        {
            dbContext.SaveChanges();
        }

    }
}
