  /**
   * Exposes data + entity metadata
   */
//⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/
  @requires:'authenticated-user'
  @odata service DataService @( path:'-data' ) {
//               ^^^^^^^^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/
//                           kind Interface
//                           display_name DataService
//                           signature_documentation
//                           > service DataService @( path:'-data' )
//                           documentation
//                           > Exposes data + entity metadata
  
    /**
     * Metadata like name and columns/elements
     */
//  ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#
    entity Entities @cds.persistence.skip {
//         ^^^^^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#
//                  kind Class
//                  display_name Entities
//                  signature_documentation
//                  > entity Entities @cds.persistence.skip
//                  enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/
//                  documentation
//                  > Metadata like name and columns/elements
//                  relationship scip-odata odata DataService . Entities# reference
//                  relationship scip-odata odata DataService . EntityContainer#Entities. reference
//    ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#name.
      key name : String;
//        ^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#name.
//             kind Field
//             display_name name
//             signature_documentation
//             > name : String
//             enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#
//             relationship scip-cap npm @sap/cds . cds/String# type_definition
//             relationship scip-odata odata DataService . Entities#name. reference
//               ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#name.
//    ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.
      columns: Composition of many {
//    ^^^^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.
//            kind Field
//            display_name columns
//            signature_documentation
//            > columns: Composition of many { name : String; type : String; isKey: Boolean; }
//            enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#
//            relationship scip-odata odata DataService . Entities#columns. reference
//      ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.name.
        name :  String;
//      ^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.name.
//           kind Field
//           display_name name
//           signature_documentation
//           > name : String
//           enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//              ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                   ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.name.
//      ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.type.
        type :  String;
//      ^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.type.
//           kind Field
//           display_name type
//           signature_documentation
//           > type : String
//           enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//              ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                   ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.type.
//      ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.isKey.
        isKey:  Boolean;
//      ^^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.isKey.
//            kind Field
//            display_name isKey
//            signature_documentation
//            > isKey: Boolean
//            enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.
//            relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//              ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.isKey.
      }
//    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#columns.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Entities#
  
    /**
     * The actual data, organized by column name
     */
//  ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#
    entity Data @cds.persistence.skip {
//         ^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#
//              kind Class
//              display_name Data
//              signature_documentation
//              > entity Data @cds.persistence.skip
//              enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/
//              documentation
//              > The actual data, organized by column name
//              relationship scip-odata odata DataService . Data# reference
//              relationship scip-odata odata DataService . EntityContainer#Data. reference
//    ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#ID.
      key ID   : String;   // to be OData-compliant
//        ^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#ID.
//           kind Field
//           display_name ID
//           signature_documentation
//           > ID : String
//           enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//           relationship scip-odata odata DataService . Data#ID. reference
//               ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#ID.
//    ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.
      record   : array of {
//    ^^^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.
//           kind Field
//           display_name record
//           signature_documentation
//           > record : array of { column : String; data : String; }
//           enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#
//           relationship scip-odata odata DataService . Data#record. reference
//      ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.column.
        column : String;
//      ^^^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.column.
//             kind Field
//             display_name column
//             signature_documentation
//             > column : String
//             enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.
//             relationship scip-cap npm @sap/cds . cds/String# type_definition
//               ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.column.
//      ⌄ enclosing_range_start scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.data.
        data   : String;
//      ^^^^ definition scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.data.
//           kind Field
//           display_name data
//           signature_documentation
//           > data : String
//           enclosing_symbol scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//               ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.data.
      }
//    ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#record.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/Data#
  
  }
//⌃ enclosing_range_end scip-cap npm @capire/data-viewer 0.1.0 DataService/
  
