using Sumners.DiceRoller.API.Mapping;
using Sumners.DiceRoller.API.Requests;
using Sumners.DiceRoller.API.Responses;
using Sumners.DiceRoller.Application.Interfaces.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.API.Services
{
    public interface IRollDiceService
    {
        RollDiceResult Execute(RollDiceRequest request);
    }

    public class RollDiceService : IRollDiceService
    {
        private readonly IRollDiceUseCase _rollDiceUseCase;

        public RollDiceService(IRollDiceUseCase rollDiceUseCase)
        {
            _rollDiceUseCase = rollDiceUseCase ?? throw new ArgumentNullException(nameof(rollDiceUseCase));
        }

        public RollDiceResult Execute(RollDiceRequest request) =>
            _rollDiceUseCase.Execute(request.ToApplication()).FromApplication();
    }
}
