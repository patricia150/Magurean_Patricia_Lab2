using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Magurean_Patricia_Lab2.Models
{
    public class Author
    {
      //  [Key]
      //  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        [Display(Name ="First Name")]
        public string FirstName { get; set; } 
        [Display(Name ="Last Name")]
        public string LastName { get; set; }
        public ICollection<Book>? Books { get; set; } // autorul are mai multe cărți
    }
}
