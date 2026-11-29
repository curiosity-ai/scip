  using { Currency } from '../db/common';
//        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
  
  
  // Workarounds for overly strict OData libs and clients
  annotate cds.UUID with @UI.Hidden  @odata.Type : 'Edm.String';
//         ^^^ reference scip-cap npm @sap/cds . cds/
//             ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
  
  annotate Currency with @Common.UnitSpecificScale : 'Decimals';
//         ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
  
