# ADR-0001: Interface desktop e limites da arquitetura

- **Status:** Aceita.
- **Data:** 14/12/2026.

## Contexto

O produto é um aplicativo financeiro local-first, com Windows e Linux como plataformas prioritárias. Regras monetárias, importação e persistência precisam ser testáveis sem depender da interface. macOS pode ser suportado se isso não aumentar materialmente o esforço.

## Decisão

- Usar C#/.NET 10 e Avalonia UI para o aplicativo desktop.
- Usar MVVM na apresentação.
- Organizar a solução em `Domain`, `Application`, `Infrastructure` e `Desktop`, com dependências internas conforme o `PLANO.md`.
- Manter macOS como plataforma secundária; não permitir que ele bloqueie Windows ou Linux.
- Não definir por este ADR banco de dados, criptografia, gerenciamento de chaves, backup ou serviços de atualização.

## Consequências

- A UI pode ser compartilhada entre os sistemas e não depende do ecossistema Apple.
- XAML/Avalonia e MVVM são conceitos novos a aprender junto com C#.
- O spike precisa validar startup, janelas, seleção de arquivos e empacotamento em Windows e Linux.
- A arquitetura em camadas não é, por si só, uma garantia de segurança; persistência protegida continua bloqueada por ADR separado.
