# Sumners.DiceRoller.API 🎲

This package provides a modular and extensible API for executing tabletop-style dice rolls, designed with Clean Architecture principles and built for reuse across games, utilities, and simulations.

## ✨ Features

- Roll single-type dice: e.g., `3d6`, `1d20`
- Parse multi-type expressions: e.g., `2d6 + 1d8 + 1d20`
- Detect critical hits for rolls like `d20`
- Immutable, testable result objects
- Request/Response models for clear integration
- Mapping layer to translate between internal and public types

## 📦 Installation

```bash
dotnet add package Sumners.DiceRoller.API
```

## ⚡ Setup

1. **Add the package reference** (see Installation above).
2. **Register services** in your DI container (for ASP.NET Core, in `Program.cs`):

```csharp
builder.Services.AddDiceRoller(); // If an extension method is provided
```

Or register required interfaces manually:

```csharp
services.AddScoped<IDiceFactory, DiceFactory>();
services.AddScoped<IRollDiceUseCase, RollDiceUseCase>();
```

3. **Use the API in your application:**

```csharp
public class DiceController : ControllerBase
{
    private readonly IRollDiceUseCase _rollDiceUseCase;

    public DiceController(IRollDiceUseCase rollDiceUseCase)
    {
        _rollDiceUseCase = rollDiceUseCase;
    }

    [HttpPost("roll")]
    public IActionResult Roll([FromBody] RollDiceRequest request)
    {
        var result = _rollDiceUseCase.Execute(request);
        return Ok(result);
    }
}
```

## 📝 Example Usage

```csharp
var request = new RollDiceRequest { DiceType = DiceType.D6, Quantity = 3 };
var result = rollDiceUseCase.Execute(request);
Console.WriteLine($"Rolled: {string.Join(", ", result.Rolls)}");
```

For advanced scenarios, see the API documentation or explore the source for more features and customization options.