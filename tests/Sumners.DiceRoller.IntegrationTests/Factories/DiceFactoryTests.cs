using NUnit.Framework;
using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Domain.ValueObjects;
using Sumners.DiceRoller.Infrastructure.Factories;
using Sumners.DiceRoller.Infrastructure.Randomness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;

namespace Sumners.DiceRoller.Infrastructure.Factories.Tests
{
    [TestFixture]
    public class DiceFactoryTests
    {
        private IDiceFactory _diceFactory;

        [SetUp]
        public void SetUp()
        {
            // each Dice (or Coin) should get its own SecureRandomGenerator
            _diceFactory = new DiceFactory(() => new SecureRandomGenerator());
        }

        [Test]
        public void Create_SidesNotTwo_Returns_DiceInstanceWithCorrectSides()
        {
            var dice = _diceFactory.Create(6);

            dice.Should().BeOfType<Dice>("Expected a Dice when sides != 2");
            dice.Sides.Should().Be(6, "Expected a Dice with 6 sides");
        }

        [Test]
        public void CreateFromString_ValidExpression_ReturnsCorrectCountsAndTypes()
        {
            const string expr = "2d20+1d4+6d6";
            var diceSet = _diceFactory
                .CreateFromString(expr)
                .ToList();

            // total dice = 2 + 1 + 6 = 9
            diceSet.Should().HaveCount(9, "Expected total number of dice to be 9");

            diceSet.Count(d => d.Sides == 20).Should().Be(2, "Expected 2 d20s");
            diceSet.Count(d => d.Sides == 4).Should().Be(1, "Expected 1 d4");
            diceSet.Count(d => d.Sides == 6).Should().Be(6, "Expected 6 d6s");
        }

        [Test]
        public void CreateFromString_NullExpression_ThrowsArgumentNullException()
        {
            var action = () => _diceFactory.CreateFromString(null).ToList();
            
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void CreateFromString_EmptyString_ThrowsArgumentNullException()
        {
            var action = () => _diceFactory.CreateFromString(string.Empty).ToList();

            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void CreateFromString_InvalidString_ThrowsArgumentException()
        {
            var action = () => _diceFactory.CreateFromString("not a dice expr").ToList();

            action.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Rolls_AreWithin1AndSidesInclusive()
        {
            // exercise one of each standard D&D die (plus d100)
            var notation = "1d4+1d6+1d8+1d10+1d12+1d20+1d100";
            var diceSet = _diceFactory
                .CreateFromString(notation)
                .ToList();

            foreach (var dice in diceSet)
            {
                int result = dice.Roll();
                result.Should().BeGreaterThanOrEqualTo(1)
                    .And.BeLessThanOrEqualTo(dice.Sides, 
                        $"Roll() should be between 1 and {dice.Sides}, but was {result}");
            }
        }
    }
}