using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Laba5_cs.Models;

namespace Laba5_cs.Gift
{
    public class GiftBox : IEnumerable<Sweet>
    {
        public string BoxName { get; set; }
        private readonly List<Sweet> _sweets = new();

        public GiftBox(string boxName)
        {
            BoxName = boxName;
        }

        public void AddSweet(Sweet sweet) => _sweets.Add(sweet);

        public double GetTotalWeight() => _sweets.Sum(s => s.Weight);

        
        public void SortByWeight() => _sweets.Sort();

       
        public void SortBySugar() => _sweets.Sort((s1, s2) => s1.SugarContent.CompareTo(s2.SugarContent));

        
        public IEnumerable<Sweet> FindBySugarRange(double minSugar, double maxSugar)
        {
            return _sweets.Where(s => s.SugarContent >= minSugar && s.SugarContent <= maxSugar);
        }

        public IEnumerator<Sweet> GetEnumerator() => _sweets.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
