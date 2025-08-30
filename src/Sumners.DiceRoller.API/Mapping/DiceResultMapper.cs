using Sumners.DiceRoller.API.Responses;
using Sumners.DiceRoller.Domain.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.API.Mapping
{
    internal static class DiceResultMapper
    {
        internal static List<DiceResult> FromDomain(this IEnumerable<Sumners.DiceRoller.Domain.ValueObjects.DiceResult> domainResults) =>
            domainResults.Select(x => x.FromDomain()).ToList();

        internal static DiceResult FromDomain(this Sumners.DiceRoller.Domain.ValueObjects.DiceResult domainResult) =>
            new DiceResult(domainResult.Dice.GetDiceType().FromDomain(), domainResult.Value);

    }
}
