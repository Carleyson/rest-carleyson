using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RestASPNETcarleyson.Model.Base;

namespace RestASPNETcarleyson.Model
{
    [Table("person")]
    public class Person : BaseEntity
    {
        [Required]
        [Column("first_name", TypeName = "varchar(80)")]
        [MaxLength(80)]
        public string FirstName { get; set; }

        [Required]
        [Column("last_name", TypeName = "varchar(80)")]
        [MaxLength(80)]
        public string LastName { get; set; }

        [Required]
        [Column("address", TypeName = "varchar(100)")]
        [MaxLength(100)]
        public string Address { get; set; }

        [Required]
        [Column("Gender", TypeName = "varchar(6)")]
        [MaxLength(6)]
        public string Gender { get; set; }

        //[NotMapped]
        //public DateTime? BirthDay { get; set; }
    }
}
