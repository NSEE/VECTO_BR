<!--
Source of "Documentation/User Manual/Release Notes Vecto.pdf".
To update the PDF:
  pandoc -f markdown+raw_html -s --embed-resources --standalone -V pagetitle="Release Notes VECTO_BR" -c ReleaseNotesVectoBR.css -o ReleaseNotesVectoBR.html ReleaseNotesVectoBR.md
  Open the HTML file in Chrome and print it to PDF (A4, without browser headers and footers).
The section "European base version" is copied from ReleaseNotesVecto5x.md.
-->

# VECTO_BR Release Notes

![](../../../VECTO/Resources/VECTO-About.png){.logo}

VECTO_BR is the Brazilian adaptation of the European VECTO, developed by Instituto Mauá de Tecnologia.

These notes contain two parts:

- **VECTO_BR v2.0:** all changes made to the European version to obtain VECTO_BR.
- **European base version:** the release notes of VECTO v5.1.3, on which VECTO_BR v2.0 is based.

For the earlier history of the European version, refer to *Release Notes Vecto (EU).pdf*. All differences are also described in the chapter *VECTO_BR: Brazilian Version* of the user manual.

# VECTO_BR v2.0 Official Release (18-12-2026)

VECTO_BR v2.0 is the first official release of VECTO_BR. It is based on **VECTO v5.1.3 Official Release (03-08-2026)**. Everything not listed here works as in VECTO v5.1.3.

## Scope

- Declaration mode covers **tractors** with **6x2** (HDV class 10) and **6x4** (HDV class 12) axle configurations. The vehicle editor offers only these configurations.
- Class 10 (6x2) represents a tractor with a 3-axle semitrailer. Class 12 (6x4) represents a tractor with a 2-axle semitrailer and a 4-axle trailer (road train, simulated as the EMS mission).
- **Official results:** the **Long Haul** mission for the 6x2 (class 10) and the **Long Haul EMS** mission for the 6x4 (class 12). VECTO still simulates and reports all other missions of these classes.

## Declaration data and generic parameters

**Driving cycle**

- The Long Haul cycle (LongHaul.vdri) is replaced by the Brazilian driving cycle. It is used for the Long Haul and the Long Haul EMS missions, and is also provided as Ciclo_Conducao_VECTO_BR_Grupo01.vdri.
- Length 100 km (EU: 100.2 km), maximum target speed 80 km/h (EU: 85 km/h), average target speed 69 km/h (EU: 83 km/h), road gradient between -7.6 % and +5.8 % (EU: -5.9 % and +5.7 %).

**Trailers** (Body_Trailers_Weights.csv)

| Trailer | Use | Curb mass [kg] | Max. gross mass [kg] | Axles | Tyres | Cargo volume [m³] | EU base |
|-----|----------|-----|------|-----|------|-----|-------------|
| ST1 | 6x2 semitrailer | 9 000 | 22 000 | 3 | 295/80 R22.5 | 109 | 7 500 kg; 24 000 kg; 3 axles; 385/65 R22.5; 91 m³ |
| ST2 (new) | 6x4 first trailer (replaces ST1-v2) | 6 000 | 18 000 | 2 | 295/80 R22.5 | 35 | ST1-v2: 7 500 kg; 3 axles; 385/65 R22.5; 91 m³ |
| T1 | 6x4 second trailer | 9 000 | 35 000 | 4 | 295/80 R22.5 | 35 | 3 400 kg; 10 500 kg; 2 axles; 235/75 R17.5; 39.8 m³ |

- The cargo volume of the 6x4 combination (ST2 + T1) is 70 m³.
- Delta CdxA for trailer operation: 0 m² as the first trailer and 2.1 m² as the second trailer, for all three trailers (EU: T1 1.3 m²).
- New trailer type **ST2** in the trailer type enumeration.
- Generic trailers use twin tyres (EU: single tyres).

**Segment table** (SegmentTable.csv)

| Parameter | Class 10 (6x2) | Class 12 (6x4) |
|-----------|------------------|------------------|
| Vehicle height [m] | 4.4 (EU: 4.0) | 3.46 (EU: 4.0) |
| Trailer / EMS combination | ST1 / ST1+T2 (unchanged) | ST2 / ST2+T1 (EU: ST1 / ST1+T2) |
| Axle load distribution, truck [%] | Long haul: 12.4/17.5/17.5 (EU: 15/10/20) | Long haul EMS: 8.1/11.5/11.5 (EU: 12.5/15/10) |
| Axle load distribution, trailer [%] | Long haul: 52.6 (EU: 55) | Long haul EMS: 23/45.9 (EU: 37.5/25) |
| Payload low/reference [kg] | Long haul: 6 000 / 22 500 (EU: 2 600 / 19 300) | Long haul EMS: 4 900 / 44 100 (EU: 3 500 / 26 500) |

**Mission profile weighting factors** (MissionProfileWeights.csv, low/reference payload)

- Class 10 (6x2) with sleeper cab (group 10-LH): Long Haul 0.20/0.80, Regional Delivery 0/0 (EU: Long Haul 0.27/0.63, Regional Delivery 0.03/0.07). Group 10-RD (day cab) is unchanged.
- Class 12 (6x4): Long Haul EMS 0.33/0.67, Regional Delivery 0/0 (EU: Regional Delivery 0.3/0.7).

**Mass limits**

- Maximum gross vehicle mass 90 t (EU: 40 t), and 74 t for EMS missions (EU: 60 t). The limits for battery electric, natural gas and externally chargeable hybrid vehicles are unchanged.
- Validation ranges of the vehicle mass inputs (curb mass, loading, gross vehicle mass) raised from 40 t to 90 t, except for EMS missions.

**Driver assistance systems (ADAS)**

- Predictive cruise control (PCC): enabling velocity 60 km/h (EU: 80 km/h).
- Eco-roll: minimum speed 40 km/h (EU: 60 km/h).
- In Engineering Mode these are the default values.

**Fuel**

- The fuel properties are the European ones. The CO₂ factor of Diesel CI is 3.13 kg CO₂/kg fuel.

## Version information

- The VECTO_BR version is independent of the European version and is set in one place (VectoBrVersion in Directory.Build.props).
- The main window, the welcome window and the About dialog show **VECTO_BR_2.0**. The About dialog also shows the European base version.
- `vectocmd` and the first line of the .vsum and .vmod files show `VECTO_BR_2.0 (based on VECTO 5.1.3)`.
- The XML reports show `VECTO_BR_2.0` as the simulation tool version.
- Development builds add the suffix `-DEV` and the note "NOT FOR CERTIFICATION" to the reports. The Deploy package is an official build without both.

## User interface and branding

- Vehicle editor (Declaration Mode): only the Tractor category and the 6x2 and 6x4 axle configurations are listed. The first entry is selected by default and the HDV class shows "-" when no configuration is available.
- New VECTO BRASIL logo in the main window, the About dialog and the component editors.
- About dialog: "Adapted for Brazil by Instituto Mauá de Tecnologia" and a Brazilian support contact (clayton@maua.br). The European support contact is kept.
- *Report Issue* dialog: issues are reported in the VECTO_BR repository on GitHub and to the Brazilian team, instead of code.europa.eu.

## Bug fixes

- Engineering Mode, vehicle editor: with more than 8 axles, the axle load distribution was flagged as invalid because floating-point rounding stopped the sum from being exactly 1. A tolerance is now used.

## Generic vehicles (examples)

- **Declaration Mode\\Group10_Tractor_6x2_BR**: class 10 tractor, 9.5 t curb mass.
- **Declaration Mode\\Group12_Tractor_6x4_BR**: class 12 tractor, 10 t curb mass.
- **Engineering Mode\\Group10_Tractor_6x2_BR**: the class 10 example in Engineering Mode (Long Haul, reference load). It gives the same result as the declaration example.
- **Engineering Mode\\Group12_Tractor_6x4_BR**: the class 12 example in Engineering Mode (Long Haul EMS, reference load, trailers ST2 and T1 with 9 axles in total). It includes the cross-wind correction of the EMS mission (CrossWind_LongHaulEMS.vcdv) and gives the same result as the declaration example.
- All examples: 336 kW / 13 l diesel engine, 12-speed AMT, CdxA 6 m², 295/80 R22.5 tyres (twin on the rear axles), PCC (use cases 1-3) and eco-roll without engine stop. VINs and certification numbers are fictitious.

Official results of the declaration examples:

| Example, mission | Payload [kg] | Fuel consumption [l/100km] | CO₂ [g/km] | CO₂ [g/t-km] |
|------------------------------|--------------|----------------------------|------------|--------------|
| 6x2, Long Haul, low | 6 000 | 29.28 | 766.3 | 127.7 |
| 6x2, Long Haul, reference | 22 500 | 38.12 | 997.6 | 44.34 |
| 6x2, weighted | 19 200 | 36.36 | 951.3 | 49.55 |
| 6x4, Long Haul EMS, low | 4 900 | 35.47 | 928.2 | 189.4 |
| 6x4, Long Haul EMS, reference | 44 100 | 56.54 | 1 479.4 | 33.55 |
| 6x4, weighted | 31 164 | 49.59 | 1 297.5 | 41.63 |

The complete reference results (reports, .vsum and .vmod files) are available in the VECTO_BR repository. They are not part of the Deploy package.

## Package and documentation

- Deploy and release folders and zip files are named YYYY_MM_DD-VECTO_BR_&lt;version&gt;. The NuGet packages use the VECTO_BR version number.
- New folder *Manufacturer Schemas* with the XML schemas for manufacturers (vehicles, components and reports) and a README.
- New chapter *VECTO_BR: Brazilian Version* in the user manual.
- These release notes replace the European ones. The European release notes are included in the folder *User Manual* as *Release Notes Vecto (EU).pdf*.

# European base version: VECTO v5.1.3 Official Release (03-08-2026)

This version replaces v5.1.1 which had to be retracted. It is the same in terms of functionality and results.

### Features

- multiple powertrains completed and single bus. (vecto/vecto!516)
- Single-gear IEPC in multiple powertrains (vecto/vecto!524)
- Added input (axle-number specific) validation for multiple-powertrain vehicles. (vecto/vecto!537)
- PCC for multiple powertrains. (vecto/vecto!565)

### Bug Fixes

- Vecto console references (vecto/vecto!507)
- Completed bus input generation for v2.7 (vecto/vecto!508)
- DefaultDriverStrategy - add accel action after gearshift + roll + brake if overload (vecto/vecto!510)
- Add retarder losses to TC max torque request (vecto/vecto!511)
- Rename constructor parameter to match factory method (vecto/vecto!512)
- Propagate 'allowDeprecated' parameter for XMLReader classes through injection hierarchy (vecto/vecto!513)
- Multiple powertrain FCHV bus execution (vecto/vecto!515)
- vsum fields for Retarder, Axlegear for multiple powertrains. (vecto/vecto!517)
- Increase max iteration in InterpolateSearch (vecto/vecto!514)
- use of battery SoC limits (input vs default) (vecto/vecto!519)
- Create fuel cell in testpowertrain (required in shift strategy) (vecto/vecto!520)
- Added missing function to DummyRunNinjectModule (vecto/vecto!521)
- Calculation of axlegear efficiency for P4 vehicles: in case of an P4, use EM-in to calculate axlegear efficiency instead of Brake-in (vecto/vecto!522)
- Added multiple-powertrain sample jobs (vecto/vecto!525)
- Avoid null reference in DeclarationData.cs (vecto/vecto!526)
- bugs regarding multiple powertrains. (vecto/vecto!527)
- Modified Torque Converter columns to handle multiple powertrains. (vecto/vecto!528)
- OVC-HEV mode for FCHV vehicles, null reference in fuel cells. (vecto/vecto!529)
- Don't allow unsupported variations of multiple powertrain vehicles. (vecto/vecto!530)
- Enable unsupported vehicles in development mode (vecto/vecto!531)
- Modified xArchitecture element in reports to support multiple powertrains. (vecto/vecto!533)
- Calculate TotalPropulsionPower for multiple-powertrain vehicles (vecto/vecto!534)
- Improved error message when not finding primary vehicle missions (vecto/vecto!535)
- Removed engine power from calculation of total propulsion for SHEV (vecto/vecto!536)
- Added missing parameter to method that creates gearbox. (vecto/vecto!538)
- Modified method signature to satisfy interface (vecto/vecto!539)
- Re-enabled unit tests, that required battery input data. (vecto/vecto!540)
- Added OVC info to tests' vehicle input (vecto/vecto!541)
- Ignore monitoring data when calculating job hash for reports (vecto/vecto!544)
- hashing tests (vecto/vecto!545)
- Save vehicle in job editor (vecto/vecto!546)
- Remove xml comments before calculating hash (vecto/vecto!547)
- Hashing Tool ignores comments when verifying XML content, and Monitoring... (vecto/vecto!551)
- Null reference & sample job file (vecto/vecto!552)
- Handle cycles that fail during setup of the follow-up run. (vecto/vecto!553)
- Added pre-processing for APT-N gearboxes (vecto/vecto!554)
- Overloaded equality operators in GearshiftPosition (vecto/vecto!556)
- TC dryRun Response in Motoring conditions (vecto/vecto!561)
- Brake Overload management (vecto/vecto!560)
- Handled PCC pre-processing for IEPC single-speed gearbox (vecto/vecto!562)
- Corrected EM ElectricPowerToBattery for multiple powertrains. (vecto/vecto!563)
- Added missing dummy axlegear to E4 axle-powertrain (vecto/vecto!564)
- Avoid null reference in TestPowertrain Gearboxes (vecto/vecto!566)
- verification of reports with bad job hashes (incl. Monitoring Data) (vecto/vecto!568)
- Handle primary cycles with insufficient fuel cell power (vecto/vecto!569)
- IHPC - add ignoreReason for clutch slipping (vecto/vecto!567)
- Brake Overload management when engaged (vecto/vecto!570)
- date parsing in fuel cell component hashing (vecto/vecto!572)
- Integrate RESS ovl/underload in EM response (vecto/vecto!571)
- failing unit tests for shift strategies (vecto/vecto!573)
- Integrate RESS ovl/underload in EM response - corrected (vecto/vecto!574)
- Handle InterUrban cycle setup fail in FCHV primary bus (vecto/vecto!575)
- fuel cell input in multiple-powertrain vehicle file (vecto/vecto!576)
- Modified version-checking method to accept versions without build part (vecto/vecto!577)

### Refactor

- Refactored multiple powertrains builder methods (vecto/vecto!509)
- Reduced build-time warnings (vecto/vecto!518)
- Project vecto sw3/task 2/unit tests amdm3 (vecto/vecto!460)
- Modified IDataBus properties/methods to handle single & multiple powertrains. (vecto/vecto!542)
- Renamed VectoRunData properties to indicate single powertrain (vecto/vecto!543)
- Minor cleanup/refactoring to reduce build-time warnings. (vecto/vecto!548)
- Cleaned up root folder (vecto/vecto!549)
- Cleanup/refactoring to reduce build-time warnings - part II. (vecto/vecto!550)
- Reduce compile-time warnings part III (vecto/vecto!555)
- Eliminated compile-time warnings in VectoCoreTests. (vecto/vecto!557)
- Reduce compile-time warnings in new Test projects. (vecto/vecto!558)
- Minor refactoring (vecto/vecto!559)
