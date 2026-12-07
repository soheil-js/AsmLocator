using dnlib.DotNet.Writer;

namespace DnLocator;

/// <summary>
/// dnlib-specific extensions for <see cref="AssemblyLocator"/>.
/// </summary>
public static class Extensions
{
    /// <param name="locator">The locator whose module is saved.</param>
    extension(AssemblyLocator locator)
    {
        /// <summary>
        /// Saves the module to <paramref name="path"/> using custom dnlib writer options.
        /// </summary>
        /// <param name="path">The path of the file to write.</param>
        /// <param name="options">The dnlib writer options.</param>
        public void Save(string path, ModuleWriterOptions options) =>
            locator.Module.Write(path, options);
    }
}