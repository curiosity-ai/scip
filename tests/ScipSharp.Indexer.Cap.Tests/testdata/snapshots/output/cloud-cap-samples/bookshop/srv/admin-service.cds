  using { sap.capire.bookshop as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                   ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                               ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/
  service AdminService @(path:'/admin') {
//        ^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                     kind Interface
//                     display_name AdminService
//                     signature_documentation
//                     > service AdminService @(path:'/admin')
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
    entity Authors as projection on my.Authors;
//         ^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//                 kind Class
//                 display_name Authors
//                 signature_documentation
//                 > entity Authors as projection on my.Authors
//                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                 relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors# reference
//                 relationship scip-odata odata AdminService . Authors# reference
//                 relationship scip-odata odata AdminService . EntityContainer#Authors. reference
//                                  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                                     ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//                                            ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
    entity Books as projection on my.Books;
//         ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//               kind Class
//               display_name Books
//               signature_documentation
//               > entity Books as projection on my.Books
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/
//               relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books# reference
//               relationship scip-odata odata AdminService . Books# reference
//               relationship scip-odata odata AdminService . EntityContainer#Books. reference
//                                ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                                   ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                                        ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
    entity Genres as projection on my.Genres;
//         ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                kind Class
//                display_name Genres
//                signature_documentation
//                > entity Genres as projection on my.Genres
//                enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres# reference
//                relationship scip-odata odata AdminService . EntityContainer#Genres. reference
//                relationship scip-odata odata AdminService . Genres# reference
//                                 ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
  }
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
