# 2. Setting up the lab

**Goal:** build a target program and load it with AsmLocator.

## Requirements

The .NET 10 SDK (`dotnet --version` prints `10.x`) and any editor.

## Create two projects

`Shop` is the **target** we inspect and patch. `Lab` is **your tool**.

```bash
mkdir CoffeeShop
cd CoffeeShop
dotnet new classlib -n Shop
dotnet new console -n Lab
dotnet add Lab package AsmLocator
```

`Lab` deliberately has **no reference** to `Shop`. It treats `Shop.dll` as a file, as it would with any assembly.

## The target

Delete `Shop/Class1.cs` and create `Shop/Shop.cs`:

<!-- target -->
```csharp
namespace Shop;

public class Product
{
    private readonly string _name;

    public Product(string name, int price)
    {
        _name = name;
        Price = price;
    }

    public string Name => _name;
    public int Price { get; set; }
}

public interface IDiscount
{
    int Apply(int total);
}

public sealed class StudentDiscount : IDiscount
{
    public int Apply(int total) => total - total / 10;
}

public class Cashier
{
    private static int _ordersServed;
    private readonly List<Product> _cart = new();

    public event EventHandler? OrderCompleted;

    public bool IsOpen => false;

    public string Welcome(string customer) => "Welcome, " + customer;

    public void Add(Product product) => _cart.Add(product);

    public void Add(string name, int price) => Add(new Product(name, price));

    public int Total()
    {
        int total = 0;
        foreach (var product in _cart)
            total += product.Price;
        return total;
    }

    public int WithTax(int amount) => amount + amount * 7 / 100;

    public string Checkout()
    {
        Console.WriteLine("Checking out");
        int total = WithTax(Total());
        _ordersServed++;
        OrderCompleted?.Invoke(this, EventArgs.Empty);
        return "Total: " + total.ToString();
    }

    public int CountExpensive() => _cart.Count(p => p.Price > 300);

    public async Task<string> PrintReceiptAsync()
    {
        await Task.Delay(1);
        return "Receipt printed";
    }
}
```

Build it:

```bash
dotnet build Shop -c Release
```

## First contact

Replace `Lab/Program.cs`:

<!-- run -->
```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");

Console.WriteLine($"Loaded {locator.Module.Name}");
```

Run it **from the `CoffeeShop` folder** (all paths in this course are relative to it):

```bash
dotnet run --project Lab
```

<!-- output -->
```text
Loaded Shop.dll
```

`locator.Module` is AsmResolver's `ModuleDefinition`. You can reach it at any time.

## Other ways to load

```csharp
var fromMemory = AssemblyLocator.FromBytes(File.ReadAllBytes(path));
var fromModule = new AssemblyLocator(existingModuleDefinition);
```

Prefer `FromBytes` when you may later overwrite or delete the input file.

[Next: Finding types →](03-types.md)
