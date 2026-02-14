# 📦 Almoxarifado Tech 2.0 - Controle de Estoque com C#

## 🎯 Sobre o Projeto
Este é um sistema de **Backend** desenvolvido durante meus estudos de Engenharia de Software. O foco principal foi a construção de uma lógica robusta para gerenciamento de entradas e saídas de materiais, garantindo a integridade dos dados e o tratamento de erros em tempo real.

O sistema simula um ambiente de almoxarifado onde é possível registrar movimentações, validar saldos e gerar um relatório final de atividades.

## 🛠️ Tecnologias e Conceitos Aplicados
* **Linguagem:** C#
* **Framework:** .NET Core
* **Estruturas de Dados:** `List<string>` para persistência de dados em memória e histórico.
* **Controle de Fluxo:** Loops `while` e condicionais aninhadas para regras de negócio.
* **Tratamento de Exceções:** Blocos `try-catch` para garantir a resiliência do sistema contra entradas inválidas.
* **Encapsulamento:** Uso de métodos estáticos para organização de alertas de estoque crítico.

## ⚙️ Funcionalidades
- [x] **Cadastro de Peças:** Identificação única por nome.
- [x] **Gestão de Inventário:** Operações de Entrada (E) e Saída (S).
- [x] **Validação de Segurança:** Impede a saída de materiais caso o estoque seja insuficiente.
- [x] **Monitoramento Crítico:** Alerta automático quando o saldo de uma peça fica abaixo de 10 unidades.
- [x] **Relatório de Sessão:** Histórico completo de todas as movimentações exibido ao encerrar o programa.

## 🚀 Como executar
1. Certifique-se de ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.
2. Abra a pasta do projeto no seu editor favorito (como o VS Code).
3. Acesse o arquivo `Program.cs` e, no terminal, execute o comando:
   ```bash
   dotnet run

 --------------------------------------------
*Este projeto faz parte do meu portfólio de estudos em Beck-end.*
