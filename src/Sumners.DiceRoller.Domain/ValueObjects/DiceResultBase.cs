using System;

namespace Sumners.DiceRoller.Domain.ValueObjects
{
    /// <summary>
    /// Serves as the base class for value objects representing the result of a dice or coin roll.
    /// </summary>
    /// <typeparam name="T">The type of dice or coin that was rolled.</typeparam>
    public abstract class DiceResultBase<T> where T : DiceBase
    {
        /// <summary>
        /// Gets the dice or coin that was rolled.
        /// </summary>
        public T Dice { get; }

        /// <summary>
        /// Gets the result value of the roll.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiceResultBase{T}"/> class.
        /// </summary>
        /// <param name="dice">The dice or coin that was rolled.</param>
        /// <param name="value">The result value of the roll.</param>
        public DiceResultBase(T dice, int value)
        {
            Dice = dice ?? throw new ArgumentNullException(nameof(dice));
            Value = value;
        }
    }
}