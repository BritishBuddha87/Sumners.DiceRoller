using Sumners.DiceRoller.API.Enums;

namespace Sumners.DiceRoller.API.Mapping
{
    internal static class DiceTypeMapper
    {
        internal static Sumners.DiceRoller.Domain.Enums.Dice.DiceType ToDomain(this DiceType apiType) =>
            (Sumners.DiceRoller.Domain.Enums.Dice.DiceType)Enum.Parse(typeof(Sumners.DiceRoller.Domain.Enums.Dice.DiceType), apiType.ToString());

        internal static DiceType FromDomain(this Sumners.DiceRoller.Domain.Enums.Dice.DiceType domainType) =>
            (DiceType)Enum.Parse(typeof(DiceType), domainType.ToString());
    }

}
