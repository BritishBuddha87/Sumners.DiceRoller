using Sumners.DiceRoller.Application.Features.DiceRoll;

namespace Sumners.DiceRoller.Application.Interfaces.Features
{
    /// <summary>
    /// Application-level use case for evaluating and executing dice rolls from a formatted string expression.
    /// </summary>
    /// <remarks>
    /// This class parses composite dice expressions like "2d6 + 1d8 + 1d20" and performs corresponding rolls
    /// using the IDiceFactory. It supports flexible input and mixed dice types, returning a unified result
    /// with total value and critical hit detection. Designed for more dynamic, user-defined rolling scenarios.
    /// </remarks>

    public interface IRollDiceFromStringUseCase
    {
        /// <summary>
        /// Executes the dice rolling use case based on the provided dice expression string.
        /// </summary>
        /// <remarks>The method expects the dice expression to follow a standard format, such as "NdX",
        /// where "N" is the number of dice and "X" is the number of sides on each die. Multiple expressions can be
        /// combined using "+". For example, "2d6+1d8" creates two six-sided dice and one eight-sided die.</remarks>
        /// <param name="diceExpression">A string containing dice expressions in a specific format, such as "2d6+1d8". Each expression specifies the
        /// number and type of dice to create.</param>
        /// <returns>A result containing the rolled dice results.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the dice expression is null or empty.</exception>
        /// <exception cref="ArgumentException">Thrown when the dice expression format is invalid.</exception>
        RollDiceResult Execute(string diceExpression);
    }
}