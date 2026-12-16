public class LigaViewModel{
    public int Id { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "La division es obligatorio")]
    public int Division { get; set; }
    [Required(ErrorMessage = "La imagen es obligatoria")]
    public string ImagenUrl { get; set; } = "";
    public Confederacion Confederacion { get; set; } ;
    [Required(ErrorMessage = "Necesita seleccionar un pais")]
    public int IdPais { get; set; }
}
