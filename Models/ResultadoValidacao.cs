namespace DesafioValidadorCartao.Models;

/// <summary>
/// Resultado da validação de um cartão de crédito
/// </summary>
public class ResultadoValidacao
{
    /// <summary>
    /// Indica se o cartão é válido
    /// </summary>
    public bool Valido { get; set; }

    /// <summary>
    /// Bandeira identificada do cartão
    /// </summary>
    public CartaoBandeira Bandeira { get; set; }

    /// <summary>
    /// Mensagem descritiva do resultado
    /// </summary>
    public string Mensagem { get; set; }

    /// <summary>
    /// Número de dígitos do cartão
    /// </summary>
    public int Comprimento { get; set; }
}
