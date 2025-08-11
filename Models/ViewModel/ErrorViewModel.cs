namespace Tipo_Datos_Semana2.Models.ViewModel
{
    public class ErrorViewModel
    {
        public string RespuestId { get; set; }
        public bool MostrarIdRespuesta => !string.IsNullOrEmpty(RespuestId);
    }
}
