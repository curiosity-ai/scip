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
  
    TravelStatus @Common.ValueListWithFixedValues;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
  
    to_Agency @Common.ValueList: {
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
      CollectionPath : 'TravelAgency',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Agency_AgencyID, ValueListProperty: 'AgencyID'},  // local data property is the foreign key
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                                                             ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Street'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PostalCode'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode_code'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PhoneNumber'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'EMailAddress'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'WebAddress'}
      ]
    };
  
    to_Customer @Common.ValueList: {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
      CollectionPath : 'Passenger',
      Label : 'Customer ID',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Customer_CustomerID, ValueListProperty: 'CustomerID'},
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'FirstName'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'LastName'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Title'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Street'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PostalCode'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode_code'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PhoneNumber'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'EMailAddress'}
      ]
    };
  
    CurrencyCode @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
      CollectionPath : 'Currencies',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'code'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'descr'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'symbol'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'minor'}
      ]
    };
  
  }
  
  
  annotate schema.Booking {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
  
    BookingStatus @Common.ValueListWithFixedValues;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
  
    to_Customer @Common.ValueList: {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
      CollectionPath : 'Passenger',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Customer_CustomerID, ValueListProperty: 'CustomerID'},
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'FirstName'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'LastName'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Title'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Street'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PostalCode'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode_code'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PhoneNumber'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'EMailAddress'}
      ]
    };
  
    to_Carrier @Common.ValueList: {
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
      CollectionPath : 'Airline',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Carrier_AirlineID, ValueListProperty: 'AirlineID'},
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CurrencyCode_code'}
      ]
    };
  
    ConnectionID @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      CollectionPath : 'Flight',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Carrier_AirlineID,    ValueListProperty: 'AirlineID'},
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: ConnectionID, ValueListProperty: 'ConnectionID'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightDate,   ValueListProperty: 'FlightDate'},
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightPrice,  ValueListProperty: 'Price'},
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'CurrencyCode_code'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'to_Airline/Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PlaneType'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'MaximumSeats'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'OccupiedSeats'}
      ],
      PresentationVariantQualifier: 'SortOrderPV'  // use presentation variant to sort by FlightDate desc
    };
  
    FlightDate @Common.ValueList: {
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      CollectionPath : 'Flight',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Carrier_AirlineID,    ValueListProperty: 'AirlineID'},
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: ConnectionID, ValueListProperty: 'ConnectionID'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightDate,   ValueListProperty: 'FlightDate'},
//                                                                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: FlightPrice,  ValueListProperty: 'Price'},
//                                                                   ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'CurrencyCode_code'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'to_Airline/Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'PlaneType'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'MaximumSeats'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'OccupiedSeats'}
      ]
    };
  
    CurrencyCode @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
      CollectionPath : 'Currencies',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'code'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'descr'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'symbol'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'minor'}
      ]
    };
  
  }
  
  
  annotate schema.BookingSupplement {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
  
    to_Supplement @Common.ValueList: {
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
      CollectionPath : 'Supplement',
      Label : '',
      Parameters : [
      {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: to_Supplement_SupplementID, ValueListProperty: 'SupplementID'},
//                                                                 ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
      {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: Price,        ValueListProperty: 'Price'},
//                                                                 ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
      {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'CurrencyCode_code'},
//                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                                                              ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Description'}
      ]
    };
  
    CurrencyCode @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
      CollectionPath : 'Currencies',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: CurrencyCode_code, ValueListProperty: 'code'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                                                                ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'descr'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'symbol'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'minor'}
      ]
    };
  }
  
  
  annotate schema.Flight with @UI.PresentationVariant#SortOrderPV : {    // used in ValueList for Bookings:ConnectionId above
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
      SortOrder      : [{
        Property   : FlightDate,
//                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
        Descending : true
      }]
    }
  {
    AirlineID @Common.ValueList: {
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
      CollectionPath : 'Airline',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: AirlineID, ValueListProperty: 'AirlineID'},
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CurrencyCode'}
      ]
    };
  
    ConnectionID @Common.ValueList: {
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
      CollectionPath : 'FlightConnection',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: AirlineID, ValueListProperty: 'AirlineID'},
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: ConnectionID, ValueListProperty: 'ConnectionID'},
//                                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirlineID_Text'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DepartureAirport'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DestinationAirport'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DepartureTime'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'ArrivalTime'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Distance'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'DistanceUnit'}
      ]
    };
  };
  
  
  
  annotate schema.FlightConnection {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
  
    AirlineID @Common.ValueList: {
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
      CollectionPath : 'Airline',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: AirlineID, ValueListProperty: 'CarrierID'},
//                                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirlineID'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CurrencyCode'}
      ]
    };
  
    DepartureAirport @Common.ValueList: {
//  ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
      CollectionPath : 'Airport',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut', LocalDataProperty: DepartureAirport_AirportID, ValueListProperty: 'Airport_ID'},  // here FK is required
//                                                                   ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                                                                                    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirportID'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode'}
      ]
    };
  
    DestinationAirport @Common.ValueList: {
//  ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
      CollectionPath : 'Airport',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut',       LocalDataProperty: DestinationAirport_AirportID, ValueListProperty: 'Airport_ID'},  // here FK is required
//                                                                         ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                                                                                            ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'AirportID'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'Name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'City'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty: 'CountryCode'}
      ]
    };
  
  }
  
  
  annotate schema.Passenger {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
  
    CountryCode @Common.ValueList : {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
      CollectionPath  : 'Countries',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut',       LocalDataProperty : CountryCode_code, ValueListProperty : 'code'},
//                                                                          ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//                                                                                      ^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'descr'}
      ]
    };
  
  }
  
  
  annotate schema.TravelAgency {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
  
    CountryCode @Common.ValueList: {
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
      CollectionPath : 'Countries',
      Label : '',
      Parameters : [
        {$Type: 'Common.ValueListParameterInOut',       LocalDataProperty: CountryCode_code, ValueListProperty: 'code'},
//                                                                         ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//                                                                                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#code.
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'name'},
        {$Type: 'Common.ValueListParameterDisplayOnly', ValueListProperty : 'descr'}
      ]
    };
  
  }
  
