  using {AdminService} from '@capire/bookshop';
//       ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
  annotate AdminService.Authors with @odata.draft.enabled;
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Authors Object Page
  //
  annotate AdminService.Authors with @(UI : {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
    HeaderInfo : {
      TypeName : 'Author',
      TypeNamePlural : 'Authors',
      Description : {Value : lifetime}
//                           ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
    },
    Facets : [
      {
        $Type : 'UI.ReferenceFacet',
        Label : '{i18n>Details}',
        Target : '@UI.FieldGroup#Details'
      },
      {
        $Type : 'UI.ReferenceFacet',
        Label : '{i18n>Books}',
//                     ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Books.
        Target : 'books/@UI.LineItem'
      },
    ],
    FieldGroup #Details : {Data : [
      {Value : placeOfBirth},
//             ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
      {Value : placeOfDeath},
//             ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
      {Value : dateOfBirth},
//             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
      {Value : dateOfDeath},
//             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
      {
        Value : age,
//              ^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
        Label : '{i18n>Age}'
//                     ^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Age.
      },
    ]},
  });
  
  
  // Workaround to avoid errors for unknown db-specific calculated fields above
  extend sap.capire.bookshop.Authors with {
//       ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//           ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                  ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                           ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#age.
    virtual age      : Integer;
//          ^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#age.
//              kind Field
//              display_name age
//              signature_documentation
//              > age : Integer
//              enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//              relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                     ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                           ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#age.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#lifetime.
    virtual lifetime : String;
//          ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#lifetime.
//                   kind Field
//                   display_name lifetime
//                   signature_documentation
//                   > lifetime : String
//                   enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//                   relationship scip-cap npm @sap/cds . cds/String# type_definition
//                     ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#lifetime.
  }
  
  annotate AdminService.Authors with {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
    age      @Common.Label : '{i18n>Age}';
//  ^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//                                  ^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Age.
    lifetime @Common.Label : '{i18n>Lifetime}'
//  ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
  }
  
  // Workaround for Fiori popup for asking user to enter a new UUID on Create
  annotate AdminService.Authors with { ID @Core.Computed; }
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//                                     ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
  
