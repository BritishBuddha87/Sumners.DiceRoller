using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Domain.Enums.Dice;
using Sumners.DiceRoller.Domain.Interfaces;
using Sumners.DiceRoller.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Infrastructure.Factories
{
    public class CoinFactory : ICoinFactory
    {
        // Delegate function to generate a new instance of IRandomGenerator
        private readonly Func<IRandomGenerator> _randomGeneratorFactory;

        /// <summary>
        /// Constructs a new DiceFactory with a factory method for generating IRandomGenerator instances.
        /// </summary>
        /// <param name="randomGeneratorFactory">
        /// A delegate that provides a new IRandomGenerator instance per Dice.
        /// </param>
        public CoinFactory(Func<IRandomGenerator> randomGeneratorFactory)
        {
            _randomGeneratorFactory = randomGeneratorFactory;
        }

        public Coin Create()
        {
            // Obtain a fresh IRandomGenerator for each dice instance
            var randomGenerator = _randomGeneratorFactory();

            return new Coin(randomGenerator);
        }
    }
}
