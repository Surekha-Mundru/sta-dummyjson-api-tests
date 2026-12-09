# DummyJSON API Tests

This project contains automated tests for the [DummyJSON API](https://dummyjson.com). The tests send requests to the API and check that the responses contain the expected results.

The scenarios are written in Gherkin, a readable format that describes each test as steps. The test code runs those steps and checks the results.

## What is tested

The suite covers authentication, users, products, and carts:

| Test | What it checks | API endpoint |
|---|---|---|
| `AUTH-01` | Logs in as `emilys` and saves the access token. | `POST /auth/login` |
| `AUTH-02` | Gets the signed-in user's details and checks the ID and name. | `GET /auth/me` |
| `USERS-01` | Finds users with red hair and checks the results. | `GET /users/filter` |
| `USERS-02` | Adds a user and checks that the response includes the submitted details. | `POST /users/add` |
| `PRODUCTS-01` | Searches for the iPhone 13 Pro and checks its price. | `GET /products/search` |
| `PRODUCTS-02` | Gets the 15th product and checks its title and price. | `GET /products` |
| `PRODUCTS-03` | Changes product 121's title and checks the response. | `PUT /products/121` |
| `CARTS-01` | Adds five products to a cart and checks their discount percentages. | `POST /carts/add` |
| `CARTS-02` | Deletes a cart and checks the response. | `DELETE /carts/1` |

## What you need

- The [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run the tests

Open a terminal in the folder containing `DummyJson.ApiTests.sln`, then run:

```bash
dotnet test
```

Run tests for one resource:

```bash
dotnet test --filter "Category=products"
```

Run one scenario by its test ID:

```bash
dotnet test --filter "Category=PRODUCTS-01"
```

In Visual Studio, the **Reqnroll for Visual Studio** extension adds Gherkin support. In VS Code, use **Cucumber (Gherkin) Full Support** for Gherkin files and the C# Dev Kit to run tests.

## Optional settings

The tests use these defaults unless you set an environment variable:

| Variable | Default | What it changes |
|---|---|---|
| `DUMMYJSON_BASE_URL` | `https://dummyjson.com/` | The API address used by the tests. |
| `DUMMYJSON_TIMEOUT_SECONDS` | `30` | How long to wait for each API request. |
| `DUMMYJSON_PASSWORD` | The demo password for `emilys` | The password used for login. |

## Project layout

The test project is in `src/DummyJson.ApiTests/`:

| Folder | What you'll find there |
|---|---|
| `Features` | The Gherkin files that describe the scenarios. |
| `StepDefinitions` | The C# code that carries out the Gherkin steps. |
| `Endpoints` | The code that builds requests for each API resource. |
| `Core` | Shared HTTP, response, JSON, and token-handling code. |
| `Models` | Types used for API request and response data. |
| `Context` | Data shared between steps in a single scenario. |
| `Hooks` | Code that runs before or after a scenario, including failure diagnostics. |
| `Config` | Settings read from environment variables. |

## How a test runs

1. A feature file describes a scenario in readable steps.
2. Step definitions connect those steps to C# code.
3. An endpoint class sends the request through the shared HTTP client.
4. The test checks the response and reports any mismatches.

Each scenario gets its own state, so tests can run separately and do not rely on a particular order. `AUTH-02` can use the token saved by `AUTH-01`; if no token is available, it signs in itself.

DummyJSON simulates many write operations rather than saving changes permanently. For those tests, the suite checks the response to the add, update, or delete request instead of expecting the change to remain in the API.

## Tools used

- **C# 12 and .NET 8** — language and runtime
- **Reqnroll** — runs the Gherkin scenarios
- **NUnit** — test runner and assertions
- **RestSharp** — sends HTTP requests
- **System.Text.Json** — JSON support
- **GitHub Actions** — continuous integration

## Use of AI

I used Anthropic's Claude as a development aid to brainstorm, draft, and refine parts of the code, Gherkin scenarios, and this README. I reviewed and tested the suggestions.
