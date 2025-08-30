using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Application.Interfaces.Features;
using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Application.Features.DiceRoll
{
    /// <summary>
    /// Application-level use case for rolling a set number of identical dice types.
    /// </summary>
    /// <remarks>
    /// This class orchestrates a standard dice roll operation using a specified dice type (e.g. "d6")
    /// and quantity. It leverages the IDiceFactory interface to create dice instances and returns
    /// aggregated roll results. Ideal for basic fixed-type roll scenarios.
    /// </remarks>
    public class RollDiceUseCase : IRollDiceUseCase
    {
        /// <summary>
        /// Factory for creating dice instances.
        /// </summary>
        private readonly IDiceFactory _diceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="RollDiceUseCase"/> class.
        /// </summary>
        /// <param name="diceFactory">
        /// The factory used to create dice instances.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="diceFactory"/> is null.
        /// </exception>
        public RollDiceUseCase(IDiceFactory diceFactory)
        {
            _diceFactory = diceFactory ?? throw new ArgumentNullException(nameof(diceFactory));
        }

        /// <summary>
        /// Executes the dice rolling use case based on the provided request.
        /// </summary>
        /// <param name="request">
        /// The request containing the type and quantity of dice to roll.
        /// </param>
        /// <returns>
        /// A result containing the rolled dice results.
        /// </returns>
        public RollDiceResult Execute(RollDiceRequest request)
        {
            var diceResults = new ConcurrentBag<DiceResult>();

            Parallel.ForEach(
                source: Enumerable.Range(1, request.Quantity),
                body: _ =>
                {
                    // Create a new dice instance using the factory
                    var dice = _diceFactory.Create(request.DiceType);

                    // Create a DiceResult object and add it to the results list
                    diceResults.Add(new DiceResult(dice, dice.Roll()));
                });

            return new RollDiceResult(diceResults.ToList());
        }
    }
}
