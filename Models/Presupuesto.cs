public class Presupuesto
{
public int IdPresupuesto{get;set;}
public string NombreDestinatario{get;set;}
public DateTime FechaCreacion{get;set;}
public List<PresupuestosDetalle> Detalle{get;set;}

public double MontoPresupuesto()
{
    if(Detalle == null || !Detalle.Any()) return 0;
    return Detalle.Sum(det => det.Cantidad * det.Producto.Precio);
}
public double MontoPresupuestoConIva()
{
    if(Detalle == null || !Detalle.Any()) return 0;
    return Detalle.Sum(det => det.Cantidad * det.Producto.Precio) * 0.21;
}
public int CantidadDeProductos()
{
    return Detalle.Sum(det=> det.Cantidad);
}
}