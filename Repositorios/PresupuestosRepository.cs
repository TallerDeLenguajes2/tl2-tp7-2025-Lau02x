using Microsoft.Data.Sqlite; 
using Productos_Espacio;
public class PresupuestosRepository
{
    string cadenaConexion = "Data Source=Tienda.db";
    public void CrearProducto(Productos p)
    {
        /*
        EJEMPLO
         using var conexion = new SQLiteConnection(cadenaConexion);
        conexion.Open();
        string sql = "SELECT Id, Nombre, DNI, Telefono FROM Paciente WHERE Id = @Id";
        using var comando = new SQLiteCommand(sql, conexion);
        comando.Parameters.Add(new SQLiteParameter("@Id", id));
        using var lector = comando.ExecuteReader();
        if (lector.Read()) // si encontró un registro
        {
        var paciente = new Paciente
        {
        Id = Convert.ToInt32(lector["Id"]),
        Nombre = lector["Nombre"].ToString(),
        DNI = lector["DNI"].ToString(),
        Telefono = lector["Telefono"].ToString()
        };
        return paciente;
        }
        return null */
    }
}