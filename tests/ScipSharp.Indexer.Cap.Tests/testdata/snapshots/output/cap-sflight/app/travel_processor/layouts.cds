  using TravelService from '../../srv/travel-service';
//      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
  
  //
  // annotations that control the Fiori layout
  //
  
  annotate TravelService.Travel with @UI : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
  
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification : [
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.Identification`. reference
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.acceptTravel',   Label  : '{i18n>AcceptTravel}'   },
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#
//                                        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Action.
//                                                                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Label.
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AcceptTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.rejectTravel',   Label  : '{i18n>RejectTravel}'   },
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#
//                                        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Action.
//                                                                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Label.
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:RejectTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.deductDiscount', Label  : '{i18n>DeductDiscount}' }
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#
//                                        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Action.
//                                                                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Label.
//                                                                                                 ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:DeductDiscount.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Travel}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travel.
      TypeNamePlural : '{i18n>Travels}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travels.
      Title          : {
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : Description
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
      },
      Description    : {
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : TravelID
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
      }
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
    PresentationVariant : {
//  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//  ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//                      kind Property
//                      display_name @PresentationVariant
//                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                      documentation
//                      > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant`
//                      relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.PresentationVariant`. reference
//                      relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      Text           : 'Default',
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Text.
      Visualizations : ['@UI.LineItem'],
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
//                       ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.LineItem`.
//                        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
      SortOrder      : [{
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#SortOrder.
        $Type      : 'Common.SortOrderType',
//                    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#
        Property   : TravelID,
//      ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Property.
//                   ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
        Descending : true
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Descending.
      }]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    SelectionFields : [
//  ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//  ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                  kind Property
//                  display_name @SelectionFields
//                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                  documentation
//                  > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                  relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
      to_Agency_AgencyID,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
      to_Customer_CustomerID,
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      TravelStatus_code
//    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                 ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.LineItem`.
    LineItem : [
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.LineItem`.
//           kind Property
//           display_name @LineItem
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//           relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.acceptTravel',   Label  : '{i18n>AcceptTravel}'   },
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#
//                                        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Action.
//                                                                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Label.
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AcceptTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.rejectTravel',   Label  : '{i18n>RejectTravel}'   },
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#
//                                        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Action.
//                                                                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Label.
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:RejectTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.deductDiscount', Label  : '{i18n>DeductDiscount}' },
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#
//                                        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Action.
//                                                                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataFieldForAction#Label.
//                                                                                                 ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:DeductDiscount.
      {
        Value : TravelID,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
        @UI.Importance : #High
//       ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                        ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      },
      {
        Value : (to_Agency.AgencyID),
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
        @HTML5.CssDefaults: {width:'16em'}
//       ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                           ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      },
      {
        Value : (to_Customer.CustomerID),
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
        @UI.Importance : #High,
//       ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                        ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
        @HTML5.CssDefaults: {width:'14em'}
//       ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                           ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      },
      { Value : BeginDate,  @HTML5.CssDefaults: {width:'9em'} },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                                               ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      { Value : EndDate,    @HTML5.CssDefaults: {width:'9em'} },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                                               ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      { Value : BookingFee, @HTML5.CssDefaults: {width:'10em'} },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                                               ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      { Value : TotalPrice, @HTML5.CssDefaults: {width:'12em'} },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
//                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                                               ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      {
        Value : (TravelStatus.code),
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                            ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
        Criticality : (TravelStatus.code = #Open ? 2 : (TravelStatus.code = #Accepted ? 3 : 0)),
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Criticality.
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                          ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
        @UI.Importance : #High,
//       ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                        ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
        @HTML5.CssDefaults: {width:'10em'}
//       ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                           ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
      }
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.LineItem`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets : [{
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.Facets`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      $Type  : 'UI.CollectionFacet',
//              ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#
      Label  : '{i18n>GeneralInformation}',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Label.
//                    ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GeneralInformation.
      ID     : 'Travel',
//    ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#ID.
      Facets : [
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Facets.
        {  // travel details
          $Type  : 'UI.ReferenceFacet',
//                  ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
          ID     : 'TravelData',
//        ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
          Target : '@UI.FieldGroup#TravelData',
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                  ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelData`.
//                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
          Label  : '{i18n>GeneralInformation}'
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                        ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GeneralInformation.
        },
        {  // price information
          $Type  : 'UI.ReferenceFacet',
//                  ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
          ID     : 'PriceData',
//        ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
          Target : '@UI.FieldGroup#PriceData',
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                  ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#PriceData`.
//                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
          Label  : '{i18n>Prices}'
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                        ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Prices.
        },
        {  // date information
          $Type  : 'UI.ReferenceFacet',
//                  ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
          ID     : 'DateData',
//        ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
          Target : '@UI.FieldGroup#DateData',
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                  ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#DateData`.
//                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
          Label  : '{i18n>Dates}'
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                        ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Dates.
        },
        {
          $Type : 'UI.ReferenceFacet',
//                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
          Label : '{i18n>Sustainability}',
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                       ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Sustainability.
          ID    : 'i18nSustainability',
//        ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
          Target: '@UI.FieldGroup#i18nSustainability',
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nSustainability`.
//                  ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
        }
      ]
    }],
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelData`.
    FieldGroup#TravelData : { Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelData`.
//             kind Property
//             display_name @FieldGroup#TravelData
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#TravelData`
//             relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelData`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                            ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value : TravelID               },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
      { Value : (to_Agency.AgencyID)     },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
      { Value : (to_Customer.CustomerID) },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      { Value : Description            },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
      {
        $Type       : 'UI.DataField',
//                     ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value       : (TravelStatus.code),
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
        Criticality : (TravelStatus.code = #Open ? 2 : (TravelStatus.code = #Accepted ? 3 : 0)),
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Criticality.
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                          ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
        Label : '{i18n>Status}' // label only necessary if differs from title of element
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Status.
      }
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelData`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#DateData`.
    FieldGroup #DateData : {Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#DateData`.
//             kind Property
//             display_name @FieldGroup#DateData
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#DateData`
//             relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#DateData`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                          ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { $Type : 'UI.DataField', Value : BeginDate },
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                      ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
      { $Type : 'UI.DataField', Value : EndDate }
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#DateData`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#PriceData`.
    FieldGroup #PriceData : {Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#PriceData`.
//             kind Property
//             display_name @FieldGroup#PriceData
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#PriceData`
//             relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#PriceData`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                           ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { $Type : 'UI.DataField', Value : BookingFee },
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                      ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
      { $Type : 'UI.DataField', Value : TotalPrice },
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                      ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
      { $Type : 'UI.DataField', Value : (CurrencyCode.code) }
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                       ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                    ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#PriceData`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nSustainability`.
    FieldGroup #i18nSustainability: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nSustainability`.
//             kind Property
//             display_name @FieldGroup#i18nSustainability
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#i18nSustainability`
//             relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nSustainability`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
      $Type: 'UI.FieldGroupType',
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#
      Data : [
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
        {
          $Type: 'UI.DataField',
//                ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value: GoGreen,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
        },
        {
          $Type: 'UI.DataField',
//                ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value: GreenFee,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
        },
        {
          $Type: 'UI.DataField',
//                ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value: TreesPlanted,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
        },
      ],
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nSustainability`.
  };
  
  annotate TravelService.Booking with @UI : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification : [
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.Identification`. reference
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
      { Value : BookingID },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Bookings}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      TypeNamePlural : '{i18n>Bookings}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      Title          : { Value : to_Customer.LastName },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
      Description    : { Value : BookingID }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
    PresentationVariant : {
//  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//  ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//                      kind Property
//                      display_name @PresentationVariant
//                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                      documentation
//                      > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant`
//                      relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.PresentationVariant`. reference
//                      relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      Visualizations : ['@UI.LineItem'],
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
//                       ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.LineItem`.
//                        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
      SortOrder      : [{
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#SortOrder.
        $Type      : 'Common.SortOrderType',
//                    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#
        Property   : BookingID,
//      ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Property.
//                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
        Descending : false
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Descending.
      }]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    SelectionFields : [],
//  ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//  ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                  kind Property
//                  display_name @SelectionFields
//                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                  documentation
//                  > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                  relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
//                     ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.LineItem`.
    LineItem : [
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.LineItem`.
//           kind Property
//           display_name @LineItem
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//           relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
      { Value : to_Carrier.AirlinePicURL,  Label : '  '},
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
//                                         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
      { Value : BookingID              },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      { Value : BookingDate            },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : (to_Customer.CustomerID) },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      { Value : (to_Carrier.AirlineID )  },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
      { Value : ConnectionID,          Label : '{i18n>FlightNumber}' },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                                    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightNumber.
      { Value : FlightDate             },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      { Value : FlightPrice            },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      { Value : (BookingStatus.code),
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                             ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
        Criticality : (BookingStatus.code = #New ? 2 : (BookingStatus.code = #Booked ? 3 : 0)),
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Criticality.
//                     ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                           ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
//                                                      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                                    ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                                                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
      }
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.LineItem`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets : [{
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.Facets`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      $Type  : 'UI.CollectionFacet',
//              ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#
      Label  : '{i18n>GeneralInformation}',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Label.
//                    ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GeneralInformation.
      ID     : 'Booking',
//    ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#ID.
      Facets : [{  // booking details
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Facets.
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        ID     : 'BookingData',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Target : '@UI.FieldGroup#GeneralInformation',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneralInformation`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
        Label  : '{i18n>Booking}'
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
      }, {  // flight details
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        ID     : 'FlightData',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Target : '@UI.FieldGroup#Flight',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#Flight`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
        Label  : '{i18n>Flight}'
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                      ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Flight.
      }]
    }, {  // supplements list
      $Type  : 'UI.ReferenceFacet',
//              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
      ID     : 'SupplementsList',
//    ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
      Target : 'to_BookSupplement/@UI.PresentationVariant',
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//              ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_BookSupplement.
//                                ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//                                 ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
      Label  : '{i18n>BookingSupplements}'
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                    ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplements.
    }],
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneralInformation`.
    FieldGroup #GeneralInformation : { Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneralInformation`.
//             kind Property
//             display_name @FieldGroup#GeneralInformation
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#GeneralInformation`
//             relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneralInformation`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                                     ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value : BookingID              },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      { Value : BookingDate,           },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : (to_Customer.CustomerID) },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      { Value : BookingDate,           },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : (BookingStatus.code),
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                             ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
        Criticality : (BookingStatus.code = #New ? 2 : (BookingStatus.code = #Booked ? 3 : 0)),
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Criticality.
//                     ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                           ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
//                                                      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                                    ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                                                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
       }
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneralInformation`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#Flight`.
    FieldGroup #Flight : { Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#Flight`.
//             kind Property
//             display_name @FieldGroup#Flight
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Flight`
//             relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#Flight`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                         ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value : (to_Carrier.AirlineID) },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
      { Value : ConnectionID           },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      { Value : FlightDate             },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      { Value : FlightPrice            }
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.FieldGroup#Flight`.
  };
  
  annotate TravelService.BookingSupplement with @UI : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification : [
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata TravelService . BookingSupplement#`@com.sap.vocabularies.UI.v1.Identification`. reference
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
      { Value : BookingSupplementID }
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata TravelService . BookingSupplement#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>BookingSupplement}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                            ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplement.
      TypeNamePlural : '{i18n>BookingSupplements}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                            ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplements.
      Title          : { Value : BookingSupplementID },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                               ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
      Description    : { Value : BookingSupplementID }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                               ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
    PresentationVariant : {
//  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//  ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//                      kind Property
//                      display_name @PresentationVariant
//                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//                      documentation
//                      > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant`
//                      relationship scip-odata odata TravelService . BookingSupplement#`@com.sap.vocabularies.UI.v1.PresentationVariant`. reference
//                      relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      Text           : 'Default',
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Text.
      Visualizations : ['@UI.LineItem'],
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
//                       ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.LineItem`.
//                        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
      SortOrder      : [{
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#SortOrder.
        $Type      : 'Common.SortOrderType',
//                    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#
        Property   : BookingSupplementID,
//      ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Property.
//                   ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
        Descending : false
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Descending.
      }]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.LineItem`.
    LineItem : [
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.LineItem`.
//           kind Property
//           display_name @LineItem
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//           relationship scip-odata odata TravelService . BookingSupplement#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
      { Value : BookingSupplementID                                       },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
      { Value : (to_Supplement.SupplementID), Label : '{i18n>ProductID}'    },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                             ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                                            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                                           ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ProductID.
      { Value : Price,                        Label : '{i18n>ProductPrice}' }
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                                            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                                           ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ProductPrice.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.UI.v1.LineItem`.
  };
  
