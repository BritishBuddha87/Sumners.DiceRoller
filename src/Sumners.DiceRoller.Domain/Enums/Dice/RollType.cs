using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumners.DiceRoller.Domain.Enums.Dice
{
    /// <summary>
    /// Enum to specify the type of roll, particularly for advantage/disadvantage mechanics.
    /// </summary>
    public enum RollType
    {
        /// <summary>
        /// A standard, single die roll.
        /// </summary>
        Standard,
        /// <summary>
        /// Roll two dice and take the higher result.
        /// </summary>
        Advantage,
        /// <summary>
        /// Roll two dice and take the lower result.
        /// </summary>
        Disadvantage
    }
}
