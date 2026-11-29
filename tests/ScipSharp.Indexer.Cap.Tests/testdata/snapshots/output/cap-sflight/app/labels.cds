  using { sap.fe.cap.travel as schema } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//            ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//               ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//                   ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
  //
  // annotations that control rendering of fields and labels
  //
  
  annotate schema.Travel with @title: '{i18n>Travel}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travel.
    TravelUUID   @UI.Hidden;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.
    TravelID     @title: '{i18n>TravelID}'      @Common.Text: Description;
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelID.
//                                                            ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
    BeginDate    @title: '{i18n>BeginDate}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BeginDate.
    EndDate      @title: '{i18n>EndDate}';
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//                              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:EndDate.
    Description  @title: '{i18n>Description}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Description.
    BookingFee   @title: '{i18n>BookingFee}'    @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingFee.
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    TotalPrice   @title: '{i18n>TotalPrice}'    @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TotalPrice.
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    GoGreen      @title: '{i18n>GoGreen}';  
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
//                              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GoGreen.
    GreenFee     @title: '{i18n>GreenFee}'      @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GreenFee.
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    TreesPlanted @title: '{i18n>TreesPlanted}'; 
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TreesPlanted.
    TravelStatus @title: '{i18n>TravelStatus}'  @Common.Text: TravelStatus.name     @Common.TextArrangement: #TextOnly;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelStatus.
//                                                            ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                         ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    to_Customer  @title: '{i18n>CustomerID}'    @Common.Text: to_Customer.LastName;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerID.
//                                                            ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                                                        ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
    to_Agency    @title: '{i18n>AgencyID}'      @Common.Text: to_Agency.Name;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AgencyID.
//                                                            ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                                                      ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
  }
  
  annotate schema.TravelStatus with {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
    code @Common.Text: name @Common.TextArrangement: #TextOnly
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
  }
  
  annotate schema.Booking with @title: '{i18n>Booking}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
    BookingUUID   @UI.Hidden;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
    to_Travel     @UI.Hidden;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
    BookingID     @title: '{i18n>BookingID}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingID.
    BookingDate   @title: '{i18n>BookingDate}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
//                               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingDate.
    ConnectionID  @title: '{i18n>ConnectionID}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ConnectionID.
    CurrencyCode  @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
    FlightDate    @title: '{i18n>FlightDate}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightDate.
    FlightPrice   @title: '{i18n>FlightPrice}'    @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightPrice.
//                                                                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    BookingStatus @title: '{i18n>BookingStatus}'  @Common.Text: BookingStatus.name    @Common.TextArrangement: #TextOnly;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingStatus.
//                                                              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                                            ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    to_Carrier    @title: '{i18n>AirlineID}'      @Common.Text: to_Carrier.Name;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AirlineID.
//                                                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                         ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
    to_Customer   @title: '{i18n>CustomerID}'     @Common.Text: to_Customer.LastName;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerID.
//                                                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                                                          ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
  }
  
  annotate schema.BookingStatus with {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
    code @Common.Text : name @Common.TextArrangement: #TextOnly
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                      ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
  }
  
  annotate schema.BookingSupplement with @title: '{i18n>BookingSupplement}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplement.
    BookSupplUUID        @UI.Hidden;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.
    to_Booking           @UI.Hidden;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
    to_Travel            @UI.Hidden;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
    to_Supplement        @title: '{i18n>SupplementID}'  @Common.Text: to_Supplement.Description;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:SupplementID.
//                                                                    ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                                                                  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
    Price                @title: '{i18n>Price}'         @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                                      ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Price.
//                                                                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                                                                           ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    BookingSupplementID  @title: '{i18n>BookingSupplementID}';
//  ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                                      ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplementID.
    CurrencyCode         @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
  }
  
  annotate schema.TravelAgency with @title: '{i18n>TravelAgency}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelAgency.
    AgencyID     @title: '{i18n>AgencyID}'      @Common.Text: Name;
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AgencyID.
//                                                            ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
    Name         @title: '{i18n>AgencyName}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AgencyName.
    Street       @title: '{i18n>Street}';
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Street.
//                              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Street.
    PostalCode   @title: '{i18n>PostalCode}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PostalCode.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PostalCode.
    City         @title: '{i18n>City}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#City.
//                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:City.
    CountryCode  @title: '{i18n>CountryCode}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CountryCode.
    PhoneNumber  @title: '{i18n>PhoneNumber}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PhoneNumber.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PhoneNumber.
    EMailAddress @title: '{i18n>EMailAddress}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#EMailAddress.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:EMailAddress.
    WebAddress   @title: '{i18n>WebAddress}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#WebAddress.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:WebAddress.
  }
  
  annotate schema.Passenger with @title: '{i18n>Passenger}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Passenger.
    CustomerID   @title: '{i18n>CustomerID}'    @Common.Text: LastName;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerID.
//                                                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
    FirstName    @title: '{i18n>FirstName}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#FirstName.
//                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FirstName.
    LastName     @title: '{i18n>LastName}';
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:LastName.
    Title        @title: '{i18n>Title}';
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Title.
//                              ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Title.
    Street       @title: '{i18n>Street}';
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Street.
//                              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Street.
    PostalCode   @title: '{i18n>PostalCode}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PostalCode.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PostalCode.
    City         @title: '{i18n>City}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#City.
//                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:City.
    CountryCode  @title: '{i18n>CountryCode}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CountryCode.
    PhoneNumber  @title: '{i18n>PhoneNumber}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PhoneNumber.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PhoneNumber.
    EMailAddress @title: '{i18n>EMailAddress}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#EMailAddress.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:EMailAddress.
  }
  
  annotate schema.Airline with @title: '{i18n>Airline}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//                                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Airline.
    AirlineID    @title: '{i18n>AirlineID}'     @Common.Text: Name;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AirlineID.
//                                                            ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
    Name         @title: '{i18n>Name}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Name.
    CurrencyCode @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#CurrencyCode.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
  }
  
  annotate schema.Flight with @title: '{i18n>Flight}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Flight.
    AirlineID     @title: '{i18n>AirlineID}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AirlineID.
    FlightDate    @title: '{i18n>FlightDate}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightDate.
    ConnectionID  @title: '{i18n>ConnectionID}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ConnectionID.
    CurrencyCode  @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
    Price         @title: '{i18n>Price}'        @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.
//                               ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Price.
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    PlaneType     @title: '{i18n>PlaneType}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PlaneType.
    MaximumSeats  @title: '{i18n>MaximumSeats}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#MaximumSeats.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:MaximumSeats.
    OccupiedSeats @title: '{i18n>OccupiedSeats}';
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#OccupiedSeats.
//                               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:OccupiedSeats.
  }
  
  annotate schema.Supplement with @title: '{i18n>Supplement}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Supplement.
    SupplementID @title: '{i18n>SupplementID}'  @Common.Text: Description;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:SupplementID.
//                                                            ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
    Price        @title: '{i18n>Price}'         @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.
//                              ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Price.
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    CurrencyCode @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
    Description  @title: '{i18n>Description}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Description.
  }
  
