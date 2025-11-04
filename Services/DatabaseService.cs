using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WGUStudentsApp.Models;

namespace WGUStudentsApp.Services
{
    public static class DatabaseService
    {
        private static SQLiteAsyncConnection _databaseConnection;

        public static async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            if (_databaseConnection != null)
                return _databaseConnection;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "WGUTracker.db");
            _databaseConnection = new SQLiteAsyncConnection(databasePath);

            await _databaseConnection.CreateTableAsync<AcademicTerm>();
            await _databaseConnection.CreateTableAsync<AcademicCourse>();
            await _databaseConnection.CreateTableAsync<CourseAssessment>();

            return _databaseConnection;
        }
    }
}
