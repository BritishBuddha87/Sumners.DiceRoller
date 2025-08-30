using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Application.Features
{
    /// <summary>
    /// Represents the base class for the result of a coin or dice roll operation, containing individual roll results
    /// and their total value.
    /// </summary>
    /// <remarks>This class provides a collection of individual roll results and calculates their total value.
    /// It is intended to be used as a base class for specific implementations of coin or dice roll results.</remarks>
    /// <typeparam name="T">The type of the individual roll result, which must derive from <see cref="DiceResultBase{T2}"/>.</typeparam>
    /// <typeparam name="T2">The type of the dice used in the roll, which must derive from <see cref="DiceBase"/>.</typeparam>
    public abstract class CoinOrDiceRollResultBase <T, T2> where T : DiceResultBase<T2> where T2 : DiceBase
    {

        public List<T> Results { get; set; } = new();
        public int Total => Results.Select(x => x.Value).Sum();

        public override string ToString()
        {
            return $"Rolls: {string.Join(", ", Results.Select(x => x.Value))} | Total: {Total}";
        }

        protected CoinOrDiceRollResultBase(List<T> results)
        {
            Results = results ?? throw new ArgumentNullException(nameof(results));
        }
    }


}
