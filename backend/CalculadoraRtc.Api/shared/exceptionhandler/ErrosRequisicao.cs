namespace CalculadoraRtc.Api.Shared.ExceptionHandler;

/// <summary>400 com detalhe próprio, como o ResponseStatusException do Spring.</summary>
public sealed class ResponseStatusException(string detalhe) : Exception(detalhe);

public sealed class ParametroAusenteException(string nome, string tipo)
    : Exception($"O parâmetro obrigatório '{nome}' ({tipo}) não foi informado.")
{
    public string Nome { get; } = nome;
}

public sealed class ParametroInvalidoException(string nome, string valor)
    : Exception($"Parâmetro inválido [{nome}: {valor}] ")
{
    public string Nome { get; } = nome;
}
