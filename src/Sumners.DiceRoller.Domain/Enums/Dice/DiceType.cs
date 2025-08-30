using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Domain.Enums.Dice
{
    public enum DiceType
    {
        Coin = 2,       // Represents a coin (2 sides)
        d4 = 4,         // Represents a 4-sided die
        d6 = 6,         // Represents a 6-sided die
        d8 = 8,         // Represents an 8-sided die
        d10 = 10,       // Represents a 10-sided die
        d12 = 12,       // Represents a 12-sided die
        d20 = 20,       // Represents a 20-sided die
        d100 = 100      // Represents a 100-sided die
    }
}
