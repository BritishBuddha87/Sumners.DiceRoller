using Sumners.DiceRoller.Domain.Interfaces;
using System.Security.Cryptography;

namespace Sumners.DiceRoller.Infrastructure.Randomness
{
    /// <summary>
    /// Provides a cryptographically secure random number generator implementation
    /// using the system's RandomNumberGenerator for generating random integers
    /// within a specified range.
    /// </summary>
    /// <remarks>
    /// This implementation ensures uniform distribution across the specified range
    /// and uses cryptographically secure methods to prevent predictability in the
    /// generated numbers, making it suitable for gaming applications where fair
    /// randomness is required.
    /// </remarks>
    public class SecureRandomGenerator : IRandomGenerator
    {
        /// <summary>
        /// Generates a random integer between the specified minimum and maximum values
        /// using a cryptographically secure random number generator.
        /// </summary>
        /// <param name="minValue">The inclusive lower bound of the random number to be generated.</param>
        /// <param name="maxValue">The exclusive upper bound of the random number to be generated.</param>
        /// <returns>A random integer between minValue (inclusive) and maxValue (exclusive).</returns>
        /// <exception cref="ArgumentException">Thrown when minValue is greater than or equal to maxValue.</exception>
        /// <remarks>
        /// The implementation uses rejection sampling to ensure uniform distribution
        /// across the entire range of possible values.
        /// </remarks>
        public int Next(int minValue, int maxValue)
        {
            // Validate input parameters
            if (minValue >= maxValue)
                throw new ArgumentException("minValue must be less than maxValue");

            // Calculate the range of possible values
            int range = maxValue - minValue;

            // Buffer to hold the random bytes for a 32-bit integer
            byte[] uint32Buffer = new byte[4];
            int result;

            // Use rejection sampling to ensure uniform distribution
            do
            {
                // Fill the buffer with random bytes
                RandomNumberGenerator.Fill(uint32Buffer);

                // Convert bytes to an integer and mask off the sign bit
                // to ensure a positive number
                result = BitConverter.ToInt32(uint32Buffer, 0) & int.MaxValue;
            }
            // Reject results that could cause modulo bias
            while (result >= int.MaxValue - (int.MaxValue % range));

            // Map the result to the desired range and offset by minValue
            return (result % range) + minValue;
        }
    }
}
