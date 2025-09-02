namespace OndeTaMotoDotnet.Application.Users.Dtos;

public record UsuarioCreateRequest(string Nome, string Cpf);
public record UsuarioResponse(Guid Id, string Nome, string Cpf, int QuantidadeMotos);