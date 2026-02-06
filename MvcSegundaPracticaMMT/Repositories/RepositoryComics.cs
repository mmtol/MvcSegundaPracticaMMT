using Microsoft.Data.SqlClient;
using MvcSegundaPracticaMMT.Models;
using System.Data;

namespace MvcSegundaPracticaMMT.Repositories
{
    public class RepositoryComics
    {
        private SqlConnection conn;
        private SqlCommand command;

        private DataTable tablaComics;

        public RepositoryComics()
        {
            string stringConn = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COMICS;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";

            conn = new SqlConnection(stringConn);
            command = new SqlCommand();

            string sql = "select * from COMICS";
            SqlDataAdapter ad = new SqlDataAdapter(sql, stringConn);
            tablaComics = new DataTable();
            ad.Fill(tablaComics);
        }

        private void InicializarCommand(string sql)
        {
            command.Connection = conn;
            command.CommandType = CommandType.Text;
            command.CommandText = sql;
        }

        public List<Comic> GetComics()
        {
            var consulta = from datos in tablaComics.AsEnumerable()
                           select datos;
            List<Comic> lista = new List<Comic>();
            foreach (var fila in consulta)
            {
                Comic comic = new Comic
                {
                    IdComic = fila.Field<int>("IDCOMIC"),
                    Nombre = fila.Field<string>("NOMBRE"),
                    Imagen = fila.Field<string>("IMAGEN"),
                    Descripcion = fila.Field<string>("DESCRIPCION"),
                };
                lista.Add(comic);
            }

            return lista;
        }

        public Comic FindComic(int idcomic)
        {
            var consulta = from datos in tablaComics.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == idcomic
                           select datos;
            DataRow fila = consulta.First();
            Comic comic = new Comic
            {
                IdComic = fila.Field<int>("IDCOMIC"),
                Nombre = fila.Field<string>("NOMBRE"),
                Imagen = fila.Field<string>("IMAGEN"),
                Descripcion = fila.Field<string>("DESCRIPCION"),
            };

            return comic;
        }

        private int SacarMaxId()
        {
            var consulta = from datos in tablaComics.AsEnumerable()
                           select datos;
            return consulta.Max(x => x.Field<int>("IDCOMIC"));
        }

        public int InsertComic(string nombre, string imagen, string descripcion)
        {
            int idComic = SacarMaxId() + 1;

            InicializarCommand("INSERT INTO COMICS VALUES (@idcomic, @nombre, @imagen, @descripcion)");
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@idcomic", idComic);
            command.Parameters.AddWithValue("@nombre", nombre);
            command.Parameters.AddWithValue("@imagen", imagen);
            command.Parameters.AddWithValue("@descripcion", descripcion);
            conn.Open();
            int filas = command.ExecuteNonQuery();
            conn.Close();
            return filas;
        }
    }
}
