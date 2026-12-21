using System.ComponentModel.DataAnnotations;

namespace ProductCatalogMVC.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории")]
        [StringLength(100)]
        [Display(Name = "Название категории")]
        public string Title { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Примечание")]
        public string? Note { get; set; }

        public List<Product> Products { get; set; } = new();
    }
}