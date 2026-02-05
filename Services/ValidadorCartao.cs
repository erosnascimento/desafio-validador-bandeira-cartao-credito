using System.Text.RegularExpressions;
using DesafioValidadorCartao.Models;

namespace DesafioValidadorCartao.Services;

/// <summary>
/// Serviço para validação de cartões de crédito
/// Implementa identificação de bandeira e validação usando o algoritmo de Luhn
/// </summary>
public class ValidadorCartao
{
    /// <summary>
    /// Valida um número de cartão de crédito e identifica sua bandeira
    /// </summary>
    /// <param name="numeroCartao">Número do cartão (aceita com ou sem espaços)</param>
    /// <returns>Resultado da validação com bandeira identificada</returns>
    public static ResultadoValidacao ValidarCartao(string numeroCartao)
    {
        // Remove espaços e caracteres especiais
        numeroCartao = Regex.Replace(numeroCartao, @"\D", "");

        // Validação básica
        if (string.IsNullOrEmpty(numeroCartao))
        {
            return new ResultadoValidacao 
            { 
                Valido = false, 
                Bandeira = CartaoBandeira.Desconhecida,
                Mensagem = "Número de cartão vazio",
                Comprimento = 0
            };
        }

        if (!Regex.IsMatch(numeroCartao, @"^\d+$"))
        {
            return new ResultadoValidacao 
            { 
                Valido = false, 
                Bandeira = CartaoBandeira.Desconhecida,
                Mensagem = "Número de cartão deve conter apenas dígitos",
                Comprimento = numeroCartao.Length
            };
        }

        int comprimento = numeroCartao.Length;

        // Identifica a bandeira
        var bandeira = IdentificarBandeira(numeroCartao);

        // Valida o comprimento do número baseado na bandeira
        if (!ValidarComprimento(numeroCartao, bandeira))
        {
            return new ResultadoValidacao 
            { 
                Valido = false, 
                Bandeira = bandeira,
                Mensagem = $"Comprimento inválido para {bandeira}. Números: {comprimento}",
                Comprimento = comprimento
            };
        }

        // Valida usando o algoritmo de Luhn
        if (!ValidarLuhn(numeroCartao))
        {
            return new ResultadoValidacao 
            { 
                Valido = false, 
                Bandeira = bandeira,
                Mensagem = "Número de cartão inválido (falha no algoritmo de Luhn)",
                Comprimento = comprimento
            };
        }

        return new ResultadoValidacao 
        { 
            Valido = true, 
            Bandeira = bandeira,
            Mensagem = $"Cartão {bandeira} válido",
            Comprimento = comprimento
        };
    }

    /// <summary>
    /// Identifica a bandeira do cartão baseado no número
    /// </summary>
    private static CartaoBandeira IdentificarBandeira(string numeroCartao)
    {
        // Aura: começa com 507860
        if (numeroCartao.StartsWith("507860"))
            return CartaoBandeira.Aura;

        // Visa: começa com 4
        if (numeroCartao.StartsWith("4"))
            return CartaoBandeira.Visa;

        // Mastercard: começa com 51-55 ou 2221-2720
        if (numeroCartao.StartsWith("51") || numeroCartao.StartsWith("52") || 
            numeroCartao.StartsWith("53") || numeroCartao.StartsWith("54") || 
            numeroCartao.StartsWith("55"))
            return CartaoBandeira.Mastercard;

        // Mastercard: intervalo 2221-2720
        if (numeroCartao.Length >= 4 && int.TryParse(numeroCartao.Substring(0, 4), out int primeirosQuatro))
        {
            if (primeirosQuatro >= 2221 && primeirosQuatro <= 2720)
                return CartaoBandeira.Mastercard;
        }

        // American Express: começa com 34 ou 37
        if (numeroCartao.StartsWith("34") || numeroCartao.StartsWith("37"))
            return CartaoBandeira.AmericanExpress;

        // Diners Club: começa com 300-305, 3095, 36 ou 38-39
        if (numeroCartao.StartsWith("36") || numeroCartao.StartsWith("38") || numeroCartao.StartsWith("39"))
            return CartaoBandeira.DinersClub;

        if (numeroCartao.StartsWith("300") || numeroCartao.StartsWith("301") || 
            numeroCartao.StartsWith("302") || numeroCartao.StartsWith("303") || 
            numeroCartao.StartsWith("304") || numeroCartao.StartsWith("305"))
            return CartaoBandeira.DinersClub;

        if (numeroCartao.StartsWith("3095"))
            return CartaoBandeira.DinersClub;

        // Discover: começa com 6011, 65 ou 644-649
        if (numeroCartao.StartsWith("6011") || numeroCartao.StartsWith("65"))
            return CartaoBandeira.Discover;

        if (numeroCartao.StartsWith("644") || numeroCartao.StartsWith("645") || 
            numeroCartao.StartsWith("646") || numeroCartao.StartsWith("647") || 
            numeroCartao.StartsWith("648") || numeroCartao.StartsWith("649"))
            return CartaoBandeira.Discover;

        // Hipercard: começa com 6062
        if (numeroCartao.StartsWith("6062"))
            return CartaoBandeira.Hipercard;

        // JCB: começa com 35 (3528-3589)
        if (numeroCartao.Length >= 4 && numeroCartao.StartsWith("35"))
        {
            if (int.TryParse(numeroCartao.Substring(0, 4), out int codigo))
            {
                if (codigo >= 3528 && codigo <= 3589)
                    return CartaoBandeira.JCB;
            }
        }

        // enRoute: começa com 2014 ou 2149
        if (numeroCartao.StartsWith("2014") || numeroCartao.StartsWith("2149"))
            return CartaoBandeira.enRoute;

        // Voyager: começa com 8699
        if (numeroCartao.StartsWith("8699"))
            return CartaoBandeira.Voyager;

        return CartaoBandeira.Desconhecida;
    }

    /// <summary>
    /// Valida o comprimento do número baseado na bandeira
    /// </summary>
    private static bool ValidarComprimento(string numeroCartao, CartaoBandeira bandeira)
    {
        int comprimento = numeroCartao.Length;

        return bandeira switch
        {
            CartaoBandeira.Visa => comprimento == 13 || comprimento == 16,
            CartaoBandeira.Mastercard => comprimento == 16,
            CartaoBandeira.AmericanExpress => comprimento == 15,
            CartaoBandeira.DinersClub => comprimento >= 14 && comprimento <= 16,
            CartaoBandeira.Discover => comprimento == 16,
            CartaoBandeira.Hipercard => comprimento == 16,
            CartaoBandeira.Aura => comprimento == 16,
            CartaoBandeira.JCB => comprimento == 16,
            CartaoBandeira.enRoute => comprimento == 15,
            CartaoBandeira.Voyager => comprimento == 14,
            _ => false
        };
    }

    /// <summary>
    /// Implementa o algoritmo de Luhn para validação de números de cartão
    /// Algoritmo:
    /// 1. Reverte o número
    /// 2. Dobra os dígitos em posições ímpares (da direita para esquerda)
    /// 3. Se o resultado for > 9, subtrai 9
    /// 4. Soma todos os dígitos
    /// 5. Se a soma é múltiplo de 10, o número é válido
    /// </summary>
    private static bool ValidarLuhn(string numeroCartao)
    {
        int soma = 0;
        bool ehSegundoDigito = false;

        // Processa de trás para frente
        for (int i = numeroCartao.Length - 1; i >= 0; i--)
        {
            int digito = numeroCartao[i] - '0';

            if (ehSegundoDigito)
            {
                digito *= 2;
                if (digito > 9)
                    digito -= 9;
            }

            soma += digito;
            ehSegundoDigito = !ehSegundoDigito;
        }

        return soma % 10 == 0;
    }
}
