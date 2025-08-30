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
    /// <summary>
    /// A factory class for creating Dice instances, either from a string expression
    /// or a single-sided value. Each Dice gets a fresh IRandomGenerator.
    /// </summary>
    public class DiceFactory : IDiceFactory
    {
        // Delegate function to generate a new instance of IRandomGenerator
        private readonly Func<IRandomGenerator> _randomGeneratorFactory;

        /// <summary>
        /// Constructs a new DiceFactory with a factory method for generating IRandomGenerator instances.
        /// </summary>
        /// <param name="randomGeneratorFactory">
        /// A delegate that provides a new IRandomGenerator instance per Dice.
        /// </param>
        public DiceFactory(Func<IRandomGenerator> randomGeneratorFactory)
        {
            _randomGeneratorFactory = randomGeneratorFactory;
        }

        public Dice Create(DiceType diceType) => Create((int)diceType);

        public Dice Create(int sides)
        {
            // Obtain a fresh IRandomGenerator for each dice instance
            var randomGenerator = _randomGeneratorFactory();

            return new Dice(sides, randomGenerator);
        }

        /// <summary>
        /// Parses a dice expression string like "2d20+1d4+6d6" and returns a collection of Dice instances.
        /// </summary>
        /// <param name="diceExpression">A dice notation string.</param>
        /// <returns>A collection of Dice objects representing the parsed expression.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the dice expression is null or empty.</exception>
        /// <exception cref="ArgumentException">Thrown when the dice expression format is invalid.</exception>
        public IEnumerable<Dice> CreateFromString(string diceExpression)
        {
            if (string.IsNullOrWhiteSpace(diceExpression))
                throw new ArgumentNullException("Dice expression cannot be null or empty.", nameof(diceExpression));

            var diceList = new List<Dice>();

            // Regex pattern to match components like "2d20", "1d4", etc.
            var regex = new Regex(@"(\d+)d(\d+)", RegexOptions.IgnoreCase);

            // Extract all matches from the expression
            var matches = regex.Matches(diceExpression);

            if (matches.Count == 0)
                throw new ArgumentException("Invalid dice expression format.", nameof(diceExpression));

            foreach (Match match in matches)
            {
                // Parse quantity and sides from the match groups
                int quantity = int.Parse(match.Groups[1].Value);
                int sides = int.Parse(match.Groups[2].Value);

                for (int i = 0; i < quantity; i++)
                {
                    // Each Dice gets a fresh random generator instance
                    diceList.Add(new Dice(sides, _randomGeneratorFactory()));
                }
            }

            return diceList;
        }
    }
}
