namespace LoginMvcMariaDb.Models.Chofer
{
    public class ChoferResultado
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int? IdChofer { get; set; }
    }
}