using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sumners.DiceRoller.API.Services;
using Sumners.DiceRoller.Application.Features.DiceRoll;
using Sumners.DiceRoller.Application.Interfaces.Factories;
using Sumners.DiceRoller.Application.Interfaces.Features;
using Sumners.DiceRoller.Domain.Interfaces;
using Sumners.DiceRoller.Infrastructure.Factories;
using Sumners.DiceRoller.Infrastructure.Randomness;

namespace Sumners.DiceRoller.API.Extensions
{
    public static class DiceRollerServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the Dice Roller services to the specified IServiceCollection.
        /// </summary>
        /// <param name="services">
        /// The IServiceCollection to add the services to.
        /// </param>
        /// <returns>
        /// The updated IServiceCollection with the Dice Roller services added.
        /// </returns>
        public static IServiceCollection AddDiceRoller(this IServiceCollection services)
        {
            services.TryAddTransient<IRandomGenerator, SecureRandomGenerator>();
            services.TryAddTransient<Func<IRandomGenerator>>(sp => () => sp.GetRequiredService<IRandomGenerator>());
            services.TryAddTransient<IDiceFactory, DiceFactory>();
            services.TryAddTransient<IRollDiceUseCase, RollDiceUseCase>();
            services.TryAddTransient<IRollDiceFromStringUseCase, RollDiceFromStringUseCase>();
            services.TryAddTransient<IRollDiceService, RollDiceService>();

            return services;
        }
    }
}