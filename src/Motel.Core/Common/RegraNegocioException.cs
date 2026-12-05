namespace Motel.Core.Common;

/// <summary>Violação de uma regra de negócio do domínio.</summary>
public class RegraNegocioException(string mensagem) : Exception(mensagem);
