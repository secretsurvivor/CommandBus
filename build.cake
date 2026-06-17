
// build.cake
// ──────────────────────────────────────────────────────────────────────────────
// Arguments
// ──────────────────────────────────────────────────────────────────────────────

var target        = Argument("target",        "Default");
var configuration = Argument("configuration", "Release");

// ──────────────────────────────────────────────────────────────────────────────
// Paths
// ──────────────────────────────────────────────────────────────────────────────

var solutionFile   = File("./CommandBus.slnx");
var artifactsDir   = Directory("./artifacts");

// ──────────────────────────────────────────────────────────────────────────────
// Shared tasks
// ──────────────────────────────────────────────────────────────────────────────

Task("Clean")
    .Does(() =>
    {
        DotNetClean(solutionFile, new DotNetCleanSettings
        {
            Configuration = configuration
        });
    });

Task("Restore")
    .IsDependentOn("Clean")
    .Does(() =>
    {
        DotNetRestore(solutionFile);
    });

Task("Build")
    .IsDependentOn("Restore")
    .Does(() =>
    {
        DotNetBuild(solutionFile, new DotNetBuildSettings
        {
            Configuration = configuration,
            NoRestore     = true
        });
    });

Task("Test")
    .IsDependentOn("Build")
    .Does(() =>
    {
        DotNetTest(solutionFile, new DotNetTestSettings
        {
            Configuration = configuration,
            NoRestore     = true,
            NoBuild       = true
        });
    });

Task("Pack")
    .IsDependentOn("Test")
    .Does(() =>
    {
        DotNetPack(solutionFile, new DotNetPackSettings
        {
            Configuration  = configuration,
            NoRestore      = true,
            NoBuild        = true,
            OutputDirectory = artifactsDir
        });
    });

// ──────────────────────────────────────────────────────────────────────────────
// Default
// ──────────────────────────────────────────────────────────────────────────────

Task("Default")
    .IsDependentOn("Pack");

RunTarget(target);
