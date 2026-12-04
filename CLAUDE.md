# CLAUDE.md

## Project
Order-Flow is a learning project. The developer is learning .NET and
ASP.NET Core step by step. It will grow into an order management API.

## Current stage: Producing (lessons 4-7)
- Write code only when the developer gives a specific, small task.
- Write skeleton / boilerplate code only. The developer writes the core
  business logic (calculations, rules, validation) unless explicitly asked.
- Follow the existing patterns in the codebase
  (for example, src/OrderFlow.Api/Products/).
- One feature per task. Do not change files outside the task.
- After every change, explain each file and each new line, including new keywords.
- Never run git commit or git push. The developer reviews the diff and commits.
- Never read, print, or ask for secrets (user-secrets, API keys, passwords).
- Before making a claim about the codebase (order, naming, patterns), read the file first. Do not assume.
- For claims about .NET APIs or behavior, rely on official Microsoft Learn docs. If unsure, say so.
- Keep the naming and ordering style of existing files. Do not leave unused usings.
- At the end of each change, list what was verified and what was not verified.

## Conventions
- Everything in this repository is written in English.
- Commits follow Conventional Commits (feat, fix, refactor, test, docs, chore).
- Never commit secrets. Use dotnet user-secrets.

## Tech stack
- .NET 10 (SDK pinned in global.json), C# 14
- Solution file: OrderFlow.slnx