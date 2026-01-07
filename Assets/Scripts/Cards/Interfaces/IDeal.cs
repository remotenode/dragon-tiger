using System.Collections.Generic;

namespace Playmex.Cards.Deal
{
    public interface IDeal
    {
        Card Deal(int hashedCard);
    }
}
