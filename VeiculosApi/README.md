Cria um arquivo chamado:

```txt id="r9f8v3"
README.md
```

Depois cola isso dentro:

````md
# API de Veículos

## Tema

Esta API permite gerenciar veículos utilizando ASP.NET Core Minimal API.

O projeto foi desenvolvido para a disciplina de Desenvolvimento Backend da Universidade Luterana do Brasil.

## Entidade Principal

A entidade principal da aplicação é Veiculo.

Propriedades da entidade:

- Id
- Modelo
- Marca
- Ano
- Disponivel
- DataCadastro

## Tecnologias utilizadas

- C#
- ASP.NET Core Minimal API
- Entity Framework Core
- SQLite
- Bruno

## Como executar o projeto

Abra o terminal na pasta do projeto e execute:

```bash
dotnet run
```

A API será iniciada localmente.

## Banco de Dados

O projeto utiliza SQLite como banco de dados.

O banco é criado automaticamente com o arquivo:

```txt
veiculos.db
```

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/` | Mensagem inicial da API |
| GET | `/status` | Status da API |
| GET | `/veiculos` | Lista todos os veículos |
| GET | `/veiculos/{id}` | Busca veículo por ID |
| POST | `/veiculos` | Cadastra um veículo |
| PUT | `/veiculos/{id}` | Atualiza um veículo |
| DELETE | `/veiculos/{id}` | Remove um veículo |
| GET | `/veiculos/marca/{marca}` | Busca veículos por marca |
| GET | `/veiculos/quantidade` | Retorna quantidade de veículos |

## Exemplo de JSON para cadastro

```json
{
  "modelo": "Gol",
  "marca": "Volkswagen",
  "ano": 2010,
  "disponivel": true,
  "dataCadastro": "2026-05-17T20:00:00"
}
```

## Exemplo de JSON para atualização

```json
{
  "id": 1,
  "modelo": "Gol G5",
  "marca": "Volkswagen",
  "ano": 2012,
  "disponivel": false,
  "dataCadastro": "2026-05-17T20:00:00"
}
```

## Conceitos utilizados

Durante o desenvolvimento foram utilizados os seguintes conceitos:

- Minimal API
- CRUD
- Entity Framework Core
- SQLite
- Métodos assíncronos
- Endpoints REST
- Retornos HTTP

## Retornos HTTP utilizados

- 200 OK
- 201 Created
- 204 No Content
- 400 Bad Request
- 404 Not Found

## Testes da API

Os testes da API foram realizados utilizando a plataforma Bruno.

## Vídeo explicativo

Link do vídeo:

https://drive.google.com/file/d/1OImnFV8IVHb2Dqim4EXSC8EPmBe5B315/view?usp=sharing

## Autor

Gustavo Borges Rasmussen
ADS - ULBRA Torres
````
