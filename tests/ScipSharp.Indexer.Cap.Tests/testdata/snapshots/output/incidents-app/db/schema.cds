  using { cuid, managed, sap.common.CodeList } from '@sap/cds/common';
//        ^^^^ reference scip-cap npm @sap/cds . cuid#
//              ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                       ^^^ reference scip-cap npm @sap/cds . sap/
//                           ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                                  ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
  namespace sap.capire.incidents;
//          ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
//                               kind Namespace
//                               display_name incidents
//                              ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
  
  /**
   * Customers using products sold by our company.
   * Customers can create support Incidents.
   */
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
  entity Customers : managed {
//       ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//                 kind Class
//                 display_name Customers
//                 signature_documentation
//                 > entity Customers : managed
//                 documentation
//                 > Customers using products sold by our company.
//                 > Customers can create support Incidents.
//                 relationship scip-cap npm @sap/cds . managed# implementation
//                   ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
    key ID         : String;
//      ^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : String
//         enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//         relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#ID.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#firstName.
    firstName      : String;
//  ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#firstName.
//            kind Field
//            display_name firstName
//            signature_documentation
//            > firstName : String
//            enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//            relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#firstName.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#lastName.
    lastName       : String;
//  ^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#lastName.
//           kind Field
//           display_name lastName
//           signature_documentation
//           > lastName : String
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#lastName.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
    name           : String = trim(firstName ||' '|| lastName);
//  ^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
//       kind Field
//       display_name name
//       signature_documentation
//       > name : String
//       enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                 ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#firstName.
//                                                   ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#lastName.
//                                                           ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#name.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#email.
    email          : EMailAddress;
//  ^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#email.
//        kind Field
//        display_name email
//        signature_documentation
//        > email : EMailAddress
//        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//        relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/EMailAddress# type_definition
//                   ^^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/EMailAddress#
//                              ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#email.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#phone.
    phone          : PhoneNumber;
//  ^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#phone.
//        kind Field
//        display_name phone
//        signature_documentation
//        > phone : PhoneNumber
//        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//        relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/PhoneNumber# type_definition
//                   ^^^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/PhoneNumber#
//                             ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#phone.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#creditCardNo.
    creditCardNo   : String(16) @assert.format: '^[1-9]\d{15}$';
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#creditCardNo.
//               kind Field
//               display_name creditCardNo
//               signature_documentation
//               > creditCardNo : String(16)
//               enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                               ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Pattern.
//                                                            ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#creditCardNo.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#addresses.
    addresses      : Composition of many Addresses on addresses.customer = $self;
//  ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#addresses.
//            kind Field
//            display_name addresses
//            signature_documentation
//            > addresses : Composition of many Addresses on addresses.customer = $self
//            enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//            relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses# type_definition
//                                       ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
//                                                    ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#addresses.
//                                                              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#customer.
//                                                                             ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#addresses.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#incidents.
    incidents      : Association to many Incidents on incidents.customer = $self;
//  ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#incidents.
//            kind Field
//            display_name incidents
//            signature_documentation
//            > incidents : Association to many Incidents on incidents.customer = $self
//            enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//            relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents# type_definition
//                                       ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//                                                    ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#incidents.
//                                                              ^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//                                                                             ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#incidents.
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
  entity Addresses : cuid, managed {
//       ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
//                 kind Class
//                 display_name Addresses
//                 signature_documentation
//                 > entity Addresses : cuid, managed
//                 relationship scip-cap npm @sap/cds . cuid# implementation
//                 relationship scip-cap npm @sap/cds . managed# implementation
//                   ^^^^ reference scip-cap npm @sap/cds . cuid#
//                         ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#customer.
    customer       : Association to Customers;
//  ^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#customer.
//           kind Field
//           display_name customer
//           signature_documentation
//           > customer : Association to Customers
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
//           relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers# type_definition
//                                  ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//                                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#customer.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#city.
    city           : String;
//  ^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#city.
//       kind Field
//       display_name city
//       signature_documentation
//       > city : String
//       enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#city.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#postCode.
    postCode       : String;
//  ^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#postCode.
//           kind Field
//           display_name postCode
//           signature_documentation
//           > postCode : String
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#postCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#streetAddress.
    streetAddress  : String;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#streetAddress.
//                kind Field
//                display_name streetAddress
//                signature_documentation
//                > streetAddress : String
//                enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#streetAddress.
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Addresses#
  
  
  /**
   * Incidents created by Customers.
   */
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
  entity Incidents : cuid, managed {
//       ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//                 kind Class
//                 display_name Incidents
//                 signature_documentation
//                 > entity Incidents : cuid, managed
//                 documentation
//                 > Incidents created by Customers.
//                 relationship scip-cap npm @sap/cds . cuid# implementation
//                 relationship scip-cap npm @sap/cds . managed# implementation
//                   ^^^^ reference scip-cap npm @sap/cds . cuid#
//                         ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
    customer       : Association to Customers;
//  ^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//           kind Field
//           display_name customer
//           signature_documentation
//           > customer : Association to Customers
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//           relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers# type_definition
//                                  ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//                                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#customer.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
    title          : String @title: 'Title';
//  ^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
//        kind Field
//        display_name title
//        signature_documentation
//        > title : String
//        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//        documentation
//        > @title: Title
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#title.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
    urgency        : Association to Urgency default 'M';
//  ^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//          kind Field
//          display_name urgency
//          signature_documentation
//          > urgency : Association to Urgency
//          enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//          relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency# type_definition
//                                  ^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#
//                                                    ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#urgency.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
    status         : Association to Status default 'N';
//  ^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//         kind Field
//         display_name status
//         signature_documentation
//         > status : Association to Status
//         enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//         relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status# type_definition
//                                  ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#
//                                                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#status.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
    conversation   : Composition of many {
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//               kind Field
//               display_name conversation
//               signature_documentation
//               > conversation : Composition of many { key ID : UUID; timestamp : type of managed:createdAt; author : type of managed:createdBy; message : String; }
//               enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.ID.
      key ID    : UUID;
//        ^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.ID.
//           kind Field
//           display_name ID
//           signature_documentation
//           > ID : UUID
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//           relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//                ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.ID.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.timestamp.
      timestamp : type of managed:createdAt;
//    ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.timestamp.
//              kind Field
//              display_name timestamp
//              signature_documentation
//              > timestamp : type of managed:createdAt
//              enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//                        ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                                ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//                                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.timestamp.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.author.
      author    : type of managed:createdBy;
//    ^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.author.
//           kind Field
//           display_name author
//           signature_documentation
//           > author : type of managed:createdBy
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//                        ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                                ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//                                        ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.author.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.message.
      message   : String;
//    ^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.message.
//            kind Field
//            display_name message
//            signature_documentation
//            > message : String
//            enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
//            relationship scip-cap npm @sap/cds . cds/String# type_definition
//                ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                     ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.message.
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#conversation.
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#
  entity Status : CodeList {
//       ^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#
//              kind Class
//              display_name Status
//              signature_documentation
//              > entity Status : CodeList
//              relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
    key code    : String enum {
//      ^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : String
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//                ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.new.
      new        = 'N';
//    ^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.new.
//        kind EnumMember
//        display_name new
//        signature_documentation
//        > new = 'N'
//        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.new.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.assigned.
      assigned   = 'A';
//    ^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.assigned.
//             kind EnumMember
//             display_name assigned
//             signature_documentation
//             > assigned = 'A'
//             enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.assigned.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.in_process.
      in_process = 'I';
//    ^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.in_process.
//               kind EnumMember
//               display_name in_process
//               signature_documentation
//               > in_process = 'I'
//               enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.in_process.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.on_hold.
      on_hold    = 'H';
//    ^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.on_hold.
//            kind EnumMember
//            display_name on_hold
//            signature_documentation
//            > on_hold = 'H'
//            enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.on_hold.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.resolved.
      resolved   = 'R';
//    ^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.resolved.
//             kind EnumMember
//             display_name resolved
//             signature_documentation
//             > resolved = 'R'
//             enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.resolved.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.closed.
      closed     = 'C';
//    ^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.closed.
//           kind EnumMember
//           display_name closed
//           signature_documentation
//           > closed = 'C'
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//                   ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.closed.
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#code.
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
    criticality : Integer;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
//              kind Field
//              display_name criticality
//              signature_documentation
//              > criticality : Integer
//              enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#
//              relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                      ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#criticality.
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Status#
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#
  entity Urgency : CodeList {
//       ^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#
//               kind Class
//               display_name Urgency
//               signature_documentation
//               > entity Urgency : CodeList
//               relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                 ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
    key code : String enum {
//      ^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : String
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.high.
      high   = 'H';
//    ^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.high.
//         kind EnumMember
//         display_name high
//         signature_documentation
//         > high = 'H'
//         enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//               ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.high.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.medium.
      medium = 'M';
//    ^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.medium.
//           kind EnumMember
//           display_name medium
//           signature_documentation
//           > medium = 'M'
//           enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//               ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.medium.
//    ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.low.
      low    = 'L';
//    ^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.low.
//        kind EnumMember
//        display_name low
//        signature_documentation
//        > low = 'L'
//        enclosing_symbol scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
//               ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.low.
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#code.
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Urgency#
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/EMailAddress#
  type EMailAddress : String;
//     ^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/EMailAddress#
//                  kind TypeAlias
//                  display_name EMailAddress
//                  signature_documentation
//                  > type EMailAddress : String
//                  relationship scip-cap npm @sap/cds . cds/String# type_definition
//                    ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/EMailAddress#
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/PhoneNumber#
  type PhoneNumber  : String;
//     ^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/PhoneNumber#
//                 kind TypeAlias
//                 display_name PhoneNumber
//                 signature_documentation
//                 > type PhoneNumber : String
//                 relationship scip-cap npm @sap/cds . cds/String# type_definition
//                    ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/PhoneNumber#
  
