using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiSqliteDemoSuCarnet
{
    public class LocalDbService
    {
        private const string DB_NAME = "demo_local_db.db3";
        private readonly SQLiteAsyncConnection _connection;

        public LocalDbService()
        {
            _connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, DB_NAME));
            _connection.CreateTableAsync<Clientes>();

        }
        public async Task<List<Clientes>> GetAllClientesAsync()
        {
            return await _connection.Table<Clientes>().ToListAsync();
        }
        public async Task<Clientes> GetById(int id)
        {
            return await _connection.Table<Clientes>().Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task Create(Clientes cliente)
        {
            await _connection.InsertAsync(cliente);
        }

        public async Task Update(Clientes cliente)
        {
            await _connection.UpdateAsync(cliente);
        }

        public async Task Delete(Clientes cliente)
        {
            await _connection.DeleteAsync(cliente);
        }
    }
}
