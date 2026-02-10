using RestASPNETcarleyson.Data.Converter.Impl;
using RestASPNETcarleyson.Data.DTO.V1;
using RestASPNETcarleyson.Model;
using RestASPNETcarleyson.Model.Context;
using RestASPNETcarleyson.Repositories;

namespace RestASPNETcarleyson.Services.Implement
{
    public class PersonServicesImplent : IPersonServices
    {
        private IRepository<Person> _repository;
        private readonly PersonConverter _converter;
        public PersonServicesImplent(IRepository<Person> repository)
        {
            _repository = repository;
            _converter = new PersonConverter();
        }
        public List<PersonDTO> FindAll()
        {
            return _converter.ParseList(_repository.FindAll());
        }
        public PersonDTO FindById(long id)
        {
            return _converter.Parse(_repository.FindById(id));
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

        public void Delete(long id)
        {
            _repository.Delete(id);
        }


    }
}
