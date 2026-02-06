using Microsoft.Data.SqlClient;
using MvcSgundaPracticaJAM.Models;
using System.Data;

namespace MvcSgundaPracticaJAM.Repositories
{
    public class RepositoryComics
    {
        SqlConnection cn;
        SqlCommand com;
        DataTable tablaComics;
        public RepositoryComics()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COMICS;User ID=SA;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            string sql = "select * from COMICS";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, this.cn);
            this.tablaComics = new DataTable();
            adapter.Fill(this.tablaComics);
        }

        public List<Comic> GetComics()
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            List<Comic> lista = new List<Comic>();
            foreach (var row in consulta)
            {
                Comic comic = new Comic
                {
                    idComic = row.Field<int>("IDCOMIC"),
                    nombre = row.Field<string>("NOMBRE"),
                    imagen = row.Field<string>("IMAGEN"),
                    descripcion = row.Field<string>("DESCRIPCION")
                };

                lista.Add(comic);
            }
            return lista;
        }
        public Comic GetDetailsComic(int idcomic)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == idcomic
                           select datos;

            var row = consulta.FirstOrDefault();
            if (row != null)
            {
                Comic comic = new Comic
                {
                    idComic = row.Field<int>("IDCOMIC"),
                    nombre = row.Field<string>("NOMBRE"),
                    imagen = row.Field<string>("IMAGEN"),
                    descripcion = row.Field<string>("DESCRIPCION")
                };
                return comic;
            }
            else
            {
                return null;
            }
        }
        public int GetMaxId()
        {

            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;
            int idComicMax = consulta.Max(z => z.Field<int>("IDCOMIC")) + 1;

            return idComicMax;
        }
        public async Task InsertComicAsync(string nombre, string imagen, string descripcion)
        {

            string sql = "insert into COMICS values(@idcomic,@nombre,@imagen,@descripcion)";
            int idComic = 0;
            idComic = GetMaxId();
            this.com.Parameters.AddWithValue("@idcomic", idComic);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@imagen", imagen);
            this.com.Parameters.AddWithValue("@descripcion", descripcion);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
