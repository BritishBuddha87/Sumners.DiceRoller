using FluentAssertions;
using Moq;
using NUnit.Framework;
using Sumners.DiceRoller.Domain.Interfaces;
using System;

namespace Sumners.DiceRoller.Domain.ValueObjects.Tests
{
    [TestFixture]
    public class DiceTests
    {
        [Test]
        public void Constructor_WithValidSides_CreatesInstance()
        {
            // Arrange
            var randomMock = new Mock<IRandomGenerator>();

            // Act
            var dice = new Dice(6, randomMock.Object);

            // Assert
            dice.Sides.Should().Be(6);
        }

        [Test]
        public void Constructor_WithLessThanTwoSides_ThrowsArgumentException()
        {
            // Arrange
            var randomMock = new Mock<IRandomGenerator>();

            // Act
            var act = () => new Dice(1, randomMock.Object);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithMessage("Dice must have at least two sides. '1' was provided. (Parameter 'sides')");
        }

        [Test]
        public void Constructor_WithNullRandomGenerator_ThrowsArgumentNullException()
        {
            // Act
            var act = () => new Dice(6, null);

            // Assert
            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("randomGenerator");
        }

        [Test]
        public void Roll_ReturnsValueFromRandomGenerator()
        {
            // Arrange
            const int expectedValue = 4;
            var randomMock = new Mock<IRandomGenerator>();
            randomMock.Setup(r => r.Next(1, 7)).Returns(expectedValue);
            var dice = new Dice(6, randomMock.Object);

            // Act
            var result = dice.Roll();

            // Assert
            result.Should().Be(expectedValue);
        }

        [Test]
        public void Roll_WithMultipleSides_RequestsCorrectRange()
        {
            // Arrange
            var randomMock = new Mock<IRandomGenerator>();
            randomMock.Setup(r => r.Next(1, 21)).Returns(7);
            var dice = new Dice(20, randomMock.Object);

            // Act
            dice.Roll();

            // Assert
            randomMock.Verify(r => r.Next(1, 21), Times.Once(),
                "Roll() should request a random number between 1 and sides (inclusive)");
        }
    }
}