// The official release marker tells the trust manifest reader and the manifest tests that this is an official release build.
// The OFFICIAL_RELEASE_BUILD symbol is defined by build/build.proj only for the official release build, so a normal local build cannot produce it.
#if OFFICIAL_RELEASE_BUILD
[assembly: System.Reflection.AssemblyMetadata("OfficialReleaseBuild", "true")]
#endif
