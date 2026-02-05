# desafio-validador-bandeira-cartao-credito
Aqui estão as regras principais por bandeira:
Algoritmo de Luhn (Validação Geral): O último dígito é um verificador. Reverte-se o número, dobra-se os dígitos em posições ímpares (e subtrai 9 se > 9), e a soma total deve ser múltiplo de 10.
Visa: Começa com '4'. Possui 13 ou 16 dígitos (foco em 16).
Mastercard: Começa com dígitos de 51 a 55 ou 2221 a 2720. Possui 16 dígitos.
American Express (Amex): Começa com 34 ou 37. Possui 15 dígitos.
Diners Club: Começa com 300-305, 3095, 36 ou 38-39. Geralmente 14 a 16 dígitos.
Discover: Começa com 6011, 65, ou 644-649. Geralmente 16 dígitos.
Hipercard: Começa com 6062.
Aura: Começa com 507860.
JCB: Começa com 35 (28-89). Geralmente 16 dígitos.
enRoute: Começa com 2014 ou 2149.
Voyager: Começa com 8699. 
