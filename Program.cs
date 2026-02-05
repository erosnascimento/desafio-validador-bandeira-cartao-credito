using DesafioValidadorCartao.Models;
using DesafioValidadorCartao.Services;

Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     Validador de Cartão de Crédito - Todas as Bandeiras        ║");
Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

// Dados de teste - um exemplo válido para cada bandeira
var cartoesTeste = new[]
{
    new { Numero = "4532015112830366", Bandeira = "Visa", Descricao = "16 dígitos" },
    new { Numero = "4485429517622493", Bandeira = "Visa", Descricao = "16 dígitos - Segundo exemplo" },
    
    new { Numero = "5425233010103442", Bandeira = "Mastercard", Descricao = "16 dígitos (51-55)" },
    new { Numero = "2221000010000007", Bandeira = "Mastercard", Descricao = "16 dígitos (2221-2720)" },
    
    new { Numero = "374245455400126", Bandeira = "American Express", Descricao = "15 dígitos (34)" },
    new { Numero = "378282246310005", Bandeira = "American Express", Descricao = "15 dígitos (37)" },
    
    new { Numero = "36148906570809", Bandeira = "Diners Club", Descricao = "14 dígitos (36)" },
    new { Numero = "38520000023237", Bandeira = "Diners Club", Descricao = "14 dígitos (38)" },
    
    new { Numero = "6011111111111117", Bandeira = "Discover", Descricao = "16 dígitos (6011)" },
    new { Numero = "6011000990139424", Bandeira = "Discover", Descricao = "16 dígitos (6011 - Segundo exemplo)" },
    
    new { Numero = "6062828080516629", Bandeira = "Hipercard", Descricao = "16 dígitos (6062)" },
    new { Numero = "6062591050181066", Bandeira = "Hipercard", Descricao = "16 dígitos (6062 - Segundo exemplo)" },
    
    new { Numero = "5078601050000000", Bandeira = "Aura", Descricao = "16 dígitos (507860)" },
    new { Numero = "5078600010000000", Bandeira = "Aura", Descricao = "16 dígitos (507860 - Segundo exemplo)" },
    
    new { Numero = "3566002020360505", Bandeira = "JCB", Descricao = "16 dígitos (3528-3589)" },
    new { Numero = "3530111333300000", Bandeira = "JCB", Descricao = "16 dígitos (3528-3589 - Segundo exemplo)" },
    
    new { Numero = "2014000000000009", Bandeira = "enRoute", Descricao = "15 dígitos (2014)" },
    new { Numero = "2149000000000003", Bandeira = "enRoute", Descricao = "15 dígitos (2149)" },
    
    new { Numero = "8699000000000000", Bandeira = "Voyager", Descricao = "14 dígitos (8699)" },
};

// Testes para validar todos os cartões
foreach (var cartao in cartoesTeste)
{
    var resultado = ValidadorCartao.ValidarCartao(cartao.Numero);
    
    string status = resultado.Valido ? "✓ VÁLIDO" : "✗ INVÁLIDO";
    string statusColor = resultado.Valido ? "\u001b[32m" : "\u001b[31m";
    string reset = "\u001b[0m";
    
    Console.WriteLine($"┌─ {resultado.Bandeira}");
    Console.WriteLine($"├─ Número: {cartao.Numero}");
    Console.WriteLine($"├─ Descrição: {cartao.Descricao}");
    Console.WriteLine($"├─ Comprimento: {resultado.Comprimento} dígitos");
    Console.WriteLine($"├─ Bandeira Detectada: {resultado.Bandeira}");
    Console.WriteLine($"└─ Status: {statusColor}{status}{reset}");
    Console.WriteLine();
}

// Teste de casos inválidos
Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
Console.WriteLine("║              Testes de Validação - Casos Inválidos             ║");
Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

var cartoesInvalidos = new[]
{
    new { Numero = "1234567890123456", Descricao = "Número desconhecido (inválido no Luhn)" },
    new { Numero = "4532015112830367", Descricao = "Visa com checksum incorreto" },
    new { Numero = "5425233010103443", Descricao = "Mastercard com checksum incorreto" },
    new { Numero = "", Descricao = "Cartão vazio" },
    new { Numero = "4111111111", Descricao = "Visa com comprimento insuficiente (10 dígitos)" },
    new { Numero = "abc123def456", Descricao = "Contém caracteres não-numéricos" },
    new { Numero = "378282246310004", Descricao = "Amex com Luhn inválido" },
};

foreach (var cartao in cartoesInvalidos)
{
    var resultado = ValidadorCartao.ValidarCartao(cartao.Numero);
    
    string statusColor = "\u001b[31m";
    string reset = "\u001b[0m";
    
    Console.WriteLine($"┌─ Teste: {cartao.Descricao}");
    Console.WriteLine($"├─ Número: {(string.IsNullOrEmpty(cartao.Numero) ? "[VAZIO]" : cartao.Numero)}");
    Console.WriteLine($"├─ Bandeira Detectada: {resultado.Bandeira}");
    Console.WriteLine($"└─ {statusColor}✗ {resultado.Mensagem}{reset}");
    Console.WriteLine();
}
