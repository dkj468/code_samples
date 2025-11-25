using ComputedProperty.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;

namespace ComputedProperty.Data
{
    public class PersonRepository : IPersonRepository
    {
        private readonly DataContext _personContext;

        public PersonRepository (DataContext PersonContext)
        {
            _personContext = PersonContext;
        }

        public async Task<int> AddPerson(Person person)
        {
            person.CreatedDate = DateTime.Now;
            person.ModifiedDate = DateTime.Now.ToUniversalTime();
            _personContext.Person.Add(person);
            var result = await _personContext.SaveChangesAsync();
            return result;
        }

        public async Task<List<Person>> GetAllPersons()
        {
            return await _personContext.Person.ToListAsync();
        }

        public async Task<Person> GetPersons(int Id)
        {
            return await _personContext.Person.FindAsync(Id);
                            
        }

        private IQueryable<Person> GetPersonQuery()
        {
            return _personContext.Person.AsQueryable();
        }
    }
}
