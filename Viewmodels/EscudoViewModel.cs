public class EscudoViewModel{
    public int Id { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "La descripcion es obligatoria")]
    public string Descripcion { get; set; } = "";
    [Required(ErrorMessage = "La imagen es obligatoria")]
    public string ImagenUrl { get; set; } = "";
    [Required(ErrorMessage = "El año es obligatorio")]
    public int Anio_fundacion { get; set; }
    [Required(ErrorMessage = "Necesita seleccionar una rareza")]
    public Rareza Rareza { get; set; } ;
    [Required(ErrorMessage = "Necesita seleccionar un pais")]
    public int IdPais { get; set; }
    [Required(ErrorMessage = "Necesita seleccionar una liga")]
    public int IdLiga { get; set; }
}
