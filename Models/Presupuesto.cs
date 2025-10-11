public class Presupuesto
{
public int IdPresupuesto{get;set;}
public string NombreDestinatario{get;set;}
public DateTime FechaCreacion{get;set;}
public List<PresupuestosDetalle> Detalle{get;set;}

public float MontoPresupuesto()
{
    foreach (PresupuestoDetalle d in detalle)
    {
        
    }
}


}