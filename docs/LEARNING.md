# Roteiro de aprendizado do Gapy

Este arquivo é um caminho de estudo prático para aprender C#, .NET e Avalonia enquanto o Gapy é construído. Avance em etapas curtas: leia um conceito, localize-o no projeto, faça um exercício pequeno e anote o que entendeu. Não é necessário dominar a arquitetura inteira antes de começar.

## Como usar este roteiro

- Trabalhe em uma etapa por vez; passe adiante quando conseguir explicar o resultado com suas palavras.
- Antes de mudar código, escreva o que espera que aconteça. Depois rode o app e compare.
- Use somente dados inventados. Não coloque extratos reais em exemplos, prompts ou arquivos de teste.
- Quando surgir uma dúvida de produto ou segurança, anote em `docs/QUESTIONS.md`; não tente adivinhar a resposta.
- Consulte o [PLANO.md](../PLANO.md) para os limites do produto e para a direção arquitetural.

## Etapa 0 — reconhecer o projeto que já existe

**Objetivo:** saber iniciar o app e identificar os arquivos principais, sem precisar entender cada linha.

- [ ] Abra `Gapy.sln` no IDE.
- [ ] No terminal, rode `dotnet sln Gapy.sln list` e identifique os quatro projetos.
- [ ] Rode `dotnet restore Gapy.sln` e depois `dotnet run --project src/Gapy.Desktop/Gapy.Desktop.csproj`.
- [ ] Abra `src/Gapy.Desktop/Program.cs`, `App.axaml`, `App.axaml.cs`, `Views/MainWindow.axaml` e `ViewModels/MainWindowViewModel.cs`.
- [ ] Desenhe o caminho do início do app até a janela aparecer: `Program → App → MainWindow → ViewModel`.

**Conceitos a aprender:**

- `.sln` é a solução que agrupa projetos; `.csproj` define um projeto, seu framework e suas referências.
- `dotnet restore` baixa/resume dependências; `dotnet run` compila e executa o projeto escolhido.
- `PackageReference` é uma dependência NuGet; `ProjectReference` é uma referência a outro projeto local.

**Onde estudar:** [Visão geral de C#](https://learn.microsoft.com/dotnet/csharp/), [comandos .NET](https://learn.microsoft.com/dotnet/core/tools/) e [comando dotnet sln](https://learn.microsoft.com/dotnet/core/tools/dotnet-sln).

**Pronto para seguir quando:** você souber apontar qual projeto inicia o app e onde a janela principal é criada.

## Etapa 1 — C# que o app vai usar

**Objetivo:** entender a sintaxe que aparece no código inicial antes de adicionar regras financeiras.

- [ ] Estude variáveis, tipos, métodos e `namespace`.
- [ ] Estude classes, `record`, propriedades, construtores e `enum`.
- [ ] Estude listas, `foreach`, LINQ básico, `DateOnly`, `Guid` e nullable (`?`).
- [ ] Estude exceções e a diferença entre validar entrada e tratar falha inesperada.
- [ ] Leia `src/Gapy.Domain/Money.cs` e explique `record struct`, `long` e `checked`.
- [ ] Leia `src/Gapy.Domain/Transactions/Transaction.cs` e identifique os tipos de cada campo.

**Exercício:** crie alguns valores `Money` inventados numa pequena área de aprendizado e calcule soma e diferença. Não use `float` ou `double` para valores monetários.

**Onde estudar:** [Tutorial oficial interativo de C#](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/), [tipos](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/) e [classes e objetos](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes).

**Pronto para seguir quando:** você conseguir ler e escrever uma classe pequena, explicar seus tipos e prever o resultado de uma operação.

## Etapa 2 — Avalonia e XAML, primeiro a tela

**Objetivo:** montar a interface visual e entender como XAML descreve controles e layout.

- [ ] Estude a estrutura básica de uma janela Avalonia e o que são `Window`, `Grid`, `StackPanel`, `TextBlock` e `Button`.
- [ ] No `MainWindow.axaml`, altere temporariamente um texto e observe a janela.
- [ ] Faça uma tela de rascunho com um campo de texto e um botão, sem importar arquivo nem salvar dados.
- [ ] Aprenda `RowDefinitions`, `ColumnDefinitions`, `Margin`, `Padding`, alinhamento e `Spacing`.
- [ ] Diferencie o arquivo `.axaml` (visual) do code-behind `.axaml.cs` (inicialização/eventos específicos da View).

**Onde estudar:** [Criar o primeiro projeto Avalonia](https://docs.avaloniaui.net/docs/get-started/create-your-first-project) e [tutoriais e amostras Avalonia](https://docs.avaloniaui.net/docs/samples-tutorials).

**Pronto para seguir quando:** você conseguir alterar o layout sem colocar regras financeiras no code-behind.

## Etapa 3 — MVVM: binding, estado e comandos

**Objetivo:** conectar a tela a um ViewModel, mantendo a View responsável pela apresentação.

- [ ] Entenda a ideia de View, ViewModel e Model no [padrão MVVM do Avalonia](https://docs.avaloniaui.net/docs/fundamentals/the-mvvm-pattern).
- [ ] Localize onde `App.axaml.cs` atribui o `DataContext` da janela.
- [ ] Siga o binding `{Binding WelcomeMessage}` entre `MainWindow.axaml` e `MainWindowViewModel.cs`.
- [ ] Entenda `ObservableObject` e por que o ViewModel notifica mudanças de propriedade.
- [ ] Acrescente um comando simples com `[RelayCommand]` para atualizar um texto ou contador de demonstração.
- [ ] Observe que a tela conhece o ViewModel por binding, mas o ViewModel não deve procurar nem alterar controles da janela.

**Onde estudar:** [Guia MVVM do Avalonia](https://docs.avaloniaui.net/docs/how-to/mvvm-how-to) e [documentação do CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/).

**Pronto para seguir quando:** um botão puder acionar um comando no ViewModel e a tela refletir uma propriedade atualizada, sem lógica no code-behind.

## Etapa 4 — projetos e camadas do Gapy

**Objetivo:** compreender os limites de dependência antes de adicionar banco de dados.

- [ ] Desenhe as referências atuais: `Application → Domain`, `Infrastructure → Application + Domain`, `Desktop → Application + Infrastructure`.
- [ ] Explique por que `Domain` não referencia Avalonia nem Infrastructure.
- [ ] Crie uma regra financeira pequena em Domain, sem interface e sem banco.
- [ ] Implemente em Application um caso de uso que chame essa regra.
- [ ] Faça o Desktop chamar o caso de uso por meio do ViewModel.
- [ ] Siga a chamada no depurador: clique → comando do ViewModel → caso de uso → regra de domínio → resultado apresentado.

**Modelo mental:**

- **Domain:** o que é uma transação e quais regras financeiras ela precisa obedecer.
- **Application:** o que o app faz quando o usuário pede uma operação.
- **Infrastructure:** como arquivos e armazenamento realizam tarefas pedidas pela aplicação.
- **Desktop:** como o usuário vê e aciona essas operações.

**Pronto para seguir quando:** você conseguir explicar em qual camada colocaria uma nova regra e por que ela não pertence às outras.

## Etapa 5 — uma primeira operação sem persistência

**Objetivo:** construir o fluxo da aplicação antes de introduzir CSV complexo ou banco.

- [ ] Faça uma tela de demonstração com dois ou três lançamentos inventados em memória.
- [ ] Exiba uma lista e um total mensal calculado por uma operação da aplicação.
- [ ] Mantenha valores em centavos inteiros.
- [ ] Mantenha regras e cálculos fora do ViewModel; o ViewModel coordena a tela e apresenta o resultado.
- [ ] Use o depurador para inspecionar entrada e saída em cada camada.

Esta etapa serve para entender o fluxo. Os lançamentos são temporários e somem ao fechar o app; não crie persistência ainda.

## Etapa 6 — importação CSV sintética

**Objetivo:** entender separação entre selecionar arquivo, interpretar linhas e validar dados.

- [ ] Estude strings, `Stream`, `async`/`await` e tratamento de erros de arquivo quando chegar a esta etapa.
- [ ] Use um arquivo CSV inventado e pequeno em `tests/Fixtures/csv/`.
- [ ] Separe seleção do arquivo na UI, leitura/parsing em Infrastructure e validação de negócio em Domain/Application.
- [ ] Mostre uma prévia; persistência não deve ocorrer antes da confirmação do usuário.

**Onde estudar:** [Tutorial de Avalonia](https://docs.avaloniaui.net/docs/samples-tutorials) e [async/await em C#](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/).

## Etapa 7 — armazenamento e segurança, somente depois de estudar a decisão

**Objetivo:** aprender persistência protegida sem escolher dependências por tentativa e erro.

- [ ] Antes de programar, ler o modelo de ameaça e registrar ADR para banco, criptografia, chaves, bloqueio e backup.
- [ ] Estudar a tecnologia escolhida nas fontes oficiais e entender onde a chave fica e como a restauração funciona.
- [ ] Implementar a persistência apenas em Infrastructure, por trás de contratos usados por Application.
- [ ] Validar o comportamento em Windows e Linux; considerar que malware ou uma sessão do sistema já comprometida pode acessar dados desbloqueados.
- [ ] Não usar extratos reais nos exercícios ou prompts.

## Ciclo de estudo para cada tarefa

1. Leia a seção relevante do `PLANO.md`.
2. Escreva em uma frase o comportamento desejado e em qual camada ele deve acontecer.
3. Consulte a documentação oficial ligada à etapa.
4. Implemente uma mudança pequena e rode o app para observar o resultado.
5. Explique o caminho dos dados com suas próprias palavras e anote a dúvida restante.

## Pergunta: precisamos mesmo de `.artifacts/`?

Não. É opcional. O projeto foi configurado para colocar saídas de compilação e arquivos intermediários numa pasta central `.artifacts/`, em vez de criar `bin/` e `obj/` dentro de cada projeto. Isso só mantém a árvore de código visualmente mais limpa; não é necessário para Avalonia, .NET ou para o produto.

O padrão do .NET — `bin/` e `obj/` em cada projeto — também funciona bem e é mais comum em tutoriais. Em qualquer opção, essas pastas são geradas automaticamente, não contêm código-fonte e devem ficar ignoradas pelo Git. A pasta `obj` que apareceu depois do restore era saída técnica normal, não um projeto extra nem dados financeiros.

Anote aqui o que aprendeu, o que conseguiu explicar sem consultar e o próximo conceito que quer revisar:

### Anotações
