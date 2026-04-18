
using System.ComponentModel.DataAnnotations;

public class Alumno
{
    [Key]
    public int id_alumno { get; set; }

    public string nombre { get; set; }
    public string apellido { get; set; }
    public string carrera { get; set; }
    public int edad { get; set; }
    public decimal promedio { get; set; }
}