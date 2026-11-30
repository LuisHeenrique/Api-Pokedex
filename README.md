# Pokédex API — Avaliação Semestral (AS)

API REST desenvolvida em **ASP.NET Core Minimal API com .NET 10**, persistência em banco de dados **SQLite via Entity Framework Core**, tipos organizados por responsabilidade (**Models**, **Dtos**, **Data**) e interface frontend integrada servida pela própria API.

---

## Tema e Objetivo

- **Tema:** Pokédex — gerenciamento de dados de Pokémon (nome, tipos, pontos de vida, descrição e imagem).
- **Objetivo da AS:** Consolidar o projeto construído ao longo das avaliações parciais (AP1 e AP2), aplicando a organização de código ensinada em aula:
  - Separação de tipos em arquivos individuais por responsabilidade (`Models`, `Dtos`, `Data`);
  - Coerência nos *namespaces* e diretivas `using`;
  - Limpeza do `Program.cs`, mantendo apenas a inicialização, injeção de dependências, middlewares e endpoints da API;
  - CRUD persistente completo no SQLite via EF Core com respostas HTTP semânticas (`200`, `201`, `204`, `400`, `404`);
  - Demonstração da integridade e persistência dos dados após reinicialização da aplicação;
  - Preservação da interface web frontend anterior e do tratamento de validações.

---

## Tecnologias e Requisitos

| Componente | Tecnologia |
|---|---|
| Backend | ASP.NET Core Minimal API (.NET 10) |
| ORM / Banco | Entity Framework Core 10.0.12 + SQLite |
| Frontend | HTML5 + CSS3 + JavaScript (Vanilla estático) |
| Testes de API | Bruno Collection |

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Bruno](https://www.usebruno.com/) (para executar os testes da API)

*Não é necessário instalar bancos externos, Node.js, Docker ou npm.*

---

## Preparação e Execução

### 1. Preparação do Banco de Dados (SQLite)

O projeto utiliza **Migrations versionadas do Entity Framework Core**.

Ao inicializar a aplicação, o método `db.Database.Migrate()` presente no `Program.cs` aplica automaticamente todas as migrações pendentes e cria o arquivo de banco local `pokedex.db` com o *seed* de 10 Pokémon iniciais.

Se desejar aplicar ou atualizar as migrações manualmente antes da execução:
```bash
dotnet ef database update
```

> **Atenção:** O arquivo de banco `pokedex.db` é gerado localmente e está no `.gitignore` (não é versionado).

### 2. Executando a API

Dentro da pasta do projeto, execute o comando:
```bash
dotnet run --urls http://localhost:5050
```

A API estará acessível em **`http://localhost:5050`**.

### 3. Acessando a Interface (Frontend)

Com a API em execução, basta abrir seu navegador em:
```
http://localhost:5050
```
O frontend é servido automaticamente a partir da pasta `wwwroot/` pelos middlewares `app.UseDefaultFiles()` e `app.UseStaticFiles()`.

---

## Árvore de Pastas e Responsabilidades

```
PokedexApi/
├── Data/
│   └── ApiDbContext.cs          # Contexto do EF Core, mapeamento do DbSet<Pokemon> e seed inicial
├── Dtos/
│   ├── PokemonDto.cs            # Objeto de transferência de saída (inclui Id e dados completos)
│   └── PokemonInputDto.cs       # Objeto de entrada (record) usado no corpo de criação e edição (sem Id)
├── Models/
│   └── Pokemon.cs               # Entidade principal do domínio com propriedades persistidas no SQLite
├── Migrations/                  # Migrações versionadas do Entity Framework Core
│   ├── 20261026225835_BancoInicial.cs
│   ├── 20261027214441_CorrigirImagensPokemons.cs
│   └── ApiDbContextModelSnapshot.cs
├── bruno/                       # Coleção de testes organizados para o Bruno
│   ├── environments/
│   │   └── Local.bru            # Variável de ambiente (baseUrl = http://localhost:5050)
│   ├── 00-status-api/           # GET / - Status e mensagem de boas-vindas
│   ├── 01-listar-pokemon/       # GET /api/pokemon - Lista todos os registros (200)
│   ├── 02-buscar-pokemon-por-id/# GET /api/pokemon/{id} - Busca por identificador (200)
│   ├── 03-criar-pokemon/        # POST /api/pokemon - Cadastro de novo registro (201)
│   ├── 03b-buscar-pokemon-criado/# GET /api/pokemon/{id-criado} - Consulta o registro criado (200)
│   ├── 04-atualizar-pokemon/    # PUT /api/pokemon/{id-criado} - Atualização de campos (200)
│   ├── 04b-confirmar-atualizacao/# GET /api/pokemon/{id-criado} - Confirmação da atualização (200)
│   ├── 05-excluir-pokemon/      # DELETE /api/pokemon/{id-criado} - Exclusão sem conteúdo (204)
│   ├── 06-buscar-pokemon-excluido/# GET /api/pokemon/{id-criado} - Verifica 404 após exclusão
│   ├── 07-buscar-pokemon-inexistente/# GET /api/pokemon/999 - Verifica 404 para ID inexistente
│   ├── 08-criar-segundo-registro-persistencia/# POST /api/pokemon - Cria segundo registro (201)
│   └── 09-consultar-apos-reinicio/# GET /api/pokemon/{id} - Confirma persistência pós-restart (200)
├── wwwroot/                     # Frontend estático
│   ├── index.html               # Estrutura visual da Pokédex
│   ├── app.js                   # Integração JavaScript com os endpoints da API
│   └── style.css                # Estilização da Pokédex
├── appsettings.json             # Configuração da Connection String do SQLite (pokedex.db)
├── appsettings.Development.json
├── PokedexApi.csproj            # Configuração do projeto .NET 10 e pacotes EF Core
├── Program.cs                   # Inicialização, injeção de dependências, middlewares e rotas
└── .gitignore                   # Exclusão de bin/, obj/, *.db e arquivos temporários
```

---

## Tabela de Rotas da API

| Método | Rota | Corpo (Body) | Sucesso | Erro | Descrição |
|---|---|---|---|---|---|
| `GET` | `/` | — | `200 OK` | — | Mensagem de status da API ou página frontend |
| `GET` | `/api` | — | `200 OK` | — | Status JSON confirmando disponibilidade |
| `GET` | `/api/pokemon` | — | `200 OK` | — | Listagem de todos os Pokémon cadastrados |
| `GET` | `/api/pokemon/{id}` | — | `200 OK` | `404 Not Found` | Busca um Pokémon específico por ID |
| `POST` | `/api/pokemon` | JSON (`PokemonInputDto`) | `201 Created` | `400 Bad Request` | Cadastra um novo Pokémon no SQLite |
| `PUT` | `/api/pokemon/{id}` | JSON (`PokemonInputDto`) | `200 OK` | `400 / 404` | Atualiza os dados de um Pokémon existente |
| `DELETE` | `/api/pokemon/{id}` | — | `204 NoContent` | `404 Not Found` | Exclui permanentemente o registro |

---

## Exemplos de JSON

### Criação / Atualização (`POST` e `PUT`)

```json
{
  "nome": "Lucario",
  "tipoPrimario": "Lutador",
  "tipoSecundario": "Aço",
  "pontosDeVida": 70,
  "descricao": "Um Pokémon que detecta e manipula energia Aura.",
  "imagemUrl": null
}
```

> **Nota:** O campo `imagemUrl` é opcional. Se não for informado ou for enviado como `null`, a API atribui dinamicamente a arte oficial da PokéAPI correspondente ao ID do registro.

---

## Testes no Bruno (Collection)

A collection completa de requisições está salva na pasta `bruno/` deste repositório.

### Como utilizar:
1. Abra o aplicativo **Bruno**.
2. Clique em **Open Collection** e selecione a pasta `bruno/` deste projeto.
3. No canto superior direito, selecione o ambiente **Local** (que define `baseUrl = http://localhost:5050`).
4. Execute as requisições na ordem numérica indicada.
5. Para os testes com o ID retornado, utilize o identificador gerado na resposta do `POST`.

---

## Vídeo de demonstração — AS

🎬 **Link do Vídeo:** [Adicione aqui a URL pública do seu vídeo novo da AS (YouTube / Google Drive)]

> **Conteúdo demonstrado no vídeo:**
> 1. Apresentação do tema e do repositório público no GitHub;
> 2. Apresentação da árvore de pastas e explicação das responsabilidades (`Models`, `Dtos`, `Data`);
> 3. Demonstração dos *namespaces*, diretivas `using` e explicação de como o `Program.cs` localiza os tipos;
> 4. Compilação com `dotnet build` e inicialização da API com aplicação automática do banco SQLite;
> 5. Execução do fluxo de testes completo no Bruno (`GET`, `POST 201`, `GET 200`, `PUT 200`, `DELETE 204`, `GET 404`);
> 6. Demonstração da persistência criando um segundo registro, finalizando a API, reiniciando o serviço e consultando novamente o mesmo ID com retorno `200 OK`;
> 7. Apresentação da Collection salva no repositório e do README com as instruções.

*(Para referência, o vídeo anterior da AP2 pode ser consultado em: https://youtu.be/RWMZAmVj7KA)*
