using System.ComponentModel;

namespace MyApiProject.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int StockAmount { get; set; }
        public bool IsPublished { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; } //liste kullandım birden fazla veri olursa diye o yüzden buradaki category 
        // kısmını diğer category.cs dosyasından çağırdım onun özelliklerini kullanailmek için
    }
}