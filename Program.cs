using System;
using System.Collections.Generic; //necessário para usar listas (List<T>)

// --- ESTRUTURA INICIAL ---
Console.WriteLine("--- ALMOXARIFADO TECH 2.0 ---");

// --- DECLARAÇÃO DE VARIÁVEIS (ESTADO DO SISTEMA) ---
string peca = "";
int estoqueAtual = 0; // variável que acumula o saldo durante a execução
bool sistemaAtivo = true; //Flag (bandeira) que controla se o loop continua rodando

// Criando a lista para o relatório final (memória temporária do sistema)
List<string> historico = new List<string>();

// --- LOOP PRINCIPAL (CICLO DE VIDA DO PROGRAMA) ---
while (sistemaAtivo)
{

    // O try-catch protege o sistema contra erros que fariam o programa "crashar"
    try 
    {
        Console.Write("\nNome da peça (ou 'sair' para encerrar): ");
        peca = Console.ReadLine()!;

        // normalização: ToLower garante que "SAIR", "Sair" ou "sair" funcionem
        if (peca.ToLower() == "sair")
        {
            sistemaAtivo = false;// altera a condição para fechar o programa
            continue; // interrompe a interação atual e volta para o teste do while
        }

        // validação de entrada vazia ou nula
        if (string.IsNullOrWhiteSpace(peca))
            throw new Exception("O nome da peça é obrigatório.");

        // --- LÓGICA DE OPERAÇÃO ---
        Console.Write("Deseja (E)ntrada ou (S)aída? ");
        string operacao = Console.ReadLine()!.ToUpper(); //converte para maiúsculo para facilitar o teste

        Console.Write($"Quantidade para {peca}: ");
        // int.Parse tenta converter o texto do teclado em número inteiro
        int movimentacao = int.Parse(Console.ReadLine()!);

        // regra de negócio: não aceitar valores negativos
        if (movimentacao < 0)
            throw new Exception("A quantidade não pode ser negativa.");

        // estrutura de decisão para as operações
        if (operacao == "E")
        {
            estoqueAtual += movimentacao; //operador de atribuição composta (soma ao saldo)
            string msg = $"✅ ENTRADA: {movimentacao} unidades de '{peca}' adicionadas.";
            Console.WriteLine(msg);
            historico.Add(msg); // adiciona a string na nossa lista de histórico
        }
        else if (operacao == "S")
        {
            // verificação de segurança: impede saldo negativo no estoque
            if (movimentacao > estoqueAtual)
            {
                Console.WriteLine("\n❌ ERRO: Estoque insuficiente!");
            }
            else
            {
                estoqueAtual -= movimentacao;// subtrai do saldo
                string msg = $"✅ SAÍDA: {movimentacao} unidades de '{peca}' retiradas.";
                Console.WriteLine(msg);
                historico.Add(msg); // adiciona a movimentação ao histórico
            }
        }
        else
        {
            //caso o usuário digite qualquer coisa diferente de E ou S
            Console.WriteLine("⚠️ Operação inválida! Use E para entrada ou S para saída.");
        }

        // --- FEEDBACK E MONITORAMENTO ---
        Console.WriteLine($"📦 SALDO ATUAL: {estoqueAtual} unidades.");

        // chamada de função externa para manter o código limpo
        VerificarEstoqueCritico(peca, estoqueAtual);
    }

    // captura erros específicos de digitação (letras onde deveria haver números)
    catch (FormatException)
    {
        Console.WriteLine("\n[ERRO]: Digite apenas números na quantidade.");
    }

    //captura erros genéricos lançados pelo 'throw new Exception'
    catch (Exception ex)
    {
        Console.WriteLine($"\n[AVISO]: {ex.Message}");
    }
}

// --- FASE DE ENCERRAMENTO (OUTPUT FINAL) ---
Console.WriteLine("\n===============================");
Console.WriteLine("      RELATÓRIO DO DIA");
Console.WriteLine("===============================");


// verifica se a lista tem algum item antes de tentar imprimir
if (historico.Count == 0)
{
    Console.WriteLine("Nenhuma movimentação realizada.");
}
else
{
    //o foreach percorre cada linha guardada na lista 'historico'
    foreach (var registro in historico)
    {
        Console.WriteLine(registro);
    }
}

Console.WriteLine("\nSistema encerrado. Bom descanso!");

// --- MÉTODOS AUXILIARES (ENCAPSULAMENTO)---
// static permite que a função seja chamada sem criar uma nova instância
static void VerificarEstoqueCritico(string nome, int qtd)
{
    //define a regra de alerta (Estoque menor que 10)
    if (qtd < 10)
    {
        Console.WriteLine($"⚠️ ALERTA: Estoque de '{nome}' está crítico ({qtd} unidades)!");
    }
}