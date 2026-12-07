# Shared sources

These files are compiled twice: into **AsmLocator** (AsmResolver) and into **DnLocator** (dnlib).

- Do not reference AsmResolver or dnlib members directly here. Use the aliases (`TypeDefinition`, `CilInstruction`, ...) and put any library-specific access into the `Compat` class of `src/AsmLocator/Backend.cs` and `src/DnLocator/Backend.cs`.
- The namespace is chosen with `#if DNLOCATOR`.
- Behaviour must be identical in both backends; `src/Tests.Shared` runs against both.
