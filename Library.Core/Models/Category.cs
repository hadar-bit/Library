using System.ComponentModel.DataAnnotations;

namespace library.Core.Models
{
    public class Category
    {
        [Key]
        public int idCategory { get; set; }
        public String nameCategory { get; set; }
        public  List<Book> Books { get; set; }

    }
}
