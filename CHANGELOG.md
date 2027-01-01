# Changelog

## [Unreleased Changes]

### Merged Pull Requests
- Qualify colliding transport parameter types ([#1528](https://github.com/christianhelle/refitter/pull/1528)) ([@christianhelle](https://github.com/christianhelle/))
- Seal deepObject query contract types ([#1534](https://github.com/christianhelle/refitter/pull/1534)) ([@christianhelle](https://github.com/christianhelle/))
- Enforce unevaluatedItems false on request arrays ([#1531](https://github.com/christianhelle/refitter/pull/1531)) ([@christianhelle](https://github.com/christianhelle/))
- Preserve false boolean items constraint ([#1529](https://github.com/christianhelle/refitter/pull/1529)) ([@christianhelle](https://github.com/christianhelle/))
- Handle boolean item schemas before normalization ([#1530](https://github.com/christianhelle/refitter/pull/1530)) ([@christianhelle](https://github.com/christianhelle/))
- Seal URL-encoded request contract types ([#1526](https://github.com/christianhelle/refitter/pull/1526)) ([@christianhelle](https://github.com/christianhelle/))
- Pin third-party workflow actions to commit hashes ([#1533](https://github.com/christianhelle/refitter/pull/1533)) ([@christianhelle](https://github.com/christianhelle/))
- Read Codecov token from repository secrets ([#1532](https://github.com/christianhelle/refitter/pull/1532)) ([@christianhelle](https://github.com/christianhelle/))
- Map file parameters from schema type instead of name ([#1527](https://github.com/christianhelle/refitter/pull/1527)) ([@christianhelle](https://github.com/christianhelle/))
- Strip formatting characters from generated identifiers ([#1521](https://github.com/christianhelle/refitter/pull/1521)) ([@christianhelle](https://github.com/christianhelle/))
- Enforce unevaluatedProperties false on generated DTOs ([#1525](https://github.com/christianhelle/refitter/pull/1525)) ([@christianhelle](https://github.com/christianhelle/))
- Promote constrained inline object schemas to named types ([#1519](https://github.com/christianhelle/refitter/pull/1519)) ([@christianhelle](https://github.com/christianhelle/))
- Reject unmapped runtime subtypes in polymorphic serializer ([#1523](https://github.com/christianhelle/refitter/pull/1523)) ([@christianhelle](https://github.com/christianhelle/))
- Seal generated multipart form object types ([#1522](https://github.com/christianhelle/refitter/pull/1522)) ([@christianhelle](https://github.com/christianhelle/))
- Handle nullable type flags in multipart scalar mapping ([#1520](https://github.com/christianhelle/refitter/pull/1520)) ([@christianhelle](https://github.com/christianhelle/))
- Reject object path parameters ([#1524](https://github.com/christianhelle/refitter/pull/1524)) ([@christianhelle](https://github.com/christianhelle/))
- Prevent operation ID collisions from rebinding generated method names ([#1515](https://github.com/christianhelle/refitter/pull/1515)) ([@christianhelle](https://github.com/christianhelle/))
- Return Stream instead of HttpResponseMessage for binary responses ([#1517](https://github.com/christianhelle/refitter/pull/1517)) ([@christianhelle](https://github.com/christianhelle/))
- Update constrained body test for non-partial contracts ([#1518](https://github.com/christianhelle/refitter/pull/1518)) ([@christianhelle](https://github.com/christianhelle/))
- Reject sanitized tag collisions when merging OpenAPI documents ([#1514](https://github.com/christianhelle/refitter/pull/1514)) ([@christianhelle](https://github.com/christianhelle/))
- Stop emitting partial on generated contract types ([#1513](https://github.com/christianhelle/refitter/pull/1513)) ([@christianhelle](https://github.com/christianhelle/))
- Isolate generated serializer context from consumer partial types ([#1512](https://github.com/christianhelle/refitter/pull/1512)) ([@christianhelle](https://github.com/christianhelle/))
- Qualify colliding response DTO names without contracts ([#1511](https://github.com/christianhelle/refitter/pull/1511)) ([@christianhelle](https://github.com/christianhelle/))
- Harden generated polymorphic discriminator resolution ([#1510](https://github.com/christianhelle/refitter/pull/1510)) ([@christianhelle](https://github.com/christianhelle/))
- Prevent constrained inline request bodies from widening to object ([#1509](https://github.com/christianhelle/refitter/pull/1509)) ([@christianhelle](https://github.com/christianhelle/))
- Sanitize parser errors before reporting them ([#1508](https://github.com/christianhelle/refitter/pull/1508)) ([@christianhelle](https://github.com/christianhelle/))
- Ignore alternative security requirements when generating header parameters ([#1507](https://github.com/christianhelle/refitter/pull/1507)) ([@christianhelle](https://github.com/christianhelle/))
- Redact whitespace in URL user-info credentials ([#1506](https://github.com/christianhelle/refitter/pull/1506)) ([@christianhelle](https://github.com/christianhelle/))
- Remove obsolete attributes using the syntax tree ([#1504](https://github.com/christianhelle/refitter/pull/1504)) ([@christianhelle](https://github.com/christianhelle/))
- Bump System.Text.Json to 10.0.16, 11.0.1 ([#1489](https://github.com/christianhelle/refitter/pull/1489)) (@dependabot[bot])
- Honor readOnly and writeOnly direction on shared DTO properties ([#1499](https://github.com/christianhelle/refitter/pull/1499)) ([@christianhelle](https://github.com/christianhelle/))
- Reject redirects to another host while downloading remote documents ([#1493](https://github.com/christianhelle/refitter/pull/1493)) ([@christianhelle](https://github.com/christianhelle/))
- Reject external references while cloning a filtered document ([#1498](https://github.com/christianhelle/refitter/pull/1498)) ([@christianhelle](https://github.com/christianhelle/))
- Reject root OpenAPI documents below a linked parent directory ([#1495](https://github.com/christianhelle/refitter/pull/1495)) ([@christianhelle](https://github.com/christianhelle/))
- Check every existing ancestor of an output path outside the working directory ([#1496](https://github.com/christianhelle/refitter/pull/1496)) ([@christianhelle](https://github.com/christianhelle/))
- Preserve explicit empty operation security when filtering documents ([#1497](https://github.com/christianhelle/refitter/pull/1497)) ([@christianhelle](https://github.com/christianhelle/))
- Disable additional properties on composed inline schemas ([#1492](https://github.com/christianhelle/refitter/pull/1492)) ([@christianhelle](https://github.com/christianhelle/))
- Escape Markdown in generated XML documentation ([#1491](https://github.com/christianhelle/refitter/pull/1491)) ([@christianhelle](https://github.com/christianhelle/))
- Bump YamlDotNet to patched 18.1.2 ([#1494](https://github.com/christianhelle/refitter/pull/1494)) ([@christianhelle](https://github.com/christianhelle/))
- Update dotnet monorepo ([#1470](https://github.com/christianhelle/refitter/pull/1470)) (@renovate[bot])
- Add Refit 18 support ([#1488](https://github.com/christianhelle/refitter/pull/1488)) ([@christianhelle](https://github.com/christianhelle/))
- Judge route parameter emptiness from the schema ([#1486](https://github.com/christianhelle/refitter/pull/1486)) ([@christianhelle](https://github.com/christianhelle/))
- Reject a catch-all parameter in the first route segment ([#1485](https://github.com/christianhelle/refitter/pull/1485)) ([@christianhelle](https://github.com/christianhelle/))
- Pin the input directory identity for the whole document read ([#1484](https://github.com/christianhelle/refitter/pull/1484)) ([@christianhelle](https://github.com/christianhelle/))
- Neutralize TeamCity service messages in console output ([#1483](https://github.com/christianhelle/refitter/pull/1483)) ([@christianhelle](https://github.com/christianhelle/))
- Keep generated methods off System.Object and IDisposable member names ([#1482](https://github.com/christianhelle/refitter/pull/1482)) ([@christianhelle](https://github.com/christianhelle/))
- Do not generate routing and framing header parameters ([#1481](https://github.com/christianhelle/refitter/pull/1481)) ([@christianhelle](https://github.com/christianhelle/))
- Stop flaking on the redirect test server accept race ([#1487](https://github.com/christianhelle/refitter/pull/1487)) ([@christianhelle](https://github.com/christianhelle/))
- Reject remote root redirects to private network destinations ([#1472](https://github.com/christianhelle/refitter/pull/1472)) ([@christianhelle](https://github.com/christianhelle/))
- Identify the settings file instead of echoing its contents in REFITTER005 ([#1475](https://github.com/christianhelle/refitter/pull/1475)) ([@christianhelle](https://github.com/christianhelle/))
- Redact credential-bearing query parameters from URLs ([#1474](https://github.com/christianhelle/refitter/pull/1474)) ([@christianhelle](https://github.com/christianhelle/))
- Verify the opened root document instead of its path ([#1473](https://github.com/christianhelle/refitter/pull/1473)) ([@christianhelle](https://github.com/christianhelle/))
- Bump System.Text.Json to patched versions ([#1476](https://github.com/christianhelle/refitter/pull/1476)) ([@christianhelle](https://github.com/christianhelle/))
- Potential fix for code scanning alert no. 193: Workflow does not contain permissions ([#1469](https://github.com/christianhelle/refitter/pull/1469)) ([@christianhelle](https://github.com/christianhelle/))


## [2.4.5](https://github.com/christianhelle/refitter/releases/tag/2.4.5) (2026-12-03)

### Merged Pull Requests
- Bump actions/checkout from 4 to 7 ([#1467](https://github.com/christianhelle/refitter/pull/1467)) (@dependabot[bot])
- docs: add rexpository as a contributor for security ([#1464](https://github.com/christianhelle/refitter/pull/1464)) (@allcontributors[bot])
- docs: add garbleartistry as a contributor for security ([#1463](https://github.com/christianhelle/refitter/pull/1463)) (@allcontributors[bot])

### Features
- Fix SonarCloud security issues in Copilot workflow ([#1468](https://github.com/christianhelle/refitter/pull/1468)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for Refit 17.1.0 ([#1459](https://github.com/christianhelle/refitter/pull/1459)) ([@christianhelle](https://github.com/christianhelle/))

### Security Vulnerability Fixes
- GHSA-5fp8-rj9f-m86r: Reject routes that become network paths when a leading path parameter is empty ([#1465](https://github.com/christianhelle/refitter/pull/1465)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-h355-g483-xc92: Verify the opened path of local $ref files ([#1462](https://github.com/christianhelle/refitter/pull/1462)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-jv35-h3j3-x255: Redact URL credentials from error output ([#1461](https://github.com/christianhelle/refitter/pull/1461)) ([@christianhelle](https://github.com/christianhelle/))


## [2.4.4](https://github.com/christianhelle/refitter/releases/tag/2.4.4) (2026-11-27)

### Security Vulnerability Fixes
- GHSA-7m49-74q2-hxc9: Reject symbolic link as the input OpenAPI document ([#1457](https://github.com/christianhelle/refitter/pull/1457)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-4j78-2jpc-xg6w: Neutralize OpenAPI text in console and build output ([#1458](https://github.com/christianhelle/refitter/pull/1458)) ([@christianhelle](https://github.com/christianhelle/))


## [2.4.3](https://github.com/christianhelle/refitter/releases/tag/2.4.3) (2026-11-24)

### Merged Pull Requests
- docs: add lanjianchun as a contributor for security ([#1455](https://github.com/christianhelle/refitter/pull/1455)) (@allcontributors[bot])
- docs: add glyphanchor as a contributor for security ([#1454](https://github.com/christianhelle/refitter/pull/1454)) (@allcontributors[bot])
- docs: add garnetarc as a contributor for security ([#1453](https://github.com/christianhelle/refitter/pull/1453)) (@allcontributors[bot])
- docs: add glenaster as a contributor for security ([#1452](https://github.com/christianhelle/refitter/pull/1452)) (@allcontributors[bot])
- docs: add swinshu1 as a contributor for security ([#1451](https://github.com/christianhelle/refitter/pull/1451)) (@allcontributors[bot])
- docs: add greenwicharbitrage as a contributor for security ([#1450](https://github.com/christianhelle/refitter/pull/1450)) (@allcontributors[bot])
- docs: add grapealbacore as a contributor for security ([#1449](https://github.com/christianhelle/refitter/pull/1449)) (@allcontributors[bot])
- Update dependency Microsoft.Extensions.Http.Resilience to 11.0.1 ([#1387](https://github.com/christianhelle/refitter/pull/1387)) (@renovate[bot])
- Update dependency Microsoft.OpenApi to 3.11.1 ([#1447](https://github.com/christianhelle/refitter/pull/1447)) (@renovate[bot])

### Features
- Replace OasReader with Microsoft.OpenApi and read documents once per run ([#1446](https://github.com/christianhelle/refitter/pull/1446)) ([@christianhelle](https://github.com/christianhelle/))
- Read each OpenAPI file once into a document set ([#1445](https://github.com/christianhelle/refitter/pull/1445)) ([@christianhelle](https://github.com/christianhelle/))
- Collapse the document loader and cap remote root downloads ([#1444](https://github.com/christianhelle/refitter/pull/1444)) ([@christianhelle](https://github.com/christianhelle/))

### Security Vulnerability Fixes
- GHSA-ch7x-rc9g-rhjc: Check the YAML reading of JSON-with-comments documents in the reference guard ([#1443](https://github.com/christianhelle/refitter/pull/1443)) ([@christianhelle](https://github.com/christianhelle/))


## [2.4.2](https://github.com/christianhelle/refitter/releases/tag/2.4.2) (2026-11-22)

### Bug Fixes
- Load OpenAPI 3.1 array schemas with boolean items ([#1440](https://github.com/christianhelle/refitter/pull/1440)) ([@christianhelle](https://github.com/christianhelle/))
- Drop integer defaults that do not fit the property type ([#1438](https://github.com/christianhelle/refitter/pull/1438)) ([@christianhelle](https://github.com/christianhelle/))
- Load documents whose callbacks reference components/callbacks ([#1439](https://github.com/christianhelle/refitter/pull/1439)) ([@christianhelle](https://github.com/christianhelle/))
- Keep enum properties nullable so native record constructors compile ([#1441](https://github.com/christianhelle/refitter/pull/1441)) ([@christianhelle](https://github.com/christianhelle/))
- Drop enum defaults that are not an enum member ([#1434](https://github.com/christianhelle/refitter/pull/1434)) ([@christianhelle](https://github.com/christianhelle/))
- Tolerate unknown collectionFormat and report document load errors ([#1436](https://github.com/christianhelle/refitter/pull/1436)) ([@christianhelle](https://github.com/christianhelle/))
- Strip XML-invalid control characters from descriptions ([#1433](https://github.com/christianhelle/refitter/pull/1433)) ([@christianhelle](https://github.com/christianhelle/))
- Rename record constructors when applying ContractTypeSuffix ([#1437](https://github.com/christianhelle/refitter/pull/1437)) ([@christianhelle](https://github.com/christianhelle/))
- Emit Content-Type header for referenced request bodies ([#1435](https://github.com/christianhelle/refitter/pull/1435)) ([@christianhelle](https://github.com/christianhelle/))

### Security Vulnerability Fixes
- GHSA-r2hq-86ch-hf3x: Escape response status keys in generated XML documentation ([#1442](https://github.com/christianhelle/refitter/pull/1442)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- OpenAPI 3.1 prefixItems together with items: false fails to load ([#1427](https://github.com/christianhelle/refitter/issues/1427)) ([@christianhelle](https://github.com/christianhelle/))
- Integer default larger than Int64 generates code that does not compile (CS1021) ([#1429](https://github.com/christianhelle/refitter/issues/1429)) ([@christianhelle](https://github.com/christianhelle/))
- OpenAPI 3 operation callback defined as $ref to components/callbacks fails to load ([#1426](https://github.com/christianhelle/refitter/issues/1426)) ([@christianhelle](https://github.com/christianhelle/))
- Native records with an enum property that has a default fail to compile (CS0266) ([#1432](https://github.com/christianhelle/refitter/issues/1432)) ([@christianhelle](https://github.com/christianhelle/))
- KeyNotFoundException rendering Liquid CSharp/Class when enum default is not in enum with x-enumNames ([#1425](https://github.com/christianhelle/refitter/issues/1425)) ([@christianhelle](https://github.com/christianhelle/))
- Invalid Swagger 2.0 collectionFormat value fails document load with no detail ([#1424](https://github.com/christianhelle/refitter/issues/1424)) ([@christianhelle](https://github.com/christianhelle/))
- Control characters (VT, FF, NUL) in description crash XML documentation rendering ([#1428](https://github.com/christianhelle/refitter/issues/1428)) ([@christianhelle](https://github.com/christianhelle/))
- ImmutableRecords combined with ContractTypeSuffix gives the record constructor the unsuffixed name (CS1520) ([#1431](https://github.com/christianhelle/refitter/issues/1431)) ([@christianhelle](https://github.com/christianhelle/))
- No Content-Type header emitted when request body is a $ref to components/requestBodies ([#1430](https://github.com/christianhelle/refitter/issues/1430)) ([@christianhelle](https://github.com/christianhelle/))


## [2.4.1](https://github.com/christianhelle/refitter/releases/tag/2.4.1) (2026-11-21)

### Features
- Bump version to 2.4.1 ([#1420](https://github.com/christianhelle/refitter/pull/1420)) ([@christianhelle](https://github.com/christianhelle/))
- Add security policy ([#1408](https://github.com/christianhelle/refitter/pull/1408)) ([@christianhelle](https://github.com/christianhelle/))

### Security Vulnerability Fixes
- Escape schema names and reject non-literal values in generated contracts ([#1407](https://github.com/christianhelle/refitter/pull/1407)) ([@christianhelle](https://github.com/christianhelle/))
- Escape Unicode line terminators and settings values in generated string literals ([#1409](https://github.com/christianhelle/refitter/pull/1409)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-mgqj-ph59-3r6r: Match $ref keys case-insensitively in the reference guard ([#1411](https://github.com/christianhelle/refitter/pull/1411)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-25j7-xpj3-7jf9: Use filesystem-aware comparison for visited reference files ([#1412](https://github.com/christianhelle/refitter/pull/1412)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-5w8x-vqhx-3jrh: Classify references by URI scheme and block remote fetches in the resolver ([#1413](https://github.com/christianhelle/refitter/pull/1413)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-wp69-6hgq-9cc3: Confine every file the resolver reads to the input directory ([#1414](https://github.com/christianhelle/refitter/pull/1414)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-rqpj-f34p-mr22: Validate discriminator mapping targets in the reference guard ([#1415](https://github.com/christianhelle/refitter/pull/1415)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-r4f2-382w-frqc: Reject symbolic links in local reference paths ([#1416](https://github.com/christianhelle/refitter/pull/1416)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-2p8r-7mx6-gh86: Map operation keys to fixed Refit attribute names ([#1417](https://github.com/christianhelle/refitter/pull/1417)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-7hgj-q592-v892: Reject network-path operation routes ([#1418](https://github.com/christianhelle/refitter/pull/1418)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-7q2f-m7jf-3gp6: Refuse to write generated output through a symbolic link ([#1419](https://github.com/christianhelle/refitter/pull/1419)) ([@christianhelle](https://github.com/christianhelle/))
- GHSA-7q2f-m7jf-3gp6: Refuse symlinked settings files and output directories ([#1421](https://github.com/christianhelle/refitter/pull/1421)) ([@christianhelle](https://github.com/christianhelle/))
- Reject deeply nested OpenAPI documents before parsing ([#1422](https://github.com/christianhelle/refitter/pull/1422)) ([@christianhelle](https://github.com/christianhelle/))
- Bound YAML alias expansion when loading OpenAPI documents ([#1423](https://github.com/christianhelle/refitter/pull/1423)) ([@christianhelle](https://github.com/christianhelle/))


## [2.4.0](https://github.com/christianhelle/refitter/releases/tag/2.4.0) (2026-11-16)

### Merged Pull Requests
- Fix SonarCloud quality gate and open issues ([#1359](https://github.com/christianhelle/refitter/pull/1359)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add superbot-helper as a contributor for bug, and security ([#1406](https://github.com/christianhelle/refitter/pull/1406)) (@allcontributors[bot])
- Fix smoke tests on macOS by using a portable mktemp template ([#1402](https://github.com/christianhelle/refitter/pull/1402)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add mvn-dips as a contributor for code, and bug ([#1395](https://github.com/christianhelle/refitter/pull/1395)) (@allcontributors[bot])
- Update dependency Swashbuckle.AspNetCore to v11 ([#1385](https://github.com/christianhelle/refitter/pull/1385)) (@renovate[bot])
- Update dotnet monorepo to v11 ([#1383](https://github.com/christianhelle/refitter/pull/1383)) (@renovate[bot])
- Add technical documentation to the docfx site ([#1382](https://github.com/christianhelle/refitter/pull/1382)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add AkazaRenn as a contributor for bug ([#1381](https://github.com/christianhelle/refitter/pull/1381)) (@allcontributors[bot])
- Update dependency Polly to 8.9.1 ([#1369](https://github.com/christianhelle/refitter/pull/1369)) (@renovate[bot])
- Update dependency AutoMapper to 16.3.0 ([#1368](https://github.com/christianhelle/refitter/pull/1368)) (@renovate[bot])
- Update dependency Polly to 8.9.0 ([#1362](https://github.com/christianhelle/refitter/pull/1362)) (@renovate[bot])
- Update dependency MSTest to 4.5.2 ([#1361](https://github.com/christianhelle/refitter/pull/1361)) (@renovate[bot])
- Update dependency Polly to 8.8.1 ([#1356](https://github.com/christianhelle/refitter/pull/1356)) (@renovate[bot])
- Update NuGet packages ([#1353](https://github.com/christianhelle/refitter/pull/1353)) ([@christianhelle](https://github.com/christianhelle/))
- Generate changelog with chlogr ([#1352](https://github.com/christianhelle/refitter/pull/1352)) ([@christianhelle](https://github.com/christianhelle/))
- Document per target framework .refitter files for multi-targeted projects ([#1351](https://github.com/christianhelle/refitter/pull/1351)) ([@christianhelle](https://github.com/christianhelle/))

### Features
- Fix MSBuild Tasks CI restore after .NET 11 upgrade ([#1393](https://github.com/christianhelle/refitter/pull/1393)) ([@christianhelle](https://github.com/christianhelle/))
- Block escaped remote $ref references in reference guard ([#1392](https://github.com/christianhelle/refitter/pull/1392)) ([@christianhelle](https://github.com/christianhelle/))
- Add .NET 11 support ([#1384](https://github.com/christianhelle/refitter/pull/1384)) ([@christianhelle](https://github.com/christianhelle/))
- Add Refit 17 support ([#1405](https://github.com/christianhelle/refitter/pull/1405)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependencies ([#1404](https://github.com/christianhelle/refitter/pull/1404)) ([@christianhelle](https://github.com/christianhelle/))
- Keep .NET 10 packages for net8.0 and net9.0 targets ([#1400](https://github.com/christianhelle/refitter/pull/1400)) ([@christianhelle](https://github.com/christianhelle/))
- Generate collection-derived contracts as classes when using native records ([#1399](https://github.com/christianhelle/refitter/pull/1399)) ([@christianhelle](https://github.com/christianhelle/))
- Keep Unicode line breaks in descriptions from escaping doc comments ([#1397](https://github.com/christianhelle/refitter/pull/1397)) ([@christianhelle](https://github.com/christianhelle/))
- Follow-ups for HTTP QUERY operation support ([#1396](https://github.com/christianhelle/refitter/pull/1396)) ([@christianhelle](https://github.com/christianhelle/))
- Support OpenAPI 3.2 query operations (HTTP QUERY) ([#1394](https://github.com/christianhelle/refitter/pull/1394)) ([@mvn-dips](https://github.com/mvn-dips/))
- Convert snake_case tags to PascalCase in ByTag interface names ([#1380](https://github.com/christianhelle/refitter/pull/1380)) ([@christianhelle](https://github.com/christianhelle/))
- Collapse pass-through generator modules ([#1375](https://github.com/christianhelle/refitter/pull/1375)) ([@christianhelle](https://github.com/christianhelle/))
- Build method parameters as records and render them to C# once ([#1373](https://github.com/christianhelle/refitter/pull/1373)) ([@christianhelle](https://github.com/christianhelle/))
- Load .refitter files and read run results the same way in every host ([#1372](https://github.com/christianhelle/refitter/pull/1372)) ([@christianhelle](https://github.com/christianhelle/))
- Share one settings sanitizer between CLI and source generator telemetry ([#1374](https://github.com/christianhelle/refitter/pull/1374)) ([@christianhelle](https://github.com/christianhelle/))
- Derive client names from the OpenAPI title in one place ([#1370](https://github.com/christianhelle/refitter/pull/1370)) ([@christianhelle](https://github.com/christianhelle/))
- Normalize OpenAPI documents in one parse with exact numbers ([#1371](https://github.com/christianhelle/refitter/pull/1371)) ([@christianhelle](https://github.com/christianhelle/))
- Find the System.Text.Json generator on source-built .NET SDKs ([#1376](https://github.com/christianhelle/refitter/pull/1376)) ([@christianhelle](https://github.com/christianhelle/))
- Lay out the generator dependencies in the telemetry target tests ([#1377](https://github.com/christianhelle/refitter/pull/1377)) ([@christianhelle](https://github.com/christianhelle/))
- Run source generator telemetry in the test/SourceGenerator sample ([#1367](https://github.com/christianhelle/refitter/pull/1367)) ([@christianhelle](https://github.com/christianhelle/))
- Add opt-out telemetry for Refitter.SourceGenerator via an MSBuild task ([#1365](https://github.com/christianhelle/refitter/pull/1365)) ([@christianhelle](https://github.com/christianhelle/))
- Run Refit source generator from Refitter source generator ([#1363](https://github.com/christianhelle/refitter/pull/1363)) ([@christianhelle](https://github.com/christianhelle/))
- Migrate tests from TUnit to MSTest v4.5 ([#1360](https://github.com/christianhelle/refitter/pull/1360)) ([@christianhelle](https://github.com/christianhelle/))
- Fix JsonSerializerContext build failure for contracts named Options ([#1358](https://github.com/christianhelle/refitter/pull/1358)) ([@christianhelle](https://github.com/christianhelle/))
- Support OpenAPI 3.2 itemSchema for streaming responses ([#1355](https://github.com/christianhelle/refitter/pull/1355)) ([@christianhelle](https://github.com/christianhelle/))
- Use discriminated base type for inline oneOf of derived types ([#1335](https://github.com/christianhelle/refitter/pull/1335)) ([@christianhelle](https://github.com/christianhelle/))
- Add option to wrap multipart form fields in a FormObject parameter ([#1347](https://github.com/christianhelle/refitter/pull/1347)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Generates record that inherits a class ([#1398](https://github.com/christianhelle/refitter/issues/1398)) ([@AkazaRenn](https://github.com/AkazaRenn/))
- ConvertSnakeCaseToPascalCase not used when converting tag to API ([#1379](https://github.com/christianhelle/refitter/issues/1379)) ([@AkazaRenn](https://github.com/AkazaRenn/))
- Source generator requires committing generated code and building twice ([#1364](https://github.com/christianhelle/refitter/issues/1364)) ([@christianhelle](https://github.com/christianhelle/))
- Unable to build JsonSerializerContext with an entity named "Options" ([#1357](https://github.com/christianhelle/refitter/issues/1357)) ([@AkazaRenn](https://github.com/AkazaRenn/))
- net11 openapi 3.2 text/event-stream ([#1348](https://github.com/christianhelle/refitter/issues/1348)) ([@MeikelLP](https://github.com/MeikelLP/))
- Json model in MultiPart ([#1346](https://github.com/christianhelle/refitter/issues/1346)) ([@MeikelLP](https://github.com/MeikelLP/))


## [2.3.1](https://github.com/christianhelle/refitter/releases/tag/2.3.1) (2026-10-17)

### Merged Pull Requests
- Upgrade Spectre.Console.Cli to 0.57.2 ([#1344](https://github.com/christianhelle/refitter/pull/1344)) ([@christianhelle](https://github.com/christianhelle/))
- Clarify contributor expectations in contributing guide ([#1339](https://github.com/christianhelle/refitter/pull/1339)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency TUnit to 1.71.0 ([#1322](https://github.com/christianhelle/refitter/pull/1322)) (@renovate[bot])

### Features
- Add option to force additional properties on closed schemas ([#1342](https://github.com/christianhelle/refitter/pull/1342)) ([@christianhelle](https://github.com/christianhelle/))
- Rename route placeholders that collide case-insensitively with other parameters ([#1341](https://github.com/christianhelle/refitter/pull/1341)) ([@christianhelle](https://github.com/christianhelle/))
- Handle object-valued enum extensions such as x-enumDescriptions ([#1337](https://github.com/christianhelle/refitter/pull/1337)) ([@christianhelle](https://github.com/christianhelle/))
- Add useGeneratedRefitClient to register clients with AddRefitGeneratedClient ([#1334](https://github.com/christianhelle/refitter/pull/1334)) ([@christianhelle](https://github.com/christianhelle/))
- Add RefitterJsonLibraryVersion MSBuild property ([#1328](https://github.com/christianhelle/refitter/pull/1328)) ([@christianhelle](https://github.com/christianhelle/))
- Fix the line endings of generated code ([#1323](https://github.com/christianhelle/refitter/pull/1323)) ([@paule96](https://github.com/paule96/))
- Remove the OasReader and Microsoft.OpenApi dependencies ([#1319](https://github.com/christianhelle/refitter/pull/1319)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Option to generate extension data properties even when schemas set additionalProperties: false ([#1340](https://github.com/christianhelle/refitter/issues/1340)) ([@rcdailey](https://github.com/rcdailey/))
- Runtime error: duplicate path/query param names ([#1338](https://github.com/christianhelle/refitter/issues/1338)) ([@lilinus](https://github.com/lilinus/))
- Object-valued x-enumDescriptions fails the whole document load ([#1336](https://github.com/christianhelle/refitter/issues/1336)) ([@rcdailey](https://github.com/rcdailey/))
- Add support for AddRefitGeneratedClient ([#1330](https://github.com/christianhelle/refitter/issues/1330)) ([@MeikelLP](https://github.com/MeikelLP/))
- Polymorphic collection generated as first oneOf type instead of base type ([#1333](https://github.com/christianhelle/refitter/issues/1333)) ([@cbsmet01111](https://github.com/cbsmet01111/))
- Refitter.MSBuild: pass JsonLibraryVersion from an MSBuild property ([#1327](https://github.com/christianhelle/refitter/issues/1327)) ([@rcdailey](https://github.com/rcdailey/))


## [2.3.0](https://github.com/christianhelle/refitter/releases/tag/2.3.0) (2026-09-28)

### Merged Pull Requests
- Update dependency TUnit to 1.69.16 ([#1282](https://github.com/christianhelle/refitter/pull/1282)) (@renovate[bot])
- Update dependency Newtonsoft.Json.Schema to 4.0.2 ([#1284](https://github.com/christianhelle/refitter/pull/1284)) (@renovate[bot])
- Update refit monorepo to 16.2.0 ([#1285](https://github.com/christianhelle/refitter/pull/1285)) (@renovate[bot])
- Update NuGet packages ([#1261](https://github.com/christianhelle/refitter/pull/1261)) ([@christianhelle](https://github.com/christianhelle/))
- Document .NET 10 system requirements ([#1260](https://github.com/christianhelle/refitter/pull/1260)) (@Copilot)
- Update dependency TUnit to 1.69.0 ([#1256](https://github.com/christianhelle/refitter/pull/1256)) (@renovate[bot])
- Improve Refitter.Core unit test coverage ([#1253](https://github.com/christianhelle/refitter/pull/1253)) ([@christianhelle](https://github.com/christianhelle/))
- Update refit monorepo to 16.1.0 ([#1252](https://github.com/christianhelle/refitter/pull/1252)) (@renovate[bot])
- Increase Refitter.Core unit test code coverage ([#1250](https://github.com/christianhelle/refitter/pull/1250)) ([@christianhelle](https://github.com/christianhelle/))
- Fix NU1605 package downgrade breaking NuGet dependency submission ([#1251](https://github.com/christianhelle/refitter/pull/1251)) ([@christianhelle](https://github.com/christianhelle/))

### Features
- Remove NSwag dependency ([#1308](https://github.com/christianhelle/refitter/pull/1308)) ([@christianhelle](https://github.com/christianhelle/))
- Delete temporary files created by unit tests ([#1306](https://github.com/christianhelle/refitter/pull/1306)) ([@christianhelle](https://github.com/christianhelle/))
- Rename duplicate parameter names in generated methods ([#1305](https://github.com/christianhelle/refitter/pull/1305)) ([@christianhelle](https://github.com/christianhelle/))
- Generate unique member names for colliding schema properties ([#1304](https://github.com/christianhelle/refitter/pull/1304)) ([@christianhelle](https://github.com/christianhelle/))
- Include allOf member properties in multipart parameters ([#1303](https://github.com/christianhelle/refitter/pull/1303)) ([@christianhelle](https://github.com/christianhelle/))
- Generate XML param docs that match the emitted method parameters ([#1302](https://github.com/christianhelle/refitter/pull/1302)) ([@christianhelle](https://github.com/christianhelle/))
- Give ByEndpoint interfaces unique names when operationIds are missing ([#1301](https://github.com/christianhelle/refitter/pull/1301)) ([@christianhelle](https://github.com/christianhelle/))
- Rename interfaces that collide with contract type names ([#1300](https://github.com/christianhelle/refitter/pull/1300)) ([@christianhelle](https://github.com/christianhelle/))
- Generate unique enum member names for values differing only by case ([#1299](https://github.com/christianhelle/refitter/pull/1299)) ([@christianhelle](https://github.com/christianhelle/))
- Support OpenAPI 3.1 components/pathItems references ([#1298](https://github.com/christianhelle/refitter/pull/1298)) ([@christianhelle](https://github.com/christianhelle/))
- Send array header parameters as comma-separated values ([#1297](https://github.com/christianhelle/refitter/pull/1297)) ([@christianhelle](https://github.com/christianhelle/))
- Honor OpenAPI 3 query parameter style and explode ([#1296](https://github.com/christianhelle/refitter/pull/1296)) ([@christianhelle](https://github.com/christianhelle/))
- Send form-urlencoded request bodies as form posts ([#1295](https://github.com/christianhelle/refitter/pull/1295)) ([@christianhelle](https://github.com/christianhelle/))
- Build deprecated schemas used by operations with warnings as errors ([#1294](https://github.com/christianhelle/refitter/pull/1294)) ([@christianhelle](https://github.com/christianhelle/))
- Load specs with numeric bounds beyond decimal.MaxValue ([#1293](https://github.com/christianhelle/refitter/pull/1293)) ([@christianhelle](https://github.com/christianhelle/))
- Fix void operations when a schema is named Task ([#1292](https://github.com/christianhelle/refitter/pull/1292)) ([@christianhelle](https://github.com/christianhelle/))
- Import System.Net.Http when interfaces return HttpResponseMessage ([#1290](https://github.com/christianhelle/refitter/pull/1290)) ([@christianhelle](https://github.com/christianhelle/))
- Remove non-identifier characters when sanitizing names ([#1289](https://github.com/christianhelle/refitter/pull/1289)) ([@christianhelle](https://github.com/christianhelle/))
- Skip TRACE operations that Refit cannot express ([#1288](https://github.com/christianhelle/refitter/pull/1288)) ([@christianhelle](https://github.com/christianhelle/))
- Emit each Apizr registration using directive once ([#1287](https://github.com/christianhelle/refitter/pull/1287)) ([@christianhelle](https://github.com/christianhelle/))
- Move MSBuild build dependency into the solution ([#1283](https://github.com/christianhelle/refitter/pull/1283)) ([@christianhelle](https://github.com/christianhelle/))
- Add OpenAPI edge case regression tests and fix BuildHelper no-op builds ([#1279](https://github.com/christianhelle/refitter/pull/1279)) ([@christianhelle](https://github.com/christianhelle/))
- Remove dead and unused code ([#1257](https://github.com/christianhelle/refitter/pull/1257)) ([@christianhelle](https://github.com/christianhelle/))
- Pass the document path to NSwag when round-tripping multi-file specs ([#1254](https://github.com/christianhelle/refitter/pull/1254)) ([@christianhelle](https://github.com/christianhelle/))
- Check cancellation before fetching remote OpenAPI documents ([#1255](https://github.com/christianhelle/refitter/pull/1255)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Duplicate parameter names in generated method signatures (CS0100) ([#1269](https://github.com/christianhelle/refitter/issues/1269)) ([@christianhelle](https://github.com/christianhelle/))
- Colliding schema property names generate invalid contract members ([#1268](https://github.com/christianhelle/refitter/issues/1268)) ([@christianhelle](https://github.com/christianhelle/))
- Multipart allOf schemas drop properties from referenced schemas ([#1277](https://github.com/christianhelle/refitter/issues/1277)) ([@christianhelle](https://github.com/christianhelle/))
- XML doc param tags don't match emitted method parameters (CS1572/CS1570) ([#1263](https://github.com/christianhelle/refitter/issues/1263)) ([@christianhelle](https://github.com/christianhelle/))
- Schema named like the generated interface causes CS0261 ([#1270](https://github.com/christianhelle/refitter/issues/1270)) ([@christianhelle](https://github.com/christianhelle/))
- Enum values differing only by case generate duplicate members ([#1267](https://github.com/christianhelle/refitter/issues/1267)) ([@christianhelle](https://github.com/christianhelle/))
- ByEndpoint interfaces collide when operations have no operationId ([#1266](https://github.com/christianhelle/refitter/issues/1266)) ([@christianhelle](https://github.com/christianhelle/))
- OpenAPI 3.1 components/pathItems references fail to load ([#1274](https://github.com/christianhelle/refitter/issues/1274)) ([@christianhelle](https://github.com/christianhelle/))
- OpenAPI 3 query parameter style and explode are ignored ([#1280](https://github.com/christianhelle/refitter/issues/1280)) ([@christianhelle](https://github.com/christianhelle/))
- Array header parameters are sent as the CLR type name ([#1281](https://github.com/christianhelle/refitter/issues/1281)) ([@christianhelle](https://github.com/christianhelle/))
- Form-urlencoded request bodies are serialized as JSON ([#1276](https://github.com/christianhelle/refitter/issues/1276)) ([@christianhelle](https://github.com/christianhelle/))
- Deprecated schemas used in operations cause CS0612 in the Refit stub ([#1278](https://github.com/christianhelle/refitter/issues/1278)) ([@christianhelle](https://github.com/christianhelle/))
- Numeric bounds larger than decimal.MaxValue fail to load the spec ([#1273](https://github.com/christianhelle/refitter/issues/1273)) ([@christianhelle](https://github.com/christianhelle/))
- Schema named Task breaks void operations (CS0029) ([#1275](https://github.com/christianhelle/refitter/issues/1275)) ([@christianhelle](https://github.com/christianhelle/))
- HttpResponseMessage return type compiles only with implicit usings ([#1272](https://github.com/christianhelle/refitter/issues/1272)) ([@christianhelle](https://github.com/christianhelle/))
- Non-ASCII punctuation in info.title produces invalid interface name ([#1271](https://github.com/christianhelle/refitter/issues/1271)) ([@christianhelle](https://github.com/christianhelle/))
- TRACE operations generate a non-existent [Trace] Refit attribute ([#1265](https://github.com/christianhelle/refitter/issues/1265)) ([@christianhelle](https://github.com/christianhelle/))
- Apizr registration emits duplicate using for Http.Resilience (CS0105) ([#1264](https://github.com/christianhelle/refitter/issues/1264)) ([@christianhelle](https://github.com/christianhelle/))


## [2.2.1](https://github.com/christianhelle/refitter/releases/tag/2.2.1) (2026-09-20)

### Merged Pull Requests
- Update dependency TUnit to 1.68.17 ([#1247](https://github.com/christianhelle/refitter/pull/1247)) (@renovate[bot])
- Update refit monorepo to v16 ([#1248](https://github.com/christianhelle/refitter/pull/1248)) (@renovate[bot])
- Update dependency TUnit to 1.68.4 ([#1234](https://github.com/christianhelle/refitter/pull/1234)) (@renovate[bot])
- Update dependency Polly to 8.8.0 ([#1239](https://github.com/christianhelle/refitter/pull/1239)) (@renovate[bot])
- Update dependency ruby to v4.0.7 ([#1240](https://github.com/christianhelle/refitter/pull/1240)) (@renovate[bot])
- Update dependency dotnet-sdk to v10 ([#1244](https://github.com/christianhelle/refitter/pull/1244)) (@renovate[bot])
- docs: add kemocca as a contributor for bug ([#1242](https://github.com/christianhelle/refitter/pull/1242)) (@allcontributors[bot])
- docs: add aritchie as a contributor for code ([#1233](https://github.com/christianhelle/refitter/pull/1233)) (@allcontributors[bot])
- Bump Microsoft.SourceLink.GitHub to 10.0.401 ([#1232](https://github.com/christianhelle/refitter/pull/1232)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency TUnit to 1.66.27 ([#1229](https://github.com/christianhelle/refitter/pull/1229)) (@renovate[bot])

### Features
- Rewrite smoke-tests.sh as a pure bash script ([#1249](https://github.com/christianhelle/refitter/pull/1249)) ([@christianhelle](https://github.com/christianhelle/))
- Emit generic JsonStringEnumConverter<TEnum> on injected enum attributes ([#1231](https://github.com/christianhelle/refitter/pull/1231)) ([@aritchie](https://github.com/aritchie/))
- Replace FluentAssertions with AwesomeAssertions ([#1246](https://github.com/christianhelle/refitter/pull/1246)) ([@christianhelle](https://github.com/christianhelle/))
- Add regression tests for IAsyncEnumerable return-type selection and settings schema ([#1245](https://github.com/christianhelle/refitter/pull/1245)) ([@christianhelle](https://github.com/christianhelle/))
- Skip IAsyncEnumerable for primitive streaming schemas ([#1243](https://github.com/christianhelle/refitter/pull/1243)) ([@christianhelle](https://github.com/christianhelle/))
- Preserve retained discriminator mappings during schema trimming ([#1237](https://github.com/christianhelle/refitter/pull/1237)) ([@rcdailey](https://github.com/rcdailey/))

### Closed Issues
- IAsyncEnumerable<string> issues ([#1241](https://github.com/christianhelle/refitter/issues/1241)) ([@kemocca](https://github.com/kemocca/))
- trimUnusedSchema removes retained discriminator mappings ([#1235](https://github.com/christianhelle/refitter/issues/1235)) ([@rcdailey](https://github.com/rcdailey/))
- trimUnusedSchema removes retained discriminator mappings ([#1236](https://github.com/christianhelle/refitter/issues/1236)) ([@rcdailey](https://github.com/rcdailey/))
- IAsyncEnumerable - JSONL/application/x-ndjson ([#299](https://github.com/christianhelle/refitter/issues/299)) ([@JohnGalt1717](https://github.com/JohnGalt1717/))


## [2.2.0](https://github.com/christianhelle/refitter/releases/tag/2.2.0) (2026-09-07)

### Merged Pull Requests
- Update dependency TUnit to 1.66.16 ([#1227](https://github.com/christianhelle/refitter/pull/1227)) (@renovate[bot])
- Update refit monorepo to 15.2.0 ([#1225](https://github.com/christianhelle/refitter/pull/1225)) (@renovate[bot])
- Update dotnet monorepo ([#1185](https://github.com/christianhelle/refitter/pull/1185)) (@renovate[bot])
- Update dependency TUnit to 1.64.6 ([#1216](https://github.com/christianhelle/refitter/pull/1216)) (@renovate[bot])
- Update refit monorepo to v15 ([#1215](https://github.com/christianhelle/refitter/pull/1215)) (@renovate[bot])

### Features
- Fix exit code, streaming, and accept header bugs ([#1228](https://github.com/christianhelle/refitter/pull/1228)) ([@christianhelle](https://github.com/christianhelle/))
- Add silent mode to CLI and smoke tests ([#1226](https://github.com/christianhelle/refitter/pull/1226)) ([@christianhelle](https://github.com/christianhelle/))
- Update Refit to v15.1.0 ([#1224](https://github.com/christianhelle/refitter/pull/1224)) ([@christianhelle](https://github.com/christianhelle/))
- Generate IAsyncEnumerable for streaming responses ([#1221](https://github.com/christianhelle/refitter/pull/1221)) ([@christianhelle](https://github.com/christianhelle/))
- Fix code scanning workflow permissions alerts ([#1218](https://github.com/christianhelle/refitter/pull/1218)) ([@christianhelle](https://github.com/christianhelle/))


## [2.1.3](https://github.com/christianhelle/refitter/releases/tag/2.1.3) (2026-08-02)

### Merged Pull Requests
- CodeRabbit auto-fixes for PR #1211 ([#1213](https://github.com/christianhelle/refitter/pull/1213)) (@coderabbitai[bot])

### Features
- Tag MSBuild-driven generations in telemetry ([#1214](https://github.com/christianhelle/refitter/pull/1214)) ([@christianhelle](https://github.com/christianhelle/))
- Resolve SonarCloud maintainability issues (Critical, Major, Minor, Info) ([#1212](https://github.com/christianhelle/refitter/pull/1212)) ([@christianhelle](https://github.com/christianhelle/))
- Fix conditional tests and improve PowerShell script error handling ([#1211](https://github.com/christianhelle/refitter/pull/1211)) ([@christianhelle](https://github.com/christianhelle/))


## [2.1.2](https://github.com/christianhelle/refitter/releases/tag/2.1.2) (2026-07-29)

### Merged Pull Requests
- Publish NuGet packages to GitHub Packages ([#1208](https://github.com/christianhelle/refitter/pull/1208)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency TUnit to 1.61.38 ([#1191](https://github.com/christianhelle/refitter/pull/1191)) (@renovate[bot])

### Features
- Pass CancellationToken to async calls to resolve SonarCloud S8949 issues ([#1209](https://github.com/christianhelle/refitter/pull/1209)) ([@christianhelle](https://github.com/christianhelle/))
- Revert MSBuild refactoring and restore CLI bundling implementation ([#1207](https://github.com/christianhelle/refitter/pull/1207)) ([@christianhelle](https://github.com/christianhelle/))
- Update Refit packages to v14.0.1 ([#1206](https://github.com/christianhelle/refitter/pull/1206)) ([@christianhelle](https://github.com/christianhelle/))
- Fix RCE attribute injection in generated Refit clients (GHSA-3fhm-p725-h3g3, GHSA-58x9-vjvp-6mx8, GHSA-p32v-8v8j-j534) ([#1178](https://github.com/christianhelle/refitter/pull/1178)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Refitter.MSBuild 2.1.0 fails on .NET 10 SDK: MissingMethodException for ValueStringBuilder.AsSpan() ([#1199](https://github.com/christianhelle/refitter/issues/1199)) ([@rcdailey](https://github.com/rcdailey/))


## [2.1.1](https://github.com/christianhelle/refitter/releases/tag/2.1.1) (2026-07-27)

### Merged Pull Requests
- Update dependency Refit to v13 ([#1188](https://github.com/christianhelle/refitter/pull/1188)) (@renovate[bot])
- chore(deps): update dependency system.reactive to v7 ([#1197](https://github.com/christianhelle/refitter/pull/1197)) (@renovate[bot])
- chore(deps): update dependency ruby to v4.0.6 ([#1194](https://github.com/christianhelle/refitter/pull/1194)) (@renovate[bot])
- chore(deps): update dependency system.text.json to v10 ([#1189](https://github.com/christianhelle/refitter/pull/1189)) (@renovate[bot])
- chore(deps): bump actions/setup-dotnet from 5 to 6 ([#1196](https://github.com/christianhelle/refitter/pull/1196)) (@dependabot[bot])
- docs: add rcdailey as a contributor for code ([#1203](https://github.com/christianhelle/refitter/pull/1203)) (@allcontributors[bot])
- docs: add rcdailey as a contributor for bug ([#1200](https://github.com/christianhelle/refitter/pull/1200)) (@allcontributors[bot])
- docs: add paule96 as a contributor for code ([#1193](https://github.com/christianhelle/refitter/pull/1193)) (@allcontributors[bot])
- Update dependency Polly to 8.7.0 ([#1187](https://github.com/christianhelle/refitter/pull/1187)) (@renovate[bot])
- Update dependency AutoMapper to 16.2.0 ([#1186](https://github.com/christianhelle/refitter/pull/1186)) (@renovate[bot])

### Features
- Fix generate response type for 202 Accepted responses ([#1202](https://github.com/christianhelle/refitter/pull/1202)) ([@rcdailey](https://github.com/rcdailey/))
- Fix the sorting of parameters to generate correct interfaces, even if the openapi spec is not sorted ([#1192](https://github.com/christianhelle/refitter/pull/1192)) ([@paule96](https://github.com/paule96/))
- Add signature-aware counted overload and related tests ([#1204](https://github.com/christianhelle/refitter/pull/1204)) ([@christianhelle](https://github.com/christianhelle/))
- Fix GHSA-x6w4-f264-3vvr: restrict unrestricted $ref resolution ([#1173](https://github.com/christianhelle/refitter/pull/1173)) ([@christianhelle](https://github.com/christianhelle/))
- Disambiguate dynamic QueryParams type names in ByTag mode ([#1198](https://github.com/christianhelle/refitter/pull/1198)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor parameter extraction into a ParameterListBuilder module ([#1180](https://github.com/christianhelle/refitter/pull/1180)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- 202 Accepted responses generate no response type ([#1201](https://github.com/christianhelle/refitter/issues/1201)) ([@rcdailey](https://github.com/rcdailey/))
- Dynamic QueryParams type is incorrectly shared by GET endpoints with the same method name across different controllers ([#1190](https://github.com/christianhelle/refitter/issues/1190)) ([@heaxo](https://github.com/heaxo/))


## [2.1.0](https://github.com/christianhelle/refitter/releases/tag/2.1.0) (2026-07-05)

### Merged Pull Requests
- Update dependency Swashbuckle.AspNetCore to 10.2.3 ([#1184](https://github.com/christianhelle/refitter/pull/1184)) (@renovate[bot])
- docs: add mrostamipoor as a contributor for bug, and security ([#1177](https://github.com/christianhelle/refitter/pull/1177)) (@allcontributors[bot])
- docs: add Gal3m as a contributor for bug, and security ([#1174](https://github.com/christianhelle/refitter/pull/1174)) (@allcontributors[bot])
- Split up Unit and Integration tests using [Category] ([#1168](https://github.com/christianhelle/refitter/pull/1168)) ([@christianhelle](https://github.com/christianhelle/))
- Remove reflection-based non-public method testing ([#1167](https://github.com/christianhelle/refitter/pull/1167)) ([@christianhelle](https://github.com/christianhelle/))
- Extract RefitterRunner as shared generation workflow ([#1166](https://github.com/christianhelle/refitter/pull/1166)) ([@christianhelle](https://github.com/christianhelle/))
- Strategy pattern for document loading ([#1165](https://github.com/christianhelle/refitter/pull/1165)) ([@christianhelle](https://github.com/christianhelle/))
- Separate output planning from writing ([#1164](https://github.com/christianhelle/refitter/pull/1164)) ([@christianhelle](https://github.com/christianhelle/))
- Introduce configuration interfaces and refactor generator dependencies ([#1163](https://github.com/christianhelle/refitter/pull/1163)) ([@christianhelle](https://github.com/christianhelle/))
- Remove method generator ([#1162](https://github.com/christianhelle/refitter/pull/1162)) ([@christianhelle](https://github.com/christianhelle/))
- Reorganize Refitter.Core into logical subfolders and cleanup ([#1161](https://github.com/christianhelle/refitter/pull/1161)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): bump actions/checkout from 6 to 7 ([#1160](https://github.com/christianhelle/refitter/pull/1160)) (@dependabot[bot])
- Refactor Refit Generator ([#1151](https://github.com/christianhelle/refitter/pull/1151)) ([@christianhelle](https://github.com/christianhelle/))
- Update test assertions for struct nullability and target framework ([#1142](https://github.com/christianhelle/refitter/pull/1142)) ([@christianhelle](https://github.com/christianhelle/))
- Improve code coverage ([#1132](https://github.com/christianhelle/refitter/pull/1132)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor RefitGenerator to add synchronous factory method and fix RS1035 ([#1131](https://github.com/christianhelle/refitter/pull/1131)) ([@christianhelle](https://github.com/christianhelle/))
- Inline FileWriter and WellKnownNamespaces utility modules ([#1130](https://github.com/christianhelle/refitter/pull/1130)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor MSBuild ([#1129](https://github.com/christianhelle/refitter/pull/1129)) ([@christianhelle](https://github.com/christianhelle/))
- Extract GenerationOrchestrator from GenerateCommand ([#1128](https://github.com/christianhelle/refitter/pull/1128)) ([@christianhelle](https://github.com/christianhelle/))
- Extract GenerationPipeline from RefitGenerator orchestration ([#1127](https://github.com/christianhelle/refitter/pull/1127)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor ParameterExtractor by splitting into parameter-type extractors ([#1125](https://github.com/christianhelle/refitter/pull/1125)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor interface generator ([#1114](https://github.com/christianhelle/refitter/pull/1114)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dotnet monorepo and resolve merge conflicts ([#1092](https://github.com/christianhelle/refitter/pull/1092)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.47.0 ([#1093](https://github.com/christianhelle/refitter/pull/1093)) (@renovate[bot])
- build(deps): bump codecov/codecov-action from 6 to 7 ([#1113](https://github.com/christianhelle/refitter/pull/1113)) (@dependabot[bot])
- Remove Squad ([#1112](https://github.com/christianhelle/refitter/pull/1112)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add Jappinen as a contributor for ideas ([#1107](https://github.com/christianhelle/refitter/pull/1107)) (@allcontributors[bot])
- Upgrade Refit to v10.2.0 due to critical bugs found in 10.1.6 ([#1108](https://github.com/christianhelle/refitter/pull/1108)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add dammitjanet as a contributor for bug ([#1104](https://github.com/christianhelle/refitter/pull/1104)) (@allcontributors[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 10.2.0 ([#1099](https://github.com/christianhelle/refitter/pull/1099)) (@renovate[bot])
- docs: add jzabroski as a contributor for ideas ([#1101](https://github.com/christianhelle/refitter/pull/1101)) (@allcontributors[bot])
- Update dependency TUnit to 1.45.29 ([#1086](https://github.com/christianhelle/refitter/pull/1086)) (@renovate[bot])
- Update dependency ruby to v4.0.5 ([#1089](https://github.com/christianhelle/refitter/pull/1089)) (@renovate[bot])
- Update dependency coverlet.collector to 10.0.1 ([#1091](https://github.com/christianhelle/refitter/pull/1091)) (@renovate[bot])
- Update dependency Microsoft.CodeAnalysis.CSharp to v5 ([#1066](https://github.com/christianhelle/refitter/pull/1066)) (@renovate[bot])
- Update dependency Refitter.SourceGenerator to v2 ([#1087](https://github.com/christianhelle/refitter/pull/1087)) (@renovate[bot])

### Features
- Decouple CLI binary dependency from MSBuild task ([#1154](https://github.com/christianhelle/refitter/pull/1154)) ([@christianhelle](https://github.com/christianhelle/))
- Update multiple dependencies to latest versions ([#1183](https://github.com/christianhelle/refitter/pull/1183)) ([@christianhelle](https://github.com/christianhelle/))
- Verify compatibility with Refit v13.1.0 ([#1181](https://github.com/christianhelle/refitter/pull/1181)) ([@christianhelle](https://github.com/christianhelle/))
- Upgrade oasreader to v3.7.0.20 ([#1182](https://github.com/christianhelle/refitter/pull/1182)) ([@christianhelle](https://github.com/christianhelle/))
- Flatten single-primitive allOf to avoid deriving from sealed types ([#1179](https://github.com/christianhelle/refitter/pull/1179)) ([@christianhelle](https://github.com/christianhelle/))
- Fix multi-file output directory validation ([#1172](https://github.com/christianhelle/refitter/pull/1172)) ([@christianhelle](https://github.com/christianhelle/))
- Add Windows Authentication option for DI clients ([#1171](https://github.com/christianhelle/refitter/pull/1171)) ([@christianhelle](https://github.com/christianhelle/))
- Propagate CancellationToken through all upstream dependencies ([#1159](https://github.com/christianhelle/refitter/pull/1159)) ([@christianhelle](https://github.com/christianhelle/))
- Enable strict build rules - treat warnings as errors ([#1158](https://github.com/christianhelle/refitter/pull/1158)) ([@christianhelle](https://github.com/christianhelle/))
- Revert extracting inline focused config records from RefitGeneratorSettings ([#1157](https://github.com/christianhelle/refitter/pull/1157)) ([@christianhelle](https://github.com/christianhelle/))
- Rename fields ([#1149](https://github.com/christianhelle/refitter/pull/1149)) ([@christianhelle](https://github.com/christianhelle/))
- Remove underscore prefix from private fields ([#1150](https://github.com/christianhelle/refitter/pull/1150)) ([@christianhelle](https://github.com/christianhelle/))
- Split RefitGeneratorSettings into focused config records ([#1148](https://github.com/christianhelle/refitter/pull/1148)) ([@christianhelle](https://github.com/christianhelle/))
- Deepen Apizr registration generator with adapter isolation and pipeline tests ([#1145](https://github.com/christianhelle/refitter/pull/1145)) ([@christianhelle](https://github.com/christianhelle/))
- RefitGenerator into separate modules (document filter, schema cleaner, code generator, pipeline) ([#1146](https://github.com/christianhelle/refitter/pull/1146)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor OpenApiDocumentFactory into separate modules ([#1144](https://github.com/christianhelle/refitter/pull/1144)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor InterfaceGenerator into composable method generators ([#1147](https://github.com/christianhelle/refitter/pull/1147)) ([@christianhelle](https://github.com/christianhelle/))
- Propagate JsonLibraryVersion and preserve ImmutableRecords for GenerateNativeRecords ([#1141](https://github.com/christianhelle/refitter/pull/1141)) ([@christianhelle](https://github.com/christianhelle/))
- Consolidate parameter extraction - Remove IParameterTypeExtractor ([#1136](https://github.com/christianhelle/refitter/pull/1136)) ([@christianhelle](https://github.com/christianhelle/))
- Convention based CLI Settings Mapper ([#1137](https://github.com/christianhelle/refitter/pull/1137)) ([@christianhelle](https://github.com/christianhelle/))
- Remove IGenerationOrchestrator ghost interface ([#1140](https://github.com/christianhelle/refitter/pull/1140)) ([@christianhelle](https://github.com/christianhelle/))
- Update GeneratorPipeline to use injected IContractsPostProcessor adapters ([#1139](https://github.com/christianhelle/refitter/pull/1139)) ([@christianhelle](https://github.com/christianhelle/))
- Fix missing interface XML docs in multi-interface generation ([#1110](https://github.com/christianhelle/refitter/pull/1110)) ([@christianhelle](https://github.com/christianhelle/))
- Ensure Refit v11 compatibility ([#1111](https://github.com/christianhelle/refitter/pull/1111)) ([@christianhelle](https://github.com/christianhelle/))
- Add JsonLibraryVersion property and CLI support for code generation ([#1106](https://github.com/christianhelle/refitter/pull/1106)) ([@christianhelle](https://github.com/christianhelle/))
- Fix sanitized reserved keywords in type names ([#1103](https://github.com/christianhelle/refitter/pull/1103)) ([@christianhelle](https://github.com/christianhelle/))
- Introduce RefitterAutoScan option in MSBuild package ([#1098](https://github.com/christianhelle/refitter/pull/1098)) ([@christianhelle](https://github.com/christianhelle/))
- Refactor GenerateCommand into focused modules and stabilize package-reference builds ([#1095](https://github.com/christianhelle/refitter/pull/1095)) ([@christianhelle](https://github.com/christianhelle/))

### Bug Fixes
- Fix Source Generator not emitting any files ([#1143](https://github.com/christianhelle/refitter/pull/1143)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Asana API "cannot derive from sealed type" ([#359](https://github.com/christianhelle/refitter/issues/359)) ([@johnnypea](https://github.com/johnnypea/))
- Broken generation for an api named "Public" ([#1102](https://github.com/christianhelle/refitter/issues/1102)) ([@dammitjanet](https://github.com/dammitjanet/))
- Using the --multiple-files argument generates Contracts.cs under a folder called Output.cs ([#1169](https://github.com/christianhelle/refitter/issues/1169)) ([@christianhelle](https://github.com/christianhelle/))
- Add option for Windows Authentication support to generated ConfigureRefitClients() ([#1170](https://github.com/christianhelle/refitter/issues/1170)) ([@christianhelle](https://github.com/christianhelle/))
- Deepen RefitGenerator: Extract Generator Pipeline from god-object orchestration ([#1116](https://github.com/christianhelle/refitter/issues/1116)) ([@christianhelle](https://github.com/christianhelle/))
- Deepen ParameterExtractor: Split 622-line shallow module into parameter-type extractors ([#1115](https://github.com/christianhelle/refitter/issues/1115)) ([@christianhelle](https://github.com/christianhelle/))
- Deepen GenerateCommand: Extract GenerationOrchestrator from thick CLI command ([#1117](https://github.com/christianhelle/refitter/issues/1117)) ([@christianhelle](https://github.com/christianhelle/))
- Inline shallow utility modules: CustomCSharpClientGenerator, FileWriter, Serializer, etc. ([#1119](https://github.com/christianhelle/refitter/issues/1119)) ([@christianhelle](https://github.com/christianhelle/))
- Fix RefitterSourceGenerator: Remove blocking I/O and async-over-sync in source generator ([#1120](https://github.com/christianhelle/refitter/issues/1120)) ([@christianhelle](https://github.com/christianhelle/))
- Deepen RefitterGenerateTask: Replace AsyncLocal test hooks with real seams ([#1121](https://github.com/christianhelle/refitter/issues/1121)) ([@christianhelle](https://github.com/christianhelle/))
- Deepen InterfaceGenerator: Replace triplicated method generation with single deep module + partitioning strategy ([#1122](https://github.com/christianhelle/refitter/issues/1122)) ([@christianhelle](https://github.com/christianhelle/))
- Architecture Deepening: Refitter Core Code Generation Modules ([#1118](https://github.com/christianhelle/refitter/issues/1118)) ([@christianhelle](https://github.com/christianhelle/))
- Build Error CS1591 Missing XML comment for publicly visible type or member ([#1109](https://github.com/christianhelle/refitter/issues/1109)) ([@ddechant-bvc](https://github.com/ddechant-bvc/))
- Allow setting JsonLibraryVersion ([#1105](https://github.com/christianhelle/refitter/issues/1105)) ([@Jappinen](https://github.com/Jappinen/))
- Refitter.MSBuild RefitterAutoScan false property ([#1094](https://github.com/christianhelle/refitter/issues/1094)) ([@jzabroski](https://github.com/jzabroski/))
- Multi-spec merge fails on equivalent duplicate schemas ([#1075](https://github.com/christianhelle/refitter/issues/1075)) ([@christianhelle](https://github.com/christianhelle/))


## [2.0.0](https://github.com/christianhelle/refitter/releases/tag/2.0.0) (2026-05-02)

### Merged Pull Requests
- docs: add umair-me as a contributor for bug ([#1084](https://github.com/christianhelle/refitter/pull/1084)) (@allcontributors[bot])
- chore(deps): update dependency ruby to v4.0.3 ([#1068](https://github.com/christianhelle/refitter/pull/1068)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.41.0 ([#1078](https://github.com/christianhelle/refitter/pull/1078)) (@renovate[bot])
- Fix docker smoke tests ([#1081](https://github.com/christianhelle/refitter/pull/1081)) ([@christianhelle](https://github.com/christianhelle/))
- Fix default solution path and update .NET version in VS Code config ([#1082](https://github.com/christianhelle/refitter/pull/1082)) ([@christianhelle](https://github.com/christianhelle/))
- House Keeping ([#1080](https://github.com/christianhelle/refitter/pull/1080)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add AntonTeyken as a contributor for bug ([#1077](https://github.com/christianhelle/refitter/pull/1077)) (@allcontributors[bot])
- Update actions/github-script action to v9 ([#1073](https://github.com/christianhelle/refitter/pull/1073)) (@renovate[bot])
- Update actions/checkout action to v6 ([#1072](https://github.com/christianhelle/refitter/pull/1072)) (@renovate[bot])
- Breaking changes and Migration Guide for v2.0.0 ([#1009](https://github.com/christianhelle/refitter/pull/1009)) ([@christianhelle](https://github.com/christianhelle/))
- Harden generation flows ([#1071](https://github.com/christianhelle/refitter/pull/1071)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit] Close remaining verified #1057 regressions ([#1070](https://github.com/christianhelle/refitter/pull/1070)) ([@christianhelle](https://github.com/christianhelle/))
- Resolve high-severity audit findings from #1057 ([#1067](https://github.com/christianhelle/refitter/pull/1067)) ([@christianhelle](https://github.com/christianhelle/))
- Update nswag monorepo to 14.7.1 ([#1065](https://github.com/christianhelle/refitter/pull/1065)) (@renovate[bot])
- [v2.0 audit] Fix pre-release regressions from #1057 ([#1064](https://github.com/christianhelle/refitter/pull/1064)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency coverlet.collector to v10 ([#1007](https://github.com/christianhelle/refitter/pull/1007)) (@renovate[bot])
- Update actions/checkout action to v6 ([#1005](https://github.com/christianhelle/refitter/pull/1005)) (@renovate[bot])
- Update actions/github-script action to v9 ([#1006](https://github.com/christianhelle/refitter/pull/1006)) (@renovate[bot])
- Upgrade Squad to v0.9.1 ([#1004](https://github.com/christianhelle/refitter/pull/1004)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency TUnit to 1.35.2 ([#1003](https://github.com/christianhelle/refitter/pull/1003)) (@renovate[bot])
- Update dependency TUnit to 1.34.5 ([#995](https://github.com/christianhelle/refitter/pull/995)) (@renovate[bot])
- CodeRabbit auto-fixes for PR #1000 ([#1001](https://github.com/christianhelle/refitter/pull/1001)) (@coderabbitai[bot])
- docs: add Timovzl as a contributor for bug ([#999](https://github.com/christianhelle/refitter/pull/999)) (@allcontributors[bot])
- docs: add dimyle as a contributor for bug ([#994](https://github.com/christianhelle/refitter/pull/994)) (@allcontributors[bot])
- Update dependency TUnit to 1.31.0 ([#989](https://github.com/christianhelle/refitter/pull/989)) (@renovate[bot])
- Update NSwag to v14.7.0 ([#980](https://github.com/christianhelle/refitter/pull/980)) (@renovate[bot])
- Update dependency AutoMapper to v16 ([#988](https://github.com/christianhelle/refitter/pull/988)) (@renovate[bot])
- Bump the nuget group with 1 update ([#987](https://github.com/christianhelle/refitter/pull/987)) (@dependabot[bot])
- Update Spectre.Console.Cli to v0.55.0 ([#985](https://github.com/christianhelle/refitter/pull/985)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency TUnit to 1.30.8 ([#983](https://github.com/christianhelle/refitter/pull/983)) (@renovate[bot])
- Update actions/github-script action to v9 ([#984](https://github.com/christianhelle/refitter/pull/984)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.30.0 ([#981](https://github.com/christianhelle/refitter/pull/981)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.29.0 ([#976](https://github.com/christianhelle/refitter/pull/976)) (@renovate[bot])
- docs: add smoerijf as a contributor for bug, and code ([#978](https://github.com/christianhelle/refitter/pull/978)) (@allcontributors[bot])
- chore(deps): update dependency tunit to 1.22.6 ([#975](https://github.com/christianhelle/refitter/pull/975)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#960](https://github.com/christianhelle/refitter/pull/960)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.22.3 ([#974](https://github.com/christianhelle/refitter/pull/974)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 10.1.7 ([#966](https://github.com/christianhelle/refitter/pull/966)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.21.30 ([#965](https://github.com/christianhelle/refitter/pull/965)) (@renovate[bot])
- Bump codecov/codecov-action from 5 to 6 ([#972](https://github.com/christianhelle/refitter/pull/972)) (@dependabot[bot])
- docs: add naji-makhoul as a contributor for ideas ([#968](https://github.com/christianhelle/refitter/pull/968)) (@allcontributors[bot])
- chore(deps): update dependency tunit to 1.21.0 ([#964](https://github.com/christianhelle/refitter/pull/964)) (@renovate[bot])
- chore(deps): update dependency oasreader to 3.5.0.19 ([#963](https://github.com/christianhelle/refitter/pull/963)) (@renovate[bot])
- chore(deps): update refit monorepo to 10.1.6 ([#961](https://github.com/christianhelle/refitter/pull/961)) (@renovate[bot])
- chore(deps): update dependency coverlet.collector to 8.0.1 ([#959](https://github.com/christianhelle/refitter/pull/959)) (@renovate[bot])
- chore(deps): update dependency ruby to v4.0.2 ([#958](https://github.com/christianhelle/refitter/pull/958)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 10.1.5 ([#952](https://github.com/christianhelle/refitter/pull/952)) (@renovate[bot])
- chore(deps): update dependency fluentassertions to 7.2.2 ([#956](https://github.com/christianhelle/refitter/pull/956)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.19.74 ([#951](https://github.com/christianhelle/refitter/pull/951)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.19.0 ([#942](https://github.com/christianhelle/refitter/pull/942)) (@renovate[bot])
- docs: add send0xx as a contributor for bug ([#946](https://github.com/christianhelle/refitter/pull/946)) (@allcontributors[bot])
- Improve code coverage to >90% ([#941](https://github.com/christianhelle/refitter/pull/941)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency polly to 8.6.6 ([#935](https://github.com/christianhelle/refitter/pull/935)) (@renovate[bot])
- Update dependency TUnit to 1.18.21 ([#934](https://github.com/christianhelle/refitter/pull/934)) (@renovate[bot])
- Fix smoke tests: --interface-only variant missing using directive for contract types ([#933](https://github.com/christianhelle/refitter/pull/933)) (@Copilot)
- chore(deps): update actions/upload-artifact action to v7 - autoclosed ([#911](https://github.com/christianhelle/refitter/pull/911)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 10.1.4 ([#902](https://github.com/christianhelle/refitter/pull/902)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.18.9 ([#903](https://github.com/christianhelle/refitter/pull/903)) (@renovate[bot])
- Bump actions/upload-artifact from 6 to 7 ([#912](https://github.com/christianhelle/refitter/pull/912)) (@dependabot[bot])
- Bump actions/checkout from 4 to 6 ([#919](https://github.com/christianhelle/refitter/pull/919)) (@dependabot[bot])
- Bump actions/github-script from 7 to 8 ([#920](https://github.com/christianhelle/refitter/pull/920)) (@dependabot[bot])
- Improve Smoke Tests execution time ([#915](https://github.com/christianhelle/refitter/pull/915)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add vgmello as a contributor for code ([#909](https://github.com/christianhelle/refitter/pull/909)) (@allcontributors[bot])
- Update dependency Swashbuckle.AspNetCore to 10.1.3 ([#889](https://github.com/christianhelle/refitter/pull/889)) (@renovate[bot])
- Update dependency TUnit to 1.15.11 ([#899](https://github.com/christianhelle/refitter/pull/899)) (@renovate[bot])
- Update dependency coverlet.collector to v8 ([#901](https://github.com/christianhelle/refitter/pull/901)) (@renovate[bot])
- Update dependency FluentAssertions to 7.2.1 ([#894](https://github.com/christianhelle/refitter/pull/894)) (@renovate[bot])
- Update dotnet monorepo ([#891](https://github.com/christianhelle/refitter/pull/891)) (@renovate[bot])
- Update dependency TUnit to 1.13.60 ([#865](https://github.com/christianhelle/refitter/pull/865)) (@renovate[bot])
- Fix MSBuild workflow ([#898](https://github.com/christianhelle/refitter/pull/898)) ([@christianhelle](https://github.com/christianhelle/))
- Update ghcr.io/devcontainers/features/powershell Docker tag to v2 ([#895](https://github.com/christianhelle/refitter/pull/895)) (@renovate[bot])
- Fix build workflow: add dotnet restore before dotnet msbuild in Prepare step ([#892](https://github.com/christianhelle/refitter/pull/892)) (@Copilot)
- Update dependency ruby to v4.0.1 ([#866](https://github.com/christianhelle/refitter/pull/866)) (@renovate[bot])
- Update dotnet monorepo ([#835](https://github.com/christianhelle/refitter/pull/835)) (@renovate[bot])
- Update Dependencies ([#886](https://github.com/christianhelle/refitter/pull/886)) ([@christianhelle](https://github.com/christianhelle/))

### Features
- Special-case the default .refitter filename before deriving OutputFilename ([#1002](https://github.com/christianhelle/refitter/pull/1002)) (@coderabbitai[bot])
- Microsoft.OpenApi v3.4 ([#945](https://github.com/christianhelle/refitter/pull/945)) ([@christianhelle](https://github.com/christianhelle/))
- Improve OpenAPI parse + codegen throughput by removing avoidable allocations and repeated regex work ([#937](https://github.com/christianhelle/refitter/pull/937)) (@Copilot)
- Sanitize malformed schema type names without renaming clean schemas ([#1085](https://github.com/christianhelle/refitter/pull/1085)) ([@christianhelle](https://github.com/christianhelle/))
- Tighten warning handling across Refitter builds ([#1079](https://github.com/christianhelle/refitter/pull/1079)) ([@christianhelle](https://github.com/christianhelle/))
- Handle equivalent duplicate schemas in multi-spec merge ([#1076](https://github.com/christianhelle/refitter/pull/1076)) ([@christianhelle](https://github.com/christianhelle/))
- Harden .refitter settings deserialization and output path handling ([#1000](https://github.com/christianhelle/refitter/pull/1000)) ([@christianhelle](https://github.com/christianhelle/))
- Verify alias handling and sanitize PascalCase properties ([#997](https://github.com/christianhelle/refitter/pull/997)) ([@christianhelle](https://github.com/christianhelle/))
- Enhance schema alias handling and property name generation ([#996](https://github.com/christianhelle/refitter/pull/996)) ([@christianhelle](https://github.com/christianhelle/))
- Made Header Parameters for Security Schemes safe to use as C# variable name ([#977](https://github.com/christianhelle/refitter/pull/977)) ([@smoerijf](https://github.com/smoerijf/))
- Add debug logging for source generator when searching for .refitter files ([#743](https://github.com/christianhelle/refitter/pull/743)) ([@codymullins](https://github.com/codymullins/))
- Fix recursive schema stack overflows ([#971](https://github.com/christianhelle/refitter/pull/971)) ([@christianhelle](https://github.com/christianhelle/))
- Add PropertyNamingPolicy support for JSON property naming ([#969](https://github.com/christianhelle/refitter/pull/969)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency tunit to 1.20.0 ([#962](https://github.com/christianhelle/refitter/pull/962)) (@renovate[bot])
- Add custom format mappings configuration ([#927](https://github.com/christianhelle/refitter/pull/927)) ([@christianhelle](https://github.com/christianhelle/))
- Fix multipart form-data parameter extraction ([#928](https://github.com/christianhelle/refitter/pull/928)) ([@christianhelle](https://github.com/christianhelle/))
- Fix #580: Nullable strings marked correctly ([#921](https://github.com/christianhelle/refitter/pull/921)) ([@christianhelle](https://github.com/christianhelle/))
- Fix #635: Refactor source generator to use context.AddSource() ([#923](https://github.com/christianhelle/refitter/pull/923)) ([@christianhelle](https://github.com/christianhelle/))
- Fix #672: MultipleInterfaces ByTag method naming scoped per-interface ([#922](https://github.com/christianhelle/refitter/pull/922)) ([@christianhelle](https://github.com/christianhelle/))
- Add Unicode support for XML doc comment generation ([#948](https://github.com/christianhelle/refitter/pull/948)) ([@christianhelle](https://github.com/christianhelle/))
- Fix broken CLI tool help text ([#940](https://github.com/christianhelle/refitter/pull/940)) ([@christianhelle](https://github.com/christianhelle/))
- Move [JsonConverter] from enum properties to enum types ([#938](https://github.com/christianhelle/refitter/pull/938)) ([@christianhelle](https://github.com/christianhelle/))
- Fix numeric suffix added to interface method names in ByTag mode ([#914](https://github.com/christianhelle/refitter/pull/914)) (@Copilot)
- Fix PR #897 review feedback and add comprehensive bearer auth tests ([#936](https://github.com/christianhelle/refitter/pull/936)) ([@christianhelle](https://github.com/christianhelle/))
- Add option for Method Level Authorization header attribute ([#897](https://github.com/christianhelle/refitter/pull/897)) ([@Roflincopter](https://github.com/Roflincopter/))
- Fix: Base type not generated for types using oneOf with discriminator ([#906](https://github.com/christianhelle/refitter/pull/906)) (@Copilot)
- Fix SonarCloud Code Quality Issues ([#932](https://github.com/christianhelle/refitter/pull/932)) (@Copilot)
- Migrate from Microsoft.OpenApi.Readers 1.x to Microsoft.OpenApi 3.x ([#907](https://github.com/christianhelle/refitter/pull/907)) ([@vgmello](https://github.com/vgmello/))
- Add support for generating a single client from multiple OpenAPI specifications ([#904](https://github.com/christianhelle/refitter/pull/904)) (@Copilot)
- Update refit monorepo to v10 (major) ([#893](https://github.com/christianhelle/refitter/pull/893)) (@renovate[bot])
- Fix null reference and XML escaping in XmlDocumentationGenerator ([#890](https://github.com/christianhelle/refitter/pull/890)) (@Copilot)
- Read group documentation from document tags. ([#887](https://github.com/christianhelle/refitter/pull/887)) ([@DJ4ddi](https://github.com/DJ4ddi/))
- Fix numeric format with pattern quirk - infer type from format for all numeric types ([#869](https://github.com/christianhelle/refitter/pull/869)) (@Copilot)

### Closed Issues
- Class name not generated if schema contains non alphanumeric character ([#1083](https://github.com/christianhelle/refitter/issues/1083)) ([@umair-me](https://github.com/umair-me/))
- AnyType + BodySerializationMethod ([#423](https://github.com/christianhelle/refitter/issues/423)) ([@MeikelLP](https://github.com/MeikelLP/))
- [v2.0 audit] Tracking epic — 46 findings since 1.7.3 ([#1057](https://github.com/christianhelle/refitter/issues/1057)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L2] OpenApiPath remains null! when OpenApiPaths is set → NRE for library consumers ([#1045](https://github.com/christianhelle/refitter/issues/1045)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L13] IdentifierUtils.Counted uses fresh HashSet per GenerateCode() call ([#1056](https://github.com/christianhelle/refitter/issues/1056)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M15] Spectre.Console.Cli 0.53 → 0.55 pre-1.0 minor bump may shift CLI parsing ([#1042](https://github.com/christianhelle/refitter/issues/1042)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M5] InlineJsonConverters semantics silently changed: per-property → per-type (custom JsonNamingPolicy regression risk) ([#1032](https://github.com/christianhelle/refitter/issues/1032)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L4] MSBuild task does regex-based JSON parsing of .refitter files ([#1047](https://github.com/christianhelle/refitter/issues/1047)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M16] CLI --generate-authentication-header changed from bool flag to enum value (silent script breakage) ([#1043](https://github.com/christianhelle/refitter/issues/1043)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M14] MSBuild task: dotnet --list-runtimes invocation is fragile (NRE, unquoted args, no fallback when target TFM dll missing) ([#1041](https://github.com/christianhelle/refitter/issues/1041)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M12] GetQueryParameters mutates the shared operationModel.Parameters collection ([#1039](https://github.com/christianhelle/refitter/issues/1039)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M7] Merge mutates input documents[0] and silently drops conflicting paths/schemas without warning ([#1034](https://github.com/christianhelle/refitter/issues/1034)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M6] Hard-coded \n in regex replacement → mixed CRLF/LF on Windows ([#1033](https://github.com/christianhelle/refitter/issues/1033)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M2] SourceGenerator user-visible warnings only emit to Debug.WriteLine (no-op in Release) ([#1029](https://github.com/christianhelle/refitter/issues/1029)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M1] SourceGenerator pipeline output uses List<Diagnostic> (defeats incremental caching) ([#1028](https://github.com/christianhelle/refitter/issues/1028)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H10] Auto-enabling GenerateOptionalPropertiesAsNullable is a silent breaking shape change ([#1026](https://github.com/christianhelle/refitter/issues/1026)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H8] Refit major bump 9 → 10 silently leaks to Refitter.SourceGenerator consumers ([#1024](https://github.com/christianhelle/refitter/issues/1024)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H9] Microsoft.OpenApi.Readers 1.x → 3.x silently changes parsing/codegen for users ([#1025](https://github.com/christianhelle/refitter/issues/1025)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H7] MSBuild IncludePatterns is substring-matched, over-includes files ([#1023](https://github.com/christianhelle/refitter/issues/1023)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H6] MSBuild predicted output paths diverge from CLI actual paths → silent missing compile items ([#1022](https://github.com/christianhelle/refitter/issues/1022)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H1] JsonSerializerContextGenerator emits non-compiling AOT context (generics, namespaces, polymorphism, nested types) ([#1017](https://github.com/christianhelle/refitter/issues/1017)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L12] Reordering of interface-generator construction in Generate() is correct but fragile ([#1055](https://github.com/christianhelle/refitter/issues/1055)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L11] OpenApiDocumentFactory.CreateAsync(IEnumerable<string>) throws wrong exception type on null ([#1054](https://github.com/christianhelle/refitter/issues/1054)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L10] IdentifierUtils.ReservedKeywords incomplete; Sanitize() does not escape keywords ([#1053](https://github.com/christianhelle/refitter/issues/1053)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L9] OperationNameGenerator.CheckForDuplicateOperationIds runs full pipeline twice in constructor ([#1052](https://github.com/christianhelle/refitter/issues/1052)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L8] XmlDocumentationGenerator.DecodeJsonEscapedText mishandles malformed \u sequences ([#1051](https://github.com/christianhelle/refitter/issues/1051)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L7] Enum-deserialization errors in .refitter give unhelpful JsonException ([#1050](https://github.com/christianhelle/refitter/issues/1050)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L6] Library code missing ConfigureAwait(false) — sync-over-async deadlock risk for hosted callers ([#1049](https://github.com/christianhelle/refitter/issues/1049)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L5] CLI reads .refitter twice (validator + execute), risks drift ([#1048](https://github.com/christianhelle/refitter/issues/1048)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L3] Default OpenApiPaths = Array.Empty<string>() round-trips into saved settings as "openApiPaths": [] ([#1046](https://github.com/christianhelle/refitter/issues/1046)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][L1] OpenApiPath + OpenApiPaths precedence is silent; no validation ([#1044](https://github.com/christianhelle/refitter/issues/1044)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M13] Static HttpClient has no timeout, no cancellation, no User-Agent ([#1040](https://github.com/christianhelle/refitter/issues/1040)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M11] CustomCSharpTypeResolver appends ? to mapped reference-type aliases regardless of nullable-reference-type setting ([#1038](https://github.com/christianhelle/refitter/issues/1038)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M10] RefitInterfaceImports.GenerateNamespaceImports throws on empty namespace list ([#1037](https://github.com/christianhelle/refitter/issues/1037)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M9] ReOrderNullableParameters mis-classifies generic parameters that contain ? ([#1036](https://github.com/christianhelle/refitter/issues/1036)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M4] ValidateOpenApiSpec does not resolve relative spec paths from settings-file directory ([#1031](https://github.com/christianhelle/refitter/issues/1031)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M3] SettingsValidator only validates the first entry of openApiPaths ([#1030](https://github.com/christianhelle/refitter/issues/1030)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H11] RefitInterfaceGenerator NRE when an OpenAPI response has no content ([#1027](https://github.com/christianhelle/refitter/issues/1027)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H4] Dynamic-querystring constructor self-assigns when parameter name starts with non-letter ([#1020](https://github.com/christianhelle/refitter/issues/1020)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H3] Security-scheme header parameter name not safely sanitized ([#1019](https://github.com/christianhelle/refitter/issues/1019)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][C6] Multi-spec merge silently drops all schemas when first spec has no components ([#1016](https://github.com/christianhelle/refitter/issues/1016)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][M8] XML doc emission does not escape user-supplied parameter / dynamic-querystring descriptions ([#1035](https://github.com/christianhelle/refitter/issues/1035)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H5] CLI: --output / -o no longer overrides settings-file outputFolder (script regression) ([#1021](https://github.com/christianhelle/refitter/issues/1021)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][H2] ParameterExtractor.ConvertToVariableName produces invalid C# identifiers (multipart form-data fields) ([#1018](https://github.com/christianhelle/refitter/issues/1018)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][C5] ConvertOneOfWithDiscriminatorToAllOf NRE on Swagger 2 / OpenAPI 3 docs without components ([#1015](https://github.com/christianhelle/refitter/issues/1015)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][C4] Forced JsonStringEnumConverter injection breaks Newtonsoft users and silently regresses internal enums ([#1014](https://github.com/christianhelle/refitter/issues/1014)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][C3] ContractTypeSuffixApplier corrupts code via raw word-boundary regex (renames members, comments, strings; double-suffix on rerun) ([#1013](https://github.com/christianhelle/refitter/issues/1013)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][C2] MSBuild task swallows CLI failures; build always reports success with stale/missing output ([#1012](https://github.com/christianhelle/refitter/issues/1012)) ([@christianhelle](https://github.com/christianhelle/))
- [v2.0 audit][C1] SourceGenerator: hint-name collisions when two .refitter files share a filename ([#1011](https://github.com/christianhelle/refitter/issues/1011)) ([@christianhelle](https://github.com/christianhelle/))
- Refitter.MSBuild 1.7.3 on .NET 10 ignores output file path ([#998](https://github.com/christianhelle/refitter/issues/998)) ([@Timovzl](https://github.com/Timovzl/))
- OpenApi client generate fails with System.ArgumentException: An item with the same key has already been added ([#991](https://github.com/christianhelle/refitter/issues/991)) ([@dimyle](https://github.com/dimyle/))
- OpenApi client generates invalid schema property name if it starts with a digit ([#992](https://github.com/christianhelle/refitter/issues/992)) ([@dimyle](https://github.com/dimyle/))
- how to keep contract Property Name as original name without Serialization ? ([#967](https://github.com/christianhelle/refitter/issues/967)) ([@naji-makhoul](https://github.com/naji-makhoul/))
- StackOverflowException in recursive schema traversal ([#973](https://github.com/christianhelle/refitter/issues/973)) ([@christianhelle](https://github.com/christianhelle/))
- Config parameter to add suffix to contract types ([#193](https://github.com/christianhelle/refitter/issues/193)) ([@naaeef](https://github.com/naaeef/))
- Non-ASCII response descriptions become \uXXXX in XML comments ([#944](https://github.com/christianhelle/refitter/issues/944)) ([@send0xx](https://github.com/send0xx/))
- Refitter failed to write generated code: System.IO.IOException: The process cannot access the file 'Generated.cs' because it is being used by another process. ([#520](https://github.com/christianhelle/refitter/issues/520)) ([@fabioloreggian](https://github.com/fabioloreggian/))
- Hyphens with JsonStringEnumConverter results in `JSON value could not be converted` ([#300](https://github.com/christianhelle/refitter/issues/300)) ([@Xeevis](https://github.com/Xeevis/))
- The using of StringEnumConverter end up generating unserializable data when different NamingPolicy is needed ([#178](https://github.com/christianhelle/refitter/issues/178)) ([@attilah](https://github.com/attilah/))
- Add SourceGenerator support to the standalone tool ([#179](https://github.com/christianhelle/refitter/issues/179)) ([@attilah](https://github.com/attilah/))
- Source generator does not work in .Net 8 ([#310](https://github.com/christianhelle/refitter/issues/310)) ([@plavoie-nms](https://github.com/plavoie-nms/))
- Code Generator adds numeric suffix to Interface method name when not needed ([#361](https://github.com/christianhelle/refitter/issues/361)) ([@dammitjanet](https://github.com/dammitjanet/))
- Base type not generated for types specified by oneOf in the schema ([#175](https://github.com/christianhelle/refitter/issues/175)) ([@attilah](https://github.com/attilah/))
- Resolve SonarCloud Code Quality Issues ([#931](https://github.com/christianhelle/refitter/issues/931)) ([@christianhelle](https://github.com/christianhelle/))
- The client parameter type's names occur wrong when multipart is include. ([#231](https://github.com/christianhelle/refitter/issues/231)) ([@safakkesikci](https://github.com/safakkesikci/))
- Support custom format-mappings via Key-Value configuration ([#438](https://github.com/christianhelle/refitter/issues/438)) ([@kirides](https://github.com/kirides/))
- Multipart endpoint [FromForm] decorated argument is missing from signature ([#222](https://github.com/christianhelle/refitter/issues/222)) ([@fearef](https://github.com/fearef/))
- Build errors when combined with `Microsoft.Extensions.ApiDescription.Server` ([#635](https://github.com/christianhelle/refitter/issues/635)) ([@qrzychu](https://github.com/qrzychu/))
- .refitter - "mutipleInterfaces": "ByTag" increments number at the end of Method Name globally instead of being related to its interface ([#672](https://github.com/christianhelle/refitter/issues/672)) ([@MrScottyTay](https://github.com/MrScottyTay/))
- Nullable Strings not being marked correctly ([#580](https://github.com/christianhelle/refitter/issues/580)) ([@JamesFieldist](https://github.com/JamesFieldist/))
- Generate the client from multiple versions ([#350](https://github.com/christianhelle/refitter/issues/350)) ([@christophergoltz](https://github.com/christophergoltz/))
- Failing CLI example with confusing error message ([#847](https://github.com/christianhelle/refitter/issues/847)) ([@lilinus](https://github.com/lilinus/))
- format: int32 quirk => Serializes to "object" when open api spec contains pattern ([#867](https://github.com/christianhelle/refitter/issues/867)) ([@rm-code](https://github.com/rm-code/))


## [1.7.3](https://github.com/christianhelle/refitter/releases/tag/1.7.3) (2026-01-25)

### Merged Pull Requests
- Add comprehensive Docker CLI documentation ([#884](https://github.com/christianhelle/refitter/pull/884)) (@Copilot)
- Add Docker Hub publishing to release workflow ([#883](https://github.com/christianhelle/refitter/pull/883)) (@Copilot)

### Features
- Update to return HttpResponseMessage for file downloads ([#877](https://github.com/christianhelle/refitter/pull/877)) ([@frogcrush](https://github.com/frogcrush/))
- Add support for systems running only .NET 10.0 (without .NET 8.0 or 9.0) in Refitter.MSBuild ([#882](https://github.com/christianhelle/refitter/pull/882)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Refitter.MSBuild Support .NET 10 ([#881](https://github.com/christianhelle/refitter/issues/881)) ([@ghost](https://github.com/ghost/))


## [1.7.2](https://github.com/christianhelle/refitter/releases/tag/1.7.2) (2026-01-21)

### Merged Pull Requests
- docs: add frogcrush as a contributor for code ([#878](https://github.com/christianhelle/refitter/pull/878)) (@allcontributors[bot])
- Migrate solution files from .sln to .slnx format ([#876](https://github.com/christianhelle/refitter/pull/876)) (@Copilot)
- Fix issue with randomly failing tests to due parallel execution ([#872](https://github.com/christianhelle/refitter/pull/872)) ([@christianhelle](https://github.com/christianhelle/))
- Add unit tests for WriteRefitterSettingsFile functionality ([#860](https://github.com/christianhelle/refitter/pull/860)) (@Copilot)
- chore(deps): update dependency tunit to 1.9.2 ([#863](https://github.com/christianhelle/refitter/pull/863)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.7.7 ([#862](https://github.com/christianhelle/refitter/pull/862)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.6.28 ([#857](https://github.com/christianhelle/refitter/pull/857)) (@renovate[bot])
- chore(deps): update dependency ruby to v4 ([#858](https://github.com/christianhelle/refitter/pull/858)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 10.1.0 ([#853](https://github.com/christianhelle/refitter/pull/853)) (@renovate[bot])
- docs: add 0x2badc0de as a contributor for bug ([#856](https://github.com/christianhelle/refitter/pull/856)) (@allcontributors[bot])
- chore(deps): update dependency tunit to 1.6.0 ([#852](https://github.com/christianhelle/refitter/pull/852)) (@renovate[bot])
- chore(deps): update dependency tunit to 1.5.70 ([#837](https://github.com/christianhelle/refitter/pull/837)) (@renovate[bot])
- docs: add lilinus as a contributor for code ([#849](https://github.com/christianhelle/refitter/pull/849)) (@allcontributors[bot])
- chore(deps): update dependency ruby to v3.4.8 ([#845](https://github.com/christianhelle/refitter/pull/845)) (@renovate[bot])

### Features
- support custom nswag template directory #844 ([#854](https://github.com/christianhelle/refitter/pull/854)) ([@kmc059000](https://github.com/kmc059000/))
- Create .refitter settings file as part of output ([#859](https://github.com/christianhelle/refitter/pull/859)) ([@christianhelle](https://github.com/christianhelle/))
- Fix integerType enum deserialization issue ([#855](https://github.com/christianhelle/refitter/pull/855)) ([@christianhelle](https://github.com/christianhelle/))
- Fix missing method parameter XML code-documentation ([#850](https://github.com/christianhelle/refitter/pull/850)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Improve Immutable Records ergonomics ([#844](https://github.com/christianhelle/refitter/issues/844)) ([@kmc059000](https://github.com/kmc059000/))
- integerType parsing in settings file fails ([#851](https://github.com/christianhelle/refitter/issues/851)) ([@0x2badc0de](https://github.com/0x2badc0de/))
- CS1573 : Method parameter has no matching XML comment ([#846](https://github.com/christianhelle/refitter/issues/846)) ([@lilinus](https://github.com/lilinus/))


## [1.7.1](https://github.com/christianhelle/refitter/releases/tag/1.7.1) (2025-12-16)

### Merged Pull Requests
- docs: add kmc059000 as a contributor for ideas, and code ([#842](https://github.com/christianhelle/refitter/pull/842)) (@allcontributors[bot])
- Bump actions/upload-artifact from 5 to 6 ([#838](https://github.com/christianhelle/refitter/pull/838)) (@dependabot[bot])
- Update dependency TUnit to 1.5.37 ([#836](https://github.com/christianhelle/refitter/pull/836)) (@renovate[bot])
- Update dotnet monorepo ([#834](https://github.com/christianhelle/refitter/pull/834)) (@renovate[bot])
- Update dependency TUnit to 1.5.6 ([#833](https://github.com/christianhelle/refitter/pull/833)) (@renovate[bot])
- Update dependency TUnit to 1.5.0 ([#832](https://github.com/christianhelle/refitter/pull/832)) (@renovate[bot])
- chore(deps): update dependency spectre.console.cli to 0.53.1 ([#827](https://github.com/christianhelle/refitter/pull/827)) (@renovate[bot])
- Fix typo in class name and Spectre.Console markup escaping issue ([#828](https://github.com/christianhelle/refitter/pull/828)) (@Copilot)
- chore(deps): update dependency polly to 8.6.5 ([#826](https://github.com/christianhelle/refitter/pull/826)) (@renovate[bot])
- Bump actions/checkout from 5 to 6 ([#825](https://github.com/christianhelle/refitter/pull/825)) (@dependabot[bot])
- chore(deps): update nswag monorepo to 14.6.3 ([#824](https://github.com/christianhelle/refitter/pull/824)) (@renovate[bot])
- chore(deps): update dependency microsoft.build.utilities.core to v18 ([#821](https://github.com/christianhelle/refitter/pull/821)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 10.0.1 ([#820](https://github.com/christianhelle/refitter/pull/820)) (@renovate[bot])
- docs: add karoberts as a contributor for bug ([#818](https://github.com/christianhelle/refitter/pull/818)) (@allcontributors[bot])
- Fix string escaping, null safety, and numeric literals in optional parameter default values ([#804](https://github.com/christianhelle/refitter/pull/804)) (@Copilot)
- chore(deps): update dependency microsoft.extensions.http.resilience to v10 ([#815](https://github.com/christianhelle/refitter/pull/815)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to v10 ([#816](https://github.com/christianhelle/refitter/pull/816)) (@renovate[bot])
- Update Spectre.Console.Cli to 0.53.0 ([#814](https://github.com/christianhelle/refitter/pull/814)) (@Copilot)
- chore(deps): update dotnet monorepo to v10 (major) ([#813](https://github.com/christianhelle/refitter/pull/813)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to 18.0.1 ([#808](https://github.com/christianhelle/refitter/pull/808)) (@renovate[bot])
- docs: add mhartmair-cubido as a contributor for bug ([#807](https://github.com/christianhelle/refitter/pull/807)) (@allcontributors[bot])

### Features
- allow omitting certain operation headers #840 ([#841](https://github.com/christianhelle/refitter/pull/841)) ([@kmc059000](https://github.com/kmc059000/))
- Migrate unit tests from xUnit to TUnit ([#830](https://github.com/christianhelle/refitter/pull/830)) ([@christianhelle](https://github.com/christianhelle/))
- Refit v9.0.2 ([#829](https://github.com/christianhelle/refitter/pull/829)) (@renovate[bot])
- Add .NET 10 support ([#822](https://github.com/christianhelle/refitter/pull/822)) ([@christianhelle](https://github.com/christianhelle/))
- Fix missing XML doc for CancellationToken ([#819](https://github.com/christianhelle/refitter/pull/819)) ([@christianhelle](https://github.com/christianhelle/))
- Fix incorrect casing on multi-part form data parameters ([#806](https://github.com/christianhelle/refitter/pull/806)) ([@christianhelle](https://github.com/christianhelle/))
- Optional parameters with default values ([#803](https://github.com/christianhelle/refitter/pull/803)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Omit certain operation headers and include all others ([#840](https://github.com/christianhelle/refitter/issues/840)) ([@kmc059000](https://github.com/kmc059000/))
- Using cancellation tokens with xml doc comments plus TreatWarningsAsErrors and documentation file ([#817](https://github.com/christianhelle/refitter/issues/817)) ([@karoberts](https://github.com/karoberts/))
- Asana API specs strange naming ([#364](https://github.com/christianhelle/refitter/issues/364)) ([@johnnypea](https://github.com/johnnypea/))
- SourceGenerator 1.5 and newer causes build error with Visual Studio 2022 ([#627](https://github.com/christianhelle/refitter/issues/627)) ([@Jappinen](https://github.com/Jappinen/))
- Multipart form data parameters wrong casing ([#805](https://github.com/christianhelle/refitter/issues/805)) ([@mhartmair-cubido](https://github.com/mhartmair-cubido/))
- Use of non generic `JsonStringEnumConverter` prohibits usage of Json-SourceGenerationContext ([#778](https://github.com/christianhelle/refitter/issues/778)) ([@dbhjoh](https://github.com/dbhjoh/))
- Improved handling of optional parameters ([#448](https://github.com/christianhelle/refitter/issues/448)) ([@frogcrush](https://github.com/frogcrush/))


## [1.7.0](https://github.com/christianhelle/refitter/releases/tag/1.7.0) (2025-11-07)

### Merged Pull Requests
- Update actions/upload-artifact action to v5 ([#798](https://github.com/christianhelle/refitter/pull/798)) (@renovate[bot])
- Update Smoke Tests workflow trigger ([#791](https://github.com/christianhelle/refitter/pull/791)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add HGCollier as a contributor for ideas ([#790](https://github.com/christianhelle/refitter/pull/790)) (@allcontributors[bot])
- docs: add 7amou3 as a contributor for ideas ([#789](https://github.com/christianhelle/refitter/pull/789)) (@allcontributors[bot])
- Re-format code ([#788](https://github.com/christianhelle/refitter/pull/788)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add christophdebaene as a contributor for bug ([#785](https://github.com/christianhelle/refitter/pull/785)) (@allcontributors[bot])
- Fix Codecov workflow to generate and upload coverage reports correctly ([#782](https://github.com/christianhelle/refitter/pull/782)) (@Copilot)
- chore(deps): update dependency microsoft.build.utilities.core to 17.14.28 ([#781](https://github.com/christianhelle/refitter/pull/781)) (@renovate[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.6.5 ([#776](https://github.com/christianhelle/refitter/pull/776)) (@renovate[bot])
- chore(deps): update dependency ruby to v3.4.7 ([#777](https://github.com/christianhelle/refitter/pull/777)) (@renovate[bot])
- chore(deps): update dependency spectre.console.cli to 0.52.0 ([#779](https://github.com/christianhelle/refitter/pull/779)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#780](https://github.com/christianhelle/refitter/pull/780)) (@renovate[bot])

### Features
- Nswag 14.6.2 ([#800](https://github.com/christianhelle/refitter/pull/800)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for customizing the default Integer format ([#792](https://github.com/christianhelle/refitter/pull/792)) ([@christianhelle](https://github.com/christianhelle/))
- Improve OpenAPI Description handling ([#787](https://github.com/christianhelle/refitter/pull/787)) ([@christianhelle](https://github.com/christianhelle/))
- Add option to remove [JsonConverter(typeof(JsonStringEnumConverter))] from generated contracts ([#786](https://github.com/christianhelle/refitter/pull/786)) ([@christianhelle](https://github.com/christianhelle/))
- Fix Multipart file array support ([#784](https://github.com/christianhelle/refitter/pull/784)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- When openapi not contains format field for integer type, it is generated as Int32 C# equivalent type ([#167](https://github.com/christianhelle/refitter/issues/167)) ([@vinaymadupathi](https://github.com/vinaymadupathi/))
- If description has /n the Generator dont add /// to comment the line for QueryParameter classes ([#613](https://github.com/christianhelle/refitter/issues/613)) ([@Fargekritt](https://github.com/Fargekritt/))
- Option to Disable JsonStringEnumConverter Attributes in Refitter Code Generation ([#652](https://github.com/christianhelle/refitter/issues/652)) ([@7amou3](https://github.com/7amou3/))
- Multipart file array generates IEnumerable<FileParameter> instead of IEnumerable<StreamPart> ([#783](https://github.com/christianhelle/refitter/issues/783)) ([@christophdebaene](https://github.com/christophdebaene/))
- Refitter.MSBuild 1.6.4 - Can't generate from .refitter file ([#763](https://github.com/christianhelle/refitter/issues/763)) ([@christianhelle](https://github.com/christianhelle/))


## [1.6.5](https://github.com/christianhelle/refitter/releases/tag/1.6.5) (2025-10-06)

### Merged Pull Requests
- chore(deps): update dependency polly to 8.6.4 ([#769](https://github.com/christianhelle/refitter/pull/769)) (@renovate[bot])
- chore(deps): update dependency xunit.runner.visualstudio to 3.1.5 ([#770](https://github.com/christianhelle/refitter/pull/770)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to v18 ([#774](https://github.com/christianhelle/refitter/pull/774)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#742](https://github.com/christianhelle/refitter/pull/742)) (@renovate[bot])
- chore(deps): update dependency newtonsoft.json to 13.0.4 ([#748](https://github.com/christianhelle/refitter/pull/748)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 9.0.6 ([#771](https://github.com/christianhelle/refitter/pull/771)) (@renovate[bot])
- chore(deps): update dependency system.reactive to 6.1.0 ([#775](https://github.com/christianhelle/refitter/pull/775)) (@renovate[bot])
- docs: add 0xced as a contributor for code ([#773](https://github.com/christianhelle/refitter/pull/773)) (@allcontributors[bot])
- docs: add david-pw as a contributor for code ([#768](https://github.com/christianhelle/refitter/pull/768)) (@allcontributors[bot])
- docs: add eoma-knowit as a contributor for code ([#766](https://github.com/christianhelle/refitter/pull/766)) (@allcontributors[bot])
- docs: add david-pw as a contributor for bug ([#764](https://github.com/christianhelle/refitter/pull/764)) (@allcontributors[bot])

### Features
- chore: add ability to skip-validation + simplify unicode logging ([#767](https://github.com/christianhelle/refitter/pull/767)) ([@ghost](https://github.com/ghost/))
- Use NSwag's built-in System.Text.Json polymorphic serialization ([#772](https://github.com/christianhelle/refitter/pull/772)) ([@0xced](https://github.com/0xced/))
- Do not remove colon from url paths, verify they're not present in operation names ([#765](https://github.com/christianhelle/refitter/pull/765)) ([@eoma-knowit](https://github.com/eoma-knowit/))


## [1.6.4](https://github.com/christianhelle/refitter/releases/tag/1.6.4) (2025-09-23)

### Merged Pull Requests
- docs: add marcohern as a contributor for ideas ([#760](https://github.com/christianhelle/refitter/pull/760)) (@allcontributors[bot])
- docs: add marcohern as a contributor for bug ([#758](https://github.com/christianhelle/refitter/pull/758)) (@allcontributors[bot])
- Fix SonarCloud maintainability issues - eliminate code duplication and improve code quality ([#753](https://github.com/christianhelle/refitter/pull/753)) (@Copilot)

### Features
- Update --operation-name-template implementation to replace all {operationName} instances with Execute ([#759](https://github.com/christianhelle/refitter/pull/759)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Explicitly setting multipleInterfaces = "ByEndpoint" causes Refitter to render names literally "{operationName}Async" ([#757](https://github.com/christianhelle/refitter/issues/757)) ([@marcohern](https://github.com/marcohern/))
- Fix SonarCloud  issues ([#752](https://github.com/christianhelle/refitter/issues/752)) ([@christianhelle](https://github.com/christianhelle/))


## [1.6.3](https://github.com/christianhelle/refitter/releases/tag/1.6.3) (2025-09-18)

### Merged Pull Requests
- Update dependency Refitter.SourceGenerator to 1.6.3 ([#755](https://github.com/christianhelle/refitter/pull/755)) (@renovate[bot])
- chore(deps): update dependency spectre.console.cli to 0.51.1 ([#741](https://github.com/christianhelle/refitter/pull/741)) (@renovate[bot])
- Bump actions/setup-dotnet from 4 to 5 ([#738](https://github.com/christianhelle/refitter/pull/738)) (@dependabot[bot])
- Bump actions/github-script from 7 to 8 ([#740](https://github.com/christianhelle/refitter/pull/740)) (@dependabot[bot])
- chore(deps): update dependency system.reactive to 6.0.2 ([#736](https://github.com/christianhelle/refitter/pull/736)) (@renovate[bot])
- chore(deps): update dependency polly to 8.6.3 ([#732](https://github.com/christianhelle/refitter/pull/732)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 9.0.4 ([#733](https://github.com/christianhelle/refitter/pull/733)) (@renovate[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.6.2 ([#731](https://github.com/christianhelle/refitter/pull/731)) (@renovate[bot])

### Features
- Introduce --simple-output CLI argument ([#751](https://github.com/christianhelle/refitter/pull/751)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for systems running only .NET 9.0 (without .NET 8.0) in Refitter.MSBuild ([#746](https://github.com/christianhelle/refitter/pull/746)) ([@christianhelle](https://github.com/christianhelle/))
- Fix MSBuild task so that the generated code is included in the compilation ([#745](https://github.com/christianhelle/refitter/pull/745)) ([@christianhelle](https://github.com/christianhelle/))
- Revert NSwag back to v14.4.0 ([#734](https://github.com/christianhelle/refitter/pull/734)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Refitter Output is mangled and unreadable ([#750](https://github.com/christianhelle/refitter/issues/750)) ([@dammitjanet](https://github.com/dammitjanet/))


## [1.6.2](https://github.com/christianhelle/refitter/releases/tag/1.6.2) (2025-08-18)

### Merged Pull Requests
- chore(deps): update dependency xunit.runner.visualstudio to 3.1.4 ([#730](https://github.com/christianhelle/refitter/pull/730)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.resilience to 9.8.0 ([#728](https://github.com/christianhelle/refitter/pull/728)) (@renovate[bot])
- Bump actions/checkout from 4 to 5 ([#727](https://github.com/christianhelle/refitter/pull/727)) (@dependabot[bot])
- Add comprehensive GitHub Copilot instructions for Refitter repository ([#725](https://github.com/christianhelle/refitter/pull/725)) (@Copilot)
- chore(deps): update dotnet monorepo to 9.0.8 ([#723](https://github.com/christianhelle/refitter/pull/723)) (@renovate[bot])
- chore(deps): update dependency xunit.runner.visualstudio to 3.1.3 ([#721](https://github.com/christianhelle/refitter/pull/721)) (@renovate[bot])
- docs: add lilinus as a contributor for bug ([#717](https://github.com/christianhelle/refitter/pull/717)) (@allcontributors[bot])
- chore(deps): update dependency polly to 8.6.2 ([#716](https://github.com/christianhelle/refitter/pull/716)) (@renovate[bot])
- docs: add SWarnberg as a contributor for bug ([#714](https://github.com/christianhelle/refitter/pull/714)) (@allcontributors[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 9.0.3 ([#710](https://github.com/christianhelle/refitter/pull/710)) (@renovate[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.6.1 ([#711](https://github.com/christianhelle/refitter/pull/711)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#712](https://github.com/christianhelle/refitter/pull/712)) (@renovate[bot])

### Features
- ASCII Art Title ([#729](https://github.com/christianhelle/refitter/pull/729)) ([@christianhelle](https://github.com/christianhelle/))
- NSwag v14.5.0 ([#722](https://github.com/christianhelle/refitter/pull/722)) (@renovate[bot])
- Fix table alignments in CLI Output ([#720](https://github.com/christianhelle/refitter/pull/720)) ([@christianhelle](https://github.com/christianhelle/))
- Fix match path on cmd prompt ([#719](https://github.com/christianhelle/refitter/pull/719)) ([@christianhelle](https://github.com/christianhelle/))
- Fix missing namespace import ([#718](https://github.com/christianhelle/refitter/pull/718)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Setup CoPilot Instructions ([#724](https://github.com/christianhelle/refitter/issues/724)) ([@christianhelle](https://github.com/christianhelle/))
- match-path doesn't work from cmd prompt ([#713](https://github.com/christianhelle/refitter/issues/713)) ([@SWarnberg](https://github.com/SWarnberg/))
- Missing usings for separate contract/interface namespaces in same file ([#715](https://github.com/christianhelle/refitter/issues/715)) ([@lilinus](https://github.com/lilinus/))


## [1.6.1](https://github.com/christianhelle/refitter/releases/tag/1.6.1) (2025-07-08)

### Merged Pull Requests
- chore(deps): update dependency xunit.runner.visualstudio to 3.1.1 ([#708](https://github.com/christianhelle/refitter/pull/708)) (@renovate[bot])
- docs: add sb-chericks as a contributor for ideas, and bug ([#707](https://github.com/christianhelle/refitter/pull/707)) (@allcontributors[bot])
- Add console output screenshots to documentation ([#705](https://github.com/christianhelle/refitter/pull/705)) ([@christianhelle](https://github.com/christianhelle/))

### Features
- Ensure that Refit interfaces have a <summary> ([#709](https://github.com/christianhelle/refitter/pull/709)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Generated Refit Code Pragmas Start Above Interface ([#706](https://github.com/christianhelle/refitter/issues/706)) ([@sb-chericks](https://github.com/sb-chericks/))


## [1.6.0](https://github.com/christianhelle/refitter/releases/tag/1.6.0) (2025-06-17)

### Merged Pull Requests
- Update dependency Refitter.SourceGenerator to 1.6.0 ([#704](https://github.com/christianhelle/refitter/pull/704)) (@renovate[bot])
- Update dependency Polly to 8.6.1 ([#703](https://github.com/christianhelle/refitter/pull/703)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to v9 ([#702](https://github.com/christianhelle/refitter/pull/702)) (@renovate[bot])
- Fix typos and grammar issues in documentation ([#701](https://github.com/christianhelle/refitter/pull/701)) (@Copilot)
- Update dotnet monorepo ([#699](https://github.com/christianhelle/refitter/pull/699)) (@renovate[bot])
- Update dependency Polly to 8.6.0 ([#698](https://github.com/christianhelle/refitter/pull/698)) (@renovate[bot])
- Update dependency Refitter.SourceGenerator to 1.5.6 ([#696](https://github.com/christianhelle/refitter/pull/696)) (@renovate[bot])

### Features
- fix missing schema for dictionary keys ([#697](https://github.com/christianhelle/refitter/pull/697)) ([@kirides](https://github.com/kirides/))
- Fancy CLI output using  Spectre Console ([#695](https://github.com/christianhelle/refitter/pull/695)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Improve documentation ([#700](https://github.com/christianhelle/refitter/issues/700)) ([@christianhelle](https://github.com/christianhelle/))
- [Bug] Refitter generates invalid [Range] attribute for decimal properties starting from v1.5.2 ([#668](https://github.com/christianhelle/refitter/issues/668)) ([@tommieemeli](https://github.com/tommieemeli/))


## [1.5.6](https://github.com/christianhelle/refitter/releases/tag/1.5.6) (2025-06-07)

### Merged Pull Requests
- Update dependency Microsoft.NET.Test.Sdk to 17.14.1 ([#692](https://github.com/christianhelle/refitter/pull/692)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to 8.1.4 ([#691](https://github.com/christianhelle/refitter/pull/691)) (@renovate[bot])
- Resolve build warnings and add TreatWarningsAsErrors ([#689](https://github.com/christianhelle/refitter/pull/689)) (@Copilot)
- docs: add velvolue as a contributor for bug ([#687](https://github.com/christianhelle/refitter/pull/687)) (@allcontributors[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 8.1.2 ([#682](https://github.com/christianhelle/refitter/pull/682)) (@renovate[bot])
- Add Contribution Guidelines ([#679](https://github.com/christianhelle/refitter/pull/679)) (@Copilot)
- chore(deps): update dependency microsoft.net.test.sdk to 17.14.0 ([#680](https://github.com/christianhelle/refitter/pull/680)) (@renovate[bot])
- chore(deps): update dependency microsoft.build.utilities.core to 17.14.8 ([#676](https://github.com/christianhelle/refitter/pull/676)) (@renovate[bot])
- chore(deps): update dependency microsoft.build.utilities.core to 17.14.7 ([#675](https://github.com/christianhelle/refitter/pull/675)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#674](https://github.com/christianhelle/refitter/pull/674)) (@renovate[bot])
- docs: add MrScottyTay as a contributor for bug ([#673](https://github.com/christianhelle/refitter/pull/673)) (@allcontributors[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.5.5 ([#671](https://github.com/christianhelle/refitter/pull/671)) (@renovate[bot])

### Features
- Do not add both [Multipart] and "Content-Type: multipart/form-data" ([#693](https://github.com/christianhelle/refitter/pull/693)) ([@jaroslaw-dutka](https://github.com/jaroslaw-dutka/))
- Add .NET 9.0 to Target Frameworks ([#690](https://github.com/christianhelle/refitter/pull/690)) ([@christianhelle](https://github.com/christianhelle/))
- Use fully qualified type name in Class template ([#686](https://github.com/christianhelle/refitter/pull/686)) ([@velvolue](https://github.com/velvolue/))

### Closed Issues
- Generates Content-Type: multipart/form-data Header which breaks Multipart uploads ([#654](https://github.com/christianhelle/refitter/issues/654)) ([@dbhjoh](https://github.com/dbhjoh/))
- Support for .NET 9 ([#684](https://github.com/christianhelle/refitter/issues/684)) ([@jrr](https://github.com/jrr/))
- Resolve build warnings ([#688](https://github.com/christianhelle/refitter/issues/688)) ([@christianhelle](https://github.com/christianhelle/))
- Missing references when generating contracts only using polymorphic serialization ([#683](https://github.com/christianhelle/refitter/issues/683)) ([@velvolue](https://github.com/velvolue/))
- Contribution Guidelines ([#678](https://github.com/christianhelle/refitter/issues/678)) ([@christianhelle](https://github.com/christianhelle/))


## [1.5.5](https://github.com/christianhelle/refitter/releases/tag/1.5.5) (2025-05-05)

### Merged Pull Requests
- chore(deps): update dependency xunit.runner.visualstudio to 3.1.0 ([#670](https://github.com/christianhelle/refitter/pull/670)) (@renovate[bot])
- docs: add tommieemeli as a contributor for bug ([#669](https://github.com/christianhelle/refitter/pull/669)) (@allcontributors[bot])
- Update nswag monorepo to 14.4.0 ([#665](https://github.com/christianhelle/refitter/pull/665)) (@renovate[bot])

### Features
- Add collection format option to CLI tool documentation ([#664](https://github.com/christianhelle/refitter/pull/664)) ([@christianhelle](https://github.com/christianhelle/))
- Made Security Header Parameters safe for C# when unsafe characters are present ([#663](https://github.com/christianhelle/refitter/pull/663)) ([@AragornHL](https://github.com/AragornHL/))

### Closed Issues
- Using CollectionFormats other than Multi ([#640](https://github.com/christianhelle/refitter/issues/640)) ([@ebarnard](https://github.com/ebarnard/))


## [1.5.4](https://github.com/christianhelle/refitter/releases/tag/1.5.4) (2025-04-26)

### Merged Pull Requests
- chore(deps): update dependency refitter.sourcegenerator to 1.5.4 ([#662](https://github.com/christianhelle/refitter/pull/662)) (@renovate[bot])
- docs: add pfeigl as a contributor for bug ([#659](https://github.com/christianhelle/refitter/pull/659)) (@allcontributors[bot])
- Update smoke tests to generate authentication headers ([#657](https://github.com/christianhelle/refitter/pull/657)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add kmfd3s as a contributor for code ([#656](https://github.com/christianhelle/refitter/pull/656)) (@allcontributors[bot])
- docs: add AragornHL as a contributor for code ([#655](https://github.com/christianhelle/refitter/pull/655)) (@allcontributors[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 8.1.1 ([#651](https://github.com/christianhelle/refitter/pull/651)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.resilience to 9.4.0 ([#650](https://github.com/christianhelle/refitter/pull/650)) (@renovate[bot])
- chore(deps): update dotnet monorepo to 9.0.4 ([#648](https://github.com/christianhelle/refitter/pull/648)) (@renovate[bot])
- chore(deps): update dependency spectre.console.cli to 0.50.0 ([#649](https://github.com/christianhelle/refitter/pull/649)) (@renovate[bot])
- chore(deps): update dependency exceptionless to 6.1.0 ([#647](https://github.com/christianhelle/refitter/pull/647)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 8.1.0 ([#646](https://github.com/christianhelle/refitter/pull/646)) (@renovate[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.5.3 ([#645](https://github.com/christianhelle/refitter/pull/645)) (@renovate[bot])

### Features
- Add Header Parameters for Security Schemes ([#653](https://github.com/christianhelle/refitter/pull/653)) ([@AragornHL](https://github.com/AragornHL/))
- Response type handling to only use 2XX range ([#661](https://github.com/christianhelle/refitter/pull/661)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for 2XX and Default Response Objects ([#660](https://github.com/christianhelle/refitter/pull/660)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Adding security schemes to the api interface generator  ([#106](https://github.com/christianhelle/refitter/issues/106)) ([@Roflincopter](https://github.com/Roflincopter/))
- 2xx and default are not recognized as responses ([#658](https://github.com/christianhelle/refitter/issues/658)) ([@pfeigl](https://github.com/pfeigl/))


## [1.5.3](https://github.com/christianhelle/refitter/releases/tag/1.5.3) (2025-03-30)

### Merged Pull Requests
- docs: add lowern1ght as a contributor for bug ([#642](https://github.com/christianhelle/refitter/pull/642)) (@allcontributors[bot])
- docs: add qrzychu as a contributor for bug ([#639](https://github.com/christianhelle/refitter/pull/639)) (@allcontributors[bot])
- docs: add sebastian-wachsmuth as a contributor for code ([#638](https://github.com/christianhelle/refitter/pull/638)) (@allcontributors[bot])
- Update dependency Swashbuckle.AspNetCore to v8 ([#633](https://github.com/christianhelle/refitter/pull/633)) (@renovate[bot])
- Update dotnet monorepo ([#630](https://github.com/christianhelle/refitter/pull/630)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to 7.3.1 ([#626](https://github.com/christianhelle/refitter/pull/626)) (@renovate[bot])
- Update dependency Atc.Test to 1.1.18 ([#628](https://github.com/christianhelle/refitter/pull/628)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to 7.3.0 ([#624](https://github.com/christianhelle/refitter/pull/624)) (@renovate[bot])
- chore(deps): update dependency microsoft.applicationinsights.windowsserver to 2.23.0 ([#614](https://github.com/christianhelle/refitter/pull/614)) (@renovate[bot])
- chore(deps): update dependency microsoft.build.utilities.core to 17.13.9 ([#612](https://github.com/christianhelle/refitter/pull/612)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to 17.13.0 ([#610](https://github.com/christianhelle/refitter/pull/610)) (@renovate[bot])
- chore(deps): update dependency fluentassertions to 7.2.0 ([#622](https://github.com/christianhelle/refitter/pull/622)) (@renovate[bot])
- chore(deps): update dependency h.generators.extensions to 1.24.2 ([#581](https://github.com/christianhelle/refitter/pull/581)) (@renovate[bot])
- chore(deps): update dependency xunit.runner.visualstudio to 3.0.2 ([#609](https://github.com/christianhelle/refitter/pull/609)) (@renovate[bot])
- chore(deps): update dependency polly to 8.5.2 ([#608](https://github.com/christianhelle/refitter/pull/608)) (@renovate[bot])
- chore(deps): update dependency atc.test to 1.1.17 ([#592](https://github.com/christianhelle/refitter/pull/592)) (@renovate[bot])
- chore(deps): update dependency apizr.integrations.fusillade to 6.4.2 ([#621](https://github.com/christianhelle/refitter/pull/621)) (@renovate[bot])
- chore(deps): update dependency apizr.integrations.automapper to 6.4.2 ([#616](https://github.com/christianhelle/refitter/pull/616)) (@renovate[bot])
- chore(deps): update dependency apizr.extensions.microsoft.caching to 6.4.2 ([#615](https://github.com/christianhelle/refitter/pull/615)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#611](https://github.com/christianhelle/refitter/pull/611)) (@renovate[bot])
- docs: add Metziell as a contributor for bug ([#620](https://github.com/christianhelle/refitter/pull/620)) (@allcontributors[bot])
- docs: add Fargekritt as a contributor for bug ([#618](https://github.com/christianhelle/refitter/pull/618)) (@allcontributors[bot])
- docs: add wocasella as a contributor for bug ([#606](https://github.com/christianhelle/refitter/pull/606)) (@allcontributors[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.5.2 ([#602](https://github.com/christianhelle/refitter/pull/602)) (@renovate[bot])

### Features
- NSwag v14.3.0 ([#644](https://github.com/christianhelle/refitter/pull/644)) (@renovate[bot])
- Convert properties with underscores to PascalCase ([#643](https://github.com/christianhelle/refitter/pull/643)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for deserializing JSON with comments and update tests ([#637](https://github.com/christianhelle/refitter/pull/637)) ([@sebastian-wachsmuth](https://github.com/sebastian-wachsmuth/))
- Temporary fix for Source Generator when running in Visual Studio ([#634](https://github.com/christianhelle/refitter/pull/634)) ([@christianhelle](https://github.com/christianhelle/))
- JSON Schema generator for documentation ([#623](https://github.com/christianhelle/refitter/pull/623)) ([@christianhelle](https://github.com/christianhelle/))
- Fix missing Content-Type [Headers] ([#619](https://github.com/christianhelle/refitter/pull/619)) ([@christianhelle](https://github.com/christianhelle/))
- Fix invalid characters in generated XML docs ([#607](https://github.com/christianhelle/refitter/pull/607)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for custom DateTimeFormat ([#604](https://github.com/christianhelle/refitter/pull/604)) ([@christianhelle](https://github.com/christianhelle/))
- Fix ISO date format handling when dateFormat is defined in settings file ([#603](https://github.com/christianhelle/refitter/pull/603)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Can we write custom middleware for generators? ([#636](https://github.com/christianhelle/refitter/issues/636)) ([@berkslv](https://github.com/berkslv/))
- Naming properties problem ([#641](https://github.com/christianhelle/refitter/issues/641)) ([@lowern1ght](https://github.com/lowern1ght/))
- Allow comments in .refitter Configuration ([#631](https://github.com/christianhelle/refitter/issues/631)) ([@sebastian-wachsmuth](https://github.com/sebastian-wachsmuth/))
- OpenAPI Schema and Authorization Attributes ([#629](https://github.com/christianhelle/refitter/issues/629)) ([@asaleh-lab](https://github.com/asaleh-lab/))
- Doesn't add Content-Type request header when body is plain JSON string ([#617](https://github.com/christianhelle/refitter/issues/617)) ([@Metziell](https://github.com/Metziell/))
- Broken xml doc when swagger descriptions contains "<" or ">" characters ([#605](https://github.com/christianhelle/refitter/issues/605)) ([@wocasella](https://github.com/wocasella/))
- date-time parameters are encoded as date when iso8601 is used ([#599](https://github.com/christianhelle/refitter/issues/599)) ([@maksionkin](https://github.com/maksionkin/))


## [1.5.2](https://github.com/christianhelle/refitter/releases/tag/1.5.2) (2025-01-29)

### Merged Pull Requests
- docs: add maksionkin as a contributor for bug ([#601](https://github.com/christianhelle/refitter/pull/601)) (@allcontributors[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.5.1 ([#598](https://github.com/christianhelle/refitter/pull/598)) (@renovate[bot])
- Remove dependency on System.Text.Json ([#597](https://github.com/christianhelle/refitter/pull/597)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency refitter.sourcegenerator to 1.5.0 ([#593](https://github.com/christianhelle/refitter/pull/593)) (@renovate[bot])
- docs: add jaroslaw-dutka as a contributor for code ([#596](https://github.com/christianhelle/refitter/pull/596)) (@allcontributors[bot])
- chore(deps): update dependency coverlet.collector to 6.0.4 ([#594](https://github.com/christianhelle/refitter/pull/594)) (@renovate[bot])

### Features
- Fix date formatting for date-time types ([#600](https://github.com/christianhelle/refitter/pull/600)) ([@christianhelle](https://github.com/christianhelle/))
- Proper support for multipart form ([#595](https://github.com/christianhelle/refitter/pull/595)) ([@jaroslaw-dutka](https://github.com/jaroslaw-dutka/))

### Closed Issues
- [FromForm] parameter on minimal api doesn't get generated on Interface ([#515](https://github.com/christianhelle/refitter/issues/515)) ([@EdgeLee](https://github.com/EdgeLee/))


## [1.5.0](https://github.com/christianhelle/refitter/releases/tag/1.5.0) (2025-01-19)

### Merged Pull Requests
- Update docs for --include-inheritance-hierarchy ([#591](https://github.com/christianhelle/refitter/pull/591)) ([@christianhelle](https://github.com/christianhelle/))
- Revert "chore(deps): update dependency fluentassertions to v8" ([#588](https://github.com/christianhelle/refitter/pull/588)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency fluentassertions to 7.1.0 ([#590](https://github.com/christianhelle/refitter/pull/590)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#587](https://github.com/christianhelle/refitter/pull/587)) (@renovate[bot])
- chore(deps): update dependency fluentassertions to v8 ([#586](https://github.com/christianhelle/refitter/pull/586)) (@renovate[bot])
- docs: add brad-technologik as a contributor for bug ([#584](https://github.com/christianhelle/refitter/pull/584)) (@allcontributors[bot])
- chore(deps): update dependency polly to 8.5.1 ([#582](https://github.com/christianhelle/refitter/pull/582)) (@renovate[bot])
- chore(deps): update dependency xunit.runner.visualstudio to 3.0.1 ([#579](https://github.com/christianhelle/refitter/pull/579)) (@renovate[bot])
- chore(deps): update dependency xunit to 2.9.3 ([#576](https://github.com/christianhelle/refitter/pull/576)) (@renovate[bot])
- docs: add velvolue as a contributor for code ([#578](https://github.com/christianhelle/refitter/pull/578)) (@allcontributors[bot])
- Update dependency Atc.Test to 1.1.9 ([#574](https://github.com/christianhelle/refitter/pull/574)) (@renovate[bot])
- Update dependency coverlet.collector to 6.0.3 ([#573](https://github.com/christianhelle/refitter/pull/573)) (@renovate[bot])
- Update dependency xunit.runner.visualstudio to v3 ([#565](https://github.com/christianhelle/refitter/pull/565)) (@renovate[bot])
- Fix Build workflow ([#567](https://github.com/christianhelle/refitter/pull/567)) ([@christianhelle](https://github.com/christianhelle/))
- Remove full code output examples from README ([#563](https://github.com/christianhelle/refitter/pull/563)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency swashbuckle.aspnetcore to 7.2.0 ([#559](https://github.com/christianhelle/refitter/pull/559)) (@renovate[bot])
- chore(deps): update dependency oasreader to 1.6.16.16 ([#556](https://github.com/christianhelle/refitter/pull/556)) (@renovate[bot])
- docs: add Fargekritt as a contributor for code ([#555](https://github.com/christianhelle/refitter/pull/555)) (@allcontributors[bot])
- docs: add hgdemers as a contributor for bug ([#553](https://github.com/christianhelle/refitter/pull/553)) (@allcontributors[bot])
- MSBuild Documentation ([#552](https://github.com/christianhelle/refitter/pull/552)) ([@christianhelle](https://github.com/christianhelle/))
- Update codecov/codecov-action action to v5 ([#549](https://github.com/christianhelle/refitter/pull/549)) (@renovate[bot])
- chore(deps): update dependency fluentassertions to v7 ([#546](https://github.com/christianhelle/refitter/pull/546)) (@renovate[bot])
- docs: add zidad as a contributor for ideas ([#545](https://github.com/christianhelle/refitter/pull/545)) (@allcontributors[bot])
- docs: add shubinp as a contributor for code ([#542](https://github.com/christianhelle/refitter/pull/542)) (@allcontributors[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 7.1.0 ([#540](https://github.com/christianhelle/refitter/pull/540)) (@renovate[bot])
- docs: add geometrikal as a contributor for bug ([#535](https://github.com/christianhelle/refitter/pull/535)) (@allcontributors[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.4.1 ([#533](https://github.com/christianhelle/refitter/pull/533)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to 17.12.0 ([#531](https://github.com/christianhelle/refitter/pull/531)) (@renovate[bot])
- chore(deps): update dotnet monorepo to v9 (major) ([#527](https://github.com/christianhelle/refitter/pull/527)) (@renovate[bot])
- chore(deps): update dependency h.generators.extensions to 1.24.0 ([#528](https://github.com/christianhelle/refitter/pull/528)) (@renovate[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to v7 ([#526](https://github.com/christianhelle/refitter/pull/526)) (@renovate[bot])
- chore(deps): update dependency polly to 8.5.0 ([#525](https://github.com/christianhelle/refitter/pull/525)) (@renovate[bot])
- chore(deps): update dependency fluentassertions to 6.12.2 ([#523](https://github.com/christianhelle/refitter/pull/523)) (@renovate[bot])
- docs: add fabioloreggian as a contributor for bug ([#521](https://github.com/christianhelle/refitter/pull/521)) (@allcontributors[bot])
- chore(deps): update refit monorepo to v8 (major) ([#519](https://github.com/christianhelle/refitter/pull/519)) (@renovate[bot])
- docs: add fsamiec as a contributor for code ([#518](https://github.com/christianhelle/refitter/pull/518)) (@allcontributors[bot])
- chore(deps): update dependency swashbuckle.aspnetcore to 6.9.0 ([#514](https://github.com/christianhelle/refitter/pull/514)) (@renovate[bot])
- chore(deps): update dependency refitter.sourcegenerator to 1.4.0 ([#513](https://github.com/christianhelle/refitter/pull/513)) (@renovate[bot])

### Features
- Discard unused union types/inheritance types via config ([#575](https://github.com/christianhelle/refitter/pull/575)) ([@kirides](https://github.com/kirides/))
- Fix incorrect error message shown due to Spectre.Console parsing ([#585](https://github.com/christianhelle/refitter/pull/585)) ([@christianhelle](https://github.com/christianhelle/))
- Return null when object subtype is not found ([#577](https://github.com/christianhelle/refitter/pull/577)) ([@velvolue](https://github.com/velvolue/))
- Show Deserializaton Errors from Source Generator ([#572](https://github.com/christianhelle/refitter/pull/572)) ([@christianhelle](https://github.com/christianhelle/))
- Limit Exceptionless telemetry ([#564](https://github.com/christianhelle/refitter/pull/564)) ([@christianhelle](https://github.com/christianhelle/))
- Added simple logic to make most identifier strings valid ([#562](https://github.com/christianhelle/refitter/pull/562)) ([@Fargekritt](https://github.com/Fargekritt/))
- Fix -v|--version CLI tool argument ([#561](https://github.com/christianhelle/refitter/pull/561)) ([@christianhelle](https://github.com/christianhelle/))
- Less strict OpenAPI Validation rules ([#558](https://github.com/christianhelle/refitter/pull/558)) ([@christianhelle](https://github.com/christianhelle/))
- Added support for custom date format ([#554](https://github.com/christianhelle/refitter/pull/554)) ([@Fargekritt](https://github.com/Fargekritt/))
- Add support for disabling telemetry in MSBuild task ([#550](https://github.com/christianhelle/refitter/pull/550)) ([@christianhelle](https://github.com/christianhelle/))
- MSBuild Custom Task ([#548](https://github.com/christianhelle/refitter/pull/548)) ([@christianhelle](https://github.com/christianhelle/))
- Clients implementing IDisposable interface ([#541](https://github.com/christianhelle/refitter/pull/541)) ([@shubinp](https://github.com/shubinp/))
- Generate IDisposable Refit Interfaces ([#543](https://github.com/christianhelle/refitter/pull/543)) ([@christianhelle](https://github.com/christianhelle/))
- [Apizr] Deprecated Optional package removed from code & doc ([#539](https://github.com/christianhelle/refitter/pull/539)) ([@JeremyBP](https://github.com/JeremyBP/))
- NSwag v14.2.0 ([#532](https://github.com/christianhelle/refitter/pull/532)) (@renovate[bot])
- added options for a custom Name Generators ([#517](https://github.com/christianhelle/refitter/pull/517)) ([@fsamiec](https://github.com/fsamiec/))

### Closed Issues
- Not so nice behavior when generating client with trim-unused-schema ([#557](https://github.com/christianhelle/refitter/issues/557)) ([@kirides](https://github.com/kirides/))
- "Error: Could not find color or style 'System.String'." ([#583](https://github.com/christianhelle/refitter/issues/583)) ([@brad-technologik](https://github.com/brad-technologik/))
- Source generator errors are hidden ([#568](https://github.com/christianhelle/refitter/issues/568)) ([@christianhelle](https://github.com/christianhelle/))
- How to use in class library? ([#534](https://github.com/christianhelle/refitter/issues/534)) ([@geometrikal](https://github.com/geometrikal/))
- [ISSUE][1.2.1-preview.54] Some impediments using CLI version. Is not enough for my needs?  ([#450](https://github.com/christianhelle/refitter/issues/450)) ([@smietanka](https://github.com/smietanka/))
- Code Generator creates unsafe interface method names ([#360](https://github.com/christianhelle/refitter/issues/360)) ([@dammitjanet](https://github.com/dammitjanet/))
- Refitter -v not showing version number ([#560](https://github.com/christianhelle/refitter/issues/560)) ([@Fargekritt](https://github.com/Fargekritt/))
- Two almost identical routes that fail at validation. ([#551](https://github.com/christianhelle/refitter/issues/551)) ([@hgdemers](https://github.com/hgdemers/))
- Thanks for the great tool! ([#522](https://github.com/christianhelle/refitter/issues/522)) ([@anaisbetts](https://github.com/anaisbetts/))
- Add PropertyNameGenerator as an optional Parameter ([#516](https://github.com/christianhelle/refitter/issues/516)) ([@fsamiec](https://github.com/fsamiec/))


## [1.4.0](https://github.com/christianhelle/refitter/releases/tag/1.4.0) (2024-10-14)

### Merged Pull Requests
- chore(deps): update dependency atc.test to 1.1.4 ([#508](https://github.com/christianhelle/refitter/pull/508)) (@renovate[bot])
- chore(deps): update dotnet monorepo ([#458](https://github.com/christianhelle/refitter/pull/458)) (@renovate[bot])
- docs: add Briaoeuidhtns as a contributor for ideas ([#503](https://github.com/christianhelle/refitter/pull/503)) (@allcontributors[bot])
- Update Apizr Dependencies to v6.1.0 ([#504](https://github.com/christianhelle/refitter/pull/504)) ([@christianhelle](https://github.com/christianhelle/))
- Bump actions/upload-artifact from 3 to 4 ([#468](https://github.com/christianhelle/refitter/pull/468)) (@dependabot[bot])
- Update dependency Atc.Test to 1.1.2 ([#501](https://github.com/christianhelle/refitter/pull/501)) (@renovate[bot])
- Update dependency Atc.Test to 1.0.107 ([#496](https://github.com/christianhelle/refitter/pull/496)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to 6.8.1 ([#494](https://github.com/christianhelle/refitter/pull/494)) (@renovate[bot])
- Update dependency xunit to 2.9.2 ([#493](https://github.com/christianhelle/refitter/pull/493)) (@renovate[bot])
- Update dependency Polly to 8.4.2 ([#492](https://github.com/christianhelle/refitter/pull/492)) (@renovate[bot])
- Update dependency Refitter.SourceGenerator to 1.3.2 ([#491](https://github.com/christianhelle/refitter/pull/491)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to 6.8.0 ([#489](https://github.com/christianhelle/refitter/pull/489)) (@renovate[bot])
- Update dependency xunit to 2.9.1 ([#487](https://github.com/christianhelle/refitter/pull/487)) (@renovate[bot])
- Update dependency Refitter.SourceGenerator to 1.3.1 ([#485](https://github.com/christianhelle/refitter/pull/485)) (@renovate[bot])
- House keeping - Update dependencies and optimize usings ([#483](https://github.com/christianhelle/refitter/pull/483)) ([@christianhelle](https://github.com/christianhelle/))
- Update dotnet monorepo (major) ([#482](https://github.com/christianhelle/refitter/pull/482)) (@renovate[bot])
- Update refit monorepo to 7.2.1 ([#480](https://github.com/christianhelle/refitter/pull/480)) (@renovate[bot])
- Update dependency Polly to v8 ([#481](https://github.com/christianhelle/refitter/pull/481)) (@renovate[bot])
- Update dependency Refitter.SourceGenerator to 1.3.0 ([#478](https://github.com/christianhelle/refitter/pull/478)) (@renovate[bot])
- Update dependency Polly to 7.2.4 ([#476](https://github.com/christianhelle/refitter/pull/476)) (@renovate[bot])
- Update dependency System.Reactive to 6.0.1 ([#477](https://github.com/christianhelle/refitter/pull/477)) (@renovate[bot])
- Update dependency Swashbuckle.AspNetCore to 6.7.3 ([#479](https://github.com/christianhelle/refitter/pull/479)) (@renovate[bot])
- Update dependency Atc.Test to 1.0.105 ([#471](https://github.com/christianhelle/refitter/pull/471)) (@renovate[bot])
- Update dependency Apizr.Extensions.Microsoft.Caching to 6.0.0 ([#472](https://github.com/christianhelle/refitter/pull/472)) (@renovate[bot])
- Update dependency Apizr.Integrations.FileTransfer.Optional to 6.0.0 ([#474](https://github.com/christianhelle/refitter/pull/474)) (@renovate[bot])
- Update dependency Apizr.Integrations.Fusillade to 6.0.0 ([#475](https://github.com/christianhelle/refitter/pull/475)) (@renovate[bot])
- Update dependency Apizr.Integrations.AutoMapper to 6.0.0 ([#473](https://github.com/christianhelle/refitter/pull/473)) (@renovate[bot])

### Features
- [Query] Required query params must be initialized from constructor ([#506](https://github.com/christianhelle/refitter/pull/506)) ([@JeremyBP](https://github.com/JeremyBP/))
- Add support for generating multiple files per Refit interface ([#502](https://github.com/christianhelle/refitter/pull/502)) ([@christianhelle](https://github.com/christianhelle/))
- Use Azure App Insights for telemetry ([#490](https://github.com/christianhelle/refitter/pull/490)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Exceptionless monthly limit exceeded in only a few days ([#488](https://github.com/christianhelle/refitter/issues/488)) ([@christianhelle](https://github.com/christianhelle/))
- "While scanning a multi-line double-quoted scalar, found wrong indentation." on valid yaml file ([#486](https://github.com/christianhelle/refitter/issues/486)) ([@eriksteinebach](https://github.com/eriksteinebach/))


## [1.3.0](https://github.com/christianhelle/refitter/releases/tag/1.3.0) (2024-09-14)

### Merged Pull Requests
- Update dependency Atc.Test to 1.0.102 ([#469](https://github.com/christianhelle/refitter/pull/469)) (@renovate[bot])
- use-polymorphic-serialization docs ([#470](https://github.com/christianhelle/refitter/pull/470)) ([@ryanheath](https://github.com/ryanheath/))
- docs: add XeClutch as a contributor for bug ([#454](https://github.com/christianhelle/refitter/pull/454)) (@allcontributors[bot])
- Add basic documentation for Polymorphic Serialization ([#466](https://github.com/christianhelle/refitter/pull/466)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add ryanheath as a contributor for code ([#463](https://github.com/christianhelle/refitter/pull/463)) (@allcontributors[bot])
- chore(deps): update dependency atc.test to 1.0.98 ([#464](https://github.com/christianhelle/refitter/pull/464)) (@renovate[bot])
- docs: add ryanheath as a contributor for ideas ([#460](https://github.com/christianhelle/refitter/pull/460)) (@allcontributors[bot])
- chore(deps): update dependency fluentassertions to 6.12.1 ([#461](https://github.com/christianhelle/refitter/pull/461)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to 17.11.1 ([#456](https://github.com/christianhelle/refitter/pull/456)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to v17.11.0 ([#444](https://github.com/christianhelle/refitter/pull/444)) (@renovate[bot])
- chore(deps): update dependency atc.test to v1.0.96 ([#442](https://github.com/christianhelle/refitter/pull/442)) (@renovate[bot])
- chore(deps): update dependency atc.test to v1.0.93 ([#441](https://github.com/christianhelle/refitter/pull/441)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.resilience to v8.8.0 ([#440](https://github.com/christianhelle/refitter/pull/440)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.polly to v8.0.8 ([#439](https://github.com/christianhelle/refitter/pull/439)) (@renovate[bot])

### Features
- Handle '%' in property names ([#455](https://github.com/christianhelle/refitter/pull/455)) ([@christianhelle](https://github.com/christianhelle/))
- added IgnoreUnrecognizedTypeDiscriminators = true ([#465](https://github.com/christianhelle/refitter/pull/465)) ([@ryanheath](https://github.com/ryanheath/))
- Added setting UsePolymorphicSerialization ([#462](https://github.com/christianhelle/refitter/pull/462)) ([@ryanheath](https://github.com/ryanheath/))
- Enable nullable annotations and disable warnings ([#452](https://github.com/christianhelle/refitter/pull/452)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for customizing Contracts namespace and output path ([#446](https://github.com/christianhelle/refitter/pull/446)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for generating multiple files ([#445](https://github.com/christianhelle/refitter/pull/445)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Missing documentation for System.Text.Json polymorphic serialization ([#467](https://github.com/christianhelle/refitter/issues/467)) ([@christianhelle](https://github.com/christianhelle/))
- Is it possible to replace the liquid files of NSwag? ([#459](https://github.com/christianhelle/refitter/issues/459)) ([@ryanheath](https://github.com/ryanheath/))
- Percent symbol '%' can be inserted as a property name ([#453](https://github.com/christianhelle/refitter/issues/453)) ([@XeClutch](https://github.com/XeClutch/))
- Explicit #nullable enable introduced v1.2.0 produces excessive warnings ([#451](https://github.com/christianhelle/refitter/issues/451)) ([@christianhelle](https://github.com/christianhelle/))
- Support generating multiple files ([#427](https://github.com/christianhelle/refitter/issues/427)) ([@christianhelle](https://github.com/christianhelle/))


## [1.2.0](https://github.com/christianhelle/refitter/releases/tag/1.2.0) (2024-08-12)

### Merged Pull Requests
- docs: add berkslv as a contributor for ideas, and code ([#437](https://github.com/christianhelle/refitter/pull/437)) (@allcontributors[bot])
- Update dependency OasReader to v1.6.16.15 ([#434](https://github.com/christianhelle/refitter/pull/434)) (@renovate[bot])
- docs: add JeremyBP as a contributor for doc ([#433](https://github.com/christianhelle/refitter/pull/433)) (@allcontributors[bot])
- docs: add JeremyBP as a contributor for code ([#429](https://github.com/christianhelle/refitter/pull/429)) (@allcontributors[bot])
- docs: add MeikelLP as a contributor for ideas ([#426](https://github.com/christianhelle/refitter/pull/426)) (@allcontributors[bot])
- docs: add bastiennoel93 as a contributor for bug ([#425](https://github.com/christianhelle/refitter/pull/425)) (@allcontributors[bot])

### Features
- Added GenerateClients options for separate generation ([#436](https://github.com/christianhelle/refitter/pull/436)) ([@berkslv](https://github.com/berkslv/))
- [Query] Dynamic Querystring Parameters implemented ([#435](https://github.com/christianhelle/refitter/pull/435)) ([@JeremyBP](https://github.com/JeremyBP/))
- [Apizr] Docs updated about Apizr integration ([#432](https://github.com/christianhelle/refitter/pull/432)) ([@JeremyBP](https://github.com/JeremyBP/))
- [Apizr] Including an xml doc param for ApizrRequestOptions parameter ([#431](https://github.com/christianhelle/refitter/pull/431)) ([@JeremyBP](https://github.com/JeremyBP/))
- [Apizr] Generate Apizr formatted Refit interface without .refitter settings file ([#430](https://github.com/christianhelle/refitter/pull/430)) ([@JeremyBP](https://github.com/JeremyBP/))
- Add the possibility to generate all the Apizr goodness ([#428](https://github.com/christianhelle/refitter/pull/428)) ([@JeremyBP](https://github.com/JeremyBP/))


## [1.1.3](https://github.com/christianhelle/refitter/releases/tag/1.1.3) (2024-07-19)

### Merged Pull Requests
- Revert Microsoft.CodeAnalysis.CSharp to v4.8.0 ([#421](https://github.com/christianhelle/refitter/pull/421)) ([@christianhelle](https://github.com/christianhelle/))
- Update nswag monorepo to v14.1.0 ([#418](https://github.com/christianhelle/refitter/pull/418)) (@renovate[bot])
- Add Dependency Injection section to docs ([#414](https://github.com/christianhelle/refitter/pull/414)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency microsoft.extensions.http.resilience to v8.7.0 ([#412](https://github.com/christianhelle/refitter/pull/412)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.polly to v8.0.7 ([#411](https://github.com/christianhelle/refitter/pull/411)) (@renovate[bot])
- chore(deps): update xunit-dotnet monorepo ([#410](https://github.com/christianhelle/refitter/pull/410)) (@renovate[bot])

### Features
- Add optional RefitSettings in generated IoC registration code ([#413](https://github.com/christianhelle/refitter/pull/413)) ([@christianhelle](https://github.com/christianhelle/))
- Improve telemetry for --settings-file usage ([#419](https://github.com/christianhelle/refitter/pull/419)) ([@christianhelle](https://github.com/christianhelle/))
- Update dependency Microsoft.CodeAnalysis.CSharp to v4.10.0 ([#416](https://github.com/christianhelle/refitter/pull/416)) (@renovate[bot])
- Introduce --immutable-records CLI tool argument ([#415](https://github.com/christianhelle/refitter/pull/415)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Support generating immutable records ([#407](https://github.com/christianhelle/refitter/issues/407)) ([@ebarnard](https://github.com/ebarnard/))


## [1.1.1](https://github.com/christianhelle/refitter/releases/tag/1.1.1) (2024-07-06)

### Merged Pull Requests
- docs: add JeremyBP as a contributor for ideas ([#405](https://github.com/christianhelle/refitter/pull/405)) (@allcontributors[bot])
- docs: add ebarnard as a contributor for ideas ([#408](https://github.com/christianhelle/refitter/pull/408)) (@allcontributors[bot])
- NSwag v14.0.8 ([#397](https://github.com/christianhelle/refitter/pull/397)) (@renovate[bot])
- chore(deps): update refit monorepo to v7.1.2 ([#406](https://github.com/christianhelle/refitter/pull/406)) (@renovate[bot])
- chore(deps): update refit monorepo to v7.1.1 ([#402](https://github.com/christianhelle/refitter/pull/402)) (@renovate[bot])
- chore(deps): update refit monorepo to v7.1.0 ([#399](https://github.com/christianhelle/refitter/pull/399)) (@renovate[bot])
- chore(deps): update dependency microsoft.codeanalysis.csharp to v4.10.0 ([#396](https://github.com/christianhelle/refitter/pull/396)) (@renovate[bot])

### Features
- UsePolly deprecation warning banner ([#403](https://github.com/christianhelle/refitter/pull/403)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for generating immutable records ([#409](https://github.com/christianhelle/refitter/pull/409)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for Microsoft HTTP Resilience library ([#400](https://github.com/christianhelle/refitter/pull/400)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Polly.Extensions.Http deprecated in favour of Microsoft.Extensions.Http.Resilience ([#398](https://github.com/christianhelle/refitter/issues/398)) ([@dammitjanet](https://github.com/dammitjanet/))


## [1.0.1](https://github.com/christianhelle/refitter/releases/tag/1.0.1) (2024-06-07)

### Merged Pull Requests
- docs: add Jappinen as a contributor for bug ([#395](https://github.com/christianhelle/refitter/pull/395)) (@allcontributors[bot])
- chore(deps): update dependency sonaranalyzer.csharp to v9.26.0.92422 ([#392](https://github.com/christianhelle/refitter/pull/392)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.polly to v8.0.6 ([#391](https://github.com/christianhelle/refitter/pull/391)) (@renovate[bot])
- chore(deps): update dependency microsoft.net.test.sdk to v17.10.0 ([#388](https://github.com/christianhelle/refitter/pull/388)) (@renovate[bot])
- chore(deps): update xunit-dotnet monorepo to v2.8.1 ([#390](https://github.com/christianhelle/refitter/pull/390)) (@renovate[bot])
- chore(deps): update dependency sonaranalyzer.csharp to v9.25.1.91650 ([#389](https://github.com/christianhelle/refitter/pull/389)) (@renovate[bot])
- docs: add sharpzilla as a contributor for ideas ([#387](https://github.com/christianhelle/refitter/pull/387)) (@allcontributors[bot])
- chore(deps): update dependency microsoft.extensions.http.polly to v8.0.5 ([#382](https://github.com/christianhelle/refitter/pull/382)) (@renovate[bot])
- chore(deps): update mcr.microsoft.com/devcontainers/dotnet docker tag to v1 ([#381](https://github.com/christianhelle/refitter/pull/381)) (@renovate[bot])
- chore(deps): update dependency sonaranalyzer.csharp to v9.25.0.90414 ([#380](https://github.com/christianhelle/refitter/pull/380)) (@renovate[bot])

### Features
- Remove SonarAnalyzer.CSharp dependency ([#394](https://github.com/christianhelle/refitter/pull/394)) ([@christianhelle](https://github.com/christianhelle/))
- Update Serializer to write indented JSON ([#384](https://github.com/christianhelle/refitter/pull/384)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Serializer improvements ([#383](https://github.com/christianhelle/refitter/issues/383)) ([@dammitjanet](https://github.com/dammitjanet/))


## [1.0.0](https://github.com/christianhelle/refitter/releases/tag/1.0.0) (2024-05-04)

### Merged Pull Requests
- chore(deps): update xunit-dotnet monorepo to v2.8.0 ([#379](https://github.com/christianhelle/refitter/pull/379)) (@renovate[bot])
- Bump Spectre.Console.Cli from 0.49.0 to 0.49.1 ([#378](https://github.com/christianhelle/refitter/pull/378)) (@dependabot[bot])
- chore(deps): update dependency sonaranalyzer.csharp to v9.24.0.89429 ([#372](https://github.com/christianhelle/refitter/pull/372)) (@renovate[bot])
- chore(deps): update dependency spectre.console.cli to v0.49.0 ([#373](https://github.com/christianhelle/refitter/pull/373)) (@renovate[bot])
- chore(deps): update xunit-dotnet monorepo ([#368](https://github.com/christianhelle/refitter/pull/368)) (@renovate[bot])
- chore(deps): update dependency sonaranalyzer.csharp to v9.23.2.88755 ([#367](https://github.com/christianhelle/refitter/pull/367)) (@renovate[bot])
- docs: add dammitjanet as a contributor for code ([#366](https://github.com/christianhelle/refitter/pull/366)) (@allcontributors[bot])
- docs: add dammitjanet as a contributor for ideas ([#363](https://github.com/christianhelle/refitter/pull/363)) (@allcontributors[bot])
- Bump Microsoft.Extensions.Http.Polly from 8.0.3 to 8.0.4 ([#358](https://github.com/christianhelle/refitter/pull/358)) (@dependabot[bot])
- Update peaceiris/actions-gh-pages action to v4 ([#356](https://github.com/christianhelle/refitter/pull/356)) (@renovate[bot])
- Update dependency Atc.Test to v1.0.89 ([#355](https://github.com/christianhelle/refitter/pull/355)) (@renovate[bot])
- Update dependency SonarAnalyzer.CSharp to v9.23.1.88495 ([#354](https://github.com/christianhelle/refitter/pull/354)) (@renovate[bot])
- Update dependency Exceptionless to v6.0.4 ([#351](https://github.com/christianhelle/refitter/pull/351)) (@renovate[bot])
- Update nswag monorepo to v14.0.7 ([#347](https://github.com/christianhelle/refitter/pull/347)) (@renovate[bot])
- Update dependency SonarAnalyzer.CSharp to v9.23.0.88079 ([#345](https://github.com/christianhelle/refitter/pull/345)) (@renovate[bot])
- Bump SonarAnalyzer.CSharp from 9.22.0.87781 to 9.23.0.88079 ([#346](https://github.com/christianhelle/refitter/pull/346)) (@dependabot[bot])
- Update nswag monorepo to v14.0.4 ([#344](https://github.com/christianhelle/refitter/pull/344)) (@renovate[bot])
- Update dependency SonarAnalyzer.CSharp to v9.22.0.87781 ([#343](https://github.com/christianhelle/refitter/pull/343)) (@renovate[bot])
- Update dependency Microsoft.CodeAnalysis.CSharp to v4.9.2 ([#341](https://github.com/christianhelle/refitter/pull/341)) (@renovate[bot])
- chore(deps): update dependency coverlet.collector to v6.0.2 ([#339](https://github.com/christianhelle/refitter/pull/339)) (@renovate[bot])
- chore(deps): update dependency microsoft.extensions.http.polly to v8.0.3 ([#337](https://github.com/christianhelle/refitter/pull/337)) (@renovate[bot])
- docs: add david-brink-talogy as a contributor for code ([#338](https://github.com/christianhelle/refitter/pull/338)) (@allcontributors[bot])
- docs: add david-brink-talogy as a contributor for bug ([#336](https://github.com/christianhelle/refitter/pull/336)) (@allcontributors[bot])

### Features
- Resolve SonarCloud discovered issues ([#340](https://github.com/christianhelle/refitter/pull/340)) ([@christianhelle](https://github.com/christianhelle/))
- Fix missing OpenAPI validation result output ([#374](https://github.com/christianhelle/refitter/pull/374)) ([@christianhelle](https://github.com/christianhelle/))
- #362 add facility to exclude namespaces from generated output file(s) ([#365](https://github.com/christianhelle/refitter/pull/365)) ([@dammitjanet](https://github.com/dammitjanet/))
- fixes #352: Collection-Type item schema was not kept ([#353](https://github.com/christianhelle/refitter/pull/353)) ([@kirides](https://github.com/kirides/))
- Fix code generator settings that are not of type string/bool ([#335](https://github.com/christianhelle/refitter/pull/335)) ([@david-brink-talogy](https://github.com/david-brink-talogy/))

### Closed Issues
- Refit Fails on Jira OpenAPI specs ([#371](https://github.com/christianhelle/refitter/issues/371)) ([@ZakariaSakab](https://github.com/ZakariaSakab/))
- Add the facility to exclude namespaces from generated code ([#362](https://github.com/christianhelle/refitter/issues/362)) ([@dammitjanet](https://github.com/dammitjanet/))
- `remove-unused-schema` not working for collection-type responses ([#352](https://github.com/christianhelle/refitter/issues/352)) ([@kirides](https://github.com/kirides/))
- Non string/boolean CodeGeneratorSettings are not honored ([#334](https://github.com/christianhelle/refitter/issues/334)) ([@david-brink-talogy](https://github.com/david-brink-talogy/))


## [0.9.9](https://github.com/christianhelle/refitter/releases/tag/0.9.9) (2024-03-07)

### Merged Pull Requests
- docs: add osc-nseguin as a contributor for code ([#333](https://github.com/christianhelle/refitter/pull/333)) (@allcontributors[bot])

### Features
- Tweak xml docs ([#332](https://github.com/christianhelle/refitter/pull/332)) ([@osc-nseguin](https://github.com/osc-nseguin/))
- Suggest using --skip-validation CLI tool argument validation error ([#329](https://github.com/christianhelle/refitter/pull/329)) ([@christianhelle](https://github.com/christianhelle/))


## [0.9.8](https://github.com/christianhelle/refitter/releases/tag/0.9.8) (2024-02-27)

### Merged Pull Requests
- Revert "chore(deps): update actions/upload-artifact action to v4" ([#323](https://github.com/christianhelle/refitter/pull/323)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add janfolbrecht as a contributor for ideas, and code ([#324](https://github.com/christianhelle/refitter/pull/324)) (@allcontributors[bot])
- Change license to MIT ([#327](https://github.com/christianhelle/refitter/pull/327)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update actions/upload-artifact action to v4 ([#318](https://github.com/christianhelle/refitter/pull/318)) (@renovate[bot])
- Bump coverlet.collector from 6.0.0 to 6.0.1 ([#319](https://github.com/christianhelle/refitter/pull/319)) (@dependabot[bot])
- chore(deps): update xunit-dotnet monorepo ([#315](https://github.com/christianhelle/refitter/pull/315)) (@renovate[bot])
- JSON schema ([#314](https://github.com/christianhelle/refitter/pull/314)) ([@christianhelle](https://github.com/christianhelle/))
- chore(deps): update dependency microsoft.extensions.http.polly to v8.0.2 ([#313](https://github.com/christianhelle/refitter/pull/313)) (@renovate[bot])

### Features
- IObservable<T> improvements ([#326](https://github.com/christianhelle/refitter/pull/326)) ([@christianhelle](https://github.com/christianhelle/))
- Generating IObservable type response ([#322](https://github.com/christianhelle/refitter/pull/322)) ([@janfolbrecht](https://github.com/janfolbrecht/))

### Closed Issues
- Support for OpenAPI version 3.1.0 ([#328](https://github.com/christianhelle/refitter/issues/328)) ([@rmunson8](https://github.com/rmunson8/))


## [0.9.7](https://github.com/christianhelle/refitter/releases/tag/0.9.7) (2024-02-07)

### Merged Pull Requests
- docs: add TimothyMakkison as a contributor for doc ([#307](https://github.com/christianhelle/refitter/pull/307)) (@allcontributors[bot])
- chore(deps): update dependency microsoft.net.test.sdk to v17.9.0 ([#311](https://github.com/christianhelle/refitter/pull/311)) (@renovate[bot])
- chore(deps): update nswag monorepo to v14.0.3 ([#309](https://github.com/christianhelle/refitter/pull/309)) (@renovate[bot])
- chore(deps): update codecov/codecov-action action to v4 ([#308](https://github.com/christianhelle/refitter/pull/308)) (@renovate[bot])
- chore: fix typo ([#306](https://github.com/christianhelle/refitter/pull/306)) ([@TimothyMakkison](https://github.com/TimothyMakkison/))


## [0.9.6](https://github.com/christianhelle/refitter/releases/tag/0.9.6) (2024-01-29)

### Merged Pull Requests
- docs: add robpalm as a contributor for code ([#301](https://github.com/christianhelle/refitter/pull/301)) (@allcontributors[bot])
- Bump ghcr.io/devcontainers/features/dotnet from 1.1.4 to 2.0.3 ([#305](https://github.com/christianhelle/refitter/pull/305)) (@dependabot[bot])
- docs: add jods4 as a contributor for bug ([#303](https://github.com/christianhelle/refitter/pull/303)) (@allcontributors[bot])
- docs: add robpalm as a contributor for ideas ([#296](https://github.com/christianhelle/refitter/pull/296)) (@allcontributors[bot])
- docs: add direncancatalkaya as a contributor for code ([#297](https://github.com/christianhelle/refitter/pull/297)) (@allcontributors[bot])
- Update nswag monorepo to v14.0.2 ([#293](https://github.com/christianhelle/refitter/pull/293)) (@renovate[bot])

### Features
- Fix response type always nullable under `generateNullableReferenceTypes` ([#304](https://github.com/christianhelle/refitter/pull/304)) ([@christianhelle](https://github.com/christianhelle/))
- Added Optional Setting to name the IServiceCollection Extension Method ([#298](https://github.com/christianhelle/refitter/pull/298)) ([@robpalm](https://github.com/robpalm/))
- fix: AliasAs attribute generation for StreamPart type ([#295](https://github.com/christianhelle/refitter/pull/295)) ([@direncancatalkaya](https://github.com/direncancatalkaya/))

### Closed Issues
- Response is always nullable under `generateNullableReferenceTypes` ([#302](https://github.com/christianhelle/refitter/issues/302)) ([@christianhelle](https://github.com/christianhelle/))
- More than one generated Client Api will result in an Extension Method Conflict for ConfigureRefitClients  ([#294](https://github.com/christianhelle/refitter/issues/294)) ([@robpalm](https://github.com/robpalm/))


## [0.9.5](https://github.com/christianhelle/refitter/releases/tag/0.9.5) (2024-01-15)

### Merged Pull Requests
- Update dependency xunit to v2.6.6 ([#291](https://github.com/christianhelle/refitter/pull/291)) (@renovate[bot])
- Update nswag monorepo to v14.0.1 ([#287](https://github.com/christianhelle/refitter/pull/287)) (@renovate[bot])

### Features
- Add support for multiple target frameworks ([#292](https://github.com/christianhelle/refitter/pull/292)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Add support for old core frameworks versions from .net6 ([#290](https://github.com/christianhelle/refitter/issues/290)) ([@yadanilov19](https://github.com/yadanilov19/))


## [0.9.4](https://github.com/christianhelle/refitter/releases/tag/0.9.4) (2024-01-12)

### Merged Pull Requests
- docs: add DJ4ddi as a contributor for ideas ([#282](https://github.com/christianhelle/refitter/pull/282)) (@allcontributors[bot])
- Align file format and output examples in docs ([#285](https://github.com/christianhelle/refitter/pull/285)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add yadanilov19 as a contributor for code ([#284](https://github.com/christianhelle/refitter/pull/284)) (@allcontributors[bot])
- docs: add DJ4ddi as a contributor for code ([#280](https://github.com/christianhelle/refitter/pull/280)) (@allcontributors[bot])

### Features
- Fixed operation name generation names when it has illegal symbols ([#283](https://github.com/christianhelle/refitter/pull/283)) ([@yadanilov19](https://github.com/yadanilov19/))
- Add return type override setting. ([#286](https://github.com/christianhelle/refitter/pull/286)) ([@DJ4ddi](https://github.com/DJ4ddi/))
- Provide more extensive method documentation. ([#281](https://github.com/christianhelle/refitter/pull/281)) ([@DJ4ddi](https://github.com/DJ4ddi/))
- Fix type accessibility deserialization. ([#279](https://github.com/christianhelle/refitter/pull/279)) ([@DJ4ddi](https://github.com/DJ4ddi/))


## [0.9.2](https://github.com/christianhelle/refitter/releases/tag/0.9.2) (2024-01-10)

### Merged Pull Requests
- Update dependency Microsoft.Extensions.Http.Polly to v8.0.1 ([#275](https://github.com/christianhelle/refitter/pull/275)) (@renovate[bot])
- Remove Qodana workflow and badge ([#276](https://github.com/christianhelle/refitter/pull/276)) ([@christianhelle](https://github.com/christianhelle/))
- Add new options to .refitter file format docs ([#274](https://github.com/christianhelle/refitter/pull/274)) ([@christianhelle](https://github.com/christianhelle/))
- Update --operation-name-generator options documentation ([#273](https://github.com/christianhelle/refitter/pull/273)) ([@christianhelle](https://github.com/christianhelle/))

### Features
- Serialize OperationNameGenerator enum as string ([#278](https://github.com/christianhelle/refitter/pull/278)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- `operationNameGenerator` enum not resolved from .refitter file ([#277](https://github.com/christianhelle/refitter/issues/277)) ([@Xeevis](https://github.com/Xeevis/))


## [0.9.0](https://github.com/christianhelle/refitter/releases/tag/0.9.0) (2024-01-09)

### Merged Pull Requests
- docs: add kami-poi as a contributor for ideas ([#261](https://github.com/christianhelle/refitter/pull/261)) (@allcontributors[bot])
- chore(deps): update nswag monorepo to v14 (major) ([#262](https://github.com/christianhelle/refitter/pull/262)) (@renovate[bot])
- Implement CustomCSharpPropertyNameGenerator  ([#271](https://github.com/christianhelle/refitter/pull/271)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add Xeevis as a contributor for bug ([#270](https://github.com/christianhelle/refitter/pull/270)) (@allcontributors[bot])
- chore(deps): update dependency oasreader to v1.6.11.14 ([#268](https://github.com/christianhelle/refitter/pull/268)) (@renovate[bot])
- chore(deps): update dependency xunit to v2.6.5 ([#266](https://github.com/christianhelle/refitter/pull/266)) (@renovate[bot])
- chore(deps): update xunit-dotnet monorepo ([#259](https://github.com/christianhelle/refitter/pull/259)) (@renovate[bot])
- docs: add eliyammine as a contributor for bug ([#256](https://github.com/christianhelle/refitter/pull/256)) (@allcontributors[bot])

### Features
- Configurable IOperationNameGenerator implementations ([#272](https://github.com/christianhelle/refitter/pull/272)) ([@christianhelle](https://github.com/christianhelle/))
- Use OasReader library for loading OAS documents with external references ([#267](https://github.com/christianhelle/refitter/pull/267)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for OAS files with external references ([#260](https://github.com/christianhelle/refitter/pull/260)) ([@christianhelle](https://github.com/christianhelle/))
- Fix issue where codeGeneratorSettings arrayType setting is not respected in Refit interface ([#257](https://github.com/christianhelle/refitter/pull/257)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- I can not generate interface ([#249](https://github.com/christianhelle/refitter/issues/249)) ([@MohMehrnia](https://github.com/MohMehrnia/))
- Already defines a member with the same parameter types ([#269](https://github.com/christianhelle/refitter/issues/269)) ([@Xeevis](https://github.com/Xeevis/))
- Support $ref references to separate files in OpenAPI specifications. ([#192](https://github.com/christianhelle/refitter/issues/192)) ([@naaeef](https://github.com/naaeef/))
- File not found when using uri ([#258](https://github.com/christianhelle/refitter/issues/258)) ([@SWarnberg](https://github.com/SWarnberg/))
- Unable to change arrayType to List or IList ([#255](https://github.com/christianhelle/refitter/issues/255)) ([@LunaWanderer1](https://github.com/LunaWanderer1/))


## [0.8.7](https://github.com/christianhelle/refitter/releases/tag/0.8.7) (2023-12-20)

### Merged Pull Requests
- Disable app data backup in AndroidManifest.xml for example MAUI app ([#253](https://github.com/christianhelle/refitter/pull/253)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add manuel-fernandez-rodriguez as a contributor for bug ([#246](https://github.com/christianhelle/refitter/pull/246)) (@allcontributors[bot])
- chore(deps): update dependency microsoft.openapi.readers to v1.6.11 ([#241](https://github.com/christianhelle/refitter/pull/241)) (@renovate[bot])
- chore(deps): update dependency microsoft.openapi.odata to v1.5.0 ([#242](https://github.com/christianhelle/refitter/pull/242)) (@renovate[bot])
- chore(deps): update actions/checkout action to v4 ([#244](https://github.com/christianhelle/refitter/pull/244)) (@renovate[bot])
- chore(deps): update actions/github-script action to v7 ([#245](https://github.com/christianhelle/refitter/pull/245)) (@renovate[bot])
- chore: Configure Renovate ([#240](https://github.com/christianhelle/refitter/pull/240)) (@renovate[bot])
- Bump xunit.runner.visualstudio from 2.5.4 to 2.5.5 ([#235](https://github.com/christianhelle/refitter/pull/235)) (@dependabot[bot])
- Bump xunit from 2.6.2 to 2.6.3 ([#237](https://github.com/christianhelle/refitter/pull/237)) (@dependabot[bot])
- docs: add mortenlaursen as a contributor for code ([#239](https://github.com/christianhelle/refitter/pull/239)) (@allcontributors[bot])
- docs: add folbrecht as a contributor for bug ([#234](https://github.com/christianhelle/refitter/pull/234)) (@allcontributors[bot])
- Bump H.Generators.Extensions from 1.20.0 to 1.22.0 ([#232](https://github.com/christianhelle/refitter/pull/232)) (@dependabot[bot])

### Features
- Show error reporting suggestion banner upon error ([#254](https://github.com/christianhelle/refitter/pull/254)) ([@christianhelle](https://github.com/christianhelle/))
- Add donation banner for Github Sponsors and buymeacoffee.com ([#252](https://github.com/christianhelle/refitter/pull/252)) ([@christianhelle](https://github.com/christianhelle/))
- Upgrade to .NET 8.0 ([#250](https://github.com/christianhelle/refitter/pull/250)) ([@christianhelle](https://github.com/christianhelle/))
- Fix source generator error - System.IO.FileNotFoundException: Could not load file or assembly 'Microsoft.Bcl.AsyncInterfaces' ([#247](https://github.com/christianhelle/refitter/pull/247)) ([@christianhelle](https://github.com/christianhelle/))
- Ensure Task<ApiResponse> is Returned for Void Methods in Generator ([#238](https://github.com/christianhelle/refitter/pull/238)) ([@mortenlaursen](https://github.com/mortenlaursen/))

### Closed Issues
- Error on build - dependency to Microsoft.Bcl.AsyncInterfaces ([#233](https://github.com/christianhelle/refitter/issues/233)) ([@folbrecht](https://github.com/folbrecht/))


## [0.8.5](https://github.com/christianhelle/refitter/releases/tag/0.8.5) (2023-11-23)

### Merged Pull Requests
- Bump Spectre.Console.Cli from 0.47.0 to 0.48.0 ([#230](https://github.com/christianhelle/refitter/pull/230)) (@dependabot[bot])
- Bump Microsoft.CodeAnalysis.CSharp from 4.7.0 to 4.8.0 ([#228](https://github.com/christianhelle/refitter/pull/228)) (@dependabot[bot])
- docs: add safakkesikci as a contributor for bug ([#226](https://github.com/christianhelle/refitter/pull/226)) (@allcontributors[bot])
- docs: add edimarquez as a contributor for code ([#224](https://github.com/christianhelle/refitter/pull/224)) (@allcontributors[bot])
- Bump xunit from 2.6.1 to 2.6.2 ([#220](https://github.com/christianhelle/refitter/pull/220)) (@dependabot[bot])
- Bump xunit.runner.visualstudio from 2.5.3 to 2.5.4 ([#221](https://github.com/christianhelle/refitter/pull/221)) (@dependabot[bot])
- Bump Microsoft.SourceLink.GitHub from 1.1.1 to 8.0.0 ([#219](https://github.com/christianhelle/refitter/pull/219)) (@dependabot[bot])
- Bump Microsoft.Extensions.Http.Polly from 7.0.13 to 8.0.0 ([#218](https://github.com/christianhelle/refitter/pull/218)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.7.2 to 17.8.0 ([#217](https://github.com/christianhelle/refitter/pull/217)) (@dependabot[bot])
- Bump H.Generators.Extensions from 1.19.0 to 1.20.0 ([#216](https://github.com/christianhelle/refitter/pull/216)) (@dependabot[bot])

### Features
- Handle paths that contain colons ([#227](https://github.com/christianhelle/refitter/pull/227)) ([@christianhelle](https://github.com/christianhelle/))
- Added InterfaceName to avoid counting in operation names ([#223](https://github.com/christianhelle/refitter/pull/223)) ([@edimarquez](https://github.com/edimarquez/))

### Closed Issues
- if a path contain colon (":") character then must be replace it ([#225](https://github.com/christianhelle/refitter/issues/225)) ([@safakkesikci](https://github.com/safakkesikci/))


## [0.8.4](https://github.com/christianhelle/refitter/releases/tag/0.8.4) (2023-11-07)

### Merged Pull Requests
- docs: add jods4 as a contributor for ideas ([#212](https://github.com/christianhelle/refitter/pull/212)) (@allcontributors[bot])
- Bump xunit from 2.6.0 to 2.6.1 ([#210](https://github.com/christianhelle/refitter/pull/210)) (@dependabot[bot])
- Bump xunit from 2.5.3 to 2.6.0 ([#209](https://github.com/christianhelle/refitter/pull/209)) (@dependabot[bot])

### Features
- Add Action<IHttpClientBuilder>? parameter in ConfigureRefitClients ([#215](https://github.com/christianhelle/refitter/pull/215)) ([@Noblix](https://github.com/Noblix/))
- Update docs on trimming unused schemas ([#213](https://github.com/christianhelle/refitter/pull/213)) ([@christianhelle](https://github.com/christianhelle/))
- Remove unreferenced schema, add `--trim-unused-schema` & `--keep-schema` ([#199](https://github.com/christianhelle/refitter/pull/199)) ([@kirides](https://github.com/kirides/))

### Closed Issues
- Remove unused schema definitions (e.g. `--remove-unreferenced-schema` )  ([#170](https://github.com/christianhelle/refitter/issues/170)) ([@kirides](https://github.com/kirides/))
- NSwag contracts ([#186](https://github.com/christianhelle/refitter/issues/186)) ([@bielik01](https://github.com/bielik01/))


## [0.8.3](https://github.com/christianhelle/refitter/releases/tag/0.8.3) (2023-10-31)

### Merged Pull Requests
- docs: add EEParker as a contributor for bug ([#206](https://github.com/christianhelle/refitter/pull/206)) (@allcontributors[bot])
- Bump xunit from 2.5.2 to 2.5.3 ([#198](https://github.com/christianhelle/refitter/pull/198)) (@dependabot[bot])
- docs: add alrz as a contributor for bug ([#195](https://github.com/christianhelle/refitter/pull/195)) (@allcontributors[bot])
- docs: add naaeef as a contributor for ideas ([#194](https://github.com/christianhelle/refitter/pull/194)) (@allcontributors[bot])
- Bump xunit.runner.visualstudio from 2.5.1 to 2.5.3 ([#191](https://github.com/christianhelle/refitter/pull/191)) (@dependabot[bot])
- Bump xunit from 2.5.1 to 2.5.2 ([#189](https://github.com/christianhelle/refitter/pull/189)) (@dependabot[bot])
- Bump Exceptionless from 6.0.2 to 6.0.3 ([#190](https://github.com/christianhelle/refitter/pull/190)) (@dependabot[bot])
- docs: add bielik01 as a contributor for ideas ([#187](https://github.com/christianhelle/refitter/pull/187)) (@allcontributors[bot])
- docs: add bielik01 as a contributor for bug ([#185](https://github.com/christianhelle/refitter/pull/185)) (@allcontributors[bot])

### Features
- Output filename customization ([#200](https://github.com/christianhelle/refitter/pull/200)) ([@christianhelle](https://github.com/christianhelle/))
- 🤖 Apply quick-fixes by Qodana ([#203](https://github.com/christianhelle/refitter/pull/203)) (@github-actions[bot])
- Enable JetBrains Qodana auto-fixes ([#202](https://github.com/christianhelle/refitter/pull/202)) ([@christianhelle](https://github.com/christianhelle/))
- Add JetBrains Qodana GitHub workflow ([#201](https://github.com/christianhelle/refitter/pull/201)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for customizable type and contract generator settings ([#188](https://github.com/christianhelle/refitter/pull/188)) ([@christianhelle](https://github.com/christianhelle/))

### Bug Fixes
- Fix extra close parenthesis in IServiceCollectionExtensions ([#207](https://github.com/christianhelle/refitter/pull/207)) ([@christianhelle](https://github.com/christianhelle/))
- Remove `namespace` settings from `codeGeneratorSettings` ([#197](https://github.com/christianhelle/refitter/pull/197)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- IServiceCollectionExtensions extra closing parenthesis with httpMessageHandlers ([#205](https://github.com/christianhelle/refitter/issues/205)) ([@EEParker](https://github.com/EEParker/))
- Single output ([#184](https://github.com/christianhelle/refitter/issues/184)) ([@bielik01](https://github.com/bielik01/))
- Manually run refit generator so the source can be directly added to the compilation rather than writing to a file ([#196](https://github.com/christianhelle/refitter/issues/196)) ([@alrz](https://github.com/alrz/))


## [0.8.2](https://github.com/christianhelle/refitter/releases/tag/0.8.2) (2023-10-10)

### Merged Pull Requests
- Add docfx site ([#182](https://github.com/christianhelle/refitter/pull/182)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add attilah as a contributor for ideas ([#180](https://github.com/christianhelle/refitter/pull/180)) (@allcontributors[bot])
- docs: add Noblix as a contributor for ideas ([#177](https://github.com/christianhelle/refitter/pull/177)) (@allcontributors[bot])

### Features
- Use Internal types to improve docfx documentation generation ([#183](https://github.com/christianhelle/refitter/pull/183)) ([@christianhelle](https://github.com/christianhelle/))
- Allow method name customization when generating multiple interfaces by endpoint ([#181](https://github.com/christianhelle/refitter/pull/181)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for generating IServiceCollection extension methods for registering Refit clients ([#174](https://github.com/christianhelle/refitter/pull/174)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Allow for naming of methods when generating interfaces by endpoint ([#176](https://github.com/christianhelle/refitter/issues/176)) ([@Noblix](https://github.com/Noblix/))


## [0.8.1](https://github.com/christianhelle/refitter/releases/tag/0.8.1) (2023-10-04)

### Merged Pull Requests
- docs: add Noblix as a contributor for code ([#173](https://github.com/christianhelle/refitter/pull/173)) (@allcontributors[bot])
- Bump Microsoft.OpenApi.Readers from 1.6.8 to 1.6.9 ([#171](https://github.com/christianhelle/refitter/pull/171)) (@dependabot[bot])

### Features
- Allow for custom relative output path in .refitter ([#172](https://github.com/christianhelle/refitter/pull/172)) ([@Noblix](https://github.com/Noblix/))


## [0.8.0](https://github.com/christianhelle/refitter/releases/tag/0.8.0) (2023-09-24)

### Merged Pull Requests
- Update .refitter file format documentation ([#169](https://github.com/christianhelle/refitter/pull/169)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add vinaymadupathi as a contributor for bug ([#168](https://github.com/christianhelle/refitter/pull/168)) (@allcontributors[bot])
- Bump H.Generators.Extensions from 1.18.0 to 1.19.0 ([#166](https://github.com/christianhelle/refitter/pull/166)) (@dependabot[bot])
- docs: add waylonmtz as a contributor for bug ([#165](https://github.com/christianhelle/refitter/pull/165)) (@allcontributors[bot])
- Bump xunit.runner.visualstudio from 2.5.0 to 2.5.1 ([#158](https://github.com/christianhelle/refitter/pull/158)) (@dependabot[bot])
- Bump xunit from 2.5.0 to 2.5.1 ([#159](https://github.com/christianhelle/refitter/pull/159)) (@dependabot[bot])
- Update docs with deails about --no-deprecated-operations ([#155](https://github.com/christianhelle/refitter/pull/155)) ([@christianhelle](https://github.com/christianhelle/))
- Fix documentation regarding --settings-file usage ([#152](https://github.com/christianhelle/refitter/pull/152)) ([@christianhelle](https://github.com/christianhelle/))
- docs: add Ekkeir as a contributor for bug ([#151](https://github.com/christianhelle/refitter/pull/151)) (@allcontributors[bot])
- docs: add Ekkeir as a contributor for doc ([#150](https://github.com/christianhelle/refitter/pull/150)) (@allcontributors[bot])
- Add matchPath option in example .refitter file in README ([#146](https://github.com/christianhelle/refitter/pull/146)) ([@christianhelle](https://github.com/christianhelle/))
- Bump Microsoft.OpenApi.Readers from 1.6.7 to 1.6.8 ([#144](https://github.com/christianhelle/refitter/pull/144)) (@dependabot[bot])

### Features
- Mark deprecated operations ([#154](https://github.com/christianhelle/refitter/pull/154)) ([@angelofb](https://github.com/angelofb/))
- Add support for optional parameters via the `--optional-nullable-parameters` CLI argument ([#163](https://github.com/christianhelle/refitter/pull/163)) ([@christianhelle](https://github.com/christianhelle/))
- Introduce `--operation-name-template` command line argument ([#164](https://github.com/christianhelle/refitter/pull/164)) ([@angelofb](https://github.com/angelofb/))
- Optional OpenAPI Path in CLI arguments ([#160](https://github.com/christianhelle/refitter/pull/160)) ([@christianhelle](https://github.com/christianhelle/))
- Generate Refit interfaces as partial ([#162](https://github.com/christianhelle/refitter/pull/162)) ([@christianhelle](https://github.com/christianhelle/))
- Speed up local smoke tests ([#156](https://github.com/christianhelle/refitter/pull/156)) ([@christianhelle](https://github.com/christianhelle/))
- Disable support keys if --no-logging is specified ([#153](https://github.com/christianhelle/refitter/pull/153)) ([@christianhelle](https://github.com/christianhelle/))
- Skip default values when collecting feature usages for Analytics ([#145](https://github.com/christianhelle/refitter/pull/145)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Generated nullable query method params are not set to a default value of null ([#157](https://github.com/christianhelle/refitter/issues/157)) ([@waylonmtz](https://github.com/waylonmtz/))
- Path to OpenAPI spec file is required in CLI command even when using a `--settings-file` parameter. ([#149](https://github.com/christianhelle/refitter/issues/149)) ([@Ekkeir](https://github.com/Ekkeir/))
- Generate Refit interfaces as `partial` by default ([#161](https://github.com/christianhelle/refitter/issues/161)) ([@kirides](https://github.com/kirides/))
- Mark deprecated operations ([#147](https://github.com/christianhelle/refitter/issues/147)) ([@angelofb](https://github.com/angelofb/))
- Improving documentation for --settings-file cli tool parameter ([#148](https://github.com/christianhelle/refitter/issues/148)) ([@Ekkeir](https://github.com/Ekkeir/))
- Unexpected initial token 'Boolean' when populating object ([#138](https://github.com/christianhelle/refitter/issues/138)) ([@danpowell88](https://github.com/danpowell88/))


## [0.7.5](https://github.com/christianhelle/refitter/releases/tag/0.7.5) (2023-09-07)

### Merged Pull Requests
- Fix #142 by changing includeTags filtering and restoring collection snapshots ([#143](https://github.com/christianhelle/refitter/pull/143)) ([@kirides](https://github.com/kirides/))

### Closed Issues
- Filter `--tag` broken ([#142](https://github.com/christianhelle/refitter/issues/142)) ([@kirides](https://github.com/kirides/))


## [0.7.4](https://github.com/christianhelle/refitter/releases/tag/0.7.4) (2023-09-06)

### Merged Pull Requests
- docs: add danpowell88 as a contributor for bug ([#139](https://github.com/christianhelle/refitter/pull/139)) (@allcontributors[bot])
- Update docs with new --tag and --match-path features ([#134](https://github.com/christianhelle/refitter/pull/134)) ([@christianhelle](https://github.com/christianhelle/))
- Bump H.Generators.Extensions from 1.16.0 to 1.18.0 ([#133](https://github.com/christianhelle/refitter/pull/133)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.7.1 to 17.7.2 ([#130](https://github.com/christianhelle/refitter/pull/130)) (@dependabot[bot])

### Features
- Introduce OpenAPI validation ([#141](https://github.com/christianhelle/refitter/pull/141)) ([@christianhelle](https://github.com/christianhelle/))
- Show help text if no arguments are passed ([#140](https://github.com/christianhelle/refitter/pull/140)) ([@christianhelle](https://github.com/christianhelle/))
- Resolve SonarCloud Code Smells ([#137](https://github.com/christianhelle/refitter/pull/137)) ([@christianhelle](https://github.com/christianhelle/))
- Fix issue when downloading an OpenAPI spec from a URL that returns a GZIP stream ([#136](https://github.com/christianhelle/refitter/pull/136)) ([@christianhelle](https://github.com/christianhelle/))
- Feature: Filtering of endpoints and tags ([#132](https://github.com/christianhelle/refitter/pull/132)) ([@kirides](https://github.com/kirides/))

### Closed Issues
- Downloading OpenAPI specification from URI using `content-encoding: gzip` fails ([#135](https://github.com/christianhelle/refitter/issues/135)) ([@christianhelle](https://github.com/christianhelle/))
- Proposal: filter generated interfaces ([#131](https://github.com/christianhelle/refitter/issues/131)) ([@kirides](https://github.com/kirides/))


## [0.7.3](https://github.com/christianhelle/refitter/releases/tag/0.7.3) (2023-08-26)

### Merged Pull Requests
- Update docs regarding accept headers ([#116](https://github.com/christianhelle/refitter/pull/116)) ([@christianhelle](https://github.com/christianhelle/))
- Bump FluentAssertions from 6.11.0 to 6.12.0 ([#126](https://github.com/christianhelle/refitter/pull/126)) (@dependabot[bot])
- docs: add yadanilov19 as a contributor for ideas ([#122](https://github.com/christianhelle/refitter/pull/122)) (@allcontributors[bot])
- Bump Microsoft.CodeAnalysis.CSharp from 4.6.0 to 4.7.0 ([#117](https://github.com/christianhelle/refitter/pull/117)) (@dependabot[bot])
- Bump H.Generators.Extensions from 1.15.1 to 1.16.0 ([#114](https://github.com/christianhelle/refitter/pull/114)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.7.0 to 17.7.1 ([#115](https://github.com/christianhelle/refitter/pull/115)) (@dependabot[bot])
- Bump NSwag.Core.Yaml from 13.19.0 to 13.20.0 ([#112](https://github.com/christianhelle/refitter/pull/112)) (@dependabot[bot])
- Bump NSwag.CodeGeneration.CSharp from 13.19.0 to 13.20.0 ([#113](https://github.com/christianhelle/refitter/pull/113)) (@dependabot[bot])
- docs: add Roflincopter as a contributor for ideas ([#110](https://github.com/christianhelle/refitter/pull/110)) (@allcontributors[bot])
- docs: add guillaumeserale as a contributor for bug ([#109](https://github.com/christianhelle/refitter/pull/109)) (@allcontributors[bot])
- Restore source generator in docs and builds ([#104](https://github.com/christianhelle/refitter/pull/104)) ([@christianhelle](https://github.com/christianhelle/))

### Features
- Source Generator Hack - Write to disk instead of the syntax tree ([#102](https://github.com/christianhelle/refitter/pull/102)) ([@christianhelle](https://github.com/christianhelle/))
- Fix incorrect assembly and file version ([#129](https://github.com/christianhelle/refitter/pull/129)) ([@christianhelle](https://github.com/christianhelle/))
- Improve local smoke tests and introduce dev containers support ([#128](https://github.com/christianhelle/refitter/pull/128)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for using .refitter file from CLI ([#127](https://github.com/christianhelle/refitter/pull/127)) ([@christianhelle](https://github.com/christianhelle/))
- Fix parameters' casing in openAPI document are not honoured in Refit interface methods ([#125](https://github.com/christianhelle/refitter/pull/125)) ([@christianhelle](https://github.com/christianhelle/))
- Exclude from generated code from code coverage ([#123](https://github.com/christianhelle/refitter/pull/123)) ([@christianhelle](https://github.com/christianhelle/))
- Add Codecov workflow and badge ([#120](https://github.com/christianhelle/refitter/pull/120)) ([@christianhelle](https://github.com/christianhelle/))
- Fix duplicate Accept headers ([#119](https://github.com/christianhelle/refitter/pull/119)) ([@christianhelle](https://github.com/christianhelle/))
- Fix issue where [Headers("Accept")] is always generated ([#111](https://github.com/christianhelle/refitter/pull/111)) ([@christianhelle](https://github.com/christianhelle/))
- Add Accept Request Header ([#108](https://github.com/christianhelle/refitter/pull/108)) ([@guillaumeserale](https://github.com/guillaumeserale/))
- Resolve SonarCloud detected code smells ([#105](https://github.com/christianhelle/refitter/pull/105)) ([@christianhelle](https://github.com/christianhelle/))
- Enable SonarCloud ([#103](https://github.com/christianhelle/refitter/pull/103)) ([@christianhelle](https://github.com/christianhelle/))

### Bug Fixes
- Remove source generator from docs and builds ([#101](https://github.com/christianhelle/refitter/pull/101)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Add support for using .refitter file from CLI ([#121](https://github.com/christianhelle/refitter/issues/121)) ([@yadanilov19](https://github.com/yadanilov19/))
- Parameters' casing in openAPI document are not honoured  in Refit interface methods ([#124](https://github.com/christianhelle/refitter/issues/124)) ([@guillaumeserale](https://github.com/guillaumeserale/))
- Duplicate Accept Headers ([#118](https://github.com/christianhelle/refitter/issues/118)) ([@christianhelle](https://github.com/christianhelle/))
- Missing "Accept" Request Header in generated files based on OAS 3.0  ([#107](https://github.com/christianhelle/refitter/issues/107)) ([@guillaumeserale](https://github.com/guillaumeserale/))
- Refitter Source Generator - generated code not being picked up by Refit's Source Generator ([#100](https://github.com/christianhelle/refitter/issues/100)) ([@guillaumeserale](https://github.com/guillaumeserale/))


## [0.7.2](https://github.com/christianhelle/refitter/releases/tag/0.7.2) (2023-08-07)

### Merged Pull Requests
- Bump Microsoft.NET.Test.Sdk from 17.6.3 to 17.7.0 ([#99](https://github.com/christianhelle/refitter/pull/99)) (@dependabot[bot])
- docs: add kirides as a contributor for code ([#96](https://github.com/christianhelle/refitter/pull/96)) (@allcontributors[bot])

### Features
- Generate Multiple interfaces based on first Tag ([#95](https://github.com/christianhelle/refitter/pull/95)) ([@kirides](https://github.com/kirides/))
- Local smoke test bash script ([#98](https://github.com/christianhelle/refitter/pull/98)) ([@christianhelle](https://github.com/christianhelle/))
- Small code cleanup in Generators ([#97](https://github.com/christianhelle/refitter/pull/97)) ([@kirides](https://github.com/kirides/))
- Rename source generator output to use .refitter file and replace extension with .g.cs ([#94](https://github.com/christianhelle/refitter/pull/94)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for generating multiple interfaces ([#93](https://github.com/christianhelle/refitter/pull/93)) ([@christianhelle](https://github.com/christianhelle/))


## [0.7.0](https://github.com/christianhelle/refitter/releases/tag/0.7.0) (2023-07-31)

### Merged Pull Requests
- Bump Microsoft.CodeAnalysis.CSharp from 4.5.0 to 4.6.0 ([#88](https://github.com/christianhelle/refitter/pull/88)) (@dependabot[bot])
- Bump xunit.runner.visualstudio from 2.4.5 to 2.5.0 ([#89](https://github.com/christianhelle/refitter/pull/89)) (@dependabot[bot])
- Bump xunit from 2.4.2 to 2.5.0 ([#87](https://github.com/christianhelle/refitter/pull/87)) (@dependabot[bot])

### Features
- Add production tests for source generators ([#92](https://github.com/christianhelle/refitter/pull/92)) ([@christianhelle](https://github.com/christianhelle/))
- Update NuGet package icon with 128x128 image ([#91](https://github.com/christianhelle/refitter/pull/91)) ([@christianhelle](https://github.com/christianhelle/))
- Add NuGet package icon ([#90](https://github.com/christianhelle/refitter/pull/90)) ([@christianhelle](https://github.com/christianhelle/))
- Introduce C# Source Generator and the .refitter file format ([#86](https://github.com/christianhelle/refitter/pull/86)) ([@christianhelle](https://github.com/christianhelle/))


## [0.6.3](https://github.com/christianhelle/refitter/releases/tag/0.6.3) (2023-07-23)

### Merged Pull Requests
- Bump xunit from 2.4.2 to 2.5.0 ([#83](https://github.com/christianhelle/refitter/pull/83)) (@dependabot[bot])
- Bump xunit.runner.visualstudio from 2.4.5 to 2.5.0 ([#82](https://github.com/christianhelle/refitter/pull/82)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.6.2 to 17.6.3 ([#81](https://github.com/christianhelle/refitter/pull/81)) (@dependabot[bot])

### Features
- General improvements on code, docs, and workflows ([#84](https://github.com/christianhelle/refitter/pull/84)) ([@christianhelle](https://github.com/christianhelle/))
- Add .editorconfig ([#85](https://github.com/christianhelle/refitter/pull/85)) ([@angelofb](https://github.com/angelofb/))


## [0.6.2](https://github.com/christianhelle/refitter/releases/tag/0.6.2) (2023-06-22)

### Features
- Additional Namespaces for generated Types ([#80](https://github.com/christianhelle/refitter/pull/80)) ([@angelofb](https://github.com/angelofb/))


## [0.6.1](https://github.com/christianhelle/refitter/releases/tag/0.6.1) (2023-06-21)

### Bug Fixes
- Fix support for spaces in operationid ([#79](https://github.com/christianhelle/refitter/pull/79)) ([@christianhelle](https://github.com/christianhelle/))
- Fix DirectoryNotFoundException ([#77](https://github.com/christianhelle/refitter/pull/77)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Generated code doesn't build if operationId contains spaces ([#78](https://github.com/christianhelle/refitter/issues/78)) ([@christianhelle](https://github.com/christianhelle/))
- DirectoryNotFoundException ([#76](https://github.com/christianhelle/refitter/issues/76)) ([@christianhelle](https://github.com/christianhelle/))


## [0.6.0](https://github.com/christianhelle/refitter/releases/tag/0.6.0) (2023-06-15)

### Merged Pull Requests
- docs: add angelofb as a contributor for code ([#71](https://github.com/christianhelle/refitter/pull/71)) (@allcontributors[bot])
- docs: add NoGRo as a contributor for code ([#75](https://github.com/christianhelle/refitter/pull/75)) (@allcontributors[bot])

### Features
- Enhanced HTTP status code 200 handling for API responses ([#74](https://github.com/christianhelle/refitter/pull/74)) ([@NoGRo](https://github.com/NoGRo/))
- Introduce --use-iso-date-format CLI tool argument ([#73](https://github.com/christianhelle/refitter/pull/73)) ([@christianhelle](https://github.com/christianhelle/))
- make use of new language features ([#72](https://github.com/christianhelle/refitter/pull/72)) ([@angelofb](https://github.com/angelofb/))
- check if query parameter is an array ([#70](https://github.com/christianhelle/refitter/pull/70)) ([@angelofb](https://github.com/angelofb/))

### Closed Issues
- String parameters with format 'date' get no Format in the QueryAttribute ([#66](https://github.com/christianhelle/refitter/issues/66)) ([@brease-colin](https://github.com/brease-colin/))


## [0.5.30](https://github.com/christianhelle/refitter/releases/tag/0.5.30) (2023-06-12)

### Merged Pull Requests
- docs: add brease-colin as a contributor for bug ([#67](https://github.com/christianhelle/refitter/pull/67)) (@allcontributors[bot])

### Bug Fixes
- Remove inline namespace imports ([#69](https://github.com/christianhelle/refitter/pull/69)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for multipart/form-data file uploads ([#65](https://github.com/christianhelle/refitter/pull/65)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Model definition with property named System results in class that does not compile ([#68](https://github.com/christianhelle/refitter/issues/68)) ([@brease-colin](https://github.com/brease-colin/))
- Refitter fails to generate FormData parameter for file upload ([#62](https://github.com/christianhelle/refitter/issues/62)) ([@richardhu-lmg](https://github.com/richardhu-lmg/))


## [0.5.28](https://github.com/christianhelle/refitter/releases/tag/0.5.28) (2023-06-10)

### Merged Pull Requests
- docs: add damianh as a contributor for bug ([#59](https://github.com/christianhelle/refitter/pull/59)) (@allcontributors[bot])
- docs: add richardhu-lmg as a contributor for bug ([#63](https://github.com/christianhelle/refitter/pull/63)) (@allcontributors[bot])
- Bump Microsoft.NET.Test.Sdk from 17.6.1 to 17.6.2 ([#61](https://github.com/christianhelle/refitter/pull/61)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.6.0 to 17.6.1 ([#55](https://github.com/christianhelle/refitter/pull/55)) (@dependabot[bot])
- docs: add Roflincopter as a contributor for code ([#54](https://github.com/christianhelle/refitter/pull/54)) (@allcontributors[bot])
- docs: add guillaumeserale as a contributor for code ([#53](https://github.com/christianhelle/refitter/pull/53)) (@allcontributors[bot])
- docs: add kirides as a contributor for bug ([#52](https://github.com/christianhelle/refitter/pull/52)) (@allcontributors[bot])
- docs: add m7clarke as a contributor for bug ([#51](https://github.com/christianhelle/refitter/pull/51)) (@allcontributors[bot])
- docs: add 1kvin as a contributor for bug ([#50](https://github.com/christianhelle/refitter/pull/50)) (@allcontributors[bot])
- docs: add yrki as a contributor for code ([#49](https://github.com/christianhelle/refitter/pull/49)) (@allcontributors[bot])
- docs: add kgamecarter as a contributor for code ([#48](https://github.com/christianhelle/refitter/pull/48)) (@allcontributors[bot])
- docs: add distantcam as a contributor for code ([#47](https://github.com/christianhelle/refitter/pull/47)) (@allcontributors[bot])
- docs: add neoGeneva as a contributor for code ([#45](https://github.com/christianhelle/refitter/pull/45)) (@allcontributors[bot])

### Features
- Fix inconsistent line endings in generated file ([#60](https://github.com/christianhelle/refitter/pull/60)) ([@christianhelle](https://github.com/christianhelle/))
- Configure All-Contributors bot ([#44](https://github.com/christianhelle/refitter/pull/44)) ([@christianhelle](https://github.com/christianhelle/))

### Bug Fixes
- Fix broken interface generated from HubSpot API's ([#64](https://github.com/christianhelle/refitter/pull/64)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Member with the same signature is already declared ([#58](https://github.com/christianhelle/refitter/issues/58)) ([@damianh](https://github.com/damianh/))
- Generated Method names contains invalid characters.  ([#56](https://github.com/christianhelle/refitter/issues/56)) ([@damianh](https://github.com/damianh/))
- Generated files have inconsistent lined endings  ([#57](https://github.com/christianhelle/refitter/issues/57)) ([@damianh](https://github.com/damianh/))
- Add Contributors using All-Contributors ([#46](https://github.com/christianhelle/refitter/issues/46)) ([@christianhelle](https://github.com/christianhelle/))


## [0.5.27](https://github.com/christianhelle/refitter/releases/tag/0.5.27) (2023-05-24)

### Merged Pull Requests
- Bump coverlet.collector from 3.2.0 to 6.0.0 ([#40](https://github.com/christianhelle/refitter/pull/40)) (@dependabot[bot])
- Bump Spectre.Console.Cli from 0.46.0 to 0.47.0 ([#39](https://github.com/christianhelle/refitter/pull/39)) (@dependabot[bot])
- Bump Exceptionless from 6.0.1 to 6.0.2 ([#38](https://github.com/christianhelle/refitter/pull/38)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.5.0 to 17.6.0 ([#37](https://github.com/christianhelle/refitter/pull/37)) (@dependabot[bot])

### Bug Fixes
- Fixes Interface generator in case the response uses a ref in yaml spec. ([#42](https://github.com/christianhelle/refitter/pull/42)) ([@Roflincopter](https://github.com/Roflincopter/))

### Closed Issues
- Generated output has Task return type instead of expected Task<T> ([#41](https://github.com/christianhelle/refitter/issues/41)) ([@Roflincopter](https://github.com/Roflincopter/))


## [0.5.26](https://github.com/christianhelle/refitter/releases/tag/0.5.26) (2023-05-11)


## [0.5.25](https://github.com/christianhelle/refitter/releases/tag/0.5.25) (2023-05-10)

### Merged Pull Requests
- Bump Exceptionless from 6.0.0 to 6.0.1 ([#36](https://github.com/christianhelle/refitter/pull/36)) (@dependabot[bot])

### Features
- Introduce Feature Usage tracking to Exceptionless ([#35](https://github.com/christianhelle/refitter/pull/35)) ([@christianhelle](https://github.com/christianhelle/))


## [0.5.3](https://github.com/christianhelle/refitter/releases/tag/0.5.3) (2023-05-08)

### Merged Pull Requests
- Bump NSwag.CodeGeneration.CSharp from 13.18.5 to 13.19.0 ([#34](https://github.com/christianhelle/refitter/pull/34)) (@dependabot[bot])
- Bump NSwag.Core.Yaml from 13.18.5 to 13.19.0 ([#33](https://github.com/christianhelle/refitter/pull/33)) (@dependabot[bot])
- Bump NSwag.CodeGeneration.CSharp from 13.18.3 to 13.18.5 ([#30](https://github.com/christianhelle/refitter/pull/30)) (@dependabot[bot])
- Bump NSwag.Core.Yaml from 13.18.3 to 13.18.5 ([#31](https://github.com/christianhelle/refitter/pull/31)) (@dependabot[bot])
- Bump NSwag.CodeGeneration.CSharp from 13.18.2 to 13.18.3 ([#28](https://github.com/christianhelle/refitter/pull/28)) (@dependabot[bot])
- Bump NSwag.Core.Yaml from 13.18.2 to 13.18.3 ([#29](https://github.com/christianhelle/refitter/pull/29)) (@dependabot[bot])

### Features
- Introduce Error logging using Exceptionless ([#32](https://github.com/christianhelle/refitter/pull/32)) ([@christianhelle](https://github.com/christianhelle/))


## [0.5.2](https://github.com/christianhelle/refitter/releases/tag/0.5.2) (2023-05-02)

### Bug Fixes
- Fix for #26 ([#27](https://github.com/christianhelle/refitter/pull/27)) ([@guillaumeserale](https://github.com/guillaumeserale/))

### Closed Issues
- OperationHeaders generation problem with headers containing a - ([#26](https://github.com/christianhelle/refitter/issues/26)) ([@guillaumeserale](https://github.com/guillaumeserale/))


## [0.5.1](https://github.com/christianhelle/refitter/releases/tag/0.5.1) (2023-05-02)

### Features
- Add injecting header parameters ([#24](https://github.com/christianhelle/refitter/pull/24)) ([@guillaumeserale](https://github.com/guillaumeserale/))
- Add --no-operation-headers CLI tool argument ([#25](https://github.com/christianhelle/refitter/pull/25)) ([@christianhelle](https://github.com/christianhelle/))


## [0.5.0](https://github.com/christianhelle/refitter/releases/tag/0.5.0) (2023-04-28)

### Features
- Add support for using Cancellation Tokens ([#23](https://github.com/christianhelle/refitter/pull/23)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Add `CancellationToken cancellationToken = default` to generated Methods ([#19](https://github.com/christianhelle/refitter/issues/19)) ([@kirides](https://github.com/kirides/))


## [0.4.2](https://github.com/christianhelle/refitter/releases/tag/0.4.2) (2023-04-24)

### Merged Pull Requests
- Bump FluentAssertions from 6.10.0 to 6.11.0 ([#16](https://github.com/christianhelle/refitter/pull/16)) (@dependabot[bot])

### Features
- Release v0.4.2 ([#22](https://github.com/christianhelle/refitter/pull/22)) ([@christianhelle](https://github.com/christianhelle/))
- Charge Target Framework to .NET 6.0 (LTS) ([#18](https://github.com/christianhelle/refitter/pull/18)) ([@christianhelle](https://github.com/christianhelle/))
- Add support for generating 'internal' types ([#21](https://github.com/christianhelle/refitter/pull/21)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Support for .net6.0 / Reasoning why .net7 is required ([#17](https://github.com/christianhelle/refitter/issues/17)) ([@kirides](https://github.com/kirides/))
- Allow specifying access modifiers for generated classes ([#20](https://github.com/christianhelle/refitter/issues/20)) ([@kirides](https://github.com/kirides/))


## [0.4.1](https://github.com/christianhelle/refitter/releases/tag/0.4.1) (2023-04-03)

### Features
- Functionality to use URL ([#15](https://github.com/christianhelle/refitter/pull/15)) ([@yrki](https://github.com/yrki/))


## [0.4.0](https://github.com/christianhelle/refitter/releases/tag/0.4.0) (2023-03-24)

### Features
- Add support for generating IApiResponse<T> as return types ([#14](https://github.com/christianhelle/refitter/pull/14)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Add support for generating IApiResponse<T> as return types ([#13](https://github.com/christianhelle/refitter/issues/13)) ([@christianhelle](https://github.com/christianhelle/))


## [0.3.16](https://github.com/christianhelle/refitter/releases/tag/0.3.16) (2023-03-22)

### Bug Fixes
- Various name encoding fixes, fix multiline descriptions ([#12](https://github.com/christianhelle/refitter/pull/12)) ([@neoGeneva](https://github.com/neoGeneva/))


## [0.3.4](https://github.com/christianhelle/refitter/releases/tag/0.3.4) (2023-03-22)

### Bug Fixes
- Add support for kebab-string-casing parameters ([#11](https://github.com/christianhelle/refitter/pull/11)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Please add support for kebab string casing parameters ([#10](https://github.com/christianhelle/refitter/issues/10)) ([@m7clarke](https://github.com/m7clarke/))


## [0.3.3](https://github.com/christianhelle/refitter/releases/tag/0.3.3) (2023-03-17)

### Bug Fixes
- Handle multipart/form-data parameters ([#9](https://github.com/christianhelle/refitter/pull/9)) ([@distantcam](https://github.com/distantcam/))


## [0.3.2](https://github.com/christianhelle/refitter/releases/tag/0.3.2) (2023-03-16)

### Merged Pull Requests
- Bump Microsoft.NET.Test.Sdk from 17.4.1 to 17.5.0 ([#3](https://github.com/christianhelle/refitter/pull/3)) (@dependabot[bot])
- Bump coverlet.collector from 3.1.2 to 3.2.0 ([#1](https://github.com/christianhelle/refitter/pull/1)) (@dependabot[bot])
- Bump Microsoft.NET.Test.Sdk from 17.3.2 to 17.4.1 ([#2](https://github.com/christianhelle/refitter/pull/2)) (@dependabot[bot])

### Features
- Introduce --interface-only CLI tool argument ([#4](https://github.com/christianhelle/refitter/pull/4)) ([@christianhelle](https://github.com/christianhelle/))

### Bug Fixes
- fix path parameters in parent ([#7](https://github.com/christianhelle/refitter/pull/7)) ([@kgamecarter](https://github.com/kgamecarter/))
- Fix missing support for Query Parameters ([#6](https://github.com/christianhelle/refitter/pull/6)) ([@christianhelle](https://github.com/christianhelle/))

### Closed Issues
- Missing path parameters in parent ([#8](https://github.com/christianhelle/refitter/issues/8)) ([@christianhelle](https://github.com/christianhelle/))
- Parameters from the query do not add into the resulting interface ([#5](https://github.com/christianhelle/refitter/issues/5)) ([@1kvin](https://github.com/1kvin/))


---
***This changelog was generated with [chlogr](https://github.com/christianhelle/chlogr). Any changes to this file will be overwritten.***