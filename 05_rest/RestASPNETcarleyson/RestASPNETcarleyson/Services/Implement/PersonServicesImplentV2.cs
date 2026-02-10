using RestASPNETcarleyson.Data.Converter.Impl;
using RestASPNETcarleyson.Data.DTO.V2;
using RestASPNETcarleyson.Model;
using RestASPNETcarleyson.Repositories;

namespace RestASPNETcarleyson.Services.Implement
{
    public class PersonServicesImplentV2 
    {
        private IRepository<Person> _repository;
        private readonly PersonConverterV2 _converter;
        public PersonServicesImplentV2(IRepository<Person> repository)
        {
            _repository = repository;
            _converter = new PersonConverterV2();
        }
        public PersonDTO Create(PersonDTO person)
        {
            var personEntity = _converter.Parse(person);
            personEntity = _repository.Create(personEntity);
            return _converter.Parse(personEntity);
        }
        public PersonDTO Update(PersonDTO person)
        {
            var personEntity = _converter.Parse(person);
            personEntity = _repository.Update(personEntity);
            return _converter.Parse(personEntity);
        }
    }
}
