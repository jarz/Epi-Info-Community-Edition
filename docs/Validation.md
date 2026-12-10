# Desktop validation

Hosted CI ([build.yml](../.github/workflows/build.yml)) builds the solution, runs
the full `Epi.UnitTests` project, runs the Python fixture-verifier regressions
and all four independent fixture verifiers, verifies binding redirects for all
14 desktop executables, runs SQLite x86 native interop and REDCap loopback
record/metadata tests, and runs the mocked disposable MongoDB cleanup test.
The MSBuild/VSTest baselines, PERMANENT-variable probe and live MongoDB round
trip below are local checks; the MongoDB round trip needs an authorized,
disposable server and is intentionally not run by CI.

All commands run from the repository root. Generated tools, logs and binaries
go to the ignored `artifacts\` directory.

## Prerequisites

Install Visual Studio Build Tools with the managed desktop and test-tools
workloads, the .NET Framework 4.8 targeting pack, and Python 3.8 or later.
Then prepare the pinned NuGet CLI and the locked legacy .NET Framework
reference assemblies:

```powershell
.\eng\Initialize-DesktopValidation.ps1
```

This downloads NuGet 6.14.0 to `artifacts\scratch\nuget.exe`, requires a valid
Microsoft Authenticode signature, and restores the
`Microsoft.NETFramework.ReferenceAssemblies` net40, net45, net451, net452,
net46 and net461 packages in locked mode from
[the bootstrap project](../eng/framework-reference-bootstrap/Bootstrap.csproj)
into `artifacts\scratch\framework-packages`. The baselines import them through
[LegacyFrameworkReferences.targets](../eng/LegacyFrameworkReferences.targets).

## Numerical baseline

The focused numerical baseline restores the Desktop solution and test packages,
builds `Epi.UnitTests` against the current source projects, and runs the
5,000-row binomial fixture, 100 2x2 reference tables, 100 linear-regression
cases, and 100 logistic-regression cases under MSTest:

```powershell
.\eng\Invoke-DesktopNumericalBaseline.ps1
```

The runner writes timestamped restore/build/VSTest logs, a TRX file, and a JSON
summary under `artifacts\tests\Desktop\`. The numerical tests read fixtures
directly and do not require the dashboard loader, Jet, or legacy configuration.
Existing numeric tolerances are preserved, including the binomial
upper-confidence-limit tolerance of one.

## Independent fixture verifiers

Independently verify all six binomial probability columns and both
confidence-limit columns with Python's standard library:

```powershell
python .\eng\tests\Verify-DesktopBinomialFixture.py
```

This calculates binomial masses and inclusive/exclusive tails with exact integer
arithmetic, and checks the fixture's doubled-smaller-inclusive-tail convention
within 0.000000000051. It also checks the Clopper-Pearson 95% limits, scaled by
the number of trials and rounded to the nearest integer (ties to even), using
exact binomial-tail inequalities at the rounding boundaries. It does not verify
the other numerical fixtures.

Independently check the linear-regression fixtures:

```powershell
python .\eng\tests\Verify-DesktopLinearFixture.py
```

For each of 100 input datasets, this solves the ordinary least-squares normal
equations with exact rational arithmetic and checks coefficients, standard
errors, variable F statistics and core ANOVA statistics within half the last
printed decimal unit. Squared standard errors are checked without approximating
square roots. It also checks p-values and t confidence limits using the
[NIST F-distribution relationship](https://www.itl.nist.gov/div898/handbook/eda/section3/eda3665.htm)
and [DLMF incomplete-beta expansion](https://dlmf.nist.gov/8.17.E8) in floating
point, allowing 0.51 of the last printed decimal unit for numerical error.

Independently check the 2x2 fixture:

```powershell
python .\eng\tests\Verify-DesktopTwoByTwoFixture.py
```

This reconstructs 100 tables and checks all 16 statistics per table. Pearson,
Mantel and Yates statistics, odds/risk ratios, and Fisher probabilities use
exact integer or rational arithmetic; chi-square p-values and Wald limits use
standard-library floating point. The one-sided Fisher value is the smaller
inclusive tail, and the two-sided value sums tables whose probability is no
greater than the observed table's. Conditional Fisher odds-ratio confidence
limits are checked with exact noncentral-hypergeometric tail inequalities within
0.000000001. Other values are checked within 0.000000000051, except Fisher
probabilities within 0.0000000005.

Independently check the logistic-regression fixtures with
`python .\eng\tests\Verify-DesktopLogisticFixture.py`. It fits 100 datasets
using Newton's method in floating point and checks 1,800 coefficient,
Wald-statistic, p-value, odds-ratio and 95% confidence-limit values within 0.002
absolute error. The observed maximum difference is approximately 0.001743; the
historical reference values are not all rounded to the converged estimates. The
Desktop logistic baseline also checks all 300 fixture Wald statistics against
the square of the product's Z scores.

Run focused verifier regressions with
`python .\eng\tests\Test-DesktopFixtureVerifiers.py`.

The fixture provenance remains unknown; these verifiers establish internal
consistency with independent calculations, not the fixtures' original source.

## Unit baseline

The broader unit baseline runs those four numerical methods plus six synthetic
optimizer/logistic/Cox tests, a Cox no-graph regression test, three statistics
boundary/date tests, 23 check-code/form-metadata tests, 16 in-memory
form-template reader cases, eight chart-renderer option-adapter tests and three
MongoDB date tests: **64 tests total**.

```powershell
.\eng\Invoke-DesktopUnitBaseline.ps1
```

Add `-IncludeRowFilterTests` to require both legacy row-filter constructor
tests, for **66 tests total**. They exercise typed parameter construction, SQL
preservation and null rejection. Add `-SkipBuild` to rerun tests against the
existing `artifacts\bin\DesktopTests\Release` output.

The synthetic numerical tests check ordinary logistic regression, matched strata
with one case and one or two controls, and a Cox model against independently
derived likelihoods. They also check that the optimizer retains consistent
results for a small non-improving step and rejects a near-singular final
information matrix. A separate Cox regression checks that null, empty and
whitespace graph lists clear previous plot state in both input paths, that
nonempty lists are retained, and that no-graph execution produces results. It
checks state before execution so a regression cannot open the legacy plot
dialog; graph rendering itself is not tested. The historical matched-logistic
fixture test remains skipped because its expected-result CSVs are missing.

The check-code tests parse documented Epi Info 7 User Guide (chapter 13)
examples and every check-code block in the checked-in templates with the
compiled Enter grammar, assert grammar-grounded rejections, and run documented
examples through the real Enter interpreter with a recording host. They also
test date literals and date-field comparisons under fixed en-US and en-GB
cultures, and a GLOBAL variable shared across synthetic parent/child interpreter
scopes. The form-metadata tests compare a new project document with the
checked-in XML `.prj` samples and check that the checked-in templates satisfy
the MakeView template loader. The form-template reader tests use an in-memory
workbook; the chart-adapter tests round-trip supported renderer settings and
reject invalid enum values without creating UI controls. The MongoDB date tests
read in-memory BSON documents through the `Epi.Data.MongoDB` wrapper in fixed
time zones, so they need no server and still detect the date shift on a UTC
machine.

These tests need no Jet/ACE, UI, MongoDB server or machine configuration. The
runner fails on zero discovery, any failure, a missing required test or class,
unexpected selected-test totals, or a chart/reader/selected row-filter class
count change. PERMANENT storage and full `.prj` loads are not part of this
baseline.

## PERMANENT-variable probe

After the unit baseline has built the test assembly, run:

```powershell
.\eng\Invoke-DesktopPermanentVariableProbe.ps1
```

It compiles [an x86 probe](../eng/probes/DesktopPermanentVariables/Program.cs)
with the Desktop test output and recording host, creates an empty synthetic
configuration in a fresh temporary directory, and checks definition,
persistence, interpreter reload, read, update and case-insensitive `UNDEFINE`.
It also verifies that a failed persisted deletion reports an error without
removing the in-memory variable. The
[Epi Info 7 User Guide](https://stacks.cdc.gov/view/cdc/40256) describes
PERMANENT values as retained until reassigned or undefined. The probe verifies
the active configuration path before and after the operations and removes the
staged files on success or failure. It does not use or change an existing
application configuration, and it is not an interactive UI or production-data
test.

## Provider and binding smoke checks

After building the desktop solution in `Release|x86`, these checks use the
actual `build\Release` assemblies and executable configs:

```powershell
.\eng\tests\Test-DesktopBindingRedirects.ps1
.\eng\tests\Test-RedcapProvider.ps1
```

The binding check runs the .NET Framework assembly binder with each executable's
config and verifies that every configured redirect resolves to its target
version. It also opens an in-memory SQLite database through the shipped x86
native interop. The REDCap check uses a loopback HTTP mock to exercise the
adapter's record and metadata requests and its integer, date, number and
checkbox conversions. Neither test contacts an external service. The live
MongoDB round trip remains a separate opt-in check because it needs a real,
disposable server.

## MongoDB round trip

The MongoDB round trip is opt-in and requires an **authorized, disposable**
server. It uses the Release|x86 application folder, `build\Release` by default:

```powershell
.\eng\Invoke-DesktopMongoRoundTrip.ps1 -BuildOnly
.\eng\Invoke-DesktopMongoRoundTrip.ps1 -ConnectionString '<uri>' -ConfirmDisposableServer
# Or start a throwaway local container, run the probe and remove the container:
.\eng\Invoke-DisposableMongoRoundTrip.ps1 -Image mongo:8.0 [-DesktopBinDirectory <app folder>]
# Optionally exercise the legacy Dashboard ExportControl against that container:
.\eng\Invoke-DisposableMongoRoundTrip.ps1 -Image mongo:8.0 -VerifyLegacyExportControl
```

[The probe](../eng/probes/MongoRoundTrip/Program.cs) runs as x86 under the
`EpiInfo.exe.config` binding redirects and checks the MongoDB.Driver/Bson,
Snappier, SharpCompress and ZstdSharp runtime versions. It has no default
server, passes the URI via a process-only environment variable, redacts
credentials, creates only an `epiinfo_roundtrip_<guid>` database, refuses an
existing name and drops only that database. It round-trips synthetic documents
with no compression, snappy, zlib and zstd, treats compression as proven only
when the server's compression counters increase, and exercises the
`Epi.Data.MongoDB` adapter: bulk-write visibility, cancellation,
duplicate-key propagation, rejection of unacknowledged writes, collection
deletion, synchronous creation and replacement. It also verifies a complete URI
and property-built settings with reserved characters in credentials. Results go
to `artifacts\tests\DesktopMongo\`.

The same probe invokes the Dashboard MongoDB export operation to verify that
Append retains existing documents and Replace removes them, including a
collection whose name itself resembles a SQL selector. An export already
cancelled before it starts preserves the destination, and unacknowledged
deletion is rejected. Collection-listing failures propagate rather than becoming
null-reference errors. These checks cover the operation, not the interactive
radio buttons or confirmation dialog. Replacement is not atomic: cancellation or
failure after deletion can leave partial data.

The optional `-VerifyLegacyExportControl` switch also constructs the legacy WPF
control and invokes its worker with synthetic data. It requires
`Configuration\EpiInfo.Config.xml` in the selected Desktop application folder
and loads that configuration; use a synthetic build configuration, not a
production one. It verifies source and field-preparation errors, cancellation,
wide-table collisions, normal and empty replacements, and wide exports. The
probe does not exercise interactive UI.

`Invoke-DisposableMongoRoundTrip.ps1` requires a running Docker engine. It
starts the image with authentication and all three network compressors enabled,
tmpfs data directories, a loopback-only port and a generated password passed
only through the process environment. It fails unless an unauthenticated command
is rejected. Cleanup removes only the container ID returned by successful
creation and reports an error if removal cannot be verified; if creation does
not return a usable ID, inspect the named container manually. Failure-path
coverage is in `eng\tests\Test-DisposableMongoCleanup.ps1`, which replaces
Docker with an in-process mock and runs in CI. MongoDB 4.4 is the supported
minimum, matching driver 3.14.1; see the
[server policy](https://github.com/jarz/Epi-Info-Workspace/blob/main/PRIORITIES.md).
This does not validate production deployment or UI export workflows.

## Scope

These are focused checks, not certification of the entire legacy test project.
Other tests still depend on dashboard/data-loading behavior, Jet and legacy
configuration paths. Historical run evidence for these checks is recorded in the
[workspace punch list](https://github.com/jarz/Epi-Info-Workspace/blob/main/PUNCHLIST.md).
