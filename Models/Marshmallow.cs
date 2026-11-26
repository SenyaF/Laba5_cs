namespace Laba5_cs.Models
{
    public class Marshmallow : Sweet
    {
        public bool IsGlazed { get; set; }

        public Marshmallow(string name, double weight, double sugarContent, bool isGlazed)
            : base(name, weight, sugarContent)
        {
            IsGlazed = isGlazed;
        }

        public override string GetDescription() => IsGlazed ? "Зефир в глазури" : "Классический зефир";
    }
}
