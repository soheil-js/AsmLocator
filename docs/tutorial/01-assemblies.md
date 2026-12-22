# 1. Inside a .NET assembly

**Goal:** know what you are searching in. No code yet.

## From C# to a file

When you build a C# project, the compiler does not produce machine code. It produces an **assembly** (a `.dll` or `.exe`) that holds two things:

1. **Metadata**: the table of contents. Which classes exist, which methods they have, their names and types.
2. **CIL** (Common Intermediate Language): the instructions inside each method. The .NET runtime turns them into machine code when the program runs.

Both are readable and editable by a program. That is what this course is about.

## The tree

```text
Module (Shop.dll)
└── Type            class Cashier
    ├── Field       _cart
    ├── Property    IsOpen
    ├── Event       OrderCompleted
    └── Method      WithTax(int amount)
        ├── Parameter       amount
        └── Body
            ├── Local variables
            └── Instructions    ldarg.1, ldc.i4.7, mul, ...
```

## What AsmLocator does

You **describe** a thing, and AsmLocator walks the tree for you. The description is called a **specification**, or *spec*:

| To find a... | Use |
|---|---|
| class, struct, interface, enum | `TypeSpec` |
| method or constructor | `MethodSpec` |
| field, property, event | `FieldSpec`, `PropertySpec`, `EventSpec` |
| parameter, local variable | `ParameterSpec`, `LocalSpec` |
| single CIL instruction | `InstructionSpec` |

Under AsmLocator sits [AsmResolver](https://github.com/Washi1337/AsmResolver), which reads and writes the file. Everything AsmLocator returns is a normal AsmResolver object.

## Check yourself

Is the text `"Hello"` in `Console.WriteLine("Hello")` part of a method's name and signature, or of its body?

<details>
<summary>Answer</summary>

The body. It is the operand of an `ldstr` instruction, so you find it with an `InstructionSpec`.

</details>

[Next: Setting up the lab →](02-setup.md)
