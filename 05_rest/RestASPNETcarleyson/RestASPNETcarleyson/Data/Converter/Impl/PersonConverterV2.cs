using RestASPNETcarleyson.Data.Converter.Contratc;
using RestASPNETcarleyson.Data.DTO.V2;
using RestASPNETcarleyson.Model;

namespace RestASPNETcarleyson.Data.Converter.Impl
{
    public class PersonConverterV2 : IParser<PersonDTO, Person>, IParser<Person, PersonDTO>
    {
        public Person Parse(PersonDTO origin)
        {
            if (origin == null) return null;
            return new Person
            {
                Id = origin.Id,
                FirstName = origin.FirstName,
                LastName = origin.LastName,
                Address = origin.Address,
                Gender = origin.Gender,
                //BirthDay = origin.BirthDay
            };
        }

        public PersonDTO Parse(Person origin)
        {
            if (origin == null) return null;
            return new PersonDTO
            {
                Id = origin.Id,
                FirstName = origin.FirstName,
                LastName = origin.LastName,
                Address = origin.Address,
                Gender = origin.Gender,
                BirthDay = DateTime.Now // Mocking BirthDay as it's not present in the Person model. In a real scenario, you would need to handle this appropriately.
                //BirthDay = origin.BirthDay ?? DateTime.Now
            };
        }

        public List<Person> ParseList(List<PersonDTO> origin)
        {

            if (origin == null) return null;
            return origin.Select(item => Parse(item)).ToList();
        }
        public List<PersonDTO> ParseList(List<Person> origin)
        {
            if (origin == null) return null;
            return origin.Select(item => Parse(item)).ToList();
        }
    }
}
