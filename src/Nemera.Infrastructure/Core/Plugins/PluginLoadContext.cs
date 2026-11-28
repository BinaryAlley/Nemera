#region ========================================================================= USING =====================================================================================
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
#endregion

namespace Nemera.Infrastructure.Core.Plugins;

/// <summary>
/// Assembly load context of a single plugin, resolving the shared host assemblies from the default context, and the plugin local dependencies and native libraries from its dependency manifest.
/// </summary>
internal sealed class PluginLoadContext : AssemblyLoadContext
{
    private readonly string _pluginDirectory;
    private readonly AssemblyDependencyResolver? _dependencyResolver;

    /// <summary>
    /// Gets a value indicating whether the plugin assembly has no dependency manifest next to it.
    /// </summary>
    public bool IsDependencyManifestMissing { get; }

    /// <summary>
    /// Gets the error that occurred while reading the dependency manifest, or <see langword="null"/> when no error occurred.
    /// </summary>
    public string? DependencyManifestError { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PluginLoadContext"/> class.
    /// </summary>
    /// <param name="pluginAssemblyPath">The path of the plugin assembly whose dependencies and native libraries are resolved from its adjacent dependency manifest.</param>
    /// <param name="name">The name of the load context.</param>
    public PluginLoadContext(string pluginAssemblyPath, string name) : base(name, isCollectible: true)
    {
        _pluginDirectory = Path.GetDirectoryName(pluginAssemblyPath) ?? throw new ArgumentException("The plugin assembly path has no directory.", nameof(pluginAssemblyPath));
        IsDependencyManifestMissing = !File.Exists(Path.ChangeExtension(pluginAssemblyPath, ".deps.json"));
        try
        {
            _dependencyResolver = new AssemblyDependencyResolver(pluginAssemblyPath);
        }
        catch (Exception exception)
        {
            // The plugin can still load its managed dependencies through the directory fallback, but the native libraries under the shared runtimes folder cannot be resolved without a readable dependency manifest,
            // so the error is recorded and the loader reports it for the plugin that it belongs to.
            _dependencyResolver = null;
            DependencyManifestError = exception.Message;
        }
    }

    /// <summary>
    /// Loads the assembly whose assembly name is specified.
    /// </summary>
    /// <param name="assemblyName">The object that describes the assembly to be loaded.</param>
    /// <returns>The loaded assembly, or <see langword="null"/> when it cannot be resolved.</returns>
    protected override Assembly? Load(AssemblyName assemblyName)
    {
        if (assemblyName.Name is null)
            return null;

        // Try to resolve the assembly from the default context first, so that the plugin shares the host and framework assemblies.
        try
        {
            return AssemblyLoadContext.Default.LoadFromAssemblyName(assemblyName);
        }
        catch (FileNotFoundException)
        {
        }

        // Fall back to resolving the assembly from the plugin directory.
        string dependencyPath = Path.Combine(_pluginDirectory, assemblyName.Name + ".dll");
        if (File.Exists(dependencyPath))
            return LoadFromAssemblyPath(dependencyPath);

        return null;
    }

    /// <summary>
    /// Loads the native library whose name is specified, using the plugin's dependency manifest to select the library of the current runtime.
    /// </summary>
    /// <param name="unmanagedDllName">The name of the native library to load.</param>
    /// <returns>The handle of the loaded native library.</returns>
    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        // The dependency resolver selects the native library for the current RID from the plugin's deps.json. When it has no match,
        // fall back to the default resolution so system libraries still load.
        string? nativeLibraryPath = _dependencyResolver?.ResolveUnmanagedDllToPath(unmanagedDllName);
        return nativeLibraryPath is null
            ? base.LoadUnmanagedDll(unmanagedDllName)
            : NativeLibrary.Load(nativeLibraryPath);
    }
}
