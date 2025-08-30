using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Application.Features.DiceRoll
{
    public class RollDiceResult : CoinOrDiceRollResultBase<DiceResult, Dice>
    {
        public RollDiceResult(List<DiceResult> diceResults) : base(diceResults)
        { }
    }
}
