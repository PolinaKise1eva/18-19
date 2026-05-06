namespace MyProgram
{
    class Product: Tovar //Продукт
    {
        public DateTime ManufactureDate {get; set;}
        public int ShelfLifeDays {get; set;}
        public DateTime ExpirationDate => ManufactureDate.AddDays(ShelfLifeDays);
        public Product(string name, double price, DateTime manufactureDate, int shelflifeDays):base(name, price)
        {
            ManufactureDate = manufactureDate;
            ShelfLifeDays = shelflifeDays;
        }
        public override bool IsExpired(DateTime currentDate)
        {
            return currentDate > ExpirationDate;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Продукт: {Name}");
            Console.WriteLine($"Цена: {Price}");
            Console.WriteLine($"Дата производства: {ManufactureDate:dd.MM.yyyy}");
            Console.WriteLine($"Срок годности (дней): {ShelfLifeDays}");
            Console.WriteLine($"Годен до: {ExpirationDate:dd.MM.yyyy}");
        }

    }
}