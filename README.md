# Pharmacy Point of Sale

**Digital Solution 9 | .NET engineering portfolio**

[Website](https://digitalsolution9.com/) · [Portfolio](https://github.com/shakaleita)

## Stock-aware checkout and decimal totals

Independent C# domain-core modernization example. This is a bounded engineering increment, not the full archived application. Legacy source remains offline pending security and redistribution review.

- Domain rules: `src/DS9.Domain/`
- Regression checks: `tests/DS9.Domain.Checks/`
- Engineering notes: `docs/ENGINEERING.md`

## Run locally

.NET 10 SDK; no external packages or database.

```bash
dotnet run --project tests/DS9.Domain.Checks/DS9.Domain.Checks.csproj
```

Compiler and runtime verification pending. Synthetic data only; no production, medical or biometric hardware claims.
