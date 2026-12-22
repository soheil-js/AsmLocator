# Tutorial: from zero to expert

This is a hands-on course. You start without knowing what is inside a `.dll`, and you finish by writing a tested, repeatable patching tool. All lessons use the **same small program** (a coffee shop), so each one builds on what you already saw.

You only need basic C#: classes, methods, `foreach` and `if`.

## The course

| Level | Lesson | You will be able to... |
|---|---|---|
| Beginner | [1. Inside a .NET assembly](01-assemblies.md) | explain what AsmLocator searches |
| | [2. Setting up the lab](02-setup.md) | build the practice project and load it |
| | [3. Finding types](03-types.md) | find classes and interfaces |
| | [4. Matching text](04-matching.md) | use exact, wildcard, regex and predicate matching |
| | [5. Finding members](05-members.md) | find methods, fields, properties, events and parameters |
| | [6. Find, Get and errors](06-find-get-errors.md) | pick the right method and fix lookup errors |
| Intermediate | [7. Reading CIL](07-reading-il.md) | read the instructions of a method |
| | [8. Searching instructions](08-searching-il.md) | find calls, strings, constants and patterns |
| | [9. Your first patch](09-first-patch.md) | change code, save it and prove it works |
| | [10. Rewriting methods](10-rewriting-methods.md) | replace bodies, accessors and metadata |
| Advanced | [11. Inserting and redirecting code](11-advanced-il.md) | add calls without breaking the stack |
| | [12. Searching the whole module](12-whole-module.md) | find targets without names, including `async` and lambdas |
| | [13. Building a real patcher](13-real-patcher.md) | write a safe command-line tool |
| | [14. Testing and AsmResolver](14-testing-asmresolver.md) | create new members and test patches |
| | [15. dnlib with DnLocator](15-dnlib.md) | do the same work on dnlib |
| | [16. Final project](16-final-project.md) | solve a complete task on your own |

## How to use it

- Type the code yourself and run it. Each program is **complete**: replace the whole of `Lab/Program.cs` with it.
- Do the **Try it yourself** exercise before opening its solution.
- Your output may differ slightly (instruction offsets, member order) with another compiler version.

> [!IMPORTANT]
> Only modify software that you own or have permission to modify. This course patches code that you write yourself.

After the course, use the [Guide](../articles/specifications.md) to go deeper into a topic and the [Reference](../articles/reference-specs.md) to look up names.

[Start with lesson 1 →](01-assemblies.md)
