 public class PaisViewModel {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Nombre { get; set; } = "";
         [Required(ErrorMessage = "El codigo iso es obligatorio")]
        public string Codigo_iso {get;set;}="";
        public Continente Continente { get; set; }
         [Required(ErrorMessage = "La imagen es obligatoria")]
        public string ImgaenUrl{get;set;}="";
    }
