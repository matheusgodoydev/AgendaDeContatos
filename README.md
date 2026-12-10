# AgendaDeContatos

Aplicação web desenvolvida em **ASP.NET Core MVC** para gerenciamento individual de contatos. Cada usuário possui sua própria conta e pode cadastrar, listar, buscar, editar e excluir contatos, garantindo que seus dados sejam acessíveis exclusivamente por ele.

**Tecnologias utilizadas:** .NET 10, ASP.NET Core MVC, ASP.NET Core Identity, Entity Framework Core e SQLite.

## Como rodar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0)
- [Git](https://git-scm.com/install/)

Roda em Windows, macOS e Linux. Não é preciso instalar banco de dados: o SQLite é criado automaticamente na primeira execução.

### Passos

No terminal:

```bash
git clone https://github.com/matheusgodoydev/AgendaDeContatos
cd AgendaDeContatos
dotnet dev-certs https --trust
dotnet run --project AgendaDeContatos
```

O comando `dotnet dev-certs https --trust` só é necessário na primeira vez: ele instala o certificado HTTPS de desenvolvimento. No Windows, confirme a janela de segurança que aparecer.

Quando o terminal mostrar `Now listening on: https://localhost:7071`, acesse **https://localhost:7071** no navegador.

### Usuários de teste

Criados automaticamente na primeira execução:

- **primeiro@gmail.com** / senha: `Primeiro@123`
- **segundo@gmail.com** / senha: `Segundo@123`

Também é possível criar uma conta nova pela tela **Criar conta**.

## Como testar

O projeto ainda não tem testes automatizados (veja "O que ficou de fora e por quê?"). Para validar as funcionalidades manualmente:

1. Entre com um dos usuários de teste (ou crie uma conta pela tela **Criar conta**).
2. Cadastre alguns contatos.
3. Teste a listagem, a busca, a edição e a exclusão.
4. Tente salvar um contato sem telefone e sem e-mail: a tela deve mostrar um erro.
5. Saia e entre com o outro usuário de teste: a lista de contatos dele deve estar vazia.
6. Ainda logado com o segundo usuário, abra o endereço de edição de um contato do primeiro (`/Contatos/Editar/{id}`): a aplicação deve responder com "página não encontrada" (404).

## Decisões técnicas

Minhas decisões técnicas tiveram como objetivo encontrar a melhor maneira de atender a todos os requisitos, garantindo qualidade e segurança com o menor esforço e tempo de desenvolvimento possível.

### Por que ASP.NET Core MVC?

Escolhi ASP.NET Core MVC principalmente por já trabalhar há mais de um ano e meio com o ecossistema .NET, então já tenho familiaridade com a plataforma, sua estrutura e seus recursos.

Além disso, considerei que o MVC atendia muito bem à proposta do projeto. Como se trata de uma aplicação web relativamente simples, em que o próprio servidor pode renderizar as páginas, não vi necessidade de separar o front-end em outra aplicação, criar uma API ou adicionar complexidade desnecessária.

O padrão MVC também permite organizar bem as responsabilidades entre Controllers, Models e Views, facilitando a manutenção e a evolução do projeto.

Dessa forma, consegui aproveitar minha experiência com a tecnologia e utilizar uma arquitetura adequada às necessidades da aplicação.

### Por que SQLite?

Escolhi o SQLite principalmente pela simplicidade de configuração e facilidade de execução. Como o banco funciona a partir de um único arquivo, não precisa de instalação ou de um servidor separado, o que facilita bastante a execução do projeto por quem for avaliá-lo.

Apesar de ser uma solução mais simples, ele atende bem às necessidades da aplicação, oferecendo os recursos relacionais necessários para trabalhar com tabelas, relacionamentos e transações.

No meu dia a dia, tenho mais contato com SQL Server, mas, para este projeto, considerei o SQLite uma escolha mais prática. Se a aplicação fosse evoluir para um ambiente de produção, avaliaria utilizar PostgreSQL ou SQL Server, dependendo das necessidades de infraestrutura e volume de acesso.

Como utilizei Entity Framework Core para a comunicação com o banco, essa possível mudança também seria facilitada, exigindo principalmente ajustes na configuração e nas particularidades do banco escolhido.

### Por que o Identity para o login?

Neste projeto, utilizei o ASP.NET Core Identity, uma biblioteca da própria Microsoft voltada à autenticação e ao gerenciamento de usuários. Ela oferece recursos prontos para cadastro, login, gerenciamento de senhas e sessões. As telas de login e cadastro foram desenvolvidas por mim, enquanto o Identity ficou responsável pelo processo de autenticação. Também utilizei cookies para manter as sessões dos usuários.

Escolhi essa solução principalmente pela segurança e praticidade. Em vez de implementar todo o processo do zero, aproveitei recursos que já vêm prontos, como armazenamento de senhas em formato de hash, bloqueio após várias tentativas de login e gerenciamento de sessões.

Também considerei implementar uma autenticação própria ou utilizar JWT. A autenticação própria exigiria implementar e manter recursos que o Identity já oferece. Já o JWT seria outra possibilidade para gerenciar a autenticação, mas, como o projeto utiliza MVC e páginas renderizadas no servidor, considerei os cookies mais simples e adequados à arquitetura, pois o próprio navegador gerencia seu envio nas requisições.

Como ponto negativo, o Identity adiciona algumas estruturas e tabelas que podem não ser necessárias em projetos menores, além de abstrair parte do funcionamento da autenticação.

Em projetos maiores, continuaria considerando o Identity, mas, caso existissem várias aplicações ou APIs, avaliaria centralizar a autenticação em um único serviço, permitindo que todas compartilhassem o mesmo sistema de login.

## O que ficou de fora e por quê?

Durante o desenvolvimento, priorizei os requisitos principais da aplicação, como cadastro, autenticação e gerenciamento de contatos. Por isso, algumas funcionalidades ficaram fora do escopo, como recuperação de senha por e-mail, confirmação de endereço de e-mail e autenticação em dois fatores.

Também ficaram de fora os testes automatizados. Com mais tempo, também investiria em testes automatizados: testes unitários da camada de negócio, principalmente para garantir que um usuário não consiga listar, editar ou excluir contatos de outro, e testes de integração para validar os fluxos de autenticação e as operações com contatos.

Em um ambiente de produção, acrescentaria também recursos de logs e monitoramento, além de avaliar a necessidade de backups automatizados e uma estratégia adequada de recuperação de dados.

## Segurança

A segurança foi pensada principalmente em dois pontos: proteger as senhas e garantir que cada usuário veja apenas os próprios contatos.

**Senhas e login:** usei o ASP.NET Core Identity, que nunca guarda a senha original, apenas uma versão criptografada (hash). Ele também exige senhas fortes e bloqueia a conta por alguns minutos após 5 tentativas erradas. Quando o login falha, a mensagem é genérica ("e-mail ou senha inválidos"), para não revelar quais e-mails estão cadastrados.

**Sessão:** depois do login, o usuário é identificado por um cookie que só trafega por HTTPS e não pode ser lido por JavaScript.

**Isolamento dos dados:** toda consulta, edição ou exclusão de contatos considera o usuário logado. Mesmo que alguém altere o endereço da página para tentar abrir o contato de outra pessoa, a aplicação responde como se o contato não existisse.

**Formulários:** usei a proteção do ASP.NET Core contra envio de formulários por outros sites (anti-CSRF).

**O que ainda falta para produção:** confirmação de e-mail, autenticação em dois fatores e limite de tentativas de login por endereço de IP.

## Uso de IA

Utilizei o Claude (Anthropic) como apoio durante o desenvolvimento:

- **Planejamento:** para comparar alternativas antes de decidir, como o banco de dados e a forma de autenticação.
- **Dúvidas:** para entender melhor o Identity, o Entity Framework e o Git.
- **Código:** para gerar a base de partes do código e das telas, a partir da estrutura e das etapas que eu fui definindo.
- **Revisão:** para revisar o projeto em busca de erros.
- **Documentação:** para organizar e revisar a escrita deste README.

Revisei, adaptei e testei tudo o que foi entregue. As decisões de estrutura e organização do projeto foram minhas, e consigo explicar cada parte do código.