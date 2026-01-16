namespace Pronia.ViewModels
{
    public class BasketItemVM
    {
        public int Id { get; set; }
        public int Count { get; set; }
        
        // Эти свойства мы будем заполнять из базы данных перед тем, как показать корзину
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
    }
}