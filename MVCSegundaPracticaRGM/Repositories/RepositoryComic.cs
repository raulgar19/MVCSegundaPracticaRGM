using Microsoft.Data.SqlClient;
using MVCSegundaPracticaRGM.Models;
using System.Data;

namespace MVCSegundaPracticaRGM.Repositories
{
    public class RepositoryComic
    {
        private DataTable tablaComics;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryComic()
        {
            string connectionString = "Data Source=LOCALHOST\\DEVELOPER;Initial Catalog=Comics;User ID=SA;Trust Server Certificate=True";
            string sql = "select * from COMICS";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);

            this.tablaComics = new DataTable();

            ad.Fill(this.tablaComics);

            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public List<Comic> GetComics()
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;

            List<Comic> comics = new List<Comic>();

            foreach (var row in consulta)
            {
                Comic comic = new Comic
                {
                    IdComic = row.Field<int>("IDCOMIC"),
                    Nombre = row.Field<string>("NOMBRE"),
                    Imagen = row.Field<string>("IMAGEN"),
                    Descripcion = row.Field<string>("DESCRIPCION"),
                };

                comics.Add(comic);
            }

            return comics;
        }

        public Comic GetComicDetails(int id)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == id
                           select datos;

            var row = consulta.FirstOrDefault();

            Comic comic = new Comic();

            comic.IdComic = row.Field<int>("IDCOMIC");
            comic.Nombre = row.Field<string>("NOMBRE");
            comic.Imagen = row.Field<string>("IMAGEN");
            comic.Descripcion = row.Field<string>("DESCRIPCION");

            return comic;
        }

        public async Task CreateComic(string nombre, string descripcion, string imagen)
        {
            int id = this.GetMaxId() + 1;

            string sql = "insert into COMICS values (@id, @nombre, @imagen, @descripcion)";

            this.com.Parameters.AddWithValue("@id", id);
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

        private int GetMaxId()
        {
            var consulta = from datos in this.tablaComics.AsEnumerable()
                           select datos;

            int maxId = consulta.Max(x => x.Field<int>("IDCOMIC"));

            return maxId;
        }
    }
}