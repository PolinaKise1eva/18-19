using System;
using System.Text.Json.Serialization;

namespace MyProgram{
    [JsonDerivedType(typeof(Product), typeDiscriminator: "product")]
    [JsonDerivedType(typeof(Batch), typeDiscriminator: "batch")]
    [JsonDerivedType(typeof(Kit), typeDiscriminator: "kit")]
    public abstract class Tovar: IComparable<Tovar>
    {
        public string Name {get; set;}
        public double Price {get; set;}
        public Tovar(string name, double price)
        {
            Name = name;
            Price = price;
        }
        public abstract bool IsExpired(DateTime currentDate);
        public abstract void PrintInfo();
        public int CompareTo(Tovar? other)
        {
            if(other == null)
            {
                return 1;
            }
            return Price.CompareTo(other.Price);
        }
    }
}