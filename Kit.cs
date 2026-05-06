namespace MyProgram
{
    class Kit: Tovar //Комплект
    {
         public List<Product> Products { get; set; } = new List<Product>();
         public Kit(string name, double price, List<Product> products):base(name, price)
         {
            Products = products;
         }
         public override bool IsExpired(DateTime currentDate)
         {
            return Products.Any(p => p.IsExpired(currentDate));
         }
         public override void PrintInfo()
         {
            Console.WriteLine($"Комплект: {Name}");
            Console.WriteLine($"Цена комплекта: {Price}");
            Console.WriteLine("Состав комплекта:");

            foreach (var product in Products)
            {
                Console.WriteLine("   ");
                product.PrintInfo();
            }
         }
    }
}