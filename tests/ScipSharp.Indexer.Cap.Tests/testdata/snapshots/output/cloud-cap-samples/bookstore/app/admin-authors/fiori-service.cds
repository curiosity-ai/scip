  using {AdminService} from '@capire/bookshop';
//       ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
  annotate AdminService.Authors with @odata.draft.enabled;
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//                                    ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . DraftRoot.
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Authors Object Page
  //
  annotate AdminService.Authors with @(UI : {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata AdminService . Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName : 'Author',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
      TypeNamePlural : 'Authors',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
      Description : {Value : lifetime}
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                           ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets : [
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata AdminService . Authors#`@com.sap.vocabularies.UI.v1.Facets`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      {
        $Type : 'UI.ReferenceFacet',
//               ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        Label : '{i18n>Details}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
        Target : '@UI.FieldGroup#Details'
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
      },
      {
        $Type : 'UI.ReferenceFacet',
//               ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        Label : '{i18n>Books}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                     ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Books.
        Target : 'books/@UI.LineItem'
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#books.
//                      ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
//                       ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
      },
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
    FieldGroup #Details : {Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//             kind Property
//             display_name @FieldGroup#Details
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Details`
//             relationship scip-odata odata AdminService . Authors#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                         ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value : placeOfBirth},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
      {Value : placeOfDeath},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
      {Value : dateOfBirth},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
      {Value : dateOfDeath},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
      {
        Value : age,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
        Label : '{i18n>Age}'
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Age.
      },
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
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
//           ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.`@com.sap.vocabularies.Common.v1.Label`.
    age      @Common.Label : '{i18n>Age}';
//  ^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//            ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//            ^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.`@com.sap.vocabularies.Common.v1.Label`.
//                         kind Property
//                         display_name @Label
//                         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.
//                         documentation
//                         > Annotation `@com.sap.vocabularies.Common.v1.Label`
//                         relationship scip-odata odata AdminService . Authors#age.`@com.sap.vocabularies.Common.v1.Label`. reference
//                         relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                                  ^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Age.
//                                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#age.`@com.sap.vocabularies.Common.v1.Label`.
//           ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.`@com.sap.vocabularies.Common.v1.Label`.
    lifetime @Common.Label : '{i18n>Lifetime}'
//  ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
//            ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//            ^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.`@com.sap.vocabularies.Common.v1.Label`.
//                         kind Property
//                         display_name @Label
//                         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.
//                         documentation
//                         > Annotation `@com.sap.vocabularies.Common.v1.Label`
//                         relationship scip-odata odata AdminService . Authors#lifetime.`@com.sap.vocabularies.Common.v1.Label`. reference
//                         relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                                           ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#lifetime.`@com.sap.vocabularies.Common.v1.Label`.
  }
  
  // Workaround for Fiori popup for asking user to enter a new UUID on Create
//                                        ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@Org.OData.Core.V1.Computed`.
  annotate AdminService.Authors with { ID @Core.Computed; }
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Authors#
//                                     ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                                         ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                         ^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@Org.OData.Core.V1.Computed`.
//                                                       kind Property
//                                                       display_name @Computed
//                                                       enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                                                       documentation
//                                                       > Annotation `@Org.OData.Core.V1.Computed`
//                                                       relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                                                     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@Org.OData.Core.V1.Computed`.
  
