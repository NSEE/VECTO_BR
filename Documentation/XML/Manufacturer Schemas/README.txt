VECTO_BR - XML SCHEMAS (XSD) FOR MANUFACTURERS
==============================================

WHAT THIS FOLDER IS
-------------------
These schemas (.xsd files) define the format of the XML files used by VECTO.
Use them to create and check XML files in other programs (XMLSpy, Visual
Studio, in-house systems etc.).

VECTO does NOT need this folder to run: the schemas are already built into
the program.


HOW TO USE
----------
1. Copy the whole folder. Keep all .xsd files together and do not rename
   them: the files refer to each other by name.
2. In your validator, select only the main schema from the tables below.
   The other files are loaded automatically.

INPUT (what the manufacturer provides to VECTO)

  XML to validate                        Main schema
  -------------------------------------  ------------------------------
  Complete vehicle                       VectoDeclarationJob.xsd
  Single component (engine, gearbox,     VectoDeclarationComponent.xsd
  axle, tyre etc.)

RESULTS (what VECTO generates)

  XML to validate                        Main schema
  -------------------------------------  ------------------------------
  Manufacturer report                    VectoOutputManufacturer.xsd
  (*.RSLT_MANUFACTURER.xml)
  Customer report                        VectoOutputCustomer.xsd
  (*.RSLT_CUSTOMER.xml)
  Monitoring report                      VectoMonitoring.xsd
  (*.RSLT_MONITORING.xml)


WHY OLDER VERSIONS ARE INCLUDED
-------------------------------
Do not delete the older versions. Newer versions reuse definitions from
earlier ones. For example, 2.7 uses types from 1.0, 2.0, 2.1, 2.3, 2.4 and
2.6. VECTO also accepts components in older versions, and a single vehicle
can mix versions.


NOTES
-----
- The schemas check only the format of the XML. A valid file can still fail
  in the simulation, for example if the engine data is inconsistent.
- Sample input XML files are included in the VECTO_BR package, under
  "Generic Vehicles\Declaration Mode", in the folders
  Group10_Tractor_6x2_BR and Group12_Tractor_6x4_BR. To get sample results,
  simulate one of them.
- The schemas for engineering mode, the bus VIF and the verification test
  report (VTP) are not included.
- Always use the folder supplied with your version of VECTO_BR.
