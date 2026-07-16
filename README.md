# mzLib

A library for mass spectrometry projects.

[![Release](https://img.shields.io/github/v/release/smith-chem-wisc/mzLib)](https://github.com/smith-chem-wisc/mzLib/releases/latest)
[![Build status](https://ci.appveyor.com/api/projects/status/0jt31252xny5aoxt/branch/master?svg=true)](https://ci.appveyor.com/project/smith-chem-wisc/mzLib/branch/master)
[![codecov](https://codecov.io/gh/smith-chem-wisc/mzLib/branch/master/graph/badge.svg)](https://codecov.io/gh/smith-chem-wisc/mzLib)
[![Coverity Scan Build Status](https://scan.coverity.com/projects/10000/badge.svg)](https://scan.coverity.com/projects/mzlib)

[![Github All Releases](https://img.shields.io/nuget/dt/mzlib)]()

![image](https://user-images.githubusercontent.com/16841846/113908189-df7a6e80-979b-11eb-9a2d-571a53e167ac.png)

NuGet packages are released here: https://www.nuget.org/packages/mzLib/

GitHub release tags are recoreded here: https://github.com/smith-chem-wisc/mzLib/releases

# Building

## Platforms

The `mzLib` package is AnyCPU. Nothing it ships binds to a native library, so
its assemblies are MSIL and run in any process architecture.

Everything x64-native lives in `mzLib.Readers.x64`: the Thermo, Bruker and
timsTOF readers, which P/Invoke x64-only libraries. That package is x64 and only
consumers who need those readers take the constraint on.

`mzLib.sln` maps every project to `Any CPU` except `Readers.x64` (native
readers) and `Test` (references `Readers.x64`), which build x64. The
configuration names are still `Debug|x64` / `Release|x64`, so `dotnet build` in
`mzLib/` behaves as before; only the per-project mappings differ. As a result,
AnyCPU projects output to `bin/Release` and the two x64 projects to
`bin/x64/Release` — the nuspecs pack from the matching paths.

Note that `<Platforms>x64</Platforms>` in a csproj is only IDE metadata and does
not set `$(Platform)`. The solution mapping is what decides, so change it there.

## Thermo libraries

The `Readers.x64` project depends on `ThermoFisher.CommonCore.*`, which Thermo
does not publish to nuget.org. Thermo distributes the packages as files in their
[RawFileReader](https://github.com/thermofisherlsms/RawFileReader) repository,
referenced here as a submodule at `ThirdParty/RawFileReader`. The `nuget.config`
at the repository root points a package source at it.

Clone with submodules:

```
git clone --recurse-submodules <repository-url>
```

If you have already cloned without them:

```
git submodule update --init
```

Restore cannot resolve `ThermoFisher.CommonCore.RawFileReader` until the
submodule is initialised.

Use of the Thermo libraries is subject to Thermo's own licence terms, which are
included in the RawFileReader repository.

## Versioning

`mzLib/Directory.Build.props` sets `VersionPrefix`, which is the version stamped
into every assembly. Release CI overrides it with the git tag via `/p:Version=`.

`AssemblyVersion` and `FileVersion` are derived from the numeric part of the
version, so a prerelease suffix never reaches them. A suffixed package still
ships assemblies stamped with a plain numeric version; the suffix appears only
in `AssemblyInformationalVersion`, alongside the commit SHA:

```
dotnet build -c Release
    Asm=1.0.580.0  File=1.0.580.0  Info=1.0.580+<sha>

dotnet build -c Release -p:VersionSuffix=preview.1
    Asm=1.0.580.0  File=1.0.580.0  Info=1.0.580-preview.1+<sha>
```

No prerelease suffix is committed. Supply one per build, so the repository stays
independent of any particular feed's naming.

## Packing

Both nuspecs take their version at pack time:

```
nuget pack mzLib.nuspec               -Version 1.0.580 -Properties Configuration=Release
nuget pack mzLib.Readers.x64.nuspec   -Version 1.0.580 -Properties Configuration=Release
```

`mzLib.Readers.x64.nuspec` uses the `$version$` token for both its own version
and its `mzLib` dependency, so the two cannot drift apart: pass a suffixed
version and the dependency follows it.

That dependency is written `[$version$]`, an exact-version range rather than
NuGet's default minimum. Readers.x64 is compiled against assemblies that ship
inside the mzLib package and registers itself into its reader registry, so a
mixed pair is not a supported combination. The bracket makes a mismatch fail at
restore instead of silently resolving to a newer mzLib.

`$version$` expands to the whole version string, prerelease suffix included, so
the two packages are released in lockstep: **pack and push both at the same
`-Version`, every time**. Re-releasing mzLib alone means re-releasing
Readers.x64 at the same new version too, even when nothing in it changed. That
version churn is deliberate — it is what makes a mismatched pair impossible to
publish.

Release builds are reproducible: `ContinuousIntegrationBuild` normalises embedded
source paths, so the same commit produces byte-for-byte identical assemblies
regardless of machine or checkout location.

# Usage
## Reading Spectra Files
To read Thermo or mzML files, use
```
ThermoStaticData staticThermo = ThermoStaticData.LoadAllStaticData(@"spectra.raw");
ThermoDynamicData dynamicThermo = ThermoDynamicData.InitiateDynamicConnection(@"spectra.raw")
Mzml mzmlFile = Mzml.LoadAllStaticData(@"spectra.mzML");
```
Both filetypes implement the same interface that has all of the necessary functionality to interact with spectra files:
```
IMsDataFile<IMsDataScan<IMzSpectrum<IMzPeak>>> thermoFile = new ThermoRawFile(@"spectra.RAW");
IMsDataFile<IMsDataScan<IMzSpectrum<IMzPeak>>> mzmlFile = new Mzml(@"spectra.mzML");
```
## Loading Databases From Online Sources
```
Loaders.LoadElements("elements.dat"); // void, loads elements into static PeriodicTable class 
IEnumerable<ModificationWithLocation> unimodMods = Loaders.LoadUnimod("unimod.dat");
IEnumerable<ModificationWithLocation> uniprotMods = Loaders.LoadUniprot("uniprot.dat");
```
## Reading Protein Database Files
To read .fasta, .xml, or .xml.gz files, use 
```
List<Protein> proteins = ProteinDbLoader.LoadProteinDb("proteins.xml", generateDecoys, allKnownModifications, IsContaminant, out unknownModifications);
```
The parameters are:
* ```bool generateDecoys``` True if wish to generate decoy proteins.
* ```IDictionary<string, IList<Modification>> allKnownModifications``` Dictionary of modifications with keys that correspond to modifications in the xml file.
* ```bool IsContaminant``` True if it is a contaminant database
* ```out Dictionary<string, Modification> unknownModifications``` An auxiliary output of modifications that were in the xml file but are not known.

## Reading Modification Files
To load modifications from ptmlist formatted files use
```
IEnumerable<ModificationWithLocation> ptms = PtmListLoader.ReadMods("ptms.txt")
```
# License
Code heavily borrowed from https://github.com/dbaileychess/CSMSL and distrubuted under the appropriate license, LGPL.

