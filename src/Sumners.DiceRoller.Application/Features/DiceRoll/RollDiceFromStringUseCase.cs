using Sumners.DiceRoller.Application.Exceptions;
using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Application.Interfaces.Features;
using Sumners.DiceRoller.Domain.Exceptions;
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
    /// Application-level use case for evaluating and executing dice rolls from a formatted string expression.
    /// </summary>
    /// <remarks>
    /// This class parses composite dice expressions like "2d6 + 1d8 + 1d20" and performs corresponding rolls
    /// using the IDiceFactory. It supports flexible input and mixed dice types, returning a unified result
    /// with total value and critical hit detection. Designed for more dynamic, user-defined rolling scenarios.
    /// </remarks>
    public class RollDiceFromStringUseCase : IRollDiceFromStringUseCase
    {
        private readonly IDiceFactory _diceFactory;

        public RollDiceFromStringUseCase(IDiceFactory diceFactory)
        {
            _diceFactory = diceFactory ?? throw new ArgumentNullException(nameof(diceFactory));
        }

        /// <summary>
        /// Executes the dice rolling use case based on the provided dice expression string.
        /// </summary>
        /// <remarks>The method expects the dice expression to follow a standard format, such as "NdX",
        /// where "N" is the number of dice and "X" is the number of sides on each die. Multiple expressions can be
        /// combined using "+". For example, "2d6+1d8" creates two six-sided dice and one eight-sided die.</remarks>
        /// <param name="diceExpression">A string containing dice expressions in a specific format, such as "2d6+1d8". Each expression specifies the
        /// number and type of dice to create.</param>
        /// <returns>A result containing the rolled dice results.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the dice expression is null or empty.</exception>
        /// <exception cref="ArgumentException">Thrown when the dice expression format is invalid.</exception>
        public RollDiceResult Execute(string diceExpression)
        {
            var diceResults = new ConcurrentBag<DiceResult>();

            var diceCollection = _diceFactory.CreateFromString(diceExpression);


            if (diceCollection == null || !diceCollection.Any())
                throw new InvalidDiceExpressionException("The dice expression is invalid or does not produce any dice.");

            Parallel.ForEach(
                source: diceCollection,
                body: dice =>
                {
                    // Create a DiceResult object and add it to the results list
                    diceResults.Add(new DiceResult(dice, dice.Roll()));
                });

            return new RollDiceResult(diceResults.ToList());
        }
    }
}
