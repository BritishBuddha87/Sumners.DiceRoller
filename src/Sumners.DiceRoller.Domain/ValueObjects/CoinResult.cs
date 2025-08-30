using Sumners.DiceRoller.Domain.Enums.Dice;
using System;

namespace Sumners.DiceRoller.Domain.ValueObjects
{
    /// <summary>
    /// Represents the result of flipping a coin, including the coin instance, the integer result, and the resulting side as an enum.
    /// </summary>
    public class CoinResult : DiceResultBase<Coin>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CoinResult"/> class.
        /// </summary>
        /// <param name="coin">The <see cref="Coin"/> that was flipped.</param>
        /// <param name="value">The integer result of the coin flip.</param>
        public CoinResult(Coin coin, int value) : base(coin, value)
        { }

        /// <summary>
        /// Gets the side of the coin that was the result of the flip, as a <see cref="CoinSide"/> enum value.
        /// </summary>
        public CoinSide Side => (CoinSide)Value;
    }
}
