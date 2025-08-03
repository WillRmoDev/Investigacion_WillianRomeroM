using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GestionProductos.Entidades;


namespace GestionProductos.DAL
{
    public class ProductoDAL
    {
        private string conexion = "Data Source=.;Initial Catalog=GestionProductosDB;Integrated Security=True";
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Productos", conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Producto
                    {
                        Id = (int)dr["Id"],
                        Nombre = dr["Nombre"].ToString(),
                        Precio = (decimal)dr["Precio"],
                        Stock = (int)dr["Stock"]
                    });
                }
            }
            return lista;
        }

        public void Insertar(Producto p)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Productos(Nombre, Precio, Stock) VALUES(@n, @p, @s)", conn);
                cmd.Parameters.AddWithValue("@n", p.Nombre);
                cmd.Parameters.AddWithValue("@p", p.Precio);
                cmd.Parameters.AddWithValue("@s", p.Stock);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Eliminar, BuscarPorId y Actualizar se agregan igual
    }

}
