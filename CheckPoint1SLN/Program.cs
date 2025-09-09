namespace CheckPoint1;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== CHECKPOINT 1 - FUNDAMENTOS C# - Turma  3ESPY ===\n");

        // ENTREGA ATÉ DIA 08/09 AS 23:59
        // Você deve criar um repositório público ou branch no github e me enviar o link pelo
        // teams antes do fim do prazo.
        // IMPORTANTE:
        // - Não haverá reposição do checkpoint.
        // - Fique atento ao prazo, nenhum trabalho será aceito após a data e vou me basear
        // - O link do seu git deve ser enviado no teams. A data e hora do recebimento do git será utilizada para verificar se foi enviado no prazo.
        // 
        
        // TODO: Implemente as chamadas de teste para demonstrar funcionamento
        // NÃO é obrigatório testar todos os caminhos/casos - apenas mostrar que funciona
        // Use valores de teste simples para validar cada implementação

        //  Treinem rodar o debugger.
        //  F9 - Coloca o breakpoint
        //  F10 - Passa sobre o método no passo a passo
        //  F11 - Entra nos métodos no passo a passo
        //  shift  + F11 - Volta do método

        
        
        Console.WriteLine("1. Testando DemonstrarTiposDados...");
        // Exemplo: Console.WriteLine(DemonstrarTiposDados());

        Console.WriteLine("\n2. Testando CalculadoraBasica (SWITCH)...");
        // Exemplo: Console.WriteLine(CalculadoraBasica(10, 5, '+'));

        Console.WriteLine("\n3. Testando ValidarIdade (IF/ELSE)...");
        // Exemplo: Console.WriteLine(ValidarIdade(25));

        Console.WriteLine("\n4. Testando ConverterString...");
        // Exemplo: Console.WriteLine(ConverterString("123", "int"));

        Console.WriteLine("\n5. Testando ClassificarNota (SWITCH)...");
        // Exemplo: Console.WriteLine(ClassificarNota(8.5));

        Console.WriteLine("\n6. Testando GerarTabuada (FOR)...");
        // Exemplo: Console.WriteLine(GerarTabuada(5));

        Console.WriteLine("\n7. Testando JogoAdivinhacao (WHILE)...");
        // Exemplo: Console.WriteLine(JogoAdivinhacao(50, new int[]{25, 75, 50}));

        Console.WriteLine("\n8. Testando ValidarSenha (DO-WHILE)...");
        // Exemplo: Console.WriteLine(ValidarSenha("MinhaSenh@123"));

        Console.WriteLine("\n9. Testando AnalisarNotas (FOREACH)...");
        // Exemplo: Console.WriteLine(AnalisarNotas(new double[]{8.5, 7.0, 9.2, 6.5, 10.0}));

        Console.WriteLine("\n10. Testando ProcessarVendas (FOREACH múltiplo)...");
        // Exemplo: Console.WriteLine(ProcessarVendas(...));

        Console.WriteLine("\n=== RESUMO: TODAS AS ESTRUTURAS FORAM TESTADAS ===");
        Console.WriteLine("✅ IF/ELSE: Testado na validação de idade");
        Console.WriteLine("✅ SWITCH: Testado na calculadora e classificação de notas");
        Console.WriteLine("✅ FOR: Testado na tabuada");
        Console.WriteLine("✅ WHILE: Testado no jogo de adivinhação");
        Console.WriteLine("✅ DO-WHILE: Testado na validação de senha");
        Console.WriteLine("✅ FOREACH: Testado na análise de notas e processamento de vendas");

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    // =====================================================================
    // QUESTÃO 1 - VARIÁVEIS E TIPOS DE DADOS (10 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: Complete o método para demonstrar diferentes tipos de dados
    /// - Declare uma variável de cada tipo primitivo (int, double, bool, char, string)
    /// - Use inferência de tipos (var) onde apropriado
    /// - Retorne uma string concatenando todos os valores
    /// </summary>
    private static string DemonstrarTiposDados()
    {
        // TODO: Implementar
        // Exemplo de retorno: "Inteiro: 42, Decimal: 3.14, Booleano: True, Caractere: A, Texto: Olá"

        int inteiro = 42;
        double decimalzinho = 3.14;
        var booleano = true;
        char caractere = 'A';
        var texto = "Olá";

        return $"Inteiro: {inteiro}, Decimal: {decimalzinho}, Booleano: {booleano}, Caractere: {caractere}, Texto: {texto}";
    }

    // =====================================================================
    // QUESTÃO 2 - OPERADORES ARITMÉTICOS (10 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: Implemente uma calculadora básica usando SWITCH
    /// - Receba dois números e um operador (+, -, *, /)
    /// - Use SWITCH para selecionar a operação
    /// - Trate divisão por zero retornando 0
    /// - Para operadores inválidos, retorne -1
    /// </summary>
    private static double CalculadoraBasica(double num1, double num2, char operador)
    {
        // TODO: Implementar OBRIGATORIAMENTE usando SWITCH
        // Exemplo de estrutura:
        // switch (operador)
        // {
        //     case '+': return num1 + num2;
        //     case '-': return num1 - num2;
        //     // etc...
        // }

        switch (operador)
        {
            case '+': return num1 + num2;
            case '-': return num1 - num2;
            case '*': return num1 * num2;
            case '/': return num2 == 0 ? 0 : num1 / num2;
            default:  return -1;
        }
    }

    // =====================================================================
    // QUESTÃO 3 - OPERADORES RELACIONAIS E LÓGICOS (10 pontos)  
    // =====================================================================

    /// <summary>
    /// TODO: Valide se uma idade é válida para diferentes contextos usando IF/ELSE
    /// - Use IF/ELSE encadeados (não switch)
    /// - Retorna "Criança" se idade < 12
    /// - Retorna "Adolescente" se idade >= 12 e < 18  
    /// - Retorna "Adulto" se idade >= 18 e <= 65
    /// - Retorna "Idoso" se idade > 65
    /// - Retorna "Idade inválida" se idade < 0 ou > 120
    /// Use operadores relacionais e lógicos
    /// </summary>
    private static string ValidarIdade(int idade)
    {
        // TODO: Implementar OBRIGATORIAMENTE usando IF/ELSE (não switch)
        // Exemplo de estrutura:
        // if (idade < 0 || idade > 120)
        //     return "Idade inválida";
        // else if (idade < 12)
        //     return "Criança";
        // Continue com else if...

        if (idade < 0 || idade > 120)
            return "Idade inválida";
        else if (idade < 12)
            return "Criança";
        else if (idade < 18)
            return "Adolescente";
        else if (idade <= 65)
            return "Adulto";
        else
            return "Idoso";
    }

    // =====================================================================
    // QUESTÃO 4 - CONVERSÃO DE TIPOS (10 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: Converta uma string para diferentes tipos
    /// - Tente converter 'valor' para int, double e bool
    /// - Se a conversão for bem-sucedida, retorne "Tipo: Valor convertido"
    /// - Se falhar, retorne "Conversão impossível para [tipo]"
    /// - Use TryParse para conversões seguras
    /// </summary>
    private static string ConverterString(string valor, string tipoDesejado)
    {
        // TODO: Implementar conversões usando TryParse
        // tipoDesejado pode ser: "int", "double", "bool"

        if (tipoDesejado == null) return "Tipo não suportado";

        var tipo = tipoDesejado.Trim().ToLowerInvariant();

        if (tipo == "int")
        {
            if (int.TryParse(valor, out var i)) return $"int: {i}";
            return "Conversão impossível para int";
        }

        if (tipo == "double")
        {
            // aceitar vírgula ou ponto
            if (double.TryParse(
                    valor,
                    System.Globalization.NumberStyles.Float | System.Globalization.NumberStyles.AllowThousands,
                    new System.Globalization.CultureInfo("pt-BR"),
                    out var d)
                || double.TryParse(
                    valor,
                    System.Globalization.NumberStyles.Float | System.Globalization.NumberStyles.AllowThousands,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out d))
            {
                return $"double: {d}";
            }
            return "Conversão impossível para double";
        }

        if (tipo == "bool")
        {
            if (bool.TryParse(valor, out var b)) return $"bool: {b}";
            return "Conversão impossível para bool";
        }

        return "Tipo não suportado";
    }

    // =====================================================================
    // QUESTÃO 5 - ESTRUTURA CONDICIONAL SWITCH (10 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: Classifique uma nota usando switch expression (C# 8+) ou switch tradicional
    /// - 9.0 a 10.0: "Excelente"
    /// - 7.0 a 8.9: "Bom" 
    /// - 5.0 a 6.9: "Regular"
    /// - 0.0 a 4.9: "Insuficiente"
    /// - Fora da faixa: "Nota inválida"
    /// </summary>
    private static string ClassificarNota(double nota)
    {
        // TODO: Implementar usando switch (pode usar switch expression se conhecer)

        return nota switch
        {
            >= 9.0 and <= 10.0 => "Excelente",
            >= 7.0 and < 9.0   => "Bom",
            >= 5.0 and < 7.0   => "Regular",
            >= 0.0 and < 5.0   => "Insuficiente",
            _                  => "Nota inválida"
        };
    }

    // =====================================================================
    // QUESTÃO 6 - ESTRUTURA FOR (10 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: OBRIGATÓRIO USAR FOR
    /// Gere a tabuada de um número de 1 a 10
    /// - Use FOR para iterar de 1 a 10
    /// - Retorne string formatada: "2 x 1 = 2\n2 x 2 = 4\n..." 
    /// - Se número for <= 0, retorne "Número inválido"
    /// </summary>
    private static string GerarTabuada(int numero)
    {
        // TODO: Implementar OBRIGATORIAMENTE com FOR

        if (numero <= 0) return "Número inválido";

        var sb = new System.Text.StringBuilder();
        for (int i = 1; i <= 10; i++)
        {
            sb.AppendLine($"{numero} x {i} = {numero * i}");
        }
        return sb.ToString().TrimEnd();
    }

    // =====================================================================
    // QUESTÃO 7 - ESTRUTURA WHILE (15 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: OBRIGATÓRIO USAR WHILE
    /// Simule um jogo de adivinhar número com tentativas limitadas
    /// - numeroSecreto: número a ser adivinhado (1-100)
    /// - tentativas: array com os palpites do jogador
    /// - Use WHILE para percorrer as tentativas
    /// - Para cada tentativa: "Tentativa X: muito alto/baixo/correto"
    /// - Pare no acerto ou quando acabar as tentativas
    /// - Retorne string com histórico completo
    /// </summary>
    private static string JogoAdivinhacao(int numeroSecreto, int[] tentativas)
    {
        // TODO: Implementar OBRIGATORIAMENTE com WHILE
        // Exemplo: "Tentativa 1: 50 - muito baixo\nTentativa 2: 75 - muito alto\nTentativa 3: 63 - correto!"

        if (tentativas == null || tentativas.Length == 0) return "Sem tentativas";

        var sb = new System.Text.StringBuilder();
        int i = 0;
        int tentativa = 1;

        while (i < tentativas.Length)
        {
            int palpite = tentativas[i];

            if (palpite == numeroSecreto)
            {
                sb.AppendLine($"Tentativa {tentativa}: {palpite} - correto!");
                break;
            }
            else if (palpite < numeroSecreto)
            {
                sb.AppendLine($"Tentativa {tentativa}: {palpite} - muito baixo");
            }
            else
            {
                sb.AppendLine($"Tentativa {tentativa}: {palpite} - muito alto");
            }

            i++;
            tentativa++;
        }

        return sb.ToString().TrimEnd();
    }

    // =====================================================================
    // QUESTÃO 8 - ESTRUTURA DO-WHILE (15 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: OBRIGATÓRIO USAR DO-WHILE
    /// Valide uma senha seguindo critérios de segurança
    /// - A senha deve ter pelo menos 8 caracteres
    /// - Deve ter pelo menos 1 número
    /// - Deve ter pelo menos 1 letra maiúscula  
    /// - Deve ter pelo menos 1 caractere especial (!@#$%&*)
    /// - Use DO-WHILE para verificar cada critério
    /// - Retorne string explicando quais critérios não foram atendidos
    /// - Se senha válida, retorne "Senha válida"
    /// </summary>
    private static string ValidarSenha(string senha)
    {
        // TODO: Implementar OBRIGATORIAMENTE com DO-WHILE
        // Use do-while para verificar cada critério da senha

        if (senha == null) senha = string.Empty;

        bool tamanhoOk = false, temNumero = false, temMaiuscula = false, temEspecial = false;

        int passo = 0;
        do
        {
            switch (passo)
            {
                case 0:
                    tamanhoOk = senha.Length >= 8;
                    break;

                case 1:
                    foreach (var c in senha)
                    {
                        if (char.IsDigit(c)) { temNumero = true; break; }
                    }
                    break;

                case 2:
                    foreach (var c in senha)
                    {
                        if (char.IsUpper(c)) { temMaiuscula = true; break; }
                    }
                    break;

                case 3:
                    const string especiais = "!@#$%&*";
                    foreach (var c in senha)
                    {
                        if (especiais.IndexOf(c) >= 0) { temEspecial = true; break; }
                    }
                    break;
            }
            passo++;
        } while (passo < 4);

        if (tamanhoOk && temNumero && temMaiuscula && temEspecial)
            return "Senha válida";

        var sb = new System.Text.StringBuilder("Senha inválida:\n");
        if (!tamanhoOk) sb.AppendLine("- Deve ter pelo menos 8 caracteres");
        if (!temNumero) sb.AppendLine("- Deve ter pelo menos 1 número");
        if (!temMaiuscula) sb.AppendLine("- Deve ter pelo menos 1 letra maiúscula");
        if (!temEspecial) sb.AppendLine("- Deve ter pelo menos 1 caractere especial (!@#$%&*)");
        return sb.ToString().TrimEnd();
    }

    // =====================================================================
    // QUESTÃO 9 - ESTRUTURA FOREACH (15 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: OBRIGATÓRIO USAR FOREACH
    /// Analise um array de notas de alunos
    /// - Use FOREACH para percorrer todas as notas
    /// - Calcule: média, quantidade de aprovados (>=7), maior nota, menor nota
    /// - Conte quantas notas estão em cada faixa: A(9-10), B(8-8.9), C(7-7.9), D(5-6.9), F(<5)
    /// - Retorne string formatada com todas as estatísticas
    /// - Se array vazio/null: "Nenhuma nota para analisar"
    /// </summary>
    private static string AnalisarNotas(double[] notas)
    {
        // TODO: Implementar OBRIGATORIAMENTE com FOREACH
        // Retorno exemplo: "Média: 7.5\nAprovados: 15\nMaior: 9.8\nMenor: 3.2\nA: 3, B: 4, C: 8, D: 2, F: 1"

        if (notas == null || notas.Length == 0) return "Nenhuma nota para analisar";

        double soma = 0;
        int aprovados = 0;
        double menor = double.MaxValue, maior = double.MinValue;
        int faixaA = 0, faixaB = 0, faixaC = 0, faixaD = 0, faixaF = 0;

        foreach (var n in notas)
        {
            soma += n;
            if (n >= 7.0) aprovados++;
            if (n > maior) maior = n;
            if (n < menor) menor = n;

            if (n >= 9.0 && n <= 10.0) faixaA++;
            else if (n >= 8.0 && n < 9.0) faixaB++;
            else if (n >= 7.0 && n < 8.0) faixaC++;
            else if (n >= 5.0 && n < 7.0) faixaD++;
            else if (n >= 0.0 && n < 5.0) faixaF++;
        }

        double media = soma / notas.Length;

        return
            $"Média: {media:0.00}\n" +
            $"Aprovados: {aprovados}\n" +
            $"Maior: {maior:0.00}\n" +
            $"Menor: {menor:0.00}\n" +
            $"A: {faixaA}, B: {faixaB}, C: {faixaC}, D: {faixaD}, F: {faixaF}";
    }

    // =====================================================================
    // QUESTÃO 10 - MULTIPLE FOREACH (DESAFIO) (20 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: OBRIGATÓRIO USAR FOREACH (múltiplos)
    /// Processe vendas por categoria e calcule comissões
    /// - vendas: array com valores de vendas
    /// - categorias: array com categorias correspondentes ("A", "B", "C")
    /// - comissoes: array com percentuais de comissão por categoria (ex: A=10%, B=7%, C=5%)
    /// - Use FOREACH para percorrer vendas e categorias simultaneamente
    /// - Use FOREACH separado para encontrar a comissão da categoria
    /// - Calcule total de vendas e total de comissões por categoria
    /// - Retorne string com relatório detalhado
    /// </summary>
    private static string ProcessarVendas(double[] vendas, string[] categorias, double[] comissoes, string[] nomesCategorias)
    {
        // TODO: Implementar com múltiplos FOREACH
        // Exemplo: "Categoria A: Vendas R$ 1500,00, Comissão R$ 150,00\nCategoria B: Vendas R$ 800,00, Comissão R$ 56,00"

        if (vendas == null || categorias == null || comissoes == null || nomesCategorias == null)
            return "Dados insuficientes";

        int nCats = nomesCategorias.Length;
        double[] totalVendasPorCat = new double[nCats];
        double[] totalComissaoPorCat = new double[nCats];

        int i = 0;
        foreach (var valorVenda in vendas)
        {
            if (i >= categorias.Length) break; // segurança
            string cat = categorias[i];

            // localizar índice da categoria via FOREACH separado
            int indiceCat = -1;
            int jBusca = 0;
            foreach (var nome in nomesCategorias)
            {
                if (nome == cat) { indiceCat = jBusca; break; }
                jBusca++;
            }

            if (indiceCat >= 0 && indiceCat < comissoes.Length)
            {
                double taxa = comissoes[indiceCat]; // ex.: 0.10 para 10%
                totalVendasPorCat[indiceCat] += valorVenda;
                totalComissaoPorCat[indiceCat] += valorVenda * taxa;
            }

            i++;
        }

        var sb = new System.Text.StringBuilder();
        int k = 0;
        foreach (var nome in nomesCategorias)
        {
            sb.AppendLine($"Categoria {nome}: Vendas R$ {totalVendasPorCat[k]:0.00}, Comissão R$ {totalComissaoPorCat[k]:0.00}");
            k++;
        }

        return sb.ToString().TrimEnd();
    }

    // =====================================================================
    // MÉTODOS AUXILIARES (NÃO ALTERAR - APENAS PARA REFERÊNCIA)
    // =====================================================================

    /// <summary>
    /// Método de exemplo demonstrando diferença entre estático e de instância
    /// ESTÁTICO: Pertence à classe, não precisa criar objeto para usar
    /// </summary>
    private static void ExemploMetodoEstatico()
    {
        Console.WriteLine("Sou um método estático - chamado direto da classe");
    }

    /// <summary>
    /// Método de exemplo de instância (comentado pois não pode ser chamado do Main estático)
    /// DE INSTÂNCIA: Pertence ao objeto, precisa criar instância da classe
    /// </summary>
    /*
    void ExemploMetodoInstancia()
    {
        Console.WriteLine("Sou um método de instância - preciso de um objeto para ser chamado");
    }
    */
}
