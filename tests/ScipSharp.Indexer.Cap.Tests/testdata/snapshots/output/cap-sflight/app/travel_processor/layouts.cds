  using TravelService from '../../srv/travel-service';
//      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
  
  //
  // annotations that control the Fiori layout
  //
  
  annotate TravelService.Travel with @UI : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
  
    Identification : [
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.acceptTravel',   Label  : '{i18n>AcceptTravel}'   },
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AcceptTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.rejectTravel',   Label  : '{i18n>RejectTravel}'   },
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:RejectTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.deductDiscount', Label  : '{i18n>DeductDiscount}' }
//                                                                                                 ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:DeductDiscount.
    ],
    HeaderInfo : {
      TypeName       : '{i18n>Travel}',
//                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travel.
      TypeNamePlural : '{i18n>Travels}',
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travels.
      Title          : {
        $Type : 'UI.DataField',
        Value : Description
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
      },
      Description    : {
        $Type : 'UI.DataField',
        Value : TravelID
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
      }
    },
    PresentationVariant : {
      Text           : 'Default',
      Visualizations : ['@UI.LineItem'],
      SortOrder      : [{
        $Type      : 'Common.SortOrderType',
        Property   : TravelID,
//                   ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
        Descending : true
      }]
    },
    SelectionFields : [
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
    LineItem : [
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.acceptTravel',   Label  : '{i18n>AcceptTravel}'   },
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AcceptTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.rejectTravel',   Label  : '{i18n>RejectTravel}'   },
//                                                                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:RejectTravel.
      { $Type  : 'UI.DataFieldForAction', Action : 'TravelService.deductDiscount', Label  : '{i18n>DeductDiscount}' },
//                                                                                                 ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:DeductDiscount.
      {
        Value : TravelID,
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
        @UI.Importance : #High
      },
      {
        Value : (to_Agency.AgencyID),
//               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
        @HTML5.CssDefaults: {width:'16em'}
      },
      {
        Value : (to_Customer.CustomerID),
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
        @UI.Importance : #High,
        @HTML5.CssDefaults: {width:'14em'}
      },
      { Value : BeginDate,  @HTML5.CssDefaults: {width:'9em'} },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
      { Value : EndDate,    @HTML5.CssDefaults: {width:'9em'} },
//              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
      { Value : BookingFee, @HTML5.CssDefaults: {width:'10em'} },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
      { Value : TotalPrice, @HTML5.CssDefaults: {width:'12em'} },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
      {
        Value : (TravelStatus.code),
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                            ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
        Criticality : (TravelStatus.code = #Open ? 2 : (TravelStatus.code = #Accepted ? 3 : 0)),
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                          ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
        @UI.Importance : #High,
        @HTML5.CssDefaults: {width:'10em'}
      }
    ],
    Facets : [{
      $Type  : 'UI.CollectionFacet',
      Label  : '{i18n>GeneralInformation}',
//                    ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GeneralInformation.
      ID     : 'Travel',
      Facets : [
        {  // travel details
          $Type  : 'UI.ReferenceFacet',
          ID     : 'TravelData',
          Target : '@UI.FieldGroup#TravelData',
          Label  : '{i18n>GeneralInformation}'
//                        ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GeneralInformation.
        },
        {  // price information
          $Type  : 'UI.ReferenceFacet',
          ID     : 'PriceData',
          Target : '@UI.FieldGroup#PriceData',
          Label  : '{i18n>Prices}'
//                        ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Prices.
        },
        {  // date information
          $Type  : 'UI.ReferenceFacet',
          ID     : 'DateData',
          Target : '@UI.FieldGroup#DateData',
          Label  : '{i18n>Dates}'
//                        ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Dates.
        },
        {
          $Type : 'UI.ReferenceFacet',
          Label : '{i18n>Sustainability}',
//                       ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Sustainability.
          ID    : 'i18nSustainability',
          Target: '@UI.FieldGroup#i18nSustainability',
        }
      ]
    }],
    FieldGroup#TravelData : { Data : [
      { Value : TravelID               },
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
      { Value : (to_Agency.AgencyID)     },
//               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
      { Value : (to_Customer.CustomerID) },
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      { Value : Description            },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
      {
        $Type       : 'UI.DataField',
        Value       : (TravelStatus.code),
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
        Criticality : (TravelStatus.code = #Open ? 2 : (TravelStatus.code = #Accepted ? 3 : 0)),
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                          ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
        Label : '{i18n>Status}' // label only necessary if differs from title of element
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Status.
      }
    ]},
    FieldGroup #DateData : {Data : [
      { $Type : 'UI.DataField', Value : BeginDate },
//                                      ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
      { $Type : 'UI.DataField', Value : EndDate }
//                                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
    ]},
    FieldGroup #PriceData : {Data : [
      { $Type : 'UI.DataField', Value : BookingFee },
//                                      ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
      { $Type : 'UI.DataField', Value : TotalPrice },
//                                      ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
      { $Type : 'UI.DataField', Value : (CurrencyCode.code) }
//                                       ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                    ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    ]},
    FieldGroup #i18nSustainability: {
      $Type: 'UI.FieldGroupType',
      Data : [
        {
          $Type: 'UI.DataField',
          Value: GoGreen,
//               ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
        },
        {
          $Type: 'UI.DataField',
          Value: GreenFee,
//               ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
        },
        {
          $Type: 'UI.DataField',
          Value: TreesPlanted,
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
        },
      ],
    }
  };
  
  annotate TravelService.Booking with @UI : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
    Identification : [
      { Value : BookingID },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
    ],
    HeaderInfo : {
      TypeName       : '{i18n>Bookings}',
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      TypeNamePlural : '{i18n>Bookings}',
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      Title          : { Value : to_Customer.LastName },
//                               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
      Description    : { Value : BookingID }
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
    },
    PresentationVariant : {
      Visualizations : ['@UI.LineItem'],
      SortOrder      : [{
        $Type      : 'Common.SortOrderType',
        Property   : BookingID,
//                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
        Descending : false
      }]
    },
    SelectionFields : [],
    LineItem : [
      { Value : to_Carrier.AirlinePicURL,  Label : '  '},
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
      { Value : BookingID              },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      { Value : BookingDate            },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : (to_Customer.CustomerID) },
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      { Value : (to_Carrier.AirlineID )  },
//               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
      { Value : ConnectionID,          Label : '{i18n>FlightNumber}' },
//              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                                    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightNumber.
      { Value : FlightDate             },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      { Value : FlightPrice            },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      { Value : (BookingStatus.code),
//               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                             ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
        Criticality : (BookingStatus.code = #New ? 2 : (BookingStatus.code = #Booked ? 3 : 0)),
//                     ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                           ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
//                                                      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                                    ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                                                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
      }
    ],
    Facets : [{
      $Type  : 'UI.CollectionFacet',
      Label  : '{i18n>GeneralInformation}',
//                    ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GeneralInformation.
      ID     : 'Booking',
      Facets : [{  // booking details
        $Type  : 'UI.ReferenceFacet',
        ID     : 'BookingData',
        Target : '@UI.FieldGroup#GeneralInformation',
        Label  : '{i18n>Booking}'
//                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
      }, {  // flight details
        $Type  : 'UI.ReferenceFacet',
        ID     : 'FlightData',
        Target : '@UI.FieldGroup#Flight',
        Label  : '{i18n>Flight}'
//                      ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Flight.
      }]
    }, {  // supplements list
      $Type  : 'UI.ReferenceFacet',
      ID     : 'SupplementsList',
      Target : 'to_BookSupplement/@UI.PresentationVariant',
      Label  : '{i18n>BookingSupplements}'
//                    ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplements.
    }],
    FieldGroup #GeneralInformation : { Data : [
      { Value : BookingID              },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      { Value : BookingDate,           },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : (to_Customer.CustomerID) },
//               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
      { Value : BookingDate,           },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : (BookingStatus.code),
//               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                             ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
        Criticality : (BookingStatus.code = #New ? 2 : (BookingStatus.code = #Booked ? 3 : 0)),
//                     ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                   ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                           ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
//                                                      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                                    ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                                                                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
       }
    ]},
    FieldGroup #Flight : { Data : [
      { Value : (to_Carrier.AirlineID) },
//               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
      { Value : ConnectionID           },
//              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      { Value : FlightDate             },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      { Value : FlightPrice            }
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    ]},
  };
  
  annotate TravelService.BookingSupplement with @UI : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
    Identification : [
      { Value : BookingSupplementID }
//              ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
    ],
    HeaderInfo : {
      TypeName       : '{i18n>BookingSupplement}',
//                            ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplement.
      TypeNamePlural : '{i18n>BookingSupplements}',
//                            ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplements.
      Title          : { Value : BookingSupplementID },
//                               ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
      Description    : { Value : BookingSupplementID }
//                               ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
    },
    PresentationVariant : {
      Text           : 'Default',
      Visualizations : ['@UI.LineItem'],
      SortOrder      : [{
        $Type      : 'Common.SortOrderType',
        Property   : BookingSupplementID,
//                   ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
        Descending : false
      }]
    },
    LineItem : [
      { Value : BookingSupplementID                                       },
//              ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
      { Value : (to_Supplement.SupplementID), Label : '{i18n>ProductID}'    },
//               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                             ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                                                           ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ProductID.
      { Value : Price,                        Label : '{i18n>ProductPrice}' }
//              ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                                                           ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ProductPrice.
    ],
  };
  
