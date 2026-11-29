  //
  //  Add Author.age and .lifetime with a DB-specific function
  //
  
  using { AdminService } from '@capire/bookshop';
//        ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
  extend projection AdminService.Authors with {
//                  ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                               ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
    strftime('%Y',dateOfDeath)-strftime('%Y',dateOfBirth)              as age: Integer,
//                ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//                                           ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//                                                                        ^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//                                                                             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
    strftime('%Y',dateOfBirth) || ' – ' || strftime('%Y',dateOfDeath)  as lifetime : String
//                ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//                                                       ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//                                                                        ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
//                                                                                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                                                               ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
  }
  
