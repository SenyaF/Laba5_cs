using Laba5_cs.Gift;
using Laba5_cs.Models;

namespace Laba5_cs.Builders
{
    public interface IGiftBuilder
    {
        IGiftBuilder SetBoxName(string name);
        IGiftBuilder AddSweet(Sweet sweet);
        GiftBox Build();
    }
}
