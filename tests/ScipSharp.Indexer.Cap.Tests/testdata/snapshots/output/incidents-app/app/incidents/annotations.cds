  using ProcessorService as service from '../../srv/processor-service';
//      ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                          ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
  using from '../../db/schema';
  
  annotate service.Customers with @title : '{i18n>Customer}';
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Customers#
//                                                ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Customer.
  annotate service.Incidents with @title : '{i18n>Incident}';
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                                                ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Incident.
  annotate service.Incidents with @odata.draft.enabled;
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
  
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    UI.LineItem : [
      {
        $Type : 'UI.DataField',
        Value : title,
//              ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
        Label : '{i18n>Title}',
//                     ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Title.
      },
      {
        $Type : 'UI.DataField',
        Value : customer.name,
//              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                       ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
        Label : '{i18n>Customer}',
//                     ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Customer.
      },
      {
        $Type : 'UI.DataField',
        Value : status.descr,
//              ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                     ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
        Criticality : status.criticality,
//                    ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
        Label : '{i18n>Status}',
//                     ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Status.
      },
      {
        $Type : 'UI.DataField',
        Value : urgency.descr,
//              ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
        Label : '{i18n>Urgency}',
//                     ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Urgency.
      },
    ]
  );
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    UI.FieldGroup #GeneratedGroup1 : {
      $Type : 'UI.FieldGroupType',
      Data : [
        {
          $Type : 'UI.DataField',
          Value : title,
//                ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
          Label : '{i18n>Title}',
//                       ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Title.
        },
           {
          $Type : 'UI.DataField',
          Value : customer_ID,
//                ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                         ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
          Label : '{i18n>Customer}',
//                       ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Customer.
        },
      ],
    },
    UI.Facets : [
      {
        $Type : 'UI.CollectionFacet',
        Label : '{i18n>Overview}',
//                     ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Overview.
        ID : 'i18nOverview',
        Facets : [
          {
        $Type : 'UI.ReferenceFacet',
        ID : 'GeneratedFacet1',
        Label : 'General Information',
        Target : '@UI.FieldGroup#GeneratedGroup1',
      },
          {
            $Type : 'UI.ReferenceFacet',
            Label : '{i18n>Details}',
//                         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Details.
            ID : 'i18nDetails',
            Target : '@UI.FieldGroup#i18nDetails',
          },],
      },
      {
        $Type : 'UI.ReferenceFacet',
        Label : '{i18n>Conversation}',
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Conversation.
        ID : 'i18nConversation',
        Target : 'conversation/@UI.LineItem#i18nConversation1',
      },
    ]
  );
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    UI.SelectionFields : [
      urgency_code,
//    ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//            ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
      status_code,
//    ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//           ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
    ]
  );
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    status @Common.Label : '{i18n>Status}'
//  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                                ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Status.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    urgency @Common.Label : '{i18n>Urgency}'
//  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                                 ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Urgency.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    status @Common.ValueListWithFixedValues : true
//  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    urgency @Common.ValueListWithFixedValues : true
//  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
  };
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    UI.HeaderInfo : {
      Title : {
        $Type : 'UI.DataField',
        Value : title,
//              ^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
      },
      TypeName : '',
      TypeNamePlural : '',
      Description : {
        $Type : 'UI.DataField',
        Value : customer.name,
//              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                       ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
      },
      TypeImageUrl : 'sap-icon://alert',
    }
  );
  annotate service.Incidents with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    UI.FieldGroup #i18nDetails : {
      $Type : 'UI.FieldGroupType',
      Data : [
        {
          $Type : 'UI.DataField',
          Value : status_code,
//                ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                       ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
          Criticality : status.criticality,
//                      ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                             ^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
        },
        {
          $Type : 'UI.DataField',
          Value : urgency_code,
//                ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                        ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
        },],
    }
  );
  annotate service.Status with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Status#
    code @Common.Text : descr
//  ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
  };
  annotate service.Urgency with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Urgency#
    code @Common.Text : descr
//  ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//                      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    customer @(Common.ValueList : {
//  ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
        $Type : 'Common.ValueListType',
        CollectionPath : 'Customers',
        Parameters : [
          {
            $Type : 'Common.ValueListParameterInOut',
            LocalDataProperty : customer_ID,
//                              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                                       ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
            ValueListProperty : 'ID',
          },
          {
            $Type : 'Common.ValueListParameterDisplayOnly',
            ValueListProperty : 'name',
          },
          {
            $Type : 'Common.ValueListParameterDisplayOnly',
            ValueListProperty : 'email',
          },
        ],
      },
      Common.ValueListWithFixedValues : false
  )};
  
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    status @Common.Text : status.descr
//  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                        ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//                               ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    urgency @Common.Text : urgency.descr
//  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//                                 ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
  };
  annotate service.Incidents with {
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    customer @Common.Text : {
//  ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
      $value : customer.name,
//             ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                      ^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
      ![@UI.TextArrangement] : #TextOnly,
    }
  };
  annotate service.Incidents.conversation with @(
//         ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                           ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
    title : '{i18n>Conversation}',
//                 ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Conversation.
    UI.LineItem #i18nConversation1 : [
      {
        $Type : 'UI.DataField',
        Value : author,
//              ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.author.
        Label : '{i18n>Author}',
//                     ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Author.
      },
      {
        $Type : 'UI.DataField',
        Value : timestamp,
//              ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.timestamp.
        Label : '{i18n>ConversationDate}',
//                     ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:ConversationDate.
      },{
        $Type : 'UI.DataField',
        Value : message,
//              ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.message.
        Label : '{i18n>Message}',
//                     ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 i18n:Message.
      },]
  );
  
