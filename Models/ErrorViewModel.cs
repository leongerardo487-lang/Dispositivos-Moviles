/* Autor: Owen Rios
   Empresa: Unimex
   Fecha: 15-07-26
   Marca Cambio: Owen Rios 15-07-26*/

namespace LoginMvcMariaDb.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
