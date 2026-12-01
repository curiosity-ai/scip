  using { sap.fe.cap.travel as schema } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//            ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//               ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//                   ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
  //
  // annotations for value helps
  //
  
  annotate schema.Travel {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
  
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
    TravelStatus @Common.ValueListWithFixedValues;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
//                                                kind Property
//                                                display_name @ValueListWithFixedValues
//                                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                documentation
//                                                > Annotation `@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`
//                                                relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues. reference
//                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
  
//            ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.ValueList`.
    to_Agency @Common.ValueList: {
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//             ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//             ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.ValueList`.
//                              kind Property
//                              display_name @ValueList
//                              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                              documentation
//                              > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                              relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'TravelAgency',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Agency_AgencyID, ValueListProperty: 'AgencyID'},  // local data property is the foreign key
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                                                             ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
//                                                                                       ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Street'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PostalCode'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode_code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PhoneNumber'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'EMailAddress'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'WebAddress'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.ValueList`.
    to_Customer @Common.ValueList: {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//               ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//               ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                kind Property
//                                display_name @ValueList
//                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                documentation
//                                > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Passenger',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : 'Customer ID',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Customer_CustomerID, ValueListProperty: 'CustomerID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//                                                                                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'FirstName'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'LastName'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Title'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Street'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PostalCode'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode_code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PhoneNumber'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'EMailAddress'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
    CurrencyCode @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                 kind Property
//                                 display_name @ValueList
//                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                 documentation
//                                 > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Currencies',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'descr'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'symbol'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'minor'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
  
  }
  
  
  annotate schema.Booking {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
  
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
    BookingStatus @Common.ValueListWithFixedValues;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues.
//                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
//                                                 kind Property
//                                                 display_name @ValueListWithFixedValues
//                                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                 documentation
//                                                 > Annotation `@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`
//                                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues. reference
//                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
  
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.ValueList`.
    to_Customer @Common.ValueList: {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//               ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//               ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                kind Property
//                                display_name @ValueList
//                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                documentation
//                                > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Passenger',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Customer_CustomerID, ValueListProperty: 'CustomerID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//                                                                                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'FirstName'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'LastName'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Title'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Street'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PostalCode'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode_code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PhoneNumber'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'EMailAddress'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//             ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.ValueList`.
    to_Carrier @Common.ValueList: {
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//              ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//              ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.ValueList`.
//                               kind Property
//                               display_name @ValueList
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                               relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Airline',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Carrier_AirlineID, ValueListProperty: 'AirlineID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                                                                                         ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CurrencyCode_code'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.`@com.sap.vocabularies.Common.v1.ValueList`.
    ConnectionID @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                 kind Property
//                                 display_name @ValueList
//                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                 documentation
//                                 > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Flight',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Carrier_AirlineID,    ValueListProperty: 'AirlineID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                                                                                            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: ConnectionID, ValueListProperty: 'ConnectionID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightDate,   ValueListProperty: 'FlightDate'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightPrice,  ValueListProperty: 'Price'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'CurrencyCode_code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'to_Airline/Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PlaneType'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'MaximumSeats'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'OccupiedSeats'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ],
      PresentationVariantQualifier: 'SortOrderPV'  // use presentation variant to sort by FlightDate desc
//    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#PresentationVariantQualifier.
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//             ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.ValueList`.
    FlightDate @Common.ValueList: {
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//              ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//              ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.ValueList`.
//                               kind Property
//                               display_name @ValueList
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                               relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Flight',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Carrier_AirlineID,    ValueListProperty: 'AirlineID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                                                                                            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: ConnectionID, ValueListProperty: 'ConnectionID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightDate,   ValueListProperty: 'FlightDate'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightPrice,  ValueListProperty: 'Price'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'CurrencyCode_code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'to_Airline/Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PlaneType'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'MaximumSeats'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'OccupiedSeats'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
    CurrencyCode @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                 kind Property
//                                 display_name @ValueList
//                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                 documentation
//                                 > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Currencies',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'descr'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'symbol'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'minor'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
  
  }
  
  
  annotate schema.BookingSupplement {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
  
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.ValueList`.
    to_Supplement @Common.ValueList: {
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                 ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                 ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                  kind Property
//                                  display_name @ValueList
//                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                  documentation
//                                  > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                  relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Supplement',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
      {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Supplement_SupplementID, ValueListProperty: 'SupplementID'},
//             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                 ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                                                                                             ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
      {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: Price,        ValueListProperty: 'Price'},
//             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                 ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                                                                               ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
      {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'CurrencyCode_code'},
//             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                                                              ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
      {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Description'}
//             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
    CurrencyCode @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                 kind Property
//                                 display_name @ValueList
//                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                 documentation
//                                 > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Currencies',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'descr'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'symbol'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'minor'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.`@com.sap.vocabularies.Common.v1.ValueList`.
  }
  
  
//                            ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#`@com.sap.vocabularies.UI.v1.PresentationVariant#SortOrderPV`.
  annotate schema.Flight with @UI.PresentationVariant#SortOrderPV : {    // used in ValueList for Bookings:ConnectionId above
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                             ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//                             ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#`@com.sap.vocabularies.UI.v1.PresentationVariant#SortOrderPV`.
//                                                    kind Property
//                                                    display_name @PresentationVariant#SortOrderPV
//                                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                                                    documentation
//                                                    > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant#SortOrderPV`
//                                                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      SortOrder      : [{
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#SortOrder.
        Property   : FlightDate,
//      ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Property.
//                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
        Descending : true
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Descending.
      }]
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#`@com.sap.vocabularies.UI.v1.PresentationVariant#SortOrderPV`.
  {
//            ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.`@com.sap.vocabularies.Common.v1.ValueList`.
    AirlineID @Common.ValueList: {
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//             ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//             ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.`@com.sap.vocabularies.Common.v1.ValueList`.
//                              kind Property
//                              display_name @ValueList
//                              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                              documentation
//                              > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                              relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Airline',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: AirlineID, ValueListProperty: 'AirlineID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                                                                              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CurrencyCode'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.`@com.sap.vocabularies.Common.v1.ValueList`.
    ConnectionID @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                 kind Property
//                                 display_name @ValueList
//                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                                 documentation
//                                 > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'FlightConnection',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: AirlineID, ValueListProperty: 'AirlineID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                                                                              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: ConnectionID, ValueListProperty: 'ConnectionID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                                                                                 ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirlineID_Text'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DepartureAirport'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DestinationAirport'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DepartureTime'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'ArrivalTime'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Distance'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DistanceUnit'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.`@com.sap.vocabularies.Common.v1.ValueList`.
  };
  
  
  
  annotate schema.FlightConnection {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
  
//            ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.`@com.sap.vocabularies.Common.v1.ValueList`.
    AirlineID @Common.ValueList: {
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//             ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//             ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.`@com.sap.vocabularies.Common.v1.ValueList`.
//                              kind Property
//                              display_name @ValueList
//                              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//                              documentation
//                              > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                              relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Airline',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: AirlineID, ValueListProperty: 'CarrierID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//                                                                              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirlineID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CurrencyCode'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//                   ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.`@com.sap.vocabularies.Common.v1.ValueList`.
    DepartureAirport @Common.ValueList: {
//  ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                    ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                     kind Property
//                                     display_name @ValueList
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Airport',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: DepartureAirport_AirportID, ValueListProperty: 'Airport_ID'},  // here FK is required
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                   ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                                                                                    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//                                                                                               ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirportID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.`@com.sap.vocabularies.Common.v1.ValueList`.
  
//                     ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.`@com.sap.vocabularies.Common.v1.ValueList`.
    DestinationAirport @Common.ValueList: {
//  ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                      ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                      ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                       kind Property
//                                       display_name @ValueList
//                                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                                       documentation
//                                       > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Airport',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut',       LocalDataProperty: DestinationAirport_AirportID, ValueListProperty: 'Airport_ID'},  // here FK is required
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                         ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                                                                                            ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//                                                                                                       ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirportID'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.`@com.sap.vocabularies.Common.v1.ValueList`.
  
  }
  
  
  annotate schema.Passenger {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
  
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.`@com.sap.vocabularies.Common.v1.ValueList`.
    CountryCode @Common.ValueList : {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//               ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//               ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                kind Property
//                                display_name @ValueList
//                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//                                documentation
//                                > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath  : 'Countries',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut',       LocalDataProperty : CountryCode_code, ValueListProperty : 'code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                          ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//                                                                                      ^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#code.
//                                                                                            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'descr'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.`@com.sap.vocabularies.Common.v1.ValueList`.
  
  }
  
  
  annotate schema.TravelAgency {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
  
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.`@com.sap.vocabularies.Common.v1.ValueList`.
    CountryCode @Common.ValueList: {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//               ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//               ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                kind Property
//                                display_name @ValueList
//                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//                                documentation
//                                > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                                relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath : 'Countries',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      Label : '',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Label.
      Parameters : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        {$Type: 'Common.ValueListParameterInOut',       LocalDataProperty: CountryCode_code, ValueListProperty: 'code'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                                                         ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//                                                                                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#code.
//                                                                                           ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'name'},
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'descr'}
//               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
      ]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.`@com.sap.vocabularies.Common.v1.ValueList`.
  
  }
  
