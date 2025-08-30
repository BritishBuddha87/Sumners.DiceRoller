using System;

namespace Sumners.DiceRoller.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown when a dice roll produces an invalid result.
    /// </summary>
    public class DiceRollException : Exception
    {
        public DiceRollException(string message) : base(message) { }
        public DiceRollException(string message, Exception innerException) : base(message, innerException) { }
    }
}
