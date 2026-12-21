using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCatalogMVC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите наименование товара")]
        [StringLength(150)]
        [Display(Name = "Наименование")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше нуля")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Цена (руб.)")]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Некорректное количество")]
        [Display(Name = "Остаток на складе")]
        public int Stock { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}