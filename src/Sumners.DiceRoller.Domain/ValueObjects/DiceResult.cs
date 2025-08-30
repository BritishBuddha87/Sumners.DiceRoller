using System;

namespace Sumners.DiceRoller.Domain.ValueObjects
{
    /// <summary>
    /// Represents the result of rolling a dice, including the dice instance and the rolled value.
    /// </summary>
    public class DiceResult : DiceResultBase<Dice>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DiceResult"/> class.
        /// </summary>
        /// <param name="dice">The <see cref="Dice"/> that was rolled.</param>
        /// <param name="value">The result value of the dice roll.</param>
        public DiceResult(Dice dice, int value) : base(dice, value)
        { }
    }
}
