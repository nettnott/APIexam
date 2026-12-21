namespace ProductsAPIexam.Models
{
    //Шаблон данных, который будет использовать контроллер
    public class Product
    {
        public int Id { get; set; } //идентификатор
        public string Name { get; set; } = ""; //наименование. = "" - защита от null
        public decimal Price { get; set; } //цена, decimal для точности

    }
}
