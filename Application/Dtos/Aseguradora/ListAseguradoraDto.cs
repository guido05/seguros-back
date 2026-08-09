namespace Application.Dtos.Aseguradora
{
    public class ListAseguradoraDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? ContactoComercial { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
    }
}