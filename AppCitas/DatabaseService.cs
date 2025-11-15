using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCitas.Models; // Para que pueda ver nuestros moldes
using SQLite;
using System.IO;


namespace AppCitas
{
    public class DatabaseService
    {
        private static SQLiteAsyncConnection _database;

        // Esta es la ruta (el camino) a donde se guardará el archivo de la base de datos
        private static string DbPath
        {
            get
            {
                var basePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(basePath, "CitasDatabase.db3");
            }
        }

        // Un método para "despertar" al guardián y preparar la base de datos
        public static async Task Init()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(DbPath);

            // Creamos las tablas (como crear cajones en un mueble) si no existen
            await _database.CreateTableAsync<Usuario>();
            await _database.CreateTableAsync<Meretriz>();
            await _database.CreateTableAsync<Cliente>();
            await _database.CreateTableAsync<Venta>();
        }

        // --- Métodos para Usuarios ---
        public static async Task<Usuario> ValidarUsuario(string user, string pass)
        {
            await Init();
            return await _database.Table<Usuario>()
                                  .Where(u => u.NombreUsuario == user && u.Contrasena == pass)
                                  .FirstOrDefaultAsync();
        }

        public static async Task AddUsuario(Usuario user)
        {
            await Init();
            await _database.InsertAsync(user);
        }

        public static async Task<Usuario> GetUsuario(string user)
        {
            await Init();
            return await _database.Table<Usuario>().Where(u => u.NombreUsuario == user).FirstOrDefaultAsync();
        }

        // --- Métodos para Meretrices (CRUD) ---
        public static async Task<List<Meretriz>> GetMeretrices()
        {
            await Init();
            return await _database.Table<Meretriz>().ToListAsync();
        }

        public static async Task AddMeretriz(Meretriz item)
        {
            await Init();
            await _database.InsertAsync(item);
        }

        public static async Task DeleteMeretriz(int id)
        {
            await Init();
            await _database.DeleteAsync<Meretriz>(id);
        }

        // --- Métodos para Clientes (CRUD) ---
        public static async Task<List<Cliente>> GetClientes()
        {
            await Init();
            return await _database.Table<Cliente>().ToListAsync();
        }

        public static async Task AddCliente(Cliente item)
        {
            await Init();
            await _database.InsertAsync(item);
        }

        public static async Task DeleteCliente(int id)
        {
            await Init();
            await _database.DeleteAsync<Cliente>(id);
        }

        // --- Métodos para Ventas (CRUD) ---
        public static async Task<List<Venta>> GetVentas()
        {
            await Init();
            return await _database.Table<Venta>().ToListAsync();
        }

        public static async Task AddVenta(Venta item)
        {
            await Init();
            await _database.InsertAsync(item);
        }

        public static async Task DeleteVenta(int id)
        {
            await Init();
            await _database.DeleteAsync<Venta>(id);
        }

        // --- Métodos para Reportes ---
        public static async Task<int> CountClientes()
        {
            await Init();
            return await _database.Table<Cliente>().CountAsync();
        }
        public static async Task<int> CountMeretrices()
        {
            await Init();
            return await _database.Table<Meretriz>().CountAsync();
        }
        public static async Task<int> CountVentas()
        {
            await Init();
            return await _database.Table<Venta>().CountAsync();
        }
    }
}