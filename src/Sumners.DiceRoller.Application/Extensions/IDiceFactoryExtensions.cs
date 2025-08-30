using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Domain.ValueObjects;

namespace Sumners.DiceRoller.Application.Extensions
{
    /// <summary>
    /// Extension methods for IDiceFactory to quickly create common D&D dice.
    /// </summary>
    public static class IDiceFactoryExtensions
    {
        /// <summary>Creates a four-sided die (d4).</summary>
        public static Dice CreateD4(this IDiceFactory diceFactory) =>
            diceFactory.Create(4);

        /// <summary>Creates a six-sided die (d6).</summary>
        public static Dice CreateD6(this IDiceFactory diceFactory) =>
            diceFactory.Create(6);

        /// <summary>Creates an eight-sided die (d8).</summary>
        public static Dice CreateD8(this IDiceFactory diceFactory) =>
            diceFactory.Create(8);

        /// <summary>Creates a ten-sided die (d10).</summary>
        public static Dice CreateD10(this IDiceFactory diceFactory) =>
            diceFactory.Create(10);

        /// <summary>Creates a twelve-sided die (d12).</summary>
        public static Dice CreateD12(this IDiceFactory diceFactory) =>
            diceFactory.Create(12);

        /// <summary>Creates a twenty-sided die (d20).</summary>
        public static Dice CreateD20(this IDiceFactory diceFactory) =>
            diceFactory.Create(20);

        /// <summary>Creates a one-hundred-sided die (d100).</summary>
        public static Dice CreateD100(this IDiceFactory diceFactory) =>
            diceFactory.Create(100);
    }
}