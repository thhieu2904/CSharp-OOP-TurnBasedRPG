using System;
using System.Configuration;
using TurnBasedRPG.Core.Interfaces;
using TurnBasedRPG.Data.Handlers;

namespace TurnBasedRPG.Data
{
    /// <summary>
    /// Quản lý kết nối Database.
    /// Singleton pattern để đảm bảo chỉ có 1 instance.
    /// </summary>
    public static class DatabaseConfig
    {
        private static IDatabaseHandler _handler;
        private static bool _isInitialized = false;
        private static string _connectionString;

        /// <summary>
        /// Lấy instance của DatabaseHandler
        /// </summary>
        public static IDatabaseHandler Handler
        {
            get
            {
                if (!_isInitialized)
                {
                    throw new InvalidOperationException(
                        "Database chưa được khởi tạo. Gọi DatabaseConfig.Initialize() trước!");
                }
                return _handler;
            }
        }

        /// <summary>
        /// Kiểm tra đã khởi tạo chưa
        /// </summary>
        public static bool IsInitialized => _isInitialized;

        /// <summary>
        /// Khởi tạo với connection string từ App.config
        /// </summary>
        public static bool Initialize()
        {
            try
            {
                _connectionString = ConfigurationManager.ConnectionStrings["TurnBasedRPGDB"]?.ConnectionString;
                
                if (string.IsNullOrEmpty(_connectionString))
                {
                    return false;
                }

                _handler = new SqlServerDatabaseHandler(_connectionString);
                _isInitialized = ((SqlServerDatabaseHandler)_handler).TestConnection();
                return _isInitialized;
            }
            catch
            {
                _isInitialized = false;
                return false;
            }
        }

        /// <summary>
        /// Khởi tạo với connection string tùy chỉnh
        /// </summary>
        public static bool Initialize(string connectionString)
        {
            try
            {
                _connectionString = connectionString;
                _handler = new SqlServerDatabaseHandler(_connectionString);
                _isInitialized = ((SqlServerDatabaseHandler)_handler).TestConnection();
                return _isInitialized;
            }
            catch
            {
                _isInitialized = false;
                return false;
            }
        }

        /// <summary>
        /// Khởi tạo với server và database name
        /// </summary>
        public static bool Initialize(string server, string database)
        {
            return Initialize($"Server={server};Database={database};Trusted_Connection=True;");
        }

        /// <summary>
        /// Lấy connection string hiện tại
        /// </summary>
        public static string GetConnectionString()
        {
            return _connectionString;
        }
    }
}
