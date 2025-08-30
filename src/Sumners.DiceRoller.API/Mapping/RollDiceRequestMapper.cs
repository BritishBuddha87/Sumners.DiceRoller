using Sumners.DiceRoller.API.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.API.Mapping
{
    internal static class RollDiceRequestMapper
    {
        internal static Sumners.DiceRoller.Application.Features.DiceRoll.RollDiceRequest ToApplication(this RollDiceRequest apiRequest) =>
            new Sumners.DiceRoller.Application.Features.DiceRoll.RollDiceRequest(apiRequest.DiceType.ToDomain(), apiRequest.Quantity);

        internal static RollDiceRequest FromApplication(this Sumners.DiceRoller.Application.Features.DiceRoll.RollDiceRequest applicationRequest) =>
            new RollDiceRequest(applicationRequest.DiceType.FromDomain(), applicationRequest.Quantity);
    }
}
