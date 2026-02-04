using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using RestASPNETcarleyson.Model.Base;

namespace RestASPNETcarleyson.Model
{
    [Table("books")]
    public class Book : BaseEntity
    {
        [Required]
        [Column("title", TypeName = "varchar(MAX)")]
        public string Title { get; set; }

        [Required]
        [Column("author", TypeName = "varchar(MAX)")]
        public string Author { get; set; }

        [Required]
        [Column("price")]
        public decimal Price { get; set; }

        [Required]
        [Column("launch_date", TypeName = "datetime2")]
        public DateTime LaunchDate { get; set; }

    }
}
