  using { sap, managed } from '@sap/cds/common';
//        ^^^ reference scip-cap npm @sap/cds . sap/
//             ^^^^^^^ reference scip-cap npm @sap/cds . managed#
  
  extend sap.common.Currencies with {
//       ^^^ reference scip-cap npm @sap/cds . sap/
//           ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                  ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
    // Currencies.code = ISO 4217 alphabetic three-letter code
    // with the first two letters being equal to ISO 3166 alphabetic country codes
    // See also:
    // [1] https://www.iso.org/iso-4217-currency-codes.html
    // [2] https://www.currency-iso.org/en/home/tables/table-a1.html
    // [3] https://www.ibm.com/support/knowledgecenter/en/SSZLC2_7.0.0/com.ibm.commerce.payments.developer.doc/refs/rpylerl2mst97.htm
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#numcode.
    numcode  : Integer;
//  ^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#numcode.
//          kind Field
//          display_name numcode
//          signature_documentation
//          > numcode : Integer
//          enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//          relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#numcode.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#exponent.
    exponent : Integer; //> e.g. 2 --> 1 Dollar = 10^2 Cent
//  ^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#exponent.
//           kind Field
//           display_name exponent
//           signature_documentation
//           > exponent : Integer
//           enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//           relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#exponent.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#minor.
    minor    : String; //> e.g. 'Cent'
//  ^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#minor.
//        kind Field
//        display_name minor
//        signature_documentation
//        > minor : String
//        enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#minor.
  }
  
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 custom/managed#
  aspect custom.managed {
//       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/
//              ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                      kind Mixin
//                      display_name managed
//                      signature_documentation
//                      > aspect custom.managed
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 custom/managed#createdAt.
    createdAt     : managed:createdAt;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 custom/managed#createdAt.
//            kind Field
//            display_name createdAt
//            signature_documentation
//            > createdAt : managed:createdAt
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                  ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                          ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 custom/managed#createdAt.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 custom/managed#createdBy.
    createdBy     : managed:createdBy;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 custom/managed#createdBy.
//            kind Field
//            display_name createdBy
//            signature_documentation
//            > createdBy : managed:createdBy
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                  ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                          ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 custom/managed#createdBy.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 custom/managed#LastChangedAt.
    LastChangedAt : managed:modifiedAt;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 custom/managed#LastChangedAt.
//                kind Field
//                display_name LastChangedAt
//                signature_documentation
//                > LastChangedAt : managed:modifiedAt
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                  ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                          ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedAt.
//                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 custom/managed#LastChangedAt.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 custom/managed#LastChangedBy.
    LastChangedBy : managed:modifiedBy;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 custom/managed#LastChangedBy.
//                kind Field
//                display_name LastChangedBy
//                signature_documentation
//                > LastChangedBy : managed:modifiedBy
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                  ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                          ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedBy.
//                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 custom/managed#LastChangedBy.
  }
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 custom/managed#
  
