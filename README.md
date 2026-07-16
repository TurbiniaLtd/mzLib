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

