using Sumners.DiceRoller.Application.Features.DiceRoll;

namespace Sumners.DiceRoller.Application.Interfaces.Features
{
    /// <summary>
    /// Application-level use case for rolling a set number of identical dice types.
    /// </summary>
    /// <remarks>
    /// This class orchestrates a standard dice roll operation using a specified dice type (e.g. "d6")
    /// and quantity. It leverages the IDiceFactory interface to create dice instances and returns
    /// aggregated roll results. Ideal for basic fixed-type roll scenarios.
    /// </remarks>
    public interface IRollDiceUseCase
    {
        /// <summary>
        /// Executes the dice rolling use case based on the provided request.
        /// </summary>
        /// <param name="request">
        /// The request containing the type and quantity of dice to roll.
        /// </param>
        /// <returns>
        /// A result containing the rolled dice results.
        /// </returns>
        RollDiceResult Execute(RollDiceRequest request);
    }
}