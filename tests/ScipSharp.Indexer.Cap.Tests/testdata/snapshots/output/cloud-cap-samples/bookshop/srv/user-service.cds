  /**
   * Exposes user information
   */
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 UserService/
  service UserService @(path: '/user') {
//        ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 UserService/
//                    kind Interface
//                    display_name UserService
//                    signature_documentation
//                    > service UserService @(path: '/user')
//                    documentation
//                    > Exposes user information
    /**
     * The current user
     */
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 UserService/me#
    @odata.singleton entity me @cds.persistence.skip {
//                          ^^ definition scip-cap npm @capire/bookshop 1.0.0 UserService/me#
//                             kind Class
//                             display_name me
//                             signature_documentation
//                             > entity me @cds.persistence.skip
//                             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 UserService/
//                             documentation
//                             > The current user
//                             relationship scip-odata odata UserService . EntityContainer#me. reference
//                             relationship scip-odata odata UserService . me# reference
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 UserService/me#id.
      id     : String; // user id
//    ^^ definition scip-cap npm @capire/bookshop 1.0.0 UserService/me#id.
//       kind Field
//       display_name id
//       signature_documentation
//       > id : String
//       enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 UserService/me#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//       relationship scip-odata odata UserService . me#id. reference
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 UserService/me#id.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 UserService/me#locale.
      locale : String;
//    ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 UserService/me#locale.
//           kind Field
//           display_name locale
//           signature_documentation
//           > locale : String
//           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 UserService/me#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//           relationship scip-odata odata UserService . me#locale. reference
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 UserService/me#locale.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 UserService/me#tenant.
      tenant : String;
//    ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 UserService/me#tenant.
//           kind Field
//           display_name tenant
//           signature_documentation
//           > tenant : String
//           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 UserService/me#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//           relationship scip-odata odata UserService . me#tenant. reference
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 UserService/me#tenant.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 UserService/me#
  
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 UserService/login().
    action login() returns me;
//         ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 UserService/login().
//               kind Method
//               display_name login
//               signature_documentation
//               > action login() returns me
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 UserService/
//               relationship scip-odata odata UserService . login(). reference
//                         ^^ reference scip-cap npm @capire/bookshop 1.0.0 UserService/me#
//                           ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 UserService/login().
  }
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 UserService/
  
