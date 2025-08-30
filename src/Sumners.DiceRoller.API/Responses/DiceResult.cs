using Sumners.DiceRoller.API.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.API.Responses
{
    public record DiceResult(DiceType DiceType, int Result);
    
}
