using System;

namespace Laba5_cs.Models
{
    public abstract class Sweet : IComparable<Sweet>
    {
        public string Name { get; set; }
        public double Weight { get; set; }       
        public double SugarContent { get; set; } 

        protected Sweet(string name, double weight, double sugarContent)
        {
            Name = name;
            Weight = weight;
            SugarContent = sugarContent;
        }

        public abstract string GetDescription();

        
        public int CompareTo(Sweet? other)
        {
            if (other == null) return 1;
            return Weight.CompareTo(other.Weight);
        }

        public override string ToString()
        {
            return $"{Name} ({GetDescription()}) | Вес: {Weight}г | Сахар: {SugarContent}г";
        }
    }
}
