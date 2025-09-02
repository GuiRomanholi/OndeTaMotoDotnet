namespace OndeTaMotoDotnet.Application.Users.Dtos;

public record MotoCreateRequest(Guid UsuarioId, string Placa, string Modelo, int Ano);
public record MotoResponse(Guid Id, string Placa, string Modelo, int Ano, Guid UsuarioId);