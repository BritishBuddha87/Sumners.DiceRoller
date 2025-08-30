using Sumners.DiceRoller.Domain.Enums.Dice;
using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Application.Interfaces.Factories
{
    /// <summary>
    /// Defines methods for creating dice objects and sets based on specified parameters.
    /// </summary>
    /// <remarks>This interface provides functionality to create individual dice or a set of dice based on a
    /// string expression. Implementations of this interface are responsible for parsing the input and generating the
    /// appropriate dice objects.</remarks>
    public interface IDiceFactory
    {
        /// <summary>
        /// Parses a string representation of dice expressions and creates a collection of <see cref="Dice"/> objects.
        /// </summary>
        /// <remarks>The method expects the dice expression to follow a standard format, such as "NdX",
        /// where "N" is the number of dice and "X" is the number of sides on each die. Multiple expressions can be
        /// combined using "+". For example, "2d6+1d8" creates two six-sided dice and one eight-sided die.</remarks>
        /// <param name="diceExpression">A string containing dice expressions in a specific format, such as "2d6+1d8". Each expression specifies the
        /// number and type of dice to create.</param>
        /// <returns>An enumerable collection of <see cref="Dice"/> objects representing the parsed dice expressions. If the
        /// input string is empty or invalid, the collection will be empty.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the dice expression is null or empty.</exception>
        /// <exception cref="ArgumentException">Thrown when the dice expression format is invalid.</exception>
        IEnumerable<Dice> CreateFromString(string diceExpression);

        /// <summary>
        /// Creates a new dice object with the specified number of sides.
        /// </summary>
        /// <param name="sides">The number of sides for the dice. Must be greater than or equal to 2.</param>
        /// <returns>A <see cref="Dice"/> instance representing a dice with the specified number of sides.</returns>
        Dice Create(int sides);

        /// <summary>
        /// Creates a new dice instance based on the specified dice type.
        /// </summary>
        /// <param name="diceType">The type of dice to create. Must be a valid <see cref="DiceType"/> value.</param>
        /// <returns>A <see cref="Dice"/> object representing the created dice.</returns>
        Dice Create(DiceType diceType);
    }
}
