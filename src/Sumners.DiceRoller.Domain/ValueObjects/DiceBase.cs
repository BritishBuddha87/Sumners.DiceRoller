using Sumners.DiceRoller.Domain.Exceptions;
using Sumners.DiceRoller.Domain.Interfaces;

namespace Sumners.DiceRoller.Domain.ValueObjects
{
    /// <summary>
    /// Represents the base class for dice, providing functionality for rolling and managing dice with a specified
    /// number of sides.
    /// </summary>
    /// <remarks>This abstract class serves as a foundation for dice-related implementations. It provides a
    /// mechanism to roll the dice using a specified random number generator and ensures that the dice have a valid
    /// number of sides. Derived classes can extend this functionality to implement specific types of dice or additional
    /// behaviors.</remarks>
    public abstract class DiceBase
    {

        // The random number generator used to roll the dice.
        private readonly IRandomGenerator _randomGenerator;
        /// <summary>
        /// Gets the number of sides on the dice.
        /// </summary>
        public int Sides { get; }

        /// <summary>
        /// Rolls the dice and returns a random result between 1 and the number of sides (inclusive).
        /// </summary>
        /// <returns>A random integer between 1 and <see cref="Sides"/>, inclusive.</returns>
        /// <exception cref="DiceRollException">Thrown when the random generator returns a value outside the valid range.</exception>
        public int Roll()
        {
            // Use the random generator to get a value in the range [1, Sides + 1), which is [1, Sides] inclusive
            int result = _randomGenerator.Next(1, Sides + 1);

            // Validate the result to ensure it is within the expected range
            if (result < 1 || result > Sides)
                throw new DiceRollException($"Random generator returned invalid dice roll result: {result}. Expected between 1 and {Sides} (inclusive).");

            return result;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Dice"/> class with the specified number of sides and a random generator.
        /// </summary>
        /// <param name="sides">The number of sides on the dice. Must be at least 2.</param>
        /// <param name="randomGenerator">The random number generator to use for rolling the dice.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="sides"/> is less than 2.</exception>
        public DiceBase(int sides, IRandomGenerator randomGenerator)
        {
            // Validate that the dice has at least two sides
            Sides = sides >= 2 ?
                sides :
                throw new ArgumentException($"Dice must have at least two sides. '{sides}' was provided.", nameof(sides));

            _randomGenerator = randomGenerator ?? throw new ArgumentNullException(nameof(randomGenerator));
        }
    }
}