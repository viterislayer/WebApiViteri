using System;
using System.ComponentModel.DataAnnotations;

public class MantenimientoAvion
{
    [Key]
    public int id_mantenimiento { get; set; }

    public string modelo_avion { get; set; }
    public DateTime fecha_mantenimiento { get; set; }
    public string tipo_mantenimiento { get; set; }
    public decimal costo { get; set; }
    public string tecnico { get; set; }
}