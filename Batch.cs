namespace MyProgram
{
    class Batch: Tovar //Партия
    {
        public int Quantity {get; set;}
        public DateTime ManufactureDate {get; set;}
        public int ShelfLifeDays {get; set;}
        public DateTime ExpirationDate => ManufactureDate.AddDays(ShelfLifeDays);
        public double TotalPrice => Price * Quantity;
        public Batch(string name, double price, int quantity, DateTime manufactureDate, int shelflifeDays):base(name, price)
        {
            Quantity = quantity;
            ManufactureDate = manufactureDate;
            ShelfLifeDays = shelflifeDays;
        }
        public override bool IsExpired(DateTime currentDate)
        {
            return currentDate > ExpirationDate;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Партия: {Name}");
            Console.WriteLine($"Цена за единицу: {Price}");
            Console.WriteLine($"Количество: {Quantity}");
            Console.WriteLine($"Общая стоимость: {TotalPrice}");
            Console.WriteLine($"Дата производства: {ManufactureDate:dd.MM.yyyy}");
            Console.WriteLine($"Срок годности (дней): {ShelfLifeDays}");
            Console.WriteLine($"Годен до: {ExpirationDate:dd.MM.yyyy}");
        }
    }
}