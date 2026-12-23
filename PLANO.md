# Plano de Desenvolvimento — Versão 3.0

_Aplicativo de gestão financeira pessoal, desktop, local-first e multiplataforma._

- **Versão:** 3.0 — nova direção aprovada para planejamento.
- **Data:** 14/12/2026 (atualizado).
- **Status:** Documento-base vigente; arquitetura de camadas, MVVM e Avalonia confirmados. Persistência segura e distribuição ainda dependem de decisões técnicas.
- **Plataformas-alvo:** Windows e Linux; macOS secundário, sem bloquear o produto.
- **Documento de referência anterior:** PLANO_1.md e PLANO_2.md (versões 0.2 idênticas, com direção mobile substituída aqui).

## 0. Como usar este documento

Este documento orienta humanos e agentes de IA. Cada decisão tem um status:

- **[DECIDIDO]**: requisito aprovado; mudança exige decisão humana registrada em ADR.
- **[PROPOSTO]**: direção recomendada, sujeita a revisão antes da implementação.
- **[EM ABERTO]**: não assumir. Registrar em `docs/QUESTIONS.md` e esclarecer antes de depender da resposta.

Em caso de conflito, prevalecem nesta ordem: **segurança e privacidade (Seção 6)**, **escopo (Seção 3)** e demais seções.

Este plano substitui a direção mobile da v0.2. As versões anteriores permanecem como histórico e referência, não como requisitos atuais.

## 1. Visão, problema e proposta

### 1.1 Problema e proposta

**Hipótese [PROPOSTO, validar]:** muitas pessoas têm dificuldade para entender para onde vai o dinheiro. Planilhas exigem manutenção manual e alguns aplicativos dependem de serviços em nuvem ou de classificação que demanda correções.

**Proposta:** um aplicativo desktop para importar extratos financeiros, organizar e categorizar transações com pouco esforço e apresentar uma visão clara dos gastos. O processamento e os dados ficam no computador do usuário. O produto não depende de servidor para funcionar.

### 1.2 Princípios do produto

1. **Segurança em primeiro lugar.** Simplicidade de uso não justifica expor dados financeiros.
2. **Local-first e offline por padrão.** A função principal não exige conexão à internet.
3. **Leitura apenas.** O app não inicia pagamentos nem acessa contas bancárias.
4. **Importação explícita.** O usuário escolhe arquivos e revisa uma prévia antes de gravar dados.
5. **Cálculos financeiros exatos.** Valores monetários são inteiros em unidades mínimas da moeda, nunca ponto flutuante.
6. **Decisões compreensíveis e auditáveis.** Mudanças de arquitetura e segurança são registradas em ADRs.

### 1.3 Público inicial e validação

**[PROPOSTO]** Validar com 5 a 10 pessoas com hábitos financeiros variados. Medir uso e comportamento, não apenas opiniões: sucesso de importação, correções de categoria, retorno ao app e ajustes concretos que o usuário relata.

### 1.4 Não objetivos do MVP [DECIDIDO]

- Aplicativo mobile.
- Versão web, sincronização entre dispositivos ou backend. São planos futuros e exigem revisão própria de segurança e privacidade.
- Integração automática com bancos, armazenamento de credenciais ou scraping.
- Pagamentos, transferências ou qualquer ação que altere contas bancárias.
- LLM remoto, telemetria, analytics e publicidade.
- Investimentos, impostos, crédito, seguros ou monetização definida.

## 2. Premissas e pontos de atenção

### 2.1 Segurança local tem limites

Manter os dados no computador reduz exposição a servidores, mas não protege automaticamente contra malware, conta de sistema comprometida, acesso físico desbloqueado, backups inseguros ou um dispositivo compartilhado. O produto deve comunicar esses limites sem prometer proteção absoluta.

### 2.2 Windows e Linux são as plataformas prioritárias

Windows e Linux são os alvos prioritários **[DECIDIDO]**. macOS pode ser mantido se funcionar com baixo esforço, mas não deve atrasar nem limitar o produto **[DECIDIDO]**. Identificar diferenças de armazenamento de segredos, permissões de arquivos, empacotamento, assinatura e atualização. Só declarar suporte a uma plataforma depois de validar seus fluxos críticos.

### 2.3 Arquivos bancários variam

CSV pode variar em delimitador, codificação, cabeçalho, datas, separador decimal, sinal e linhas introdutórias. Arquivos de conta e de cartão também diferem. Perfis de importação e mapeamento manual devem ser considerados desde o desenho do domínio. Fixtures de teste devem ser sintéticas.

### 2.4 A categorização é parte central do valor

Descrições de estabelecimentos são inconsistentes. Normalização, regras editáveis, tratamento de transferências próprias e pagamento de fatura têm impacto direto na qualidade dos relatórios. Gráficos não compensam lançamentos incorretos.

### 2.5 Segurança e desenvolvimento assistido por IA

Código gerado por IA precisa de revisão, em especial em criptografia, persistência, importação e aritmética financeira. Extratos reais não devem ser usados em prompts, repositório, issues, logs ou fixtures.

## 3. Escopo e roadmap

### 3.1 Priorização inicial [PROPOSTO]

| Prioridade | Escopo |
|---|---|
| **Must** | Aplicativo desktop para Windows e Linux (macOS secundário); importar CSV com prévia; persistir dados localmente; deduplicar importações; lançar e editar transações; normalizar estabelecimentos; categorizar por regras editáveis; identificar transferências e pagamentos de fatura; visão mensal de entradas, saídas, categorias e estabelecimentos; proteção local dos dados; exportação/backup com estratégia segura. |
| **Should** | Faturas de cartão em CSV; regras criadas a partir de correções; recorrências; orçamento por categoria; mapeamento manual de colunas salvo como perfil. |
| **Could** | OFX; insights descritivos; relatórios exportáveis; tema escuro. |
| **Fora do MVP** | Mobile, web, sincronização, backend, Open Finance, pagamentos, LLM remoto e telemetria. |

O mecanismo exato de proteção do banco e de backup é um gate de segurança: Must descreve a necessidade de proteger os dados; a implementação não começa antes da decisão técnica correspondente (ADR).

### 3.2 Fases e gates [PROPOSTO]

| Fase | Objetivo | Gate de saída |
|---|---|---|
| **F0 — decisões e validação** | Entrevistas, levantamento de sistemas e bancos usados, coleta de estruturas de CSV sem dados pessoais, decisões de escopo e segurança. | Fluxo de importação validado com arquivos sintéticos ou redigidos; plataforma e critérios do piloto documentados; decisões bloqueadoras registradas. |
| **F1 — spike de segurança e distribuição** | Protótipo mínimo em Windows e Linux: abrir/importar arquivo, persistência protegida, bloqueio da sessão e exportação/backup conforme ADR. Verificar macOS apenas se o custo for baixo. | Fluxos críticos testados em Windows e Linux; modelo de ameaça, limitações, instalação e atualização documentados. |
| **F2 — núcleo financeiro** | Modelo de dados, dinheiro em inteiros, parser CSV, deduplicação, regras, normalização, transferências e fatura. | Fixtures sintéticas cobrem formatos suportados; importação repetida não duplica; regras financeiras revisadas. |
| **F3 — MVP usável** | Interface, fluxo de revisão, dashboard, backup/restauração e documentação de onboarding. | Usuários de teste conseguem importar, corrigir categorias e restaurar backup em Windows e Linux. |
| **F4 — piloto** | Uso acompanhado por 5 a 10 pessoas durante período definido antes do início. | Métricas e entrevistas avaliadas; decisão registrada: continuar, ajustar, pivotar ou encerrar. |
| **Futuro — web** | Avaliar produto web e requisitos de conta, servidor, sincronização, privacidade e operação. | Novo plano e revisão de segurança aprovados antes de qualquer implementação web. |

Não estimar duração até decidir framework, disponibilidade semanal e experiência prévia.

## 4. Requisitos

### 4.1 Requisitos funcionais [PROPOSTO]

| ID | Requisito | Critério inicial de aceite |
|---|---|---|
| RF-01 | Importar extrato CSV de conta. | Detectar formatos suportados ou permitir mapeamento manual de data, descrição e valor. |
| RF-02 | Pré-visualizar e validar importação. | Nenhum dado é persistido antes da confirmação; erros são compreensíveis e não exibem conteúdo sensível desnecessário. |
| RF-03 | Deduplicar importações. | Reimportar arquivo ou período sobreposto não cria duplicatas; estratégia registrada em ADR. |
| RF-04 | Categorizar por regras editáveis. | Regras têm prioridade explícita; correções manuais podem sugerir uma regra. |
| RF-05 | Normalizar estabelecimentos. | Nome canônico e aliases podem ser revistos pelo usuário. |
| RF-06 | Tratar transferências e fatura. | Transferência entre contas próprias e quitação de cartão não são contadas como gasto duplicado. |
| RF-07 | Lançamentos manuais. | Criar, editar e excluir com indicação de origem manual. |
| RF-08 | Dashboard mensal. | Mostrar entradas, saídas, gastos por categoria, principais estabelecimentos e comparação temporal. |
| RF-09 | Backup/exportação e restauração. | Formato e criptografia definidos por ADR; restauração validada em cada sistema suportado. |
| RF-10 | Fatura de cartão CSV. | Escopo e perfil definidos após levantamento dos arquivos dos pilotos. |

### 4.2 Requisitos não funcionais [PROPOSTO]

- **RNF-01:** nenhuma conexão de saída é necessária para a função principal; qualquer exceção exige ADR e consentimento explícito.
- **RNF-02:** nenhum analytics, publicidade, telemetria ou SDK com rede.
- **RNF-03:** banco e backups protegidos conforme decisão de segurança validada em Windows e Linux; avaliar macOS se mantido.
- **RNF-04:** valores monetários armazenados e calculados como inteiros em centavos (BRL no MVP); nunca `float`/`double` para dinheiro.
- **RNF-05:** logs não contêm nomes, descrições ou valores de transações.
- **RNF-06:** interface em pt-BR no MVP, acessível por teclado e leitor de tela nos fluxos principais.
- **RNF-07:** metas de desempenho, volume de transações e requisitos mínimos de sistema ficam em aberto até definir o conjunto de testes e plataformas.

## 5. Arquitetura inicial

### 5.1 Princípios [DECIDIDO]

- Separar domínio financeiro da interface e do sistema operacional.
- Não confiar em ocultar controles na UI como mecanismo de autorização ou proteção.
- Isolar persistência, criptografia, armazenamento de segredos, acesso a arquivos e distribuição atrás de interfaces pequenas.
- Importadores plugáveis, testados com fixtures sintéticas e limites explícitos de tamanho e formato.
- Sem dependência de rede no domínio nem em caminhos comuns do app.
- Evitar dependências sem justificativa, manutenção verificável e análise de licença e comportamento de rede.

### 5.2 Arquitetura escolhida: camadas com domínio independente e MVVM na interface [DECIDIDO]

Para este app, a arquitetura será **em camadas**, com dependências apontando para dentro, e **MVVM** na camada de interface Avalonia. Não usaremos MVC como padrão geral.

São decisões complementares: camadas organizam os limites entre interface, casos de uso, regras financeiras e acesso a dados; MVVM organiza a comunicação entre telas Avalonia e seus estados/comandos. O objetivo é manter as regras financeiras independentes da interface e do sistema operacional, sem criar uma arquitetura distribuída ou abstrações antes de existir necessidade.

```text
Desktop (Avalonia, Views + ViewModels)
             ↓ chama
Application (casos de uso e portas/interfaces)
             ↓ usa
Domain (regras financeiras e modelo; sem dependências externas)

Infrastructure (SQLite, arquivos, criptografia/adaptadores)
             ↑ implementa portas definidas para os casos de uso
Desktop é o composition root: conecta Application às implementações de Infrastructure.
```

Regras de dependência:

1. `Domain` não referencia nenhum outro projeto da solução nem framework de UI, banco ou sistema operacional.
2. `Application` pode referenciar `Domain`; contém operações como importar transações, categorizar e consultar totais.
3. `Infrastructure` referencia `Application` e `Domain` para implementar interfaces de persistência, importação e serviços de plataforma.
4. `Desktop` referencia `Application` e `Infrastructure`, monta as dependências na inicialização e apresenta o estado aos usuários.
5. `Domain` e `Application` não conhecem Avalonia. ViewModels não executam SQL, não fazem parsing de CSV e não contêm regras de cálculo.
6. Código de segurança deve ficar concentrado em implementações pequenas, com contratos explícitos e revisão humana; camadas por si só não tornam o app seguro.

Escolhemos essa forma em vez de MVC puro porque o app tem regras financeiras e persistência local que precisam continuar testáveis sem abrir janelas. Escolhemos uma versão enxuta de arquitetura limpa, em vez de impor todos os seus padrões, para evitar cerimônia excessiva num app pequeno. Não criar projetos separados para cada entidade, serviço ou tela.

### 5.3 Estrutura de solução e arquivos [DECIDIDO]

Estrutura alvo para a solução. Os nomes são provisórios e podem ser ajustados quando o nome do produto for definido:

```text
Gapy.sln
README.md                             # visão geral e comandos para executar
.gitignore                            # arquivos locais, segredos e saídas geradas
Directory.Build.props                 # configurações comuns de compilação e nullable
Directory.Packages.props              # versões NuGet centralizadas
NuGet.Config                          # fonte oficial NuGet, sem feeds adicionais
global.json                           # opcional; ainda não criado (fixa o SDK quando necessário)
.artifacts/
  obj/<projeto>/                       # arquivos gerados pelo restore/MSBuild
  bin/<projeto>/                       # saídas geradas da compilação
src/
  Gapy.Domain/
    Gapy.Domain.csproj
    Money.cs                           # valor monetário exato
    Transactions/
      Transaction.cs
      TransactionType.cs
    Categories/
      Category.cs
      CategorizationRule.cs
    Imports/
      ImportProfile.cs
      ImportPreview.cs
    Errors/                            # erros de domínio tipados, se necessários
  Gapy.Application/
    Gapy.Application.csproj
    Abstractions/
      ITransactionRepository.cs
      IImportFileReader.cs
      IBackupService.cs
    Transactions/
      ImportTransactions/
        ImportTransactionsCommand.cs
        ImportTransactionsHandler.cs
      CategorizeTransaction/
      GetMonthlySummary/
    Common/                            # resultados e validações compartilhados
  Gapy.Infrastructure/
    Gapy.Infrastructure.csproj
    Persistence/
      AppDbContext.cs                  # nome ilustrativo; tecnologia ainda depende de ADR
      Migrations/
      Repositories/
    Imports/
      CsvImportFileReader.cs
      Profiles/
    Security/
      DatabaseProtection.cs            # somente após ADR e validação
    Platform/
      Windows/
      Linux/
      MacOS/                            # opcional; nunca bloqueia Windows/Linux
  Gapy.Desktop/
    Gapy.Desktop.csproj
    Program.cs
    App.axaml                           # configuração global da aplicação Avalonia
    Views/
      MainWindow.axaml
      Import/
      Transactions/
      Dashboard/
    ViewModels/
      MainWindowViewModel.cs
      Import/
      Transactions/
      Dashboard/
    Services/                           # navegação e serviços de apresentação, se necessários
    Assets/
tests/
  Gapy.Domain.Tests/
  Gapy.Application.Tests/
  Gapy.Infrastructure.Tests/
  Gapy.Desktop.Tests/                   # apenas quando houver comportamento de UI a testar
  Fixtures/
    csv/                                 # arquivos inventados, nunca extratos reais
docs/
  adr/
  QUESTIONS.md                         # criar quando houver decisões em aberto bloqueadoras
  LEARNING.md
Project/
  Project.csproj                       # ponte temporária para o caminho antigo esperado pelo IDE
```

Projetos e referências:

```text
Gapy.Domain           → nenhuma referência a projetos da solução
Gapy.Application      → Gapy.Domain
Gapy.Infrastructure   → Gapy.Application + Gapy.Domain
Gapy.Desktop          → Gapy.Application + Gapy.Infrastructure
Gapy.*.Tests          → somente o projeto que a suíte testa (e framework de teste)
```

O repositório agora tem a solução `Gapy.sln` e os projetos `src/Gapy.*`. O projeto Desktop usa Avalonia e CommunityToolkit.Mvvm; versões de pacotes ficam centralizadas em `Directory.Packages.props`. `Directory.Build.props` direciona arquivos intermediários e saídas para `.artifacts/`, evitando `obj/` e `bin/` dentro de cada projeto.

`Project/Project.csproj` é uma ponte de compatibilidade: ela referencia `src/Gapy.Desktop/Gapy.Desktop.csproj` e existe porque o IDE ainda procurava o caminho antigo. Ela **não** faz parte de `Gapy.sln` nem contém código do app. O fluxo normal de trabalho é abrir `Gapy.sln`; quando o IDE não precisar mais do caminho legado, a ponte pode ser removida.

O scaffold atual contém a janela Avalonia, seu code-behind, um ViewModel inicial e os projetos vazios de Application e Infrastructure. Em Domain há `Money` e uma entidade inicial `Transaction`. As pastas de casos de uso, importadores, persistência, segurança e testes na árvore acima são destino planejado, ainda não implementado. O domínio ainda não contém banco nem código de importação. Não adicionar pacotes de banco, criptografia ou armazenamento de segredos até registrar as decisões correspondentes.

### O que fica em cada arquivo de interface

- `Program.cs`: ponto de entrada do executável; cria o Avalonia AppBuilder e inicia o ciclo de vida desktop.
- `App.axaml`: estilos e configuração XAML global; `App.axaml.cs` configura a janela principal ao iniciar.
- `Views/*.axaml`: marcação visual (XAML) das janelas e telas.
- `Views/*.axaml.cs`: code-behind mínimo para inicializar a View; regras financeiras não devem ir aqui.
- `ViewModels/*.cs`: estado da tela e comandos que chamam casos de uso; não fazem SQL nem parsing.
- `Domain/*.cs`: tipos e regras de negócio puros, sem dependências de Avalonia, SQLite ou sistema operacional.
- `Application`: casos de uso e contratos que o domínio da aplicação precisa.
- `Infrastructure`: implementações concretas de banco, importação e integrações locais depois de aprovadas.

### 5.4 Fluxo de uma operação (exemplo: importar CSV)

1. A pessoa escolhe o arquivo na `ImportView`.
2. `ImportViewModel` valida campos simples da tela e chama o caso de uso de prévia em `Application`.
3. O caso de uso pede a leitura a uma interface (`IImportFileReader`); `Infrastructure` interpreta o CSV e devolve linhas normalizadas ou erros.
4. `Application` valida regras de negócio usando `Domain` e produz uma prévia, ainda sem persistir transações.
5. A pessoa confirma; outro comando de `Application` pede deduplicação e gravação via interface do repositório.
6. A implementação do repositório em `Infrastructure` persiste conforme o ADR do banco.
7. A ViewModel recebe o resultado e atualiza a tela; não acessa diretamente banco ou arquivo.

Essa separação permite testar o cálculo e a deduplicação sem Avalonia, testar o parser com fixtures, e testar a janela sem embutir lógica financeira na UI.

### 5.5 Visão lógica

```text
Aplicativo desktop (Windows / Linux; macOS opcional)
  Interface: importação, revisão, transações, categorias e relatórios
  Domínio: Money, transações, regras, deduplicação e agregações
  Importadores: CSV e, futuramente, outros formatos aprovados
  Persistência: banco local protegido conforme ADR
  Adaptadores de plataforma: segredos, arquivos, bloqueio, instalação/atualização

Sem servidor no MVP. Sem tráfego de rede para a função principal.
```

### 5.6 Stack e decisões técnicas

| Decisão | Status | Observação |
|---|---|---|
| Linguagem/runtime | C# / .NET 10 [DECIDIDO como base atual] | O projeto inicial já usa `net10.0`; confirmar política de atualização do SDK antes de publicar. |
| Framework desktop | Avalonia UI [DECIDIDO] | Usar MVVM; validar primeiro em Windows e Linux. macOS é secundário e não deve ampliar o escopo. |
| Pacotes iniciais | Avalonia 12.2.1; CommunityToolkit.Mvvm 8.4.2 [DECIDIDO para scaffold] | Fixados centralmente; atualizar só com revisão de compatibilidade e segurança. |
| Arquitetura | Camadas com domínio independente + MVVM na UI [DECIDIDO] | Ver Seções 5.2–5.4. |
| Banco local | [EM ABERTO] | Avaliar SQLite e alternativas, migrações, criptografia, backup e funcionamento em Windows e Linux. |
| Gerenciamento de chave | [EM ABERTO] | Avaliar cofres nativos por sistema e como lidar com senha, recuperação, reinstalação e troca de usuário em Windows e Linux. |
| Bloqueio de sessão | [EM ABERTO] | Definir autenticação local, tempo de bloqueio e comportamento ao suspender/fechar o app. |
| Distribuição/atualizações | [EM ABERTO] | Definir canais por sistema, assinatura, integridade do pacote e processo de atualização segura. |

Não selecionar bibliotecas de segurança nem afirmar que a base está cifrada até validar a implementação real e registrar a decisão em ADR.

### 5.7 Modelo de dados inicial [PROPOSTO]

Entidades candidatas: `Account`, `ImportProfile`, `ImportBatch`, `Transaction`, `Merchant`, `Category`, `Rule` e `Budget`. Campos e relacionamentos finais dependem dos casos de uso e da estratégia de migração.

Transação deve preservar descrição original importada para permitir revisão e reprocessamento. Deduplicação não pode depender apenas de uma suposição sobre unicidade de data, valor e descrição: pagamentos idênticos podem ocorrer. Projetar e validar com casos sintéticos e registros bancários redigidos quando necessário.

## 6. Segurança e privacidade — prioridade máxima

### 6.1 Regras inegociáveis [DECIDIDO]

1. Nunca solicitar, armazenar ou transmitir credenciais bancárias; nunca fazer scraping ou iniciar pagamentos.
2. Nunca criar algoritmos criptográficos próprios. Usar primitivas e bibliotecas reconhecidas, após revisão da adequação e manutenção.
3. Dados financeiros não saem do computador no MVP. Qualquer mudança requer decisão humana registrada, consentimento explícito e revisão do modelo de ameaça.
4. Sem telemetria, analytics, publicidade ou SDKs de terceiros que enviem dados.
5. Testes, exemplos, issues, documentação e prompts de IA usam dados sintéticos; dados reais não vão para ferramentas de IA.
6. Logs e mensagens de erro não devem revelar conteúdo financeiro.
7. Segredos de assinatura, chaves privadas e credenciais de publicação nunca entram no repositório ou histórico Git.
8. Uma dependência nova precisa de justificativa, licença verificada, avaliação de manutenção e inspeção de acesso à rede e arquivos.
9. Segurança precisa ser validada em Windows e Linux; comportamento igual entre plataformas não pode ser presumido. Validar macOS caso seja mantido.

### 6.2 Ameaças a considerar

| Ameaça | Direção de mitigação a validar |
|---|---|
| Computador perdido, compartilhado ou sessão deixada aberta | Proteção do banco, bloqueio automático, encerramento de sessão e orientação clara ao usuário. |
| Malware, conta do sistema comprometida ou usuário com privilégios administrativos | Documentar limite de proteção; não prometer resistência a um sistema comprometido. |
| Backup/snapshot do sistema ou sincronização de pasta levando dados a nuvem | Escolher localização e política de backup conscientemente; documentar que serviços do sistema podem copiar arquivos. |
| CSV original em pasta comum ou sincronizada | Importação via seletor, cópia temporária controlada quando possível, limpeza de temporários e instrução para apagar o original. Não afirmar que o app apaga cópias externas. |
| Backup exportado perdido ou roubado | Criptografia autenticada com formato versionado e derivação de chave revisada; senha perdida pode significar perda irrecuperável. |
| Arquivo malformado ou malicioso | Limites de tamanho, validação, parsing robusto, falha segura e testes de casos adversos. |
| Dependência comprometida ou atualização adulterada | Lockfile, revisão de alterações, verificação de integridade/assinatura e canal de atualização confiável. |
| Falha ou corrupção do banco | Migrações transacionais, backup recuperável e validação de restauração. |
| Vazamento por logs, crash reports ou IA | Desativar envio automático; redigir conteúdo; usar apenas dados sintéticos. |

### 6.3 Modelo de ameaça e validação [PROPOSTO]

Antes de implementar armazenamento definitivo, documentar: quem pode atacar, quais ativos existem, limites de confiança, superfície local e caminhos de backup/importação. Definir quais ameaças o MVP reduz e quais não consegue mitigar (por exemplo, malware com acesso à sessão desbloqueada).

Decisões de criptografia devem especificar biblioteca e versão, algoritmo/modo suportado, geração e armazenamento de chave, derivação de senha se houver, tratamento de nonce/IV, autenticação, rotação, migração e recuperação. Revisar com fontes primárias e testar em instalação limpa em Windows e Linux; validar macOS caso seja mantido.

### 6.4 Privacidade e responsabilidade

O design local reduz a coleta pelo mantenedor, mas não determina sozinho obrigações legais ou declarações de distribuição. Antes de disponibilizar publicamente, revisar requisitos de privacidade, licença, políticas de distribuição e processo de resposta a vulnerabilidades. Este documento não é aconselhamento jurídico.

## 7. Importação e integração bancária

### 7.1 Importação do MVP [PROPOSTO]

CSV é o formato inicial recomendado. O app deve detectar perfis conhecidos, permitir mapeamento manual de colunas e mostrar uma prévia antes de confirmar. Tratar codificação, delimitadores, separador decimal, datas, sinal, cabeçalhos e preâmbulos explicitamente. Suporte a bancos deve vir de arquivos sintéticos que reproduzam estrutura, não dados pessoais.

### 7.2 Open Finance

Fora do MVP. Integração automática implica terceiros, rede, contratos e revisão regulatória, além de enfraquecer a promessa de dados exclusivamente locais. Reabrir somente com evidência de que importação manual é uma barreira importante e um plano aprovado em novo ADR/plano. Nenhuma decisão de integração está tomada.

## 8. Uso de IA e processo de desenvolvimento

### 8.1 Divisão de trabalho [PROPOSTO]

- Humano projeta e revisa modelo de dados, armazenamento seguro, chaves, backup/restauração, regras financeiras e distribuição.
- IA pode ajudar com parsing, interface, documentação e testes a partir de critérios claros e fixtures sintéticas.
- Código gerado não é considerado validado até revisão humana e evidência de funcionamento.
- O responsável pelo projeto deve conseguir explicar mudanças em áreas críticas antes de aceitá-las.

### 8.2 Como aprender e construir a arquitetura manualmente [PROPOSTO]

Aprender a arquitetura implementando um fluxo pequeno de ponta a ponta, sem gerar toda a solução de uma vez:

1. Estudar projetos .NET: `.sln` agrupa projetos; `.csproj` configura cada projeto; referências entre projetos definem o que pode depender de quê.
2. Criar `Gapy.Domain` e uma classe `Money` simples, sem Avalonia ou banco. Compilar e compreender cada propriedade e validação.
3. Criar `Gapy.Application`, referenciar Domain e implementar um caso de uso pequeno, como calcular total mensal a partir de uma lista.
4. Criar um teste do caso de uso. Antes de adicionar UI ou banco, verificar que regra financeira funciona sem recursos externos.
5. Criar `Gapy.Infrastructure` e implementar uma abstração necessária, por exemplo um leitor de CSV sintético. Não criar interfaces especulativas.
6. Criar `Gapy.Desktop` com uma tela Avalonia mínima e um ViewModel que chama o caso de uso. Usar o depurador para acompanhar entrada, chamada e resultado.
7. A cada passo, desenhar as referências entre projetos e explicar por que uma mudança pertence àquela camada. Se a resposta for apenas “porque a arquitetura mandou”, simplificar e estudar o conceito.
8. Consultar documentação oficial de C#, .NET e Avalonia para os conceitos usados; manter `docs/LEARNING.md` com dúvidas, decisões e exemplos próprios.

Para cada fluxo novo, primeiro descrever o que o usuário faz, qual regra de negócio ocorre, quais dados precisam ser lidos ou gravados e qual parte depende do sistema operacional. Essa resposta indica a camada. Evitar copiar nomes de pastas como receita: arquitetura é o conjunto de limites e dependências, não a árvore por si só.

### 8.4 Regras para agentes de IA

1. Ler este documento e `AGENTS.md` antes de trabalhar.
2. Não resolver decisões [EM ABERTO] por conta própria; registrar dúvida em `docs/QUESTIONS.md`.
3. Usar inteiros para valores monetários; nunca ponto flutuante.
4. Não adicionar rede, telemetria, analytics, sincronização ou SDKs remotos sem aprovação humana e ADR.
5. Não usar dados financeiros reais em fixtures, exemplos, logs ou prompts.
6. Não implementar criptografia própria nem escolher biblioteca de segurança sem decisão documentada.
7. Não incluir segredos, chaves de assinatura ou credenciais no código, nos testes ou no Git.
8. Toda nova dependência deve ser justificada e avaliada quanto a manutenção, licença, permissões e tráfego de rede.
9. Mudanças em segurança devem explicar ameaça tratada, limite e forma de validação.
10. Não editar este plano sem aprovação humana, exceto atualização de status explicitamente autorizada.

## 9. Qualidade, testes e entrega

**[PROPOSTO]** CI deve executar formatação, análise estática, testes, verificação de dependências e varredura de segredos. Suíte de domínio deve cobrir dinheiro, deduplicação, regras e prioridades, transferências, fatura, migrações, parsing e arquivos malformados.

Para cada release de teste, validar instalação limpa, importação, uso offline, encerramento/bloqueio, backup e restauração em Windows e Linux. Segurança relacionada a APIs nativas exige teste no sistema correspondente, não apenas testes unitários compartilhados. Validar macOS caso seja mantido.

Definição de pronto inicial: critérios de aceite atendidos; testes relevantes passam; nenhuma rede não aprovada; dependências justificadas; documentação/ADR atualizados; mudança revisada por humano; pacote e comportamento verificados nos sistemas afetados.

## 10. UX e confiança

- Interface desktop clara, operável por teclado e com estados de erro compreensíveis.
- Mostrar origem e situação das importações e permitir revisar transações não categorizadas.
- Não sugerir recomendações financeiras genéricas. Começar com informação descritiva e verificável.
- Explicar onde os dados são guardados, como fazer backup e quais são os limites de segurança local.
- Evitar exibir valores em notificações ou áreas do sistema operacional sem necessidade.

## 11. Riscos

| Risco | Impacto | Mitigação inicial |
|---|---|---|
| Framework não atende bem Windows e Linux | Alto | Spike antes de consolidar a stack; macOS não deve impor custo adicional. |
| Proteção local ou gestão de chaves inconsistente entre sistemas | Muito alto | Modelo de ameaça e protótipo de segurança por plataforma antes do núcleo do app. |
| CSV varia ou muda | Médio/alto | Perfis, fallback manual, fixtures sintéticas e prévia. |
| Categorização ou deduplicação incorreta | Alto | Casos de domínio definidos, revisão, correção e testes. |
| Usuário perde dados ou backup | Alto | Backup versionado, restauração testada e aviso claro sobre senha. |
| Dependência vulnerável ou abandonada | Alto | Revisão de dependências, versões fixas e atualização controlada. |
| Escopo cresce para web, sync ou Open Finance | Alto | Fora do MVP; novo plano e ADR antes de iniciar. |
| Dados reais expostos em IA, logs ou suporte | Muito alto | Política de dados sintéticos e canais de diagnóstico sem conteúdo financeiro. |
| Distribuição e atualização inseguras | Alto | Estratégia por sistema com assinatura e validação de integridade. |

## 12. Validação e métricas do piloto

### 12.1 Baseline [PROPOSTO]

- Como cada pessoa acompanha dinheiro hoje.
- Sistemas operacionais e experiência com instalação de software.
- Bancos e tipos de extrato usados, registrando apenas estrutura do arquivo, sem conteúdo pessoal.
- Percepção de gastos em algumas categorias antes de usar o app.

### 12.2 Métricas candidatas

| Dimensão | Métrica |
|---|---|
| Ativação | Consegue instalar, importar e revisar na primeira sessão. |
| Importação | Tempo e proporção de importações concluídas sem assistência. |
| Qualidade | Transações categorizadas sem correção e duplicatas detectadas. |
| Retenção | Uso em semanas consecutivas do período de piloto. |
| Utilidade | Ajuste concreto relatado e comparação com baseline. |
| Confiança | Entrevista sobre armazenamento local, backup e disposição para continuar usando. |

Fixar período, metas e critérios de pivotar antes de iniciar o piloto; amostras pequenas fornecem evidência qualitativa, não prova estatística. Bugs devem ser reportados com exemplos sintéticos ou redação de dados.

## 13. Decisões em aberto

| ID | Decisão | Observação |
|---|---|---|
| D-01 | Validar Avalonia no spike em Windows e Linux | Framework confirmado; o spike verifica operação, empacotamento e experiência. macOS é secundário. |
| D-02 | Distribuições Linux e versões mínimas do Windows/Linux | Definir pelo público e pelos resultados do spike. |
| D-03 | Banco, criptografia em repouso e gestão de chaves | Decisão de segurança bloqueadora. |
| D-04 | Política de bloqueio, autenticação local e inatividade | Considerar computadores pessoais e compartilhados. |
| D-05 | Política de backups locais/automáticos e formato de exportação | Evitar cópias não intencionais e permitir restauração segura. |
| D-06 | Distribuição, assinatura e atualização por sistema | Necessário para reduzir risco de pacote adulterado. |
| D-07 | Bancos e formatos CSV dos pilotos | Define perfis iniciais. |
| D-08 | Projeto de aprendizado/portfólio ou produto | Afeta licença, suporte e distribuição. |
| D-09 | Código aberto, source-available ou fechado | Avaliar confiança e manutenção. |
| D-10 | Horas disponíveis e prazo | Necessário para roadmap realista. |
| D-11 | LLM no produto | Proposta: nenhum no MVP; qualquer uso remoto contradiz operação local por padrão. |
| D-12 | Política e escopo de backup | Como lidar com pasta sincronizada e cópias de sistema operacional. |
| D-13 | Quais recursos podem usar rede | Proposta: nenhum para função principal; exceções futuras precisam de ADR. |

## 14. Backlog inicial

| ID | Tarefa | Responsabilidade sugerida | Fase |
|---|---|---|---|
| T-001 | Entrevistas, baseline e levantamento de sistemas/bancos | Humano | F0 |
| T-002 | Coletar estruturas de CSV sem dados pessoais e criar fixtures sintéticas | Humano + IA/revisão | F0 |
| T-003 | Spike Avalonia em Windows e Linux e registrar ADR de configuração/versões | Humano + IA/revisão | F1 |
| T-004 | Criar modelo de ameaça e requisitos de segurança desktop | Humano | F0 |
| T-005 | Definir banco, chaves, backup, bloqueio e rede permitida em ADRs | Humano | F0/F1 |
| T-006 | Spike instalável com persistência protegida e importação em Windows e Linux; avaliar macOS à parte | Humano + IA/revisão | F1 |
| T-007 | Definir assinatura, empacotamento e atualização segura | Humano + IA/revisão | F1 |
| T-010 | Estrutura do repositório, licença, `AGENTS.md`, ADRs e `QUESTIONS.md` | Humano + IA | F1 |
| T-020 | Modelo de dados, migrações e tipo Money | Humano | F2 |
| T-021 | Perfis CSV, mapeamento manual e deduplicação | IA + revisão humana | F2 |
| T-022 | Normalização, categorias, regras e transferências/fatura | Humano + IA/revisão | F2 |
| T-030 | Interface, revisão de não categorizadas e dashboard | IA + revisão humana | F3 |
| T-031 | Backup/restauração e onboarding de privacidade | Humano + IA/revisão | F3 |
| T-040 | Piloto, métricas e decisão de continuidade | Humano | F4 |

## 15. Glossário

| Termo | Significado |
|---|---|
| Local-first | Dados e lógica principal permanecem no dispositivo do usuário. |
| CSV | Formato textual tabular frequentemente usado para exportar extratos. |
| ADR | Registro curto de uma decisão arquitetural, contexto e alternativas. |
| Fixture sintética | Arquivo de teste inventado que reproduz formato/estrutura sem dados de uma pessoa real. |
| Modelo de ameaça | Descrição de ativos, agentes, superfícies de ataque, limites e mitigações. |

## 16. Histórico

| Versão | Data | Mudanças |
|---|---|---|
| 0.1 | 08/12/2026 | Plano inicial, posteriormente substituído. |
| 0.2 | 09/12/2026 | Direção mobile-first para iOS/Android, CSV e ausência de backend no MVP. |
| 3.0 | 10/12/2026 | Nova direção desktop local-first; Windows e Linux prioritários; web futura. |
| 3.1 | 14/12/2026 | Arquitetura em camadas com domínio independente e MVVM/Avalonia; estrutura da solução e fluxo de importação documentados; macOS secundário. |
| 3.2 | 14/12/2026 | Avalonia confirmado; estrutura inicial .NET criada com projetos Domain, Application, Infrastructure e Desktop. |
