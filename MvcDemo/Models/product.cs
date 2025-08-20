
// adding data annotation for validation purpose
using System.ComponentModel.DataAnnotations;
namespace MvcDemo.Models
{
    public class Product
    {
        public int Id { get; set; }



        [Required(ErrorMessage="Name is requried")]
        public string? Name { get; set; }


        [Range(0.01, 10000.00, ErrorMessage = "Price must be between $0.01 and $10,000.00.")]
        public decimal Price { get; set; }

    }
}
