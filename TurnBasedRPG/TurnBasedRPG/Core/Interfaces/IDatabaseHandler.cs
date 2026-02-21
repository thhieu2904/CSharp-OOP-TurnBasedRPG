using System;
using System.Collections.Generic;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Interfaces
{
    /// <summary>
    /// Interface cho Data Access Layer.
    /// Cho phép swap database (SQL Server, SQLite, etc.) mà không ảnh hưởng Business Logic.
    /// Thể hiện tính ABSTRACTION và Dependency Inversion.
    /// </summary>
    public interface IDatabaseHandler
    {
        // Player operations
        PlayerSaveModel GetPlayerById(int playerId);
        List<PlayerSaveModel> GetAllPlayers();
        int CreateNewPlayer(string name, string className);
        void SavePlayer(PlayerSaveModel player);
        void DeletePlayer(int playerId);

        // Config operations
        ClassConfigModel GetClassConfig(string className);
        List<ClassConfigModel> GetAllClassConfigs();
        EnemyConfigModel GetEnemyByStage(int stageNumber);
        List<EnemyConfigModel> GetAllEnemies();
    }
}
