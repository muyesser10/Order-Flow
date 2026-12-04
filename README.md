# Order-Flow

A hands-on .NET learning journey: building a production-oriented order management API with ASP.NET Core, step by step.

## Tech stack

- .NET 10, C# 14
- ASP.NET Core Minimal API

## Features

### Web API (Lesson 4)

| Method | Path | Returns |
|---|---|---|
| GET | `/` | A plain text greeting |
| GET | `/products` | The product catalog as JSON |
| GET | `/customers` | Sample customers as JSON (made-up names, `example.com` emails) |
| GET | `/store` | Store settings from configuration (name, free shipping threshold) |
| GET | `/payment/status` | Only whether the payment API key is configured. The key itself is never returned. |

- **Request timing:** a middleware logs the method, path, status code and duration of every request.
- **Dependency injection:** endpoints depend on interfaces (`IProductCatalog`, `ICustomerDirectory`). The in-memory implementations can be replaced by database implementations by changing only the registration line.
- **Configuration:** settings come from `appsettings.json`, are bound to typed options classes, and secrets are kept out of the repository with user secrets.
- **Structured logging:** services write logs with `ILogger<T>`, so every log line shows which class wrote it.

### Console app (Lessons 1-3)

- **Product catalog** with categories and stock. Products validate themselves: a product with an empty SKU, a non-positive price or negative stock cannot be created.
- **Supplier import:** products are loaded from `products.csv` at startup. Malformed rows are skipped and reported; a missing file does not stop the program.
- **Catalog report:** out-of-stock products, products sorted by price, products per category and total inventory value.
- **Discount codes:**

  | Code | Rule |
  |---|---|
  | `WELCOME10` | 10% off |
  | `FLAT50` | 50 TL off (never more than the subtotal) |
  | `BIG20` | 20% off for orders of 1,000 TL or more |
  | `CAP25` | 25% off, up to 100 TL |
  | `SAVE30` | 30 TL off for orders of 300 TL or more |

- **Checkout:** subtotal, discount, shipping (free from 1,000 TL) and 20% VAT.

## How to run

### Prerequisites

- .NET SDK 10.0.401 or a later 10.0 SDK (pinned in `global.json`)

### Web API

From the repository root:

```bash
dotnet run --project src/OrderFlow.Api
```

Open the address shown in the `Now listening on:` line and add a path, for example `/products`.

**Optional: payment API key.** Without it, `/payment/status` returns `false`. To try it locally, store a fake value with user secrets. The value is saved outside the repository:

```bash
dotnet user-secrets set "Payment:ApiKey" "test_sk_demo_12345" --project src/OrderFlow.Api
```

Never put a real key in `appsettings.json` or any other file in this repository.

### Console app

```bash
dotnet run --project src/OrderFlow.Playground
```

- At startup the supplier file is imported. Two of its rows are invalid on purpose, so you will see two `Skipped` lines.
- Enter a SKU from the catalog (e.g. `COF-001`, `TEA-001`). SKUs are case-insensitive.
- Enter a quantity. Stock is checked before the item is added to the cart.
- Press Enter on an empty SKU line to finish shopping.
- Enter a discount code (`WELCOME10`, `FLAT50`, `BIG20`, `CAP25`, `SAVE30`) or press Enter to skip. If a code does not apply to your cart, you will see why.
- Test data: `CRO-001` is out of stock, `MUG-001` is not for sale.

Example: a cart with two items and the welcome discount (free shipping from 1,000 TL):

```
SKU (Press Enter to finish): COF-001
Quantity: 40
Added: 40 x Filter Coffee
SKU (Press Enter to finish): TEA-001
Quantity: 2
Added: 2 x Green Tea
SKU (Press Enter to finish): 
===Your Cart===
1. Filter Coffee - 40 x 189,90 TL = 7.596,00 TL
2. Green Tea - 2 x 64,50 TL = 129,00 TL
Subtotal: 7.725,00 TL
Discount code (press Enter to skip): WELCOME10
Discount: -772,50 TL
Shipping Fee: 0,00 TL
VAT (%20): 1.390,50 TL
Total: 8.343,00 TL
```

> Number formatting follows your system language. The example above was produced on a Turkish (`tr-TR`) system; on an English system you will see `7,596.00` and `20%`.

## Project structure

```
CLAUDE.md                        # rules for Claude Code in this repository
.claude/settings.json            # Claude Code permissions (commit and push are blocked)
docs/
└── api-contract.md              # draft REST API contract for products
src/OrderFlow.Api/
├── Program.cs                   # service registration, request timing middleware, endpoints
├── appsettings.json             # store settings and log levels
├── appsettings.Development.json # log levels for development
├── Products/                    # Product, IProductCatalog, InMemoryProductCatalog
├── Customers/                   # Customer, ICustomerDirectory, InMemoryCustomerDirectory
├── Store/                       # StoreOptions
└── Payment/                     # PaymentOptions, PaymentStatus
src/OrderFlow.Playground/
├── Program.cs                   # console flow: import, report, cart, checkout
├── products.csv                 # sample supplier file (two invalid rows on purpose)
├── Product.cs
├── ProductCategory.cs
├── CartItem.cs
├── CheckoutSummary.cs
├── IDiscount.cs                 # discount contract
├── DiscountBase.cs              # shared rules: cap at subtotal, rounding
├── PercentageDiscount.cs
├── FixedAmountDiscount.cs
├── MinimumSubtotalDiscount.cs
├── CappedPercentageDiscount.cs
└── MinimumSubtotalFixedDiscount.cs
```

## How AI is used in this project

This project is also practice in working with AI the way many teams do today. Two tools are involved, each with clear rules.

**Claude as a tutor**

- Explains each topic first: the theory, then how it is used in real business projects.
- Plans how the topic fits into Order-Flow and asks me to write the logic as pseudocode before any C#.
- Gives hints instead of answers when I get stuck, and goes through corrections line by line.
- Ends every session with a quiz. The questions I miss come back at the start of the next session.

**Claude Code, Lessons 0-3: learning stage**

- It could read the code, explain it and suggest improvements, but it could not create or edit files.
- I typed every code change myself and did not commit code I could not explain.

**Claude Code, from Lesson 4: producing stage**

Claude Code may now write repetitive scaffolding. I write the core business logic myself. My workflow:

1. **A clear task.** I describe what to build, where, which existing code it should look like, what it must not touch, and how I will verify it.
2. **Plan first.** It presents a plan before changing anything. I approve what fits and ask for changes where it does not. In the first task it claimed the `using` lines were sorted alphabetically; they were not, so I told it where the new line should go.
3. **Approval for every edit.** Each file change needs my approval, and `.claude/settings.json` blocks `git commit` and `git push`, so only I commit.
4. **Review.** I compare `git diff` with the plan. In the `/customers` task everything matched and nothing outside the task was touched. Then I run `dotnet build` and call the endpoint.
5. **Tighter rules.** After the first task I added verification and quality rules to `CLAUDE.md`: read the file before making claims about the code, base claims about .NET on official Microsoft Learn documentation, keep the existing style, and list what was verified and what was not.

Secrets are never shared with AI. Only fake values such as `test_sk_demo_12345` are used.

## Learning progress

| Lesson | Topic | Status |
|---|---|---|
| 0 | Setup and AI-assisted workflow | Done |
| 1 | C# fundamentals | Done |
| 2 | OOP and modern C# | Done |
| 3 | Web fundamentals | Done |
| 4 | ASP.NET Core fundamentals | Done |
| 5 | Web API development | Next |

Concepts practiced:

- **Lesson 2:** encapsulation, interfaces, inheritance, abstract classes and the template method pattern, enums, records, generics, delegates and lambdas, LINQ, exceptions, async/await.
- **Lesson 3:** HTTP requests and responses, methods and status codes, REST resource design, JSON, cookies, sessions and JWT, calling an API with `fetch`, and designing an API contract before writing code.
- **Lesson 4:** the web host and `Program.cs`, the request pipeline and middleware order, short-circuiting, endpoints, dependency injection and service lifetimes, configuration layers and the options pattern, user secrets, structured logging with `ILogger<T>`, async in a web server, and reviewing AI-generated code.