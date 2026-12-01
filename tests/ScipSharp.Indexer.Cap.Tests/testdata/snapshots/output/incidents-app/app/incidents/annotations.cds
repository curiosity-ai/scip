  using ProcessorService as service from '../../srv/processor-service';
//      ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                          ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
  using from '../../db/schema';
  
  annotate service.Customers with @title : '{i18n>Customer}';
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Customers#
//                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                                ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Customer.
  annotate service.Incidents with @title : '{i18n>Incident}';
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                                ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Incident.
  annotate service.Incidents with @odata.draft.enabled;
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . DraftRoot.
  
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.LineItem`.
    UI.LineItem : [
//  ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.LineItem`.
//              kind Property
//              display_name @LineItem
//              enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//              documentation
//              > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//              relationship scip-odata odata ProcessorService . Incidents#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//              relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
      {
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : title,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
        Label : '{i18n>Title}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Title.
      },
      {
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : customer.name,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                       ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
        Label : '{i18n>Customer}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Customer.
      },
      {
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : status.descr,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                     ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
        Criticality : status.criticality,
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Criticality.
//                    ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
        Label : '{i18n>Status}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Status.
      },
      {
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : urgency.descr,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
        Label : '{i18n>Urgency}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Urgency.
      },
    ]
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.LineItem`.
  );
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneratedGroup1`.
    UI.FieldGroup #GeneratedGroup1 : {
//  ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneratedGroup1`.
//                kind Property
//                display_name @FieldGroup#GeneratedGroup1
//                enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                documentation
//                > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#GeneratedGroup1`
//                relationship scip-odata odata ProcessorService . Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneratedGroup1`. reference
//                relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
      $Type : 'UI.FieldGroupType',
//             ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#
      Data : [
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
        {
          $Type : 'UI.DataField',
//                 ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value : title,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
          Label : '{i18n>Title}',
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                       ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Title.
        },
           {
          $Type : 'UI.DataField',
//                 ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value : customer_ID,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                         ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
          Label : '{i18n>Customer}',
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                       ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Customer.
        },
      ],
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneratedGroup1`.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.Facets`.
    UI.Facets : [
//  ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.Facets`.
//            kind Property
//            display_name @Facets
//            enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//            documentation
//            > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//            relationship scip-odata odata ProcessorService . Incidents#`@com.sap.vocabularies.UI.v1.Facets`. reference
//            relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      {
        $Type : 'UI.CollectionFacet',
//               ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#
        Label : '{i18n>Overview}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Label.
//                     ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Overview.
        ID : 'i18nOverview',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#ID.
        Facets : [
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Facets.
          {
        $Type : 'UI.ReferenceFacet',
//               ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        ID : 'GeneratedFacet1',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Label : 'General Information',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
        Target : '@UI.FieldGroup#GeneratedGroup1',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#GeneratedGroup1`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
      },
          {
            $Type : 'UI.ReferenceFacet',
//                   ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
            Label : '{i18n>Details}',
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Details.
            ID : 'i18nDetails',
//          ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
            Target : '@UI.FieldGroup#i18nDetails',
//          ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                    ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nDetails`.
//                     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
          },],
      },
      {
        $Type : 'UI.ReferenceFacet',
//               ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        Label : '{i18n>Conversation}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Conversation.
        ID : 'i18nConversation',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Target : 'conversation/@UI.LineItem#i18nConversation1',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//                             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.`@com.sap.vocabularies.UI.v1.LineItem#i18nConversation1`.
//                              ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
      },
    ]
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.Facets`.
  );
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    UI.SelectionFields : [
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                     kind Property
//                     display_name @SelectionFields
//                     enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                     relationship scip-odata odata ProcessorService . Incidents#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                     relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
      urgency_code,
//    ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//            ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
      status_code,
//    ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//           ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
    ]
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.SelectionFields`.
  );
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//         ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.Label`.
    status @Common.Label : '{i18n>Status}'
//  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//          ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//          ^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.Label`.
//                       kind Property
//                       display_name @Label
//                       enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.Label`
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                                ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Status.
//                                       ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.Label`.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//          ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.Label`.
    urgency @Common.Label : '{i18n>Urgency}'
//  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//           ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//           ^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.Label`.
//                        kind Property
//                        display_name @Label
//                        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                        documentation
//                        > Annotation `@com.sap.vocabularies.Common.v1.Label`
//                        relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                                 ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Urgency.
//                                         ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.Label`.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//         ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
    status @Common.ValueListWithFixedValues : true
//  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//          ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues.
//          ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
//                                          kind Property
//                                          display_name @ValueListWithFixedValues
//                                          enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                                          documentation
//                                          > Annotation `@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`
//                                          relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues. reference
//                                               ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//          ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
    urgency @Common.ValueListWithFixedValues : true
//  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues.
//           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
//                                           kind Property
//                                           display_name @ValueListWithFixedValues
//                                           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                                           documentation
//                                           > Annotation `@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`
//                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues. reference
//                                                ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
  };
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    UI.HeaderInfo : {
//  ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//                kind Property
//                display_name @HeaderInfo
//                enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                documentation
//                > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//                relationship scip-odata odata ProcessorService . Incidents#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//                relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      Title : {
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : title,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
      },
      TypeName : '',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
      TypeNamePlural : '',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
      Description : {
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : customer.name,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                       ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
      },
      TypeImageUrl : 'sap-icon://alert',
//    ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeImageUrl.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
  );
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nDetails`.
    UI.FieldGroup #i18nDetails : {
//  ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nDetails`.
//                kind Property
//                display_name @FieldGroup#i18nDetails
//                enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                documentation
//                > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#i18nDetails`
//                relationship scip-odata odata ProcessorService . Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nDetails`. reference
//                relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
      $Type : 'UI.FieldGroupType',
//             ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#
      Data : [
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
        {
          $Type : 'UI.DataField',
//                 ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value : status_code,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                       ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
          Criticality : status.criticality,
//        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Criticality.
//                      ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                             ^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
        },
        {
          $Type : 'UI.DataField',
//                 ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
          Value : urgency_code,
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                        ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
        },],
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#`@com.sap.vocabularies.UI.v1.FieldGroup#i18nDetails`.
  );
  annotate service.Status with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Status#
//       ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.`@com.sap.vocabularies.Common.v1.Text`.
    code @Common.Text : descr
//  ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//        ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.`@com.sap.vocabularies.Common.v1.Text`.
//                    kind Property
//                    display_name @Text
//                    enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                    documentation
//                    > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                    relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
//                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.`@com.sap.vocabularies.Common.v1.Text`.
  };
  annotate service.Urgency with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Urgency#
//       ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.`@com.sap.vocabularies.Common.v1.Text`.
    code @Common.Text : descr
//  ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//        ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.`@com.sap.vocabularies.Common.v1.Text`.
//                    kind Property
//                    display_name @Text
//                    enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//                    documentation
//                    > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                    relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
//                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.`@com.sap.vocabularies.Common.v1.Text`.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//             ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.ValueList`.
    customer @(Common.ValueList : {
//  ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//             ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//             ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.ValueList`.
//                              kind Property
//                              display_name @ValueList
//                              enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                              documentation
//                              > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                              relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
        $Type : 'Common.ValueListType',
//               ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#
        CollectionPath : 'Customers',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
        Parameters : [
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
          {
            $Type : 'Common.ValueListParameterInOut',
//                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
            LocalDataProperty : customer_ID,
//          ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                                       ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
            ValueListProperty : 'ID',
//          ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
          },
          {
            $Type : 'Common.ValueListParameterDisplayOnly',
//                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
            ValueListProperty : 'name',
//          ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
          },
          {
            $Type : 'Common.ValueListParameterDisplayOnly',
//                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
            ValueListProperty : 'email',
//          ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
          },
        ],
      },
//    ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.ValueList`.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
      Common.ValueListWithFixedValues : false
//    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues.
//    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
//                                    kind Property
//                                    display_name @ValueListWithFixedValues
//                                    enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                                    documentation
//                                    > Annotation `@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`
//                                    relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues. reference
//                                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
  )};
  
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//         ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.Text`.
    status @Common.Text : status.descr
//  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//          ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//          ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.Text`.
//                      kind Property
//                      display_name @Text
//                      enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                      documentation
//                      > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                      relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                        ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                               ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
//                                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.`@com.sap.vocabularies.Common.v1.Text`.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//          ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.Text`.
    urgency @Common.Text : urgency.descr
//  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//           ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//           ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.Text`.
//                       kind Property
//                       display_name @Text
//                       enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                                 ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
//                                     ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.`@com.sap.vocabularies.Common.v1.Text`.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//           ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.Text`.
    customer @Common.Text : {
//  ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//            ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//            ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.Text`.
//                        kind Property
//                        display_name @Text
//                        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                        documentation
//                        > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                        relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
      $value : customer.name,
//             ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                      ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
      ![@UI.TextArrangement] : #TextOnly,
//       ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . TextArrangement.
//                              ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . TextArrangementType#TextOnly.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.`@com.sap.vocabularies.Common.v1.Text`.
  };
  annotate service.Incidents.conversation with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                           ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
    title : '{i18n>Conversation}',
//  ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                 ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Conversation.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.`@com.sap.vocabularies.UI.v1.LineItem#i18nConversation1`.
    UI.LineItem #i18nConversation1 : [
//  ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.`@com.sap.vocabularies.UI.v1.LineItem#i18nConversation1`.
//              kind Property
//              display_name @LineItem#i18nConversation1
//              enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//              documentation
//              > Annotation `@com.sap.vocabularies.UI.v1.LineItem#i18nConversation1`
//              relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
      {
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : author,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.author.
        Label : '{i18n>Author}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Author.
      },
      {
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : timestamp,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.timestamp.
        Label : '{i18n>ConversationDate}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:ConversationDate.
      },{
        $Type : 'UI.DataField',
//               ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#
        Value : message,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.message.
        Label : '{i18n>Message}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Message.
      },]
//      ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.`@com.sap.vocabularies.UI.v1.LineItem#i18nConversation1`.
  );
  
