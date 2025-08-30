using Sumners.DiceRoller.Domain.Enums.Dice;
using Sumners.DiceRoller.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Domain.ValueObjects
{
    /// <summary>
    /// Represents a coin that can be flipped to simulate a random outcome of heads or tails.
    /// </summary>
    /// <remarks>The <see cref="Coin"/> class provides functionality to simulate a coin flip using a random
    /// number generator. It inherits from the <see cref="Dice"/> class, with a fixed number of sides set to 2,
    /// representing the two possible outcomes: heads and tails.</remarks>
    public class Coin : DiceBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="Coin"/> class with a random generator.
        /// </summary>
        /// <param name="randomGenerator">The random number generator to use for rolling the dice.</param>
        public Coin(IRandomGenerator randomGenerator) : base(2, randomGenerator)
        { }

        /// <summary>
        /// Simulates flipping a coin and returns the resulting side.
        /// </summary>
        /// <remarks>The result is determined randomly and mapped to a value of the <see cref="CoinSide">
        /// enumeration.</remarks>
        /// <returns>The side of the coin that is facing up after the flip, represented as a <see cref="CoinSide">.</returns>
        public CoinSide Flip()
        {
            // Roll the coin and map the result to CoinSide
            return (CoinSide)Roll();
        }
    }
}
