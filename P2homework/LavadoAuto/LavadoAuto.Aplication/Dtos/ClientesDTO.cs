namespace LavadoAuto.Aplication.Dtos
{
    public class ClienteDTO
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string PuntosFidelidad { get; set; } = string.Empty;
       
    }
}
