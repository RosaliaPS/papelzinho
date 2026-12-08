# Papelzinho

Sistema web para organização de amigos ocultos, desenvolvido com C#, ASP.NET Core e Blazor.

O Papelzinho permite criar grupos, compartilhar convites, cadastrar participantes, registrar sugestões de presentes e realizar sorteios com envio individual dos resultados por e-mail.

## Funcionalidades

- Cadastro e autenticação de organizadores.
- Confirmação de e-mail e recuperação de senha.
- Criação e gerenciamento de grupos.
- Definição da data da confraternização.
- Configuração dos valores mínimo e máximo dos presentes.
- Compartilhamento de convites por link.
- Cadastro de participantes sem necessidade de criar uma conta.
- Registro de até quatro sugestões de presentes por participante.
- Sorteio automatizado sem autorreferência.
- Envio individual dos resultados por e-mail.
- Encerramento das inscrições após o sorteio.
- Interface responsiva.

## Tecnologias utilizadas

| Tecnologia | Aplicação |
|---|---|
| C# | Linguagem principal |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core | Backend |
| Blazor Interactive Server | Interface interativa |
| Razor Pages | Páginas de autenticação |
| Entity Framework Core | Persistência de dados |
| SQLite | Banco de dados |
| ASP.NET Core Identity | Autenticação e gerenciamento de contas |
| MailKit | Envio de e-mails via SMTP |
| HTML, CSS e JavaScript | Interface e interatividade |
| Bootstrap | Componentes visuais |
| Git | Controle de versão |

## Segurança

O projeto implementa mecanismos iniciais de segurança, incluindo:

- Armazenamento seguro de senhas pelo Identity.
- Confirmação obrigatória de e-mail dos organizadores.
- Tokens temporários de confirmação e recuperação.
- Bloqueio por tentativas incorretas de autenticação.
- Rate Limiting nas rotas de autenticação.
- Validação de dados no servidor.
- Controle de acesso aos grupos.
- Proteção contra sorteios duplicados.
- Gerenciamento de credenciais por configurações externas.

## Estrutura do projeto

```text
AmigoOculto/
├── Areas/          # Autenticação
├── Components/     # Componentes e páginas Blazor
├── Data/           # Contexto do banco de dados
├── Migrations/     # Migrações do Entity Framework
├── Pages/          # Layout das páginas Razor
├── Properties/     # Configurações de execução
├── Services/       # Serviços e regras de negócio
├── wwwroot/        # Recursos estáticos
└── Program.cs     # Configuração da aplicação
```

## Executando localmente

### Pré-requisitos

- .NET SDK 10
- Git
- Conta de e-mail com acesso SMTP para testar os envios

### Configuração

Clone o repositório e acesse a pasta do projeto.

Crie uma cópia do arquivo `appsettings.example.json` com o nome `appsettings.json`.

Configure as credenciais SMTP utilizando o .NET User Secrets:

```bash
dotnet user-secrets set "Email:Usuario" "seu-email"
dotnet user-secrets set "Email:Senha" "sua-senha-de-aplicativo"
```

Restaure as dependências:

```bash
dotnet restore
```

Execute as migrações:

```bash
dotnet ef database update
```

Inicie a aplicação:

```bash
dotnet run
```

Acesse o endereço informado no terminal.

## Aprendizados

Durante o desenvolvimento, foram aplicados conceitos de:

- Programação orientada a objetos.
- Injeção de dependências.
- Separação de responsabilidades.
- Programação assíncrona.
- Modelagem de banco de dados.
- Operações CRUD.
- Transações de banco de dados.
- Autenticação e autorização.
- Validação de formulários.
- Reutilização de componentes.
- Integração com serviços SMTP.
- Tratamento de exceções.

## Status do projeto

Versão 1.0 funcional e testada em ambiente local. Publicação em produção planejada para uma etapa futura.

## Autora

**Rosália Pereira Santos**

Estudante de Engenharia de Software.

Projeto pessoal desenvolvido para aplicar conhecimentos de desenvolvimento web, backend, banco de dados e segurança de aplicações.