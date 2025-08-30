using Sumners.DiceRoller.API.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.API.Mapping
{
    internal static class RollDiceResultMapper
    {
        internal static RollDiceResult FromApplication(this Sumners.DiceRoller.Application.Features.DiceRoll.RollDiceResult applicationResult) =>
            new RollDiceResult(applicationResult.Results.FromDomain());
    }
}
