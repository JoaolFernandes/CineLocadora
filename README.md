# 🎬 CineLocadora — Sistema de Gestão de Locadora de Filmes

Aplicação web completa desenvolvida em **C# / .NET 10** com arquitetura em **4 camadas**, **ASP.NET Core MVC**, **API RESTful** documentada via **Swagger** e persistência em **PostgreSQL** utilizando **Entity Framework Core**.

---

## 1. Identificação

* **Instituição:** Centro Universitário de Patos de Minas (UNIPAM)
* **Integrante:** João Lucas Fernandes
* **Professor:** Eric Ferreira Schmiele
* **Disciplina:** Desenvolvimento de Sistemas de Informação Avançado I
* **Domínio Escolhido:** Locadora de Filmes (`CineLocadora` / `LocadoraFilmes`) — gerenciamento de catálogo de **Filmes** e categorias de **Gêneros**, controle de estoque disponível, valor de diária, busca instantânea e exposição de endpoints RESTful.

---

## 2. Arquitetura e Tecnologias

A solução está organizada seguindo os princípios de separação de responsabilidades em 4 projetos:

* **`LocadoraFilmes.Domain`**: Entidades de domínio (`Filme` e `Genero`), regras de integridade e interfaces de repositório.
* **`LocadoraFilmes.Application`**: Serviços de aplicação (`FilmeService` e `GeneroService`), DTOs (`FilmeDto`) e validações de negócio.
* **`LocadoraFilmes.Infrastructure`**: Contexto do banco de dados (`AppDbContext`), mapeamentos EF Core, Migrations e repositórios concretos (`FilmeRepository` e `GeneroRepository`).
* **`LocadoraFilmes.Web`**: Interface Web (ASP.NET Core MVC / Razor Views) e Controlador de API REST (`FilmesApiController`) com Swagger UI.

**Stack Tecnológica:**
* .NET 10 (`net10.0`) & C#
* ASP.NET Core MVC & Web API REST
* Entity Framework Core (Code-First Migrations)
* PostgreSQL 16 (via Docker)
* Swashbuckle / Swagger UI
* Bootstrap 5 & Bootstrap Icons

---

## 3. Comandos de Execução

### Pré-requisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado
* [Docker](https://www.docker.com/) instalado e em execução
* Ferramenta CLI do Entity Framework Core (`dotnet-ef`)

### Passo a Passo

1. **Clone o repositório e acesse a pasta da solução:**
   ```bash
   git clone LocadoraFilmes
   ```

2. **Suba o container do PostgreSQL via Docker:**
   ```bash
   docker run --name postgres-locadora \
     -e POSTGRES_USER=postgres \
     -e POSTGRES_PASSWORD=postgres \
     -e POSTGRES_DB=trabalho_dotnet \
     -p 5432:5432 \
     -d postgres:16
   ```

3. **Instale a ferramenta `dotnet-ef` (caso ainda não possua) e aplique as Migrations no banco de dados:**
   ```bash
   dotnet tool install --global dotnet-ef --version 10.*
   dotnet ef database update --project LocadoraFilmes.Infrastructure --startup-project LocadoraFilmes.Web
   ```

4. **(Opcional) Popule o banco com os 8 gêneros e 100 filmes iniciais:**
   ```bash
   docker exec -i postgres-locadora psql -U postgres -d trabalho_dotnet < seed.sql
   ```

5. **Inicie a aplicação:**
   ```bash
   dotnet run --project LocadoraFilmes.Web
   ```

6. **Acesse no navegador:**
   * **Aplicação Web (MVC):** `http://localhost:5186`
   * **Documentação Interativa (Swagger API):** `http://localhost:5186/swagger`

---

## 4. Exemplos de Requisição JSON (API REST)

A API REST expõe os recursos de filmes na rota base `/api/filmes` (`GET`, `GET /{id}`, `POST`, `PUT /{id}` e `DELETE /{id}`) para testes via **Swagger**, **Postman** ou arquivo **`.http`**.

### 4.1. `GET /api/filmes` — Listar Todos os Filmes
Retorna a lista completa de filmes cadastrados no catálogo (`200 OK`).

* **Requisição:**
  ```http
  GET http://localhost:5186/api/filmes
  Accept: application/json
  ```

* **Exemplo de Resposta (`200 OK`):**
  ```json
  [
    {
      "id": 100,
      "titulo": "Encontros e Despedidas 2026",
      "generoId": 8,
      "anoLancamento": 2026,
      "valorDiaria": 14.50,
      "estoqueDisponivel": 5
    },
    {
      "id": 99,
      "titulo": "O Exorcista: Enganos",
      "generoId": 7,
      "anoLancamento": 2026,
      "valorDiaria": 15.50,
      "estoqueDisponivel": 4
    }
  ]
  ```

---

### 4.2. `GET /api/filmes/{id}` — Buscar Filme por ID
Consulta os dados de um filme específico pelo seu identificador (`200 OK` ou `404 Not Found` caso o ID não exista).

* **Requisição:**
  ```http
  GET http://localhost:5186/api/filmes/100
  Accept: application/json
  ```

* **Exemplo de Resposta (`200 OK`):**
  ```json
  {
    "id": 100,
    "titulo": "Encontros e Despedidas 2026",
    "generoId": 8,
    "anoLancamento": 2026,
    "valorDiaria": 14.50,
    "estoqueDisponivel": 5
  }
  ```

---

### 4.3. `POST /api/filmes` — Cadastrar Novo Filme
Cria um novo filme no banco de dados vinculado a um `generoId` ativo (`1` = Ação, `2` = Ficção Científica, `3` = Drama, `4` = Animação, `5` = Suspense, `6` = Comédia, `7` = Terror, `8` = Romance).

* **Payload JSON (`POST http://localhost:5186/api/filmes`):**
  ```json
  {
    "titulo": "Interestelar",
    "generoId": 2,
    "anoLancamento": 2014,
    "valorDiaria": 16.50,
    "estoqueDisponivel": 8
  }
  ```

* **Exemplo de Resposta (`201 Created`):**
  ```json
  {
    "id": 101,
    "titulo": "Interestelar",
    "generoId": 2,
    "anoLancamento": 2014,
    "valorDiaria": 16.50,
    "estoqueDisponivel": 8
  }
  ```

---

### 4.4. `PUT /api/filmes/{id}` — Atualizar Filme Existente
Atualiza todos os campos de um filme já cadastrado (neste exemplo, alterando o registro de `id: 100`).

* **Payload JSON (`PUT http://localhost:5186/api/filmes/100`):**
  ```json
  {
    "id": 100,
    "titulo": "Encontros e Despedidas 2026 (Edição Especial)",
    "generoId": 8,
    "anoLancamento": 2026,
    "valorDiaria": 18.90,
    "estoqueDisponivel": 12
  }
  ```

* **Resposta Esperada:** `204 No Content` (ou `200 OK` com o objeto atualizado).

---

### 4.5. `DELETE /api/filmes/{id}` — Excluir Filme
Remove permanentemente o filme informado pela rota.

* **Requisição:**
  ```http
  DELETE http://localhost:5186/api/filmes/101
  ```

* **Resposta Esperada:** `204 No Content` (ou `200 OK`).

---

### 4.6. Arquivo `.http` Completo (VS Code / Visual Studio)

```http
@baseUrl = http://localhost:5186

### 1. GET - Listar todos os filmes
GET {{baseUrl}}/api/filmes
Accept: application/json

### 2. GET - Buscar filme por ID
GET {{baseUrl}}/api/filmes/100
Accept: application/json

### 3. POST - Cadastrar novo filme
POST {{baseUrl}}/api/filmes
Content-Type: application/json

{
  "titulo": "Interestelar",
  "generoId": 2,
  "anoLancamento": 2014,
  "valorDiaria": 16.50,
  "estoqueDisponivel": 8
}

### 4. PUT - Atualizar filme existente
PUT {{baseUrl}}/api/filmes/100
Content-Type: application/json

{
  "id": 100,
  "titulo": "Encontros e Despedidas 2026 (Edição Especial)",
  "generoId": 8,
  "anoLancamento": 2026,
  "valorDiaria": 18.90,
  "estoqueDisponivel": 12
}

### 5. DELETE - Excluir filme
DELETE {{baseUrl}}/api/filmes/101
```

---

## 5. Resultados e Demonstração das Telas

### 5.1. Tela Inicial (`Home/Index`)
![Tela Inicial - CineLocadora](docs/imagens/01-tela-inicial.png)

**Explicação da tela:**  
Apresenta a página inicial do sistema **CineLocadora** com identidade visual em tema escuro (*Midnight Black*, *Cobalt Blue* e *Acid Lime*). Conta com barra de navegação superior fixa contendo atalhos para **Início**, **Gêneros**, **Filmes** e o botão **Swagger API** à direita. Na área principal, exibe o banner de boas-vindas com botões de acesso rápido e três cards resumindo os módulos do sistema: gerenciamento de gêneros, controle de catálogo/estoque e endpoints da API REST.

---

### 5.2. Listagem de Gêneros (`Generos/Index`)
![Listagem de Gêneros](docs/imagens/02-listagem-generos.png)

**Explicação da tela:**  
Exibe a tabela completa de categorias cadastradas no banco de dados (8 gêneros iniciais), ordenada automaticamente pelos registros mais recentes (`AtualizadoEm`). Possui barra de pesquisa instantânea via JavaScript (filtrando por nome ou descrição sem distinção de acentos ou letras maiúsculas), contador dinâmico de itens exibidos, badge de status (`Ativo`) e botões de ação para editar ou excluir registros — contando com regra de negócio que impede a exclusão de gêneros que possuam filmes vinculados.

---

### 5.3. Cadastro de Novo Gênero (`Generos/Create` — Formulário)
![Formulário Novo Gênero](docs/imagens/03-novo-genero-vazio.png)

**Explicação da tela:**  
Interface de criação de novas categorias de filmes, apresentando os campos **Nome**, **Descrição** e a caixa de seleção **Ativo** marcada por padrão, além dos botões **Salvar** e **Cancelar**.

---

### 5.4. Cadastro de Novo Gênero Preenchido (`Generos/Create` — Exemplo "Crime")
![Formulário Novo Gênero Preenchido](docs/imagens/04-novo-genero-preenchido.png)

**Explicação da tela:**  
Demonstração prática do preenchimento do formulário para adicionar o gênero **Crime** (*"Investigações policiais, assaltos elaborados, máfias e tramas no submundo do crime."*). Ao clicar em **Salvar**, a camada de serviço grava o registro no PostgreSQL com timestamp UTC atual, fazendo com que ele apareça imediatamente no topo da listagem.

---

### 5.5. Catálogo de Filmes (`Filmes/Index`)
![Catálogo de Filmes](docs/imagens/05-catalogo-filmes.png)

**Explicação da tela:**  
Tela principal de gestão do acervo da locadora com os 100 filmes cadastrados. Dispõe de barra de busca instantânea (por título, gênero ou ano de lançamento), ordenação automática que posiciona no topo os títulos recém-criados ou editados, badges de identificação de gênero, formatação monetária em Real (`R$`), indicador de unidades em estoque e ações rápidas de edição e exclusão.

---

### 5.6. Cadastro de Novo Filme (`Filmes/Create`)
![Formulário Novo Filme](docs/imagens/06-novo-filme.png)

**Explicação da tela:**  
Formulário para inclusão de novos títulos no catálogo. O campo **Gênero** carrega dinamicamente as categorias ativas do banco de dados (`SelectList`), acompanhado dos campos **Título**, **Ano de Lançamento**, **Valor da Diária** e **Estoque Disponível**, todos submetidos às validações de domínio antes da persistência via EF Core.

---

### 5.7. Edição de Filme (`Filmes/Edit`)
![Formulário Editar Filme](docs/imagens/07-editar-filme.png)

**Explicação da tela:**  
Tela de alteração cadastral carregando os dados atuais de um título selecionado (neste exemplo, *Star Wars: Episode VII - The Force Awakens*, gênero *Ficção Científica*, lançamento em *2015*, diária de *R$ 10,20* e *15* unidades em estoque). Ao confirmar em **Atualizar**, o registro é persistido no banco e reposicionado no topo da tabela de filmes.

---

### 5.8. Documentação Interativa da API REST (`Swagger UI`)
![Swagger UI - FilmesApi](docs/imagens/08-swagger-api.png)

**Explicação da tela:**  
Interface do **Swagger UI** (`/swagger`) gerada automaticamente para o controlador `FilmesApi`, expondo os cinco endpoints RESTful (`GET /api/filmes`, `POST /api/filmes`, `GET /api/filmes/{id}`, `PUT /api/filmes/{id}` e `DELETE /api/filmes/{id}`) e o schema `FilmeDto`, permitindo testar requisições e visualizar códigos de status HTTP diretamente pelo navegador.

---

### 5.9. Persistência e Relacionamento no PostgreSQL (`DBeaver — Filmes e Gêneros`)
![DBeaver - Consulta Filmes e Gêneros](docs/imagens/09-dbeaver-filmes-generos.png)

**Explicação da tela:**  
Visualização no cliente SQL **DBeaver** conectado ao banco PostgreSQL `trabalho_dotnet` (porta `5432`), executando um `INNER JOIN` entre as tabelas `"Filmes"` e `"Generos"` e comprovando o armazenamento dos 100 registros criados via Migrations e script `seed.sql`.

---

### 5.10. Integridade Referencial e Agrupamento (`DBeaver — Resumo por Gênero`)
![DBeaver - Agrupamento por Gênero](docs/imagens/10-dbeaver-agrupamento-generos.png)

**Explicação da tela:**  
Consulta SQL analítica (`LEFT JOIN` com `GROUP BY`, `COUNT` e `SUM`) executada no DBeaver sobre o banco `trabalho_dotnet`, evidenciando a integridade referencial da chave estrangeira `GeneroId` e totalizando a quantidade de títulos e o estoque disponível em cada categoria.
