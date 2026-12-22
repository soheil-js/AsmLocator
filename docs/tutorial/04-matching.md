# 4. Matching text

**Goal:** find things when you know only part of a name.

Almost every text property of a spec is a `StringMatcher`.

<!-- run -->
```csharp
using System.Text.RegularExpressions;
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");

void Show(string title, StringMatcher name)
{
    var spec = new TypeSpec { Namespace = "Shop", Name = name };
    var found = locator.FindTypes(spec).Select(t => t.Name!.ToString());
    Console.WriteLine($"{title,-22}{string.Join(", ", found)}");
}

Show("exact", "Cashier");
Show("wildcard *", "*Discount");
Show("wildcard ?", "Produc?");
Show("regex", StringMatcher.FromRegex("^(Product|Cashier)$"));
Show("ignore case", StringMatcher.Wildcard("cash*", ignoreCase: true));
Show("predicate", StringMatcher.Where(n => n.Length == 7));
```

<!-- output -->
```text
exact                 Cashier
wildcard *            IDiscount, StudentDiscount
wildcard ?            Product
regex                 Product, Cashier
ignore case           Cashier
predicate             Product, Cashier
```

## The rules

| You write | Matches |
|---|---|
| `"Cashier"` | exactly `Cashier`, case-sensitive |
| `"*Discount"` | anything ending in `Discount` |
| `"Produc?"` | `Produc` plus exactly one character |
| `"*"` | anything |

A wildcard must cover the **whole** text, so "contains" is `"*text*"`. A regex matches **anywhere** unless you add `^` and `$`.

Full details: [String matching](../articles/string-matching.md).

## Try it yourself

Find types in `Shop` whose name contains the letter `o`, ignoring case.

<details>
<summary>Solution</summary>

```csharp
Show("contains o", StringMatcher.Wildcard("*o*", ignoreCase: true));
```

</details>

[Next: Finding members →](05-members.md)
