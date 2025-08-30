namespace Sumners.DiceRoller.Application.Exceptions
{
    [Serializable]
    internal class InvalidDiceExpressionException : Exception
    {
        public InvalidDiceExpressionException()
        {
        }

        public InvalidDiceExpressionException(string? message) : base(message)
        {
        }

        public InvalidDiceExpressionException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}