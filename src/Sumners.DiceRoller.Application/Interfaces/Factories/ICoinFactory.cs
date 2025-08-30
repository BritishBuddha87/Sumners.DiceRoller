using Sumners.DiceRoller.Domain.Enums.Dice;
using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Application.Interfaces.Factories
{
    public interface ICoinFactory
    {
        Coin Create();
    }
}
