using ComputedProperty.Models;

namespace ComputedProperty.Data
{
    public interface IPersonRepository
    {
        Task<List<Person>> GetAllPersons();
        Task<Person> GetPersons(int Id);
        Task<int> AddPerson(Person person);
    }
}
