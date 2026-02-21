using System;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Core.Enums;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Factories
{
    /// <summary>
    /// Factory Pattern để tạo đối tượng Character từ tên class.
    /// Sử dụng khi load từ database (CurrentClass là string).
    /// </summary>
    public static class CharacterFactory
    {
        /// <summary>
        /// Tạo character mới từ config
        /// </summary>
        public static AbstractCharacter CreateCharacter(string className, string playerName, ClassConfigModel config)
        {
            switch (className.ToLower())
            {
                case "warrior":
                    return new Warrior(playerName, config);
                case "mage":
                    return new Mage(playerName, config);
                case "paladin":
                    return new Paladin(playerName, config);
                default:
                    throw new ArgumentException($"Unknown class: {className}");
            }
        }

        /// <summary>
        /// Load character từ save data
        /// </summary>
        public static AbstractCharacter LoadCharacter(PlayerSaveModel saveData)
        {
            switch (saveData.ClassName.ToLower())
            {
                case "warrior":
                    return new Warrior(saveData);
                case "mage":
                    return new Mage(saveData);
                case "paladin":
                    return new Paladin(saveData);
                default:
                    throw new ArgumentException($"Unknown class: {saveData.ClassName}");
            }
        }

        /// <summary>
        /// Tạo character từ enum
        /// </summary>
        public static AbstractCharacter CreateCharacter(CharacterClass characterClass, string playerName, ClassConfigModel config)
        {
            switch (characterClass)
            {
                case CharacterClass.Warrior:
                    return new Warrior(playerName, config);
                case CharacterClass.Mage:
                    return new Mage(playerName, config);
                case CharacterClass.Paladin:
                    return new Paladin(playerName, config);
                default:
                    throw new ArgumentException($"Unknown class: {characterClass}");
            }
        }
    }
}
