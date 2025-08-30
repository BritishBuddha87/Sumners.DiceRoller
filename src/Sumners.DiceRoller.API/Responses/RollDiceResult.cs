using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.API.Responses
{
    public record RollDiceResult(IReadOnlyList<DiceResult> Results)
    {
        public int Total => Results.Select(x => x.Result).Sum();

        public override string ToString()
        {
            return $"Rolls: {string.Join(", ", Results.Select(x => x.Result))} | Total: {Total}";
        }
    }


}
