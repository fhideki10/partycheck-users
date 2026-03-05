namespace PartyCheck.Users.Api.DTOs.Responses;

/// <summary>
/// DTO para respostas paginadas
/// </summary>
public class PagedResponse<T>
{
    public IEnumerable<T> Dados { get; set; } = Enumerable.Empty<T>();
    public int PaginaAtual { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas => (int)Math.Ceiling((double)TotalRegistros / TamanhoPagina);
    public bool TemProximaPagina => PaginaAtual < TotalPaginas;
    public bool TemPaginaAnterior => PaginaAtual > 1;
}

