using Laba5_cs.Gift;
using Laba5_cs.Models;

namespace Laba5_cs.Builders
{
    public class NewYearGiftBuilder : IGiftBuilder
    {
        private GiftBox _giftBox;

        public NewYearGiftBuilder()
        {
            _giftBox = new GiftBox("Стандартный новогодний набор");
        }

        public IGiftBuilder SetBoxName(string name)
        {
            _giftBox.BoxName = name;
            return this;
        }

        public IGiftBuilder AddSweet(Sweet sweet)
        {
            _giftBox.AddSweet(sweet);
            return this;
        }

        public GiftBox Build()
        {
            var result = _giftBox;
            _giftBox = new GiftBox("Стандартный новогодний набор");
            return result;
        }
    }
}
