using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using TurnBasedRPG.Core.Interfaces;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Data.Handlers
{
    /// <summary>
    /// Implementation của IDatabaseHandler cho SQL Server.
    /// Thể hiện Dependency Inversion - BLL phụ thuộc Interface, không phụ thuộc implementation cụ thể.
    /// </summary>
    public class SqlServerDatabaseHandler : IDatabaseHandler
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor nhận connection string
        /// </summary>
        public SqlServerDatabaseHandler(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Constructor với server và database name
        /// </summary>
        public SqlServerDatabaseHandler(string server, string database)
        {
            _connectionString = $"Server={server};Database={database};Trusted_Connection=True;";
        }

        #region Player Operations

        public PlayerSaveModel GetPlayerById(int playerId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = @"SELECT PlayerID, Name, ClassName, CurrentStage, Level, CurrentEXP,
                                CurrentHP, MaxHP, CurrentMana, MaxMana, Attack, Defense, 
                                CreatedAt, UpdatedAt
                                FROM PlayerSave WHERE PlayerID = @PlayerID";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PlayerID", playerId);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToPlayerSaveModel(reader);
                        }
                    }
                }
            }
            return null;
        }

        public List<PlayerSaveModel> GetAllPlayers()
        {
            var players = new List<PlayerSaveModel>();
            
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = @"SELECT PlayerID, Name, ClassName, CurrentStage, Level, CurrentEXP,
                                CurrentHP, MaxHP, CurrentMana, MaxMana, Attack, Defense, 
                                CreatedAt, UpdatedAt
                                FROM PlayerSave ORDER BY UpdatedAt DESC";
                
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        players.Add(MapToPlayerSaveModel(reader));
                    }
                }
            }
            return players;
        }

        public int CreateNewPlayer(string name, string className)
        {
            // Lấy base stats từ ClassConfig
            var classConfig = GetClassConfig(className);
            if (classConfig == null)
                throw new Exception($"Class '{className}' không tồn tại trong database!");

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = @"INSERT INTO PlayerSave 
                                (Name, ClassName, CurrentStage, Level, CurrentEXP, 
                                 CurrentHP, MaxHP, CurrentMana, MaxMana, Attack, Defense)
                                OUTPUT INSERTED.PlayerID
                                VALUES 
                                (@Name, @ClassName, 1, 1, 0, 
                                 @HP, @HP, @Mana, @Mana, @Attack, @Defense)";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@ClassName", className);
                    command.Parameters.AddWithValue("@HP", classConfig.BaseHP);
                    command.Parameters.AddWithValue("@Mana", classConfig.BaseMana);
                    command.Parameters.AddWithValue("@Attack", classConfig.BaseAttack);
                    command.Parameters.AddWithValue("@Defense", classConfig.BaseDefense);
                    
                    return (int)command.ExecuteScalar();
                }
            }
        }

        public void SavePlayer(PlayerSaveModel player)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = @"UPDATE PlayerSave SET
                                CurrentStage = @Stage,
                                Level = @Level,
                                CurrentEXP = @EXP,
                                CurrentHP = @CurrentHP,
                                MaxHP = @MaxHP,
                                CurrentMana = @CurrentMana,
                                MaxMana = @MaxMana,
                                Attack = @Attack,
                                Defense = @Defense,
                                UpdatedAt = GETDATE()
                                WHERE PlayerID = @PlayerID";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PlayerID", player.PlayerID);
                    command.Parameters.AddWithValue("@Stage", player.CurrentStage);
                    command.Parameters.AddWithValue("@Level", player.Level);
                    command.Parameters.AddWithValue("@EXP", player.CurrentEXP);
                    command.Parameters.AddWithValue("@CurrentHP", player.CurrentHP);
                    command.Parameters.AddWithValue("@MaxHP", player.MaxHP);
                    command.Parameters.AddWithValue("@CurrentMana", player.CurrentMana);
                    command.Parameters.AddWithValue("@MaxMana", player.MaxMana);
                    command.Parameters.AddWithValue("@Attack", player.Attack);
                    command.Parameters.AddWithValue("@Defense", player.Defense);
                    
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeletePlayer(int playerId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = "DELETE FROM PlayerSave WHERE PlayerID = @PlayerID";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PlayerID", playerId);
                    command.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region Class Config Operations

        public ClassConfigModel GetClassConfig(string className)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = @"SELECT ClassID, ClassName, BaseHP, BaseMana, BaseAttack, BaseDefense,
                                HP_Growth, Mana_Growth, Attack_Growth, Defense_Growth,
                                SkillName, SkillDescription, SkillManaCost
                                FROM ClassConfig WHERE ClassName = @ClassName";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClassName", className);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ClassConfigModel
                            {
                                ClassID = reader.GetInt32(0),
                                ClassName = reader.GetString(1),
                                BaseHP = reader.GetInt32(2),
                                BaseMana = reader.GetInt32(3),
                                BaseAttack = reader.GetInt32(4),
                                BaseDefense = reader.GetInt32(5),
                                HP_Growth = reader.GetInt32(6),
                                Mana_Growth = reader.GetInt32(7),
                                Attack_Growth = reader.GetInt32(8),
                                Defense_Growth = reader.GetInt32(9),
                                SkillName = reader.IsDBNull(10) ? null : reader.GetString(10),
                                SkillDescription = reader.IsDBNull(11) ? null : reader.GetString(11),
                                SkillManaCost = reader.IsDBNull(12) ? 0 : reader.GetInt32(12)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<ClassConfigModel> GetAllClassConfigs()
        {
            var configs = new List<ClassConfigModel>();
            
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = "SELECT * FROM ClassConfig";
                
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        configs.Add(new ClassConfigModel
                        {
                            ClassID = reader.GetInt32(0),
                            ClassName = reader.GetString(1),
                            BaseHP = reader.GetInt32(2),
                            BaseMana = reader.GetInt32(3),
                            BaseAttack = reader.GetInt32(4),
                            BaseDefense = reader.GetInt32(5)
                        });
                    }
                }
            }
            return configs;
        }

        #endregion

        #region Enemy Operations

        public EnemyConfigModel GetEnemyByStage(int stageNumber)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = @"SELECT EnemyID, EnemyName, EnemyType, StageNumber, 
                                HP, Attack, Defense, EXPReward
                                FROM EnemyConfig WHERE StageNumber = @Stage";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Stage", stageNumber);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new EnemyConfigModel
                            {
                                EnemyID = reader.GetInt32(0),
                                EnemyName = reader.GetString(1),
                                EnemyType = reader.GetString(2),
                                StageNumber = reader.GetInt32(3),
                                HP = reader.GetInt32(4),
                                Attack = reader.GetInt32(5),
                                Defense = reader.GetInt32(6),
                                EXPReward = reader.GetInt32(7)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<EnemyConfigModel> GetAllEnemies()
        {
            var enemies = new List<EnemyConfigModel>();
            
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = "SELECT * FROM EnemyConfig ORDER BY StageNumber";
                
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        enemies.Add(new EnemyConfigModel
                        {
                            EnemyID = reader.GetInt32(0),
                            EnemyName = reader.GetString(1),
                            EnemyType = reader.GetString(2),
                            StageNumber = reader.GetInt32(3),
                            HP = reader.GetInt32(4),
                            Attack = reader.GetInt32(5),
                            Defense = reader.GetInt32(6),
                            EXPReward = reader.GetInt32(7)
                        });
                    }
                }
            }
            return enemies;
        }

        #endregion

        #region Helper Methods

        private PlayerSaveModel MapToPlayerSaveModel(SqlDataReader reader)
        {
            return new PlayerSaveModel
            {
                PlayerID = reader.GetInt32(0),
                Name = reader.GetString(1),
                ClassName = reader.GetString(2),
                CurrentStage = reader.GetInt32(3),
                Level = reader.GetInt32(4),
                CurrentEXP = reader.GetInt32(5),
                CurrentHP = reader.GetInt32(6),
                MaxHP = reader.GetInt32(7),
                CurrentMana = reader.GetInt32(8),
                MaxMana = reader.GetInt32(9),
                Attack = reader.GetInt32(10),
                Defense = reader.GetInt32(11),
                CreatedAt = reader.GetDateTime(12),
                UpdatedAt = reader.GetDateTime(13)
            };
        }

        /// <summary>
        /// Test kết nối database
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
