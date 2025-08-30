using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Domain.Interfaces
{
    /// <summary>
    /// Defines a mechanism for generating random integers within a specified range.
    /// </summary>
    /// <remarks>Implementations of this interface provide random number generation functionality. The
    /// generated numbers are inclusive of <paramref name="minValue"/> and exclusive of <paramref
    /// name="maxValue"/>.</remarks>
    public interface IRandomGenerator
    {
        /// <summary>
        /// Returns a random integer that is within a specified range.
        /// </summary>
        /// <param name="minValue">The inclusive lower bound of the random number returned.</param>
        /// <param name="maxValue">The exclusive upper bound of the random number returned. Must be greater than <paramref name="minValue"/>.</param>
        /// <returns>A random integer greater than or equal to <paramref name="minValue"/> and less than <paramref
        /// name="maxValue"/>.</returns>
        int Next(int minValue, int maxValue);
    }
}
