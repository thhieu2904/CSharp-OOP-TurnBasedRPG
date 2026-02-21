using System;

namespace TurnBasedRPG.Data.Models
{
    /// <summary>
    /// Model ánh xạ với bảng ClassConfig trong database.
    /// Chứa thông tin cấu hình của từng class nhân vật.
    /// </summary>
    public class ClassConfigModel
    {
        public int ClassID { get; set; }
        public string ClassName { get; set; }
        
        // Base stats
        public int BaseHP { get; set; }
        public int BaseMana { get; set; }
        public int BaseAttack { get; set; }
        public int BaseDefense { get; set; }
        
        // Growth per level
        public int HP_Growth { get; set; }
        public int Mana_Growth { get; set; }
        public int Attack_Growth { get; set; }
        public int Defense_Growth { get; set; }

        // Skill info (optional)
        public string SkillName { get; set; }
        public string SkillDescription { get; set; }
        public int SkillManaCost { get; set; }
    }
}
