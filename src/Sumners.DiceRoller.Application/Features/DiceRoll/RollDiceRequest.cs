using Sumners.DiceRoller.Domain.Enums.Dice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Application.Features.DiceRoll
{
    /// <summary>
    /// Represents a request to roll one or more dice of a specified type.
    /// </summary>
    public class RollDiceRequest
    {
        /// <summary>
        /// Gets or sets the type of dice to roll (e.g., d6, d20).
        /// </summary>
        public DiceType DiceType { get; set; }

        /// <summary>
        /// Gets or sets the number of dice to roll.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="RollDiceRequest"/> class with the specified dice type and quantity.
        /// </summary>
        /// <param name="diceType">The type of dice to roll.</param>
        /// <param name="quantity">The number of dice to roll. Must be greater than zero.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="quantity"/> is less than or equal to zero.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="diceType"/> is not a valid value of <see cref="DiceType"/>.</exception>
        public RollDiceRequest(DiceType diceType, int quantity)
        {
            // Validate that the quantity is greater than zero
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

            // Validate that the dice type is defined in the DiceType enum
            if (!Enum.IsDefined(typeof(DiceType), diceType))
                throw new ArgumentOutOfRangeException(nameof(diceType), "Invalid dice type specified.");

            DiceType = diceType;
            Quantity = quantity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RollDiceRequest"/> class with the specified dice type and a default quantity of 1.
        /// </summary>
        /// <param name="diceType">The type of dice to roll.</param>
        public RollDiceRequest(DiceType diceType) : this(diceType, 1)
        {
            // Default constructor initializes with a quantity of 1
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RollDiceRequest"/> class with the specified dice type (as an integer) and quantity.
        /// </summary>
        /// <param name="diceType">The integer value representing the type of dice to roll.</param>
        /// <param name="quantity">The number of dice to roll. Must be greater than zero.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="quantity"/> is less than or equal to zero.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="diceType"/> is not a valid value of <see cref="DiceType"/>.</exception>
        public RollDiceRequest(int diceType, int quantity)
            : this((DiceType)diceType, quantity)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RollDiceRequest"/> class with the specified dice type (as an integer) and a default quantity of 1.
        /// </summary>
        /// <param name="diceType">The integer value representing the type of dice to roll.</param>
        public RollDiceRequest(int diceType)
            : this((DiceType)diceType, 1)
        {
        }
    }
}
