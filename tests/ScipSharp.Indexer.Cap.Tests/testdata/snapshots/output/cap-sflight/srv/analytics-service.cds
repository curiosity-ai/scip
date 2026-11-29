  using { sap.fe.cap.travel as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//            ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//               ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//                   ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                             ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
  service AnalyticsService @(path:'/analytics') {
//        ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                         kind Interface
//                         display_name AnalyticsService
//                         signature_documentation
//                         > service AnalyticsService @(path:'/analytics')
  
    // @(restrict: [
    //   { grant: 'READ', to: 'authenticated-user'},
    // ])
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    @readonly
    entity Bookings as projection on my.Booking {
//         ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                  kind Class
//                  display_name Bookings
//                  signature_documentation
//                  > entity Bookings as projection on my.Booking { @UI.Hidden: false BookingUUID as ID, to_Travel.TravelID, BookingID, @title : 'Travel/Booking ID' to_Travel.TravelID || '/' || BookingID as CombinedID : String, ConnectionID, FlightDate, @title: '{i18n>CurrencyCode}' 'USD' as CurrencyCode_code : String(3), @Measures.ISOCurrency: CurrencyCode_code FlightPrice, @title: '{i18n>BookingStatus}' @Common.Text: s …
//                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                  relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking# reference
//                                   ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
      @UI.Hidden: false
      BookingUUID as ID,
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
//                   ^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
//                      kind Field
//                      display_name ID
//                      signature_documentation
//                      > @UI.Hidden: false BookingUUID as ID
//                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                      relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID. reference
//                    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#TravelID.
      to_Travel.TravelID,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//              ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#TravelID.
//                       kind Field
//                       display_name TravelID
//                       signature_documentation
//                       > to_Travel.TravelID
//                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                       relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID. reference
//                     ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#TravelID.
      BookingID,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
  
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
      @title : 'Travel/Booking ID'
      to_Travel.TravelID || '/' || BookingID as CombinedID : String,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//                                 ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                                              ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
//                                                         kind Field
//                                                         display_name CombinedID
//                                                         signature_documentation
//                                                         > @title : 'Travel/Booking ID' to_Travel.TravelID || '/' || BookingID as CombinedID
//                                                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                         documentation
//                                                         > @title: Travel/Booking ID
//                                                         relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                                           ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
  
  
      ConnectionID,
//    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      FlightDate,
//    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
  
      // pretend all bookings have the same currency so the FlightPrice can be aggregated
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
      @title: '{i18n>CurrencyCode}'
//                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
      'USD' as CurrencyCode_code : String(3),
//             ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
//                               kind Field
//                               display_name CurrencyCode_code
//                               signature_documentation
//                               > @title: '{i18n>CurrencyCode}' 'USD' as CurrencyCode_code
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                               documentation
//                               > @title: Currency Code
//                               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
      //CurrencyCode.code as CurrencyCode_code,
      @Measures.ISOCurrency: CurrencyCode_code
//                           ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
      FlightPrice,
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
  
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      @title: '{i18n>BookingStatus}'
//                   ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingStatus.
      @Common.Text: statusName @Common.TextArrangement: #TextOnly
//                  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#statusName.
      BookingStatus.code   as status,
//    ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                            ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
//                                   kind Field
//                                   display_name status
//                                   signature_documentation
//                                   > @title: '{i18n>BookingStatus}' @Common.Text: statusName @Common.TextArrangement: #TextOnly BookingStatus.code as status
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                   documentation
//                                   > @title: Booking Status
//                                   relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code. reference
//                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#statusName.
      BookingStatus.name   as statusName,
//    ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                  ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                            ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#statusName.
//                                       kind Field
//                                       display_name statusName
//                                       signature_documentation
//                                       > BookingStatus.name as statusName
//                                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                       relationship scip-cap npm @sap/cds . sap/common/CodeList#name. reference
//                                     ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#statusName.
  
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      @Common.Text: airlineName
//                  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airlineName.
      to_Carrier.AirlineID as airline,
//    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                            ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
//                                    kind Field
//                                    display_name airline
//                                    signature_documentation
//                                    > @Common.Text: airlineName to_Carrier.AirlineID as airline
//                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                    relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID. reference
//                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airlineName.
      to_Carrier.Name      as airlineName,
//    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//               ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//                            ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airlineName.
//                                        kind Field
//                                        display_name airlineName
//                                        signature_documentation
//                                        > to_Carrier.Name as airlineName
//                                        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                        relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name. reference
//                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airlineName.
  
      BookingDate,
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
  
      to_Travel,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
      to_Carrier,
//    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
  
      // Java has a problem with this association
      to_Flight,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
  
      // Workaround:
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#PlaneType.
      to_Flight.PlaneType,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType.
//              ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#PlaneType.
//                        kind Field
//                        display_name PlaneType
//                        signature_documentation
//                        > to_Flight.PlaneType
//                        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                        relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType. reference
//                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#PlaneType.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#Distance.
      to_Flight.to_Connection.Distance,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#Distance.
//                            ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#Distance.
//                                     kind Field
//                                     display_name Distance
//                                     signature_documentation
//                                     > to_Flight.to_Connection.Distance
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                     relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#Distance. reference
//                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#Distance.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DistanceUnit.
      to_Flight.to_Connection.DistanceUnit,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                            ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DistanceUnit.
//                            ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DistanceUnit.
//                                         kind Field
//                                         display_name DistanceUnit
//                                         signature_documentation
//                                         > to_Flight.to_Connection.DistanceUnit
//                                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                         relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DistanceUnit. reference
//                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DistanceUnit.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepAirport.
      @Common.Label: '{i18n>DepartureAirport}'
//                          ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:DepartureAirport.
      @Common.Text: DepCity
//                  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepCity.
      to_Flight.to_Connection.DepartureAirport.AirportID as DepAirport,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                            ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                                             ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//                                                          ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepAirport.
//                                                                     kind Field
//                                                                     display_name DepAirport
//                                                                     signature_documentation
//                                                                     > @Common.Label: '{i18n>DepartureAirport}' @Common.Text: DepCity to_Flight.to_Connection.DepartureAirport.AirportID as DepAirport
//                                                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                                     documentation
//                                                                     > @Common.Label: Departure Airport
//                                                                     relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID. reference
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepAirport.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepCity.
      to_Flight.to_Connection.DepartureAirport.City      as DepCity,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                            ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                                             ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City.
//                                                          ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepCity.
//                                                                  kind Field
//                                                                  display_name DepCity
//                                                                  signature_documentation
//                                                                  > to_Flight.to_Connection.DepartureAirport.City as DepCity
//                                                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                                  relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City. reference
//                                                                ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepCity.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestAirport.
      @Common.Label: '{i18n>ArrivalAirport}'
//                          ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ArrivalAirport.
      @Common.Text: DestCity
//                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestCity.
      to_Flight.to_Connection.DestinationAirport.AirportID as DestAirport,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                            ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//                                                            ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestAirport.
//                                                                        kind Field
//                                                                        display_name DestAirport
//                                                                        signature_documentation
//                                                                        > @Common.Label: '{i18n>ArrivalAirport}' @Common.Text: DestCity to_Flight.to_Connection.DestinationAirport.AirportID as DestAirport
//                                                                        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                                        documentation
//                                                                        > @Common.Label: Arrival Airport
//                                                                        relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID. reference
//                                                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestAirport.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestCity.
      to_Flight.to_Connection.DestinationAirport.City      as DestCity,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                            ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                                               ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City.
//                                                            ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestCity.
//                                                                     kind Field
//                                                                     display_name DestCity
//                                                                     signature_documentation
//                                                                     > to_Flight.to_Connection.DestinationAirport.City as DestCity
//                                                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                                     relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City. reference
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestCity.
  
  
    };
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
  
    // for value help
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/BookingStatus#
    entity BookingStatus as projection on my.BookingStatus;
//         ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/BookingStatus#
//                       kind Class
//                       display_name BookingStatus
//                       signature_documentation
//                       > entity BookingStatus as projection on my.BookingStatus
//                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                       relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus# reference
//                                        ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                                           ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
//                                                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/BookingStatus#
  
    // for detail page:
  
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#
    @readonly
    entity Travels as projection on my.Travel {
//         ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#
//                 kind Class
//                 display_name Travels
//                 signature_documentation
//                 > entity Travels as projection on my.Travel { *, @Common.Label: '{i18n>CustomerName}' to_Customer.FirstName || ' ' || to_Customer.LastName as CustomerName : String, }
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel# reference
//                                  ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
      *,
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#CustomerName.
      @Common.Label: '{i18n>CustomerName}'
//                          ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerName.
      to_Customer.FirstName || ' ' || to_Customer.LastName as CustomerName : String,
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#FirstName.
//                                    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                                ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//                                                            ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#CustomerName.
//                                                                         kind Field
//                                                                         display_name CustomerName
//                                                                         signature_documentation
//                                                                         > @Common.Label: '{i18n>CustomerName}' to_Customer.FirstName || ' ' || to_Customer.LastName as CustomerName
//                                                                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#
//                                                                         documentation
//                                                                         > @Common.Label: Customer Name
//                                                                         relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                                                           ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#CustomerName.
    };
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#
  
    annotate Travels:TravelID with @Common.Text: null;
//           ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#
//                   ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
  
    annotate my.Airport:AirportID @Common.Text: City;
//           ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//                      ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//                                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City.
    annotate my.FlightConnection:Distance @(
//           ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//              ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                               ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#Distance.
      Common.Label: '{i18n>Distance}',
//                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Distance.
      Measures.Unit : DistanceUnit
//                    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DistanceUnit.
    );
  }
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
  
