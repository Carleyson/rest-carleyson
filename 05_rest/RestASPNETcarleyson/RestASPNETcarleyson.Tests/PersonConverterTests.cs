using System;
using System.Collections.Generic;
using System.Text;
using RestASPNETcarleyson.Data.DTO.V2;
using RestASPNETcarleyson.Model;
using RestASPNETcarleyson.Data.Converter.Impl;
using FluentAssertions;

namespace RestASPNETcarleyson.Tests
{
    public class PersonConverterTests
    {
        private readonly PersonConverterV2 _converter;
        public PersonConverterTests()
        {
            _converter = new PersonConverterV2();
        }

        //PersonDTO to Person conversion test
        [Fact]
        public void Parse_ShouldConvertPersonDTOToPerson()
        {
            // Arrange: prepare the data, objects, and dependencies required for the test
            var dto = new PersonDTO
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                Gender = "Male",
                BirthDay = new DateTime(2000, 1, 1)
            };

            var expectedPerson = new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                Gender = "Male",
            };

            //act: execute the method being tested
            var person = _converter.Parse(dto);


            //Assert: define the expected outcome of the test
            person.Should().NotBeNull();
            person.Id.Should().Be(expectedPerson.Id);
            person.FirstName.Should().Be(expectedPerson.FirstName);
            person.LastName.Should().Be(expectedPerson.LastName);
            person.Address.Should().Be(expectedPerson.Address);
            person.Gender.Should().Be(expectedPerson.Gender);
        }
        [Fact]
        public void Parse_NullPersonDTO_ShouldReturnNull()
        {
            // Arrange
            PersonDTO dto = null;
            // Act
            var person = _converter.Parse(dto);
            // Assert
            person.Should().BeNull();
        }

        // Person <- PersonDTO conversion tests
        [Fact]
        public void Parse_ShouldConvertPersonToPersonDTO()
        {
            // Arrange: prepare the data, objects, and dependencies required for the test
            var entity = new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                Gender = "Male",
                //BirthDay = new DateTime(2000, 1, 1)
            };

            var expectedPerson = new PersonDTO
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                Gender = "Male",
            };

            //act: execute the method being tested
            var person = _converter.Parse(entity);


            //Assert: define the expected outcome of the test
            person.Should().NotBeNull();
            person.Id.Should().Be(expectedPerson.Id);
            person.FirstName.Should().Be(expectedPerson.FirstName);
            person.LastName.Should().Be(expectedPerson.LastName);
            person.Address.Should().Be(expectedPerson.Address);
            person.Gender.Should().Be(expectedPerson.Gender);
            person.Should().BeEquivalentTo(expectedPerson, options => options.Excluding(person => person.BirthDay));
            person.BirthDay.Should().NotBeNull();
        }

        [Fact]
        public void Parse_NullPerson_ShouldReturnNull()
        {
            // Arrange
            Person dto = null;
            // Act
            var person = _converter.Parse(dto);
            // Assert
            person.Should().BeNull();
        }
        [Fact]
        public void ParseList_ShouldConvertPersonDTOListToPersonList()
        {
            // Arrange
            var dtoList = new List<PersonDTO>
            {
                //arrange
                new PersonDTO
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Address = "123 Main St",
                    Gender = "Male",
                    BirthDay = new DateTime(2000, 1, 1)
                },
                new PersonDTO
                {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Address = "456 Elm St",
                    Gender = "Female",
                    BirthDay = new DateTime(1995, 5, 15)
                }
            };
            //act
            var personList = _converter.ParseList(dtoList);
            //Assert
            personList.Should().NotBeNull();
            personList.Should().HaveCount(2);
            personList[0].Should().BeEquivalentTo(new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                Gender = "Male",
                //BirthDay = new DataTime(1989, 10, 2)
            });
            personList[1].Should().BeEquivalentTo(new Person
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith",
                Address = "456 Elm St",
                Gender = "Female",
            });
            personList[0].FirstName.Should().Be("John");
            personList[1].FirstName.Should().Be("Jane");
        }

        [Fact]
        public void Parse_NullListPersonDTOShouldReturnNull()
        {
            List<PersonDTO> dTO = null;
            var listPerson = _converter.ParseList(dTO);
            listPerson.Should().BeNull();
        }
        [Fact]
        public void ParseList_ShouldConvertPersonListToPersonDTOList()
        {
            // Arrange
            var dtoList = new List<Person>
            {
                //arrange
                new Person
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Address = "123 Main St",
                    Gender = "Male",
                    //BirthDay = new DateTime(2000, 1, 1)
                },
                new Person
                {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Address = "456 Elm St",
                    Gender = "Female",
                    //BirthDay = new DateTime(1995, 5, 15)
                }
            };
            //act
            var personList = _converter.ParseList(dtoList);
            //Assert
            personList.Should().NotBeNull();
            personList.Should().HaveCount(2);
            personList[0].Should().BeEquivalentTo(new PersonDTO
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                Gender = "Male",
                BirthDay = new DateTime(1989, 10, 2)
            }, options => options.Excluding(person => person.BirthDay));
            personList[1].Should().BeEquivalentTo(new PersonDTO
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith",
                Address = "456 Elm St",
                Gender = "Female",
                BirthDay = new DateTime(1995, 5, 15)
            }, options => options.Excluding(person => person.BirthDay));
            personList[0].FirstName.Should().Be("John");
            personList[1].FirstName.Should().Be("Jane");
        }

        [Fact]
        public void Parse_NullListPersonShouldReturnNull()
        {
            List<Person> dTO = null;
            var listPerson = _converter.ParseList(dTO);
            listPerson.Should().BeNull();
        }
    }
}    
