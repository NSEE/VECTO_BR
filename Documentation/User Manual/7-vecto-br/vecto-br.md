# VECTO_BR: Brazilian Version

VECTO_BR is the Brazilian adaptation of the European VECTO, developed by Instituto Mauá de Tecnologia. This chapter describes **VECTO_BR 2.0**, which is based on the official European release **VECTO 5.1.3**.

Everything not mentioned in this chapter works as in VECTO 5.1.3, as described in the other chapters of this manual. Where a value in another chapter differs from this chapter, this chapter applies.

- [Scope](#vecto_br-scope)
- [Driving Cycle](#vecto_br-driving-cycle)
- [Trailers](#vecto_br-trailers)
- [Segment Table](#vecto_br-segment-table)
- [Mission Profile Weighting](#vecto_br-mission-profile-weighting)
- [Mass Limits](#vecto_br-mass-limits)
- [Driver Assistance Systems](#vecto_br-driver-assistance-systems)
- [Fuel](#vecto_br-fuel)
- [User Interface and Version Information](#vecto_br-user-interface-and-version-information)
- [Example Vehicles and Reference Results](#vecto_br-example-vehicles-and-reference-results)
- [XML Schemas for Manufacturers](#vecto_br-xml-schemas-for-manufacturers)

The main differences at a glance:

| Topic                          | VECTO 5.1.3 (EU)            | VECTO_BR 2.0                             |
|--------------------------------|-----------------------------|------------------------------------------|
| Vehicles in the vehicle editor (Declaration Mode) | Vans, rigid trucks, tractors | Tractors 6x2 (class 10) and 6x4 (class 12) |
| Long Haul cycle                | European cycle, 100.2 km    | Brazilian cycle, 100 km                  |
| Trailers                       | European trailers           | Brazilian trailers, twin tyres           |
| Reference payload, 6x2 Long Haul | 19300 kg                  | 22500 kg                                 |
| Reference payload, 6x4 Long Haul EMS | 26500 kg              | 44100 kg                                 |
| Maximum gross vehicle mass     | 40 t (EMS: 60 t)            | 90 t (EMS: 74 t)                         |
| PCC enabling velocity          | 80 km/h                     | 60 km/h                                  |
| Eco-roll minimum speed         | 60 km/h                     | 40 km/h                                  |
| CO~2~ factor of Diesel CI      | 3.13 kg CO~2~/kg fuel       | 3.13 kg CO~2~/kg fuel (unchanged)        |

## VECTO_BR: Scope

VECTO_BR covers two vehicle configurations in [Declaration Mode](#declaration-mode):

| HDV class | Axle configuration | Vehicle combination                                     | Official result         |
|-----------|--------------------|---------------------------------------------------------|-------------------------|
| 10        | 6x2                | Tractor with 3-axle semitrailer                         | Long Haul mission       |
| 12        | 6x4                | Tractor with 2-axle semitrailer and 4-axle trailer (road train) | Long Haul EMS mission |

The [Vehicle Editor](#vehicle-editor-general-tab) lists only these configurations in Declaration Mode.

VECTO still simulates and reports all missions of the European segment table (e.g. Regional Delivery and Construction). For VECTO_BR only the missions in the table above are official results.

Engineering Mode is not restricted.

## VECTO_BR: Driving Cycle

The Long Haul cycle (`LongHaul.vdri`) is replaced by the Brazilian driving cycle. It is used for the Long Haul and the Long Haul EMS missions. The same cycle is also provided as `Ciclo_Conducao_VECTO_BR_Grupo01.vdri`. All other cycles are unchanged.

| Parameter                                  | VECTO 5.1.3 (EU) | VECTO_BR 2.0     |
|--------------------------------------------|------------------|------------------|
| Length                                     | 100.2 km         | 100.0 km         |
| Maximum target speed                       | 85 km/h          | 80 km/h          |
| Average target speed (distance-weighted)   | 83.4 km/h        | 69.0 km/h        |
| Road gradient                              | -5.9 % to +5.7 % | -7.6 % to +5.8 % |

## VECTO_BR: Trailers

Generic trailer data (`Body_Trailers_Weights.csv`). European values in parentheses:

| Trailer | Use                    | Curb mass [kg] | Max. gross mass [kg] | Axles | Tyres                         | Cargo volume [m³] |
|---------|------------------------|----------------|----------------------|-------|-------------------------------|-------------------|
| ST1     | 6x2 semitrailer        | 9000 (7500)    | 22000 (24000)        | 3 (3) | 295/80 R22.5 (385/65 R22.5)   | 109 (91)          |
| ST2     | 6x4 first trailer      | 6000           | 18000                | 2     | 295/80 R22.5                  | 35                |
| T1      | 6x4 second trailer     | 9000 (3400)    | 35000 (10500)        | 4 (2) | 295/80 R22.5 (235/75 R17.5)   | 35 (39.8)         |

- ST2 is a new trailer type. It replaces the European entry ST1-v2.
- The cargo volume of the 6x4 combination (ST2 + T1) is 70 m³.
- The additional air drag area (delta CdxA) of all three trailers is 0 m² when used as the first trailer and 2.1 m² when used as the second trailer (EU, T1: 1.3 m²).
- Generic trailers are simulated with twin tyres (EU: single tyres).

## VECTO_BR: Segment Table

Changes in `SegmentTable.csv` for classes 10 and 12. European values in parentheses:

| Parameter                                   | Class 10 (6x2), Long Haul       | Class 12 (6x4), Long Haul EMS      |
|---------------------------------------------|---------------------------------|------------------------------------|
| Vehicle height [m]                          | 4.4 (4.0)                       | 3.46 (4.0)                         |
| Trailer(s)                                  | ST1 (ST1)                       | ST2 + T1 (ST1 + T2)                |
| Axle load share, truck axles 1/2/3 [%]      | 12.4/17.5/17.5 (15/10/20)       | 8.1/11.5/11.5 (12.5/15/10)         |
| Axle load share, trailer(s) [%]             | 52.6 (55)                       | 23/45.9 (37.5/25)                  |
| Payload low/reference [kg]                  | 6000/22500 (2600/19300)         | 4900/44100 (3500/26500)            |

The vehicle height applies to all missions of the class. In class 12, the missions without EMS use the semitrailer ST2 instead of ST1. Payloads and axle load shares of the other missions are unchanged.

## VECTO_BR: Mission Profile Weighting

Weighting factors used for the weighted results (`MissionProfileWeights.csv`), given as low/reference payload. European values in parentheses:

| Weighting group                | Long Haul              | Long Haul EMS     | Regional Delivery   |
|--------------------------------|------------------------|-------------------|---------------------|
| 10-LH (class 10, sleeper cab)  | 0.20/0.80 (0.27/0.63)  | 0/0 (0/0)         | 0/0 (0.03/0.07)     |
| 12 (class 12)                  | 0/0 (0/0)              | 0.33/0.67 (0/0)   | 0/0 (0.3/0.7)       |

**Note:** Class 10 vehicles with a day cab are assigned to group 10-RD, which keeps the European factors (Long Haul 0.03/0.07, Regional Delivery 0.27/0.63). The weighting of vocational vehicles is also unchanged.

## VECTO_BR: Mass Limits

- The maximum gross vehicle mass is 90 t (EU: 40 t). For EMS missions it is 74 t (EU: 60 t).
- The limits for battery electric vehicles (42 t, EMS: 62 t) and for natural gas and externally chargeable hybrid vehicles (41 t, EMS: 61 t) are the European ones.
- Outside EMS missions, the validation limits of the curb mass, the loading and the gross vehicle mass are raised from 40 t to 90 t.

## VECTO_BR: Driver Assistance Systems

The thresholds of [eco-roll](#advanced-driver-assistant-systems-eco-roll) and [predictive cruise control](#advanced-driver-assistant-systems-predictive-cruise-control) are adapted to the lower speeds of the Brazilian cycle:

| Parameter                                     | VECTO 5.1.3 (EU) | VECTO_BR 2.0 |
|-----------------------------------------------|------------------|--------------|
| Predictive cruise control: enabling velocity  | 80 km/h          | 60 km/h      |
| Eco-roll: minimum speed                       | 60 km/h          | 40 km/h      |

These values are fixed in Declaration Mode. In Engineering Mode they are the default values and can be changed in the [Job Editor](#job-editor).

## VECTO_BR: Fuel

VECTO_BR 2.0 uses the European [fuel properties](#fuel-properties) without changes. The CO~2~ factor of Diesel CI is 3.13 kg CO~2~/kg fuel.

## VECTO_BR: User Interface and Version Information

The version of VECTO_BR is independent of the European version. Both are shown where they are needed:

| Place                                         | Text                                        |
|-----------------------------------------------|---------------------------------------------|
| Title of the main and the welcome window      | `VECTO_BR_2.0`                              |
| About dialog                                  | `VECTO_BR_2.0 (based on VECTO 5.1.3)`       |
| `vectocmd.exe -V`                             | `VECTO_BR_2.0 (based on VECTO 5.1.3)`       |
| First line of the .vsum and .vmod files       | `VECTO_BR_2.0 (based on VECTO 5.1.3)`       |
| `SimulationToolVersion` in the XML reports    | `VECTO_BR_2.0`                              |

Development builds add the suffix `-DEV` to the version, and their XML reports contain the text `!!NOT FOR CERTIFICATION!!`. They must not be used for official results.

Support for VECTO_BR: see the *About* dialog, or use *Report Issue* in the same menu to open an issue in the [VECTO_BR repository](https://github.com/NSEE/VECTO_BR/issues).

One error of the European version is corrected: in Engineering Mode, the vehicle editor could reject a valid axle load distribution for vehicles with many axles because of rounding.

## VECTO_BR: Example Vehicles and Reference Results

| Folder in `Generic Vehicles`                        | Description                                                        |
|-----------------------------------------------------|--------------------------------------------------------------------|
| `Declaration Mode\Group10_Tractor_6x2_BR`           | Class 10 tractor, 9.5 t curb mass                                  |
| `Declaration Mode\Group12_Tractor_6x4_BR`           | Class 12 tractor, 10 t curb mass                                   |
| `Engineering Mode\Group10_Tractor_6x2_BR`           | The class 10 example in Engineering Mode, Long Haul, reference load |
| `Engineering Mode\Group12_Tractor_6x4_BR`           | The class 12 example in Engineering Mode, Long Haul EMS, reference load |

All examples have a 336 kW / 13 l diesel engine, a 12-speed AMT, a CdxA of 6 m², 295/80 R22.5 tyres, predictive cruise control and eco-roll without engine stop. VINs and certification numbers are fictitious.

Simulating the declaration examples with VECTO_BR 2.0 gives these official results:

| Example, mission            | Payload [kg] | Fuel consumption [l/100km] | CO~2~ [g/km] | CO~2~ [g/t-km] |
|-----------------------------|--------------|----------------------------|--------------|----------------|
| 6x2, Long Haul, low         | 6000         | 29.28                      | 766.3        | 127.7          |
| 6x2, Long Haul, reference   | 22500        | 38.12                      | 997.6        | 44.34          |
| 6x2, weighted               | 19200        | 36.36                      | 951.3        | 49.55          |
| 6x4, Long Haul EMS, low     | 4900         | 35.47                      | 928.2        | 189.4          |
| 6x4, Long Haul EMS, reference | 44100      | 56.54                      | 1479.4       | 33.55          |
| 6x4, weighted               | 31164        | 49.59                      | 1297.5       | 41.63          |

The engineering examples give the same results as the declaration examples with reference payload: 6x2 Long Haul and 6x4 Long Haul EMS. The 6x4 engineering example includes the trailers ST2 and T1 (9 axles, CdxA 8.1 m²). Its file `CrossWind_LongHaulEMS.vcdv` contains the cross-wind correction that Declaration Mode uses for the EMS mission, because Engineering Mode otherwise uses the correction of a tractor with semitrailer.

## VECTO_BR: XML Schemas for Manufacturers

The folder `Manufacturer Schemas` contains the XML schemas (XSD) needed to check input files (vehicles and components) and results (manufacturer, customer and monitoring reports) in other programs. The `README.txt` in the folder explains which schema to use. VECTO itself does not need this folder.
