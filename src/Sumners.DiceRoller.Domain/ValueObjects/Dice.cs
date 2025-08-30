using Sumners.DiceRoller.Domain.Interfaces;
using Sumners.DiceRoller.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Domain.ValueObjects
{
    /// <summary>
    /// Represents a dice with a specified number of sides and provides functionality to roll it using a random generator.
    /// </summary>
    /// <remarks>
    /// The <see cref="Dice"/> class inherits from <see cref="DiceBase"/> and implements the functionality
    /// </remarks>
    public class Dice : DiceBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Dice"/> class with the specified number of sides and a random generator.
        /// </summary>
        /// <param name="sides">The number of sides on the dice. Must be at least 2.</param>
        /// <param name="randomGenerator">The random number generator to use for rolling the dice.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="sides"/> is less than 2.</exception>
        public Dice(int sides, IRandomGenerator randomGenerator) : base(sides, randomGenerator)
        {
        }
    }
}
