  //
  //  Add Author.age and .lifetime with a DB-specific function
  //
  
  using { AdminService } from '@capire/bookshop';
//        ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
  extend projection AdminService.Authors with {
//                  ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                               ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
    YEARS_BETWEEN(dateOfBirth, dateOfDeath)         as age: Integer,
//                ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//                             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//                                                     ^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//                                                         kind Field
//                                                         display_name age
//                                                         signature_documentation
//                                                         > YEARS_BETWEEN(dateOfBirth, dateOfDeath) as age
//                                                         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//                                                         relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                                                         relationship scip-odata odata AdminService . Authors#age. reference
//                                                          ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
    YEAR(dateOfBirth) || ' – ' || YEAR(dateOfDeath) as lifetime : String
//       ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//                                     ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//                                                     ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
//                                                              kind Field
//                                                              display_name lifetime
//                                                              signature_documentation
//                                                              > YEAR(dateOfBirth) || ' – ' || YEAR(dateOfDeath) as lifetime
//                                                              enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//                                                              relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                                              relationship scip-odata odata AdminService . Authors#lifetime. reference
//                                                                ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                                            ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
  }
  
