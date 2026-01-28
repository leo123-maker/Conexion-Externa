using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using Conexion_Externa.Models;
namespace Conexion_Externa.Servicio
{
    public class Database
    {
        private readonly string _connection =
            "Server=127.0.0.1;Port=3306;Database=mibase;Uid=root;Pwd=1234;";

        public async Task crear(string nombre, string email, decimal salario)
        {
            using var conn = new MySqlConnection(_connection);
            await conn.OpenAsync();

            string query =
                "INSERT INTO pruebas (Nombre, Email, Salario) VALUES (@nombre, @email, @salario);";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@salario", salario);
            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<List<Empleados>> Obtener()
        {
            var lista = new List<Empleados>();
            using var conn = new MySqlConnection(_connection);
            await conn.OpenAsync();

            string query = "SELECT ID, Nombre, Email, Salario FROM pruebas;";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                var empleo = new Empleados
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Nombre = reader["Nombre"].ToString(),
                    Email =  reader["Email"].ToString(),
                    Salario = Convert.ToDouble(reader["Salario"])
                };
                lista.Add(empleo);
            }
            return lista;
        }
        public async Task Actualizo(int id, string nombre, string email, decimal salario)
        {
            using var conn = new MySqlConnection(_connection);
            await conn.OpenAsync();
            string query =
                "UPDATE pruebas SET Nombre = @nombre, Email = @email, Salario = @salario WHERE ID = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@salario", salario);
            await cmd.ExecuteNonQueryAsync();
        }
        public async Task Elimino(int id)
        {
            using var conn = new MySqlConnection(_connection);
            await conn.OpenAsync();
            string query = "DELETE FROM pruebas WHERE ID = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
