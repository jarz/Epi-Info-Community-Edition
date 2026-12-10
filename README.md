# Epi-Info-Community-Edition

**Epi Info™ for Windows Download**
https://www.cdc.gov/epiinfo/pc.html

Epi Info™ is a public domain suite of interoperable software tools designed for the global community of public health practitioners and researchers. It provides for easy data entry form and database construction, a customized data entry experience, and data analyses with epidemiologic statistics, maps, and graphs for public health professionals who may lack an information technology background.  

The collection of software tools comprising Epi Info™ Desktop equips public health professionals with a wide range of capabilities. These include the ability to: 

- **Conduct Epidemiologic Analysis:** Transform data and perform many types of statistical analyses. Create 2x2 tables and matched-pair case-control studies. Use the new Visual Dashboard feature for regression analysis. Create informative charts using robust chart building capabilities. 

- **Create Forms and Enter Data:** Quickly create questionnaires and data entry forms. Epi Info Desktop will automatically create a database on the basis of a questionnaire designed in the Form Designer module or from an existing data dictionary. Users can enter new data, modify existing data, or search for records. 

- **Generate Maps:** Construct display-quality geographic maps showing data collected using Epi Info Desktop, or display data stored in a variety of other file formats and database systems. More readily identify clusters and trends. Incorporate additional layers to show how data points are related. 

- **Design Custom Solutions:** Leverage Epi Info Desktop’s application programming interface to create custom public health informatics solutions. 

- **Seamless Integration:** Forms and data can easily be shared between Epi Info Desktop and web/cloud products: Epi Info Web Survey, Epi Info Web Analysis and Visualization, and Epi Info Cloud Data Capture as well as with Android and iOS mobile applications. 

Epi Info™ covers the four major functions needed to mitigate a disease outbreak in real time. First, clinical and historical information must be collected from individuals in the affected area as accurately and quickly as possible. This requires an interview questionnaire to systematically collect the data while ensuring the highest possible quality; the Form Designer module supports this function. The Form Designer allows the user to drag and drop different data collection widgets—such as selection menus, check boxes, and text-entry fields—onto a canvas and associate the data collected with variables stored in a database. A system of "check codes" allows the Form Designer to perform logical or mathematical tests to validate the data and disable fields rendered inapplicable by previously entered data. The forms are flexible; new questions can be added during data collection, allowing epidemiologists to pursue new leads in the dynamic environment of a public health emergency. The Enter Data module supports data entry by using the questionnaires developed in Form Designer to prompt the subject and interviewer for specific data. The systematic collection of data makes it possible for the epidemiologist to analyze those data immediately, in contrast to the unstructured interview in which notes need to be collected and interpreted after the fact. 
 

There are two analytical modules in Epi Info™, Classic Analysis and the Visual Dashboard. These offer similar tools but differ in how they are configured and how results are presented. Visual Dashboard is the newest analysis module and has the most up-to-date and user-friendly interface. It allows the user to select standard statistical tests and specialized epidemiological tools from a menu and configure them using a graphical interface. Once the input data are defined, the tool's output, typically in the form of a graph or chart, is dropped onto a canvas. This process can be repeated with as many analyses as needed, turning the canvas into an analytical "dashboard" that is updated every time new data are entered into the system. 

The Map module complements the data collection and analytical modules by allowing the user to plot location data on geographic information system (GIS) base maps or shape files. The locations of individuals can be colored or filtered based on other data such as clinical presentation or risk factors.  Maps can be zoomed in and out and overlaid with demographic data and other reference content. The ability to rapidly create views on the distribution of cases in relation to other factors allows an intuitive exploration of data that can then be used to propose testable hypotheses, shaving weeks or months off the hunt for the source of the outbreak.  This savings of time and effort can not only reduce the financial cost of mitigation efforts, but it can also reduce morbidity and mortality. 

## Package management

The analysis interpreter, REDCap, Office, SQLite and MongoDB data adapters,
and both standalone test projects use PackageReference, managed by
[Directory.Packages.props](Directory.Packages.props), and track their
[interpreter](Epi.Core.Interpreter/packages.lock.json) and
[REDCap](Epi.Data.REDCap/packages.lock.json),
[Office](Epi.Data.Office/packages.lock.json) and
[SQLite](Epi.Data.SQLite/packages.lock.json) and
[MongoDB](Epi.Data.MongoDB/packages.lock.json) and
[test project](Epi.UnitTests/packages.lock.json) and
[standalone map test](Tests/packages.lock.json) restore locks. They still target
.NET Framework 4.8. CI uses locked restore; update central versions and lock
files together when intentionally upgrading a dependency. The standalone map
test overrides the central MSTest version to retain its existing 1.1.18
dependencies; `Epi.UnitTests` uses 2.2.10. Their adapters are copied into
test output rather than loaded from the old packages directory. REDCap's former
`RedcapAPI` 1.1.0 package contained only a netstandard2.1 library that the
net48 project did not reference; the adapter already compiles its own REDCap
source. The migration omits that incompatible, unused package, retaining its
actually referenced dependency versions. Classic web projects in other
repositories remain on `packages.config` pending compatibility checks.
The [NuGet configuration](NuGet.Config) keeps any legacy `packages.config`
restores in the repository's ignored `packages` directory. PackageReference
uses NuGet's global package cache, or `NUGET_PACKAGES` when explicitly set.

## Validation

CI builds the solution and runs the unit tests, the statistical fixture
verifiers, the executable binding-redirect and SQLite x86 smoke checks, the
REDCap loopback adapter test, and the MongoDB cleanup test. The local numerical
and unit baselines, the PERMANENT-variable probe and the opt-in MongoDB
round trip live in [eng](eng); see [Desktop validation](docs/Validation.md).

## Replacing the form-import workbook provider

Excel form import uses `IFormTemplateWorkbookReader` and `IFormTemplateWorkbook`
in `Epi.Windows.MakeView/Excel`. The default `ExcelInteropWorkbookReader` still
requires Windows and Microsoft Excel; it owns and releases the Excel COM objects.
An alternative provider can be supplied to
`ProjectFromExcelDialog(string selectedExcel, IFormTemplateWorkbookReader workbookReader)`
without changing form parsing or XML generation.

Providers expose one-based cells from the first sheet as **displayed text** (so
formatted values such as `00123` survive). `RowCount` includes the header row;
the existing format assumes that the form starts at A1. Named dropdown sheets
return nonempty, unformatted values from their first used column in row order.
Missing sheets and unreadable workbooks must throw rather than return empty data.
Open failures are reported through the standard exception dialog, rather than
assuming every provider error means Microsoft Excel is missing.
The dialog disposes the opened workbook on success or failure.
`FormTemplateReader` converts this contract to the existing `Card` model without
referencing Excel or UI types; its focused tests are in
`Epi.UnitTests/FormMetadata/FormTemplateReaderTests.cs`.

This is an incremental dependency boundary, not an OSS provider replacement.

## Chart rendering boundaries

The column and line chart gadgets accept `IColumnChartRenderer` and
`ILineChartRenderer`, respectively, through constructor injection. Set the
corresponding `DashboardControl.ColumnChartRenderer` and `LineChartRenderer`
properties before creating, cloning, or loading gadgets to use alternatives
in the dashboard. Renderers receive vendor-neutral options and computed data
points, and return a WPF element
implementing `IRenderedChart` for exports and clipboard actions. The default
adapters remain ComponentArt and map legacy parameters by enum name; existing
canvas serialization stays unchanged. Alternative renderers must report
unsupported settings rather than silently dropping them. Other chart types and
mapping are not yet migrated.

## Windows build and warning checks

The supported desktop CI build uses `Release|x86`. Restore dependencies and build
the solution and unit-test project with the same warning check used by CI:

```powershell
nuget restore "Epi Info 7.sln" -NonInteractive
nuget restore Epi.UnitTests\Epi.UnitTests.csproj -NonInteractive
msbuild "Epi Info 7.sln" /m /nologo /v:minimal /warnaserror:CS0168,CS0162,CS0252,CS0472,CS0109,CS0108,CS0114,CS0219,BC42104,BC42105,BC42107,BC42109,BC42353,BC42020,BC42099 /p:Configuration=Release /p:Platform=x86
msbuild Epi.UnitTests/Epi.UnitTests.csproj /m /nologo /v:minimal /warnaserror:CS0168,CS0162,CS0252,CS0472,CS0109,CS0108,CS0114,CS0219,BC42104,BC42105,BC42107,BC42109,BC42353,BC42020,BC42099 /p:Configuration=Release /p:Platform=x86
```

`CS0168` (declared variables that are never used), `CS0162` (unreachable
code), `CS0252` (possible unintended reference comparison), `CS0472`
(comparison with an impossible value), `CS0109` (unnecessary `new` modifier),
`CS0108` (member hides an inherited member), `CS0114` (member hides a
virtual inherited member), `CS0219` (assigned local is never used), and
`BC42104` (local used before assignment), `BC42105` (function return not
assigned on every path), `BC42107` (property return not assigned on every
path), `BC42109` (structure used before assignment), `BC42353` (function return
not assigned on every path), `BC42020` (implicit `Object` local), and `BC42099`
(unused local constant) are
treated as errors in both CI builds. Other existing compiler and MSBuild
warnings remain visible; their cleanup and broader warning gates are still
outstanding.

The last fully validated clean `Release|x86` solution rebuild, before the
latest focused warning fixes, reported 459 warning-log lines; this includes
repeated WPF diagnostics from temporary and primary builds.
The breakdown is
`BC40000` (18), `CS0067` (211), `CS0414` (22), `CS0612` (12),
`CS0618` (77), `CS0649` (15), `MSB3305` (101), and `MSB3884` (3). These
warnings have not been blanket-suppressed: obsolete compatibility APIs,
potentially public events, serialized data fields, UI state, external COM
type-library conversions, and missing legacy rulesets require individual
review. Stale, unassigned logistic-regression result fields were removed from
the Kaplan-Meier and Cox proportional-hazards paths; those controls use their
survival-analysis result arrays. The unused `GuiMediator` dirty flag,
unread record-permission flags, and dead test-result fields were also removed.
`Epi.UnitTests` builds for x86 and reports 67 passed, 3 skipped, with no
test-project compiler warnings; rebuilding its dependencies still reports the
missing legacy ruleset warning.
Subsequent isolated dashboard and REDCap Release builds removed six obsolete
dashboard-parameter warning lines and all seven never-assigned-field warnings
from the REDCap JSON message model. A before/after Newtonsoft probe confirmed
that each payload member, including `ResponseQA`, still deserializes. A full
solution rebuild has not yet verified the new aggregate warning count.
`Tests` compiles with no warnings when its project references are prebuilt;
rebuilding its dependency graph as `Release|AnyCPU` reports 3,128 warning-log
lines, mostly XML-documentation warnings in referenced projects. That legacy
map test remains ignored because a failed map load can open a modal dialog and
the test has no success assertion. The wider solution
matrix remains unvalidated; the Silverlight 5 client cannot build without its
missing targets, and the installer project requires unavailable Visual Studio
installer tooling.

For `Epi.Core` alone, an isolated `Debug|AnyCPU` rebuild using a prebuilt
Debug plugin dependency produced one warning (`CS0067` for the public
`ConfigurationUpdated` event), down from 160 warning-log lines when normal
warning level 4 was first enabled. This probe does not validate the full
Debug solution or its dependency graph. Other project configurations still
have warning level 0 and need separate review.
Isolated `Debug|AnyCPU` rebuilds of the Enter check-code engine and menu
command plugin also pass with level 4 enabled and prebuilt dependencies. Both
report a missing `AllRules.ruleset` (`MSB3884`); the menu plugin additionally
reports an unassigned field in an incomplete parser rule (`CS0649`).
The legacy `Tests` project also passes an isolated `Debug|AnyCPU` rebuild
with level 4 enabled and prebuilt `EpiDashboard` output, with no compiler
diagnostics in the project probe.
`Epi.Analysis.Statistics` also passes an isolated `Debug|AnyCPU` rebuild with
level 4 enabled and prebuilt Debug dependencies, with no compiler diagnostics
in the project probe.
`Epi.Data.SqlServer` also passes an isolated `Debug|AnyCPU` rebuild with level
4 enabled. XML documentation mismatches in `SqlDatabase` and `SqlDBFactory`
were corrected; the only remaining project diagnostic is the missing
`AllRules.ruleset` (`MSB3884`).
Isolated `Debug|AnyCPU` rebuilds of the PostgreSQL and SQLite providers also
pass with level 4 enabled and prebuilt Debug dependencies. PostgreSQL reports
no warnings in the probe; SQLite reports the missing `AllRules.ruleset` and
retains its existing `CS1591` documentation-warning exclusion.

The remaining diagnostics are retained for specific reasons: `BC40000` is
from legacy Visual Basic compatibility layout calls whose output has not been
verified against replacements; `CS0067` and `CS0414` cover compatibility
events, callbacks, and access state that may be externally observed;
`CS0612` and `CS0618` cover legacy dashboard and data APIs that need targeted
migration; `CS0649` includes provider response/certificate state and an
incomplete legacy rule; `MSB3305` comes from Windows Portable Device COM
type-library signatures that the importer cannot marshal directly; and
`MSB3884` comes from three projects referencing a Visual Studio 2010 ruleset
not installed with the current toolchain. These warnings remain visible
rather than being suppressed.
