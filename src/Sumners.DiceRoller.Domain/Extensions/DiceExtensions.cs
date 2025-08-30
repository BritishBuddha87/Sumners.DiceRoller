using Sumners.DiceRoller.Domain.Enums.Dice;
using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Domain.Extensions
{
    // <summary>
    /// Provides extension methods for Dice to support
    /// specialized roll types and post-roll processing.
    /// </summary>
    public static class DiceExtensions
    {
        /// <summary>
        /// Rolls the dice and post-processes the result according to the specified type.
        /// </summary>
        /// <param name="dice">The Dice instance.</param>
        /// <param name="rollType">The semantic type of roll (e.g., Advantage, Disadvantage).</param>
        /// <returns>The final roll value after applying the roll type logic.</returns>
        public static int RollWithType(this Dice dice, RollType rollType)
        {
            switch (rollType)
            {
                case RollType.Standard:
                    // Just a normal roll
                    return dice.Roll();

                case RollType.Advantage:
                    // Roll twice, take the higher
                    var first = dice.Roll();
                    var second = dice.Roll();
                    return Math.Max(first, second);

                case RollType.Disadvantage:
                    // Roll twice, take the lower
                    first = dice.Roll();
                    second = dice.Roll();
                    return Math.Min(first, second);

                default:
                    // Fallback to standard if new types are added later
                    return dice.Roll();
            }
        }

        /// <summary>
        /// Rolls a collection of dice with optional roll-type logic.
        /// </summary>
        /// <param name="diceSet">
        /// A non-empty, read-only collection of Dice.
        /// </param>
        /// <param name="rollType">
        /// Determines if rolls are standard, advantage, or disadvantage.
        /// </param>
        /// <returns>
        /// The summed result of all processed rolls.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown if diceSet is null or has zero elements.
        /// </exception>
        public static int Roll(this IReadOnlyCollection<Dice> diceSet, RollType rollType = RollType.Standard)
        {
            if (diceSet == null || diceSet.Count == 0)
                throw new ArgumentException("Dice set cannot be null or empty.", nameof(diceSet));

            switch (rollType)
            {
                case RollType.Advantage:
                    // Roll each die twice, take the higher for each, then sum
                    return diceSet.Sum(d => Math.Max(d.Roll(), d.Roll()));
                case RollType.Disadvantage:
                    // Roll each die twice, take the lower for each, then sum
                    return diceSet.Sum(d => Math.Min(d.Roll(), d.Roll()));
                case RollType.Standard: // Just roll each die and sum the results
                default: // Fallback to standard if new types are added later
                    return diceSet.Sum(d => d.Roll());
            }
        }

        public static DiceType GetDiceType(this Dice dice) => DiceType
            .GetValues(typeof(DiceType))
            .Cast<DiceType>()
            .FirstOrDefault(dt => (int)dt == dice.Sides);
    }
}
