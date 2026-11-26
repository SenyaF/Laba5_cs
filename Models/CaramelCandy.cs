namespace Laba5_cs.Models
{
    public class CaramelCandy : Sweet
    {
        public string Filling { get; set; } 

        public CaramelCandy(string name, double weight, double sugarContent, string filling)
            : base(name, weight, sugarContent)
        {
            Filling = filling;
        }

        public override string GetDescription() => $"Карамель (начинка: {Filling})";
    }
}
