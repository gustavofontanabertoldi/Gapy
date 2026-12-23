# Gapy

Aplicativo desktop local-first de gestão financeira pessoal. Windows e Linux são os alvos prioritários; macOS é secundário. Leia primeiro [PLANO.md](PLANO.md).

## Estrutura

- `Gapy.Domain`: conceitos e regras financeiras sem dependências de interface ou armazenamento.
- `Gapy.Application`: casos de uso e contratos necessários pelo domínio da aplicação.
- `Gapy.Infrastructure`: implementações de arquivos, importação e persistência quando essas decisões forem aprovadas.
- `Gapy.Desktop`: interface Avalonia com MVVM e composição das dependências.

## Executar

Requisitos: .NET SDK 10.0. Para restaurar dependências e iniciar a interface:

```bash
dotnet restore Gapy.sln
dotnet run --project src/Gapy.Desktop/Gapy.Desktop.csproj
```

O protótipo inicial ainda não importa nem persiste dados. A camada de banco e qualquer pacote de criptografia só serão adicionados depois de uma decisão de segurança registrada em `docs/adr/`.
