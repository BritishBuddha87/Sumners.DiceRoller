using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using NUnit.Framework;
using Sumners.DiceRoller.API.Extensions;
using Sumners.DiceRoller.API.Services;
using Sumners.DiceRoller.Application.Features.DiceRoll;
using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Application.Interfaces.Features;
using Sumners.DiceRoller.Domain.Interfaces;
using Sumners.DiceRoller.Infrastructure.Factories;
using Sumners.DiceRoller.Infrastructure.Randomness;
using System;

namespace Sumners.DiceRoller.IntegrationTests.Extensions
{
    [TestFixture]
    public class DiceRollerServiceCollectionExtensionsTests
    {

        [Test]
        public void CallingAddDiceRollerRegistersRequiredInterfaces()
        {
            //Arrange
            var services = new ServiceCollection();

            // Act
            services.AddDiceRoller();

            // Assert
            var serviceProvider = services.BuildServiceProvider();

            serviceProvider.GetService<IRandomGenerator>()
                .Should().NotBeNull("Expected IRandomGenerator to be created")
                .And.BeOfType<SecureRandomGenerator>("Expected IRandomGenerator to be a SecureRandomGenerator");

            serviceProvider.GetService<Func<IRandomGenerator>>()
                .Should().NotBeNull("Expected Func<IRandomGenerator> to be created");

            serviceProvider.GetService<IDiceFactory>()
                .Should().NotBeNull("Expected IDiceFactory to be created")
                .And.BeOfType<DiceFactory>("Expected IDiceFactory to be a DiceFactory");

            serviceProvider.GetService<IRollDiceUseCase>()
                .Should().NotBeNull("Expected IRollDiceUseCase to be created")
                .And.BeOfType<RollDiceUseCase>("Expected IRollDiceUseCase to be a RollDiceUseCase");

            serviceProvider.GetService<IRollDiceFromStringUseCase>()
                .Should().NotBeNull("Expected IRollDiceFromStringUseCase to be created")
                .And.BeOfType<RollDiceFromStringUseCase>("Expected IRollDiceFromStringUseCase to be a RollDiceFromStringUseCase");

            serviceProvider.GetService<IRollDiceService>()
                .Should().NotBeNull("Expected IRollDiceService to be created")
                .And.BeOfType<RollDiceService>("Expected IRollDiceService to be a RollDiceService");
        }

        [Test]
        public void CallingAddDiceRollerICanRollADice()
        {
            //Arrange
            var services = new ServiceCollection();
            services.AddDiceRoller();
            var serviceProvider = services.BuildServiceProvider();

            // Act
            var rollDiceService = serviceProvider.GetRequiredService<IRollDiceService>();

            var result = rollDiceService.Execute(new API.Requests.RollDiceRequest(API.Enums.DiceType.d20));

            // Assert
            result
                .Should().NotBeNull("Expected result to have been returned");

            result.Total
                .Should().BeOneOf(Enumerable.Range(1, 20), "Expected the Total result to be between 1 and 20 inclusive");

            result.Results
                .Should().HaveCount(1, "Expected one result since quantity was 1");

            result.Results.Single().Result
                .Should().BeOneOf(Enumerable.Range(1, 20), "Expected the result to be between 1 and 20 inclusive");

        }
    }
}
