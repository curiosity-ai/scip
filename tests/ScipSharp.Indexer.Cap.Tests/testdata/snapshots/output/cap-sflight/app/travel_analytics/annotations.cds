  using AnalyticsService as service from '../../srv/analytics-service';
//      ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                          ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    Aggregation.CustomAggregate #FlightPrice : 'Edm.Decimal',
    Aggregation.CustomAggregate #CurrencyCode_code : 'Edm.String',
    Common.SemanticKey : [ID],
//                        ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
  ) {
    ID                @ID : 'ID';
//  ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
    FlightPrice       @Aggregation.default: #SUM;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    CurrencyCode_code @Aggregation.default: #MAX;
//  ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
  };
  
  annotate service.Bookings with @Aggregation.ApplySupported : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    Transformations : [
      'aggregate',
      'topcount',
      'bottomcount',
      'identity',
      'concat',
      'groupby',
      'filter',
      'search'
    ],
    GroupableProperties  : [
      TravelID,
//    ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#TravelID.
      BookingID,
//    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      CombinedID,
//    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
      ConnectionID,
//    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      FlightDate,
//    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      CurrencyCode_code,
//    ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
      status,
//    ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      airline,
//    ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
    ],
    AggregatableProperties : [
      {Property : status      },
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      {Property : FlightPrice },
//                ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      {Property : ID          },
//                ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
    ],
  };
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    Analytics.AggregatedProperty #countBookings :
    {
      Name                 : 'countBookings',
      AggregationMethod    : 'countdistinct',
      AggregatableProperty : ID,
//                           ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
      @Common.Label        : '{i18n>Bookings}'
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
    },
    Analytics.AggregatedProperty #minPrice :
    {
      Name                 : 'minPrice',
      AggregationMethod    : 'min',
      AggregatableProperty : FlightPrice,
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @Common.Label        : '{i18n>MinPrice}'
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:MinPrice.
    },
    Analytics.AggregatedProperty #maxPrice :
    {
      Name                 : 'maxPrice',
      AggregationMethod    : 'max',
      AggregatableProperty : FlightPrice,
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @Common.Label        : '{i18n>MaxPrice}'
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:MaxPrice.
    },
    Analytics.AggregatedProperty #avgPrice :
    {
      Name                 : 'avgPrice',
      AggregationMethod    : 'average',
      AggregatableProperty : FlightPrice,
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @Common.Label        : '{i18n>AvgPrice}'
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AvgPrice.
    },
    // measure "sum of prices" is available by default (but name/label doesn't indicate summing -> ?)
    // Analytics.AggregatedProperty #sumPrice :
    //  {
    //   Name                 : 'sumPrice',
    //   AggregationMethod    : 'sum',
    //   AggregatableProperty : FlightPrice,
    //   @Common.Label        : '{i18n>TotalPrice}'
    // }
  );
  
  
  annotate service.Bookings with @UI.LineItem : [
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    {
      Value          : TravelID,
//                     ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#TravelID.
      @UI.Importance : #High,
      @HTML5.CssDefaults: {width:'8em'},
    }, {
      Value          : BookingID,
//                     ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      Label          : '{i18n>Booking}',
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
      @UI.Importance : #High,
      @HTML5.CssDefaults: {width:'8em'},
    }, {
      Value          : airline,
//                     ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      @UI.Importance : #High,
      @HTML5.CssDefaults: {width:'14em'},
    }, {
      Value          : ConnectionID,
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      @UI.Importance : #High,
      @HTML5.CssDefaults: {width:'8em'},
    }, {
      Value          : FlightDate,
//                     ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      @UI.Importance : #High,
    }, {
      Value          : FlightPrice,
//                     ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @UI.Importance : #High,
      @HTML5.CssDefaults: {width:'12em'},
    }, {
      Value          : status,
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      @UI.Importance : #High,
      @HTML5.CssDefaults: {width:'8em'},
    }
  ];
  
  
  annotate service.Bookings with @UI.Chart : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    Title               : '{i18n>Bookings}',
//                               ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
    ChartType           : #Column,
    DynamicMeasures : [
      '@Analytics.AggregatedProperty#minPrice',
      '@Analytics.AggregatedProperty#maxPrice',
      '@Analytics.AggregatedProperty#avgPrice'
    ],
    Dimensions          : [airline],
//                         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
    MeasureAttributes   : [{
      DynamicMeasure : '@Analytics.AggregatedProperty#minPrice',
      Role    : #Axis1
    }],
    DimensionAttributes : [{
      Dimension : airline,
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      Role      : #Category
    }],
  };
  annotate service.Bookings with @UI.PresentationVariant : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    GroupBy : [  // default grouping in table
      airline,
//    ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      status
//    ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
    ],
    Total : [    // default aggregation in table
      FlightPrice
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    ],
    Visualizations : [
      '@UI.Chart',
      '@UI.LineItem',
    ]
  };
  
  
  //
  // Visual Filters
  //
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    UI.PresentationVariant #pvAirline : {
      Visualizations : ['@UI.Chart#chartAirline']
    },
    UI.Chart #chartAirline : {
      ChartType           : #Bar,
      DynamicMeasures : [
        '@Analytics.AggregatedProperty#countBookings',
      ],
      Dimensions          : [airline],
//                           ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      MeasureAttributes   : [{
        DynamicMeasure : '@Analytics.AggregatedProperty#countBookings',
        Role      : #Axis1,
      }],
      DimensionAttributes : [{
        Dimension : airline,
//                  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
        Role      : #Category
      }],
    }
  ) {
    airline @(
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      Common.ValueList #vlAirline : {
        CollectionPath               : 'Bookings',
        PresentationVariantQualifier : 'pvAirline',
        Parameters                   : [{
          $Type             : 'Common.ValueListParameterInOut',
          LocalDataProperty : airline,
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
          ValueListProperty : 'airline'
        }]
      },
      Common.ValueList : {
        CollectionPath : 'Airline',
        Parameters : [{
          $Type             : 'Common.ValueListParameterInOut',
          LocalDataProperty : airline,
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
          ValueListProperty : 'AirlineID',
        }, {
            $Type : 'Common.ValueListParameterDisplayOnly',
            ValueListProperty : 'Name',
        }]
      }
    )
  };
  
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    UI.PresentationVariant #pvStatus : {
      Visualizations : ['@UI.Chart#chartStatus']
    },
    UI.Chart #chartStatus : {
      ChartType           : #Bar,
      DynamicMeasures : [
        '@Analytics.AggregatedProperty#countBookings',
      ],
      Dimensions          : [status],
//                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      MeasureAttributes   : [{
        DynamicMeasure : '@Analytics.AggregatedProperty#countBookings',
        Role      : #Axis1,
      }],
      DimensionAttributes : [{
        Dimension : status,
//                  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
        Role      : #Category
      }]
    }
  ) {
    status @(
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      Common.ValueList #vlStatus : {
        CollectionPath               : 'Bookings',
        PresentationVariantQualifier : 'pvStatus',
        Parameters                   : [{
          $Type             : 'Common.ValueListParameterInOut',
          LocalDataProperty : status,
//                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
          ValueListProperty : 'status'
        }]
      },
      Common.ValueList : {
        CollectionPath : 'BookingStatus',
        Parameters : [{
          $Type : 'Common.ValueListParameterInOut',
          LocalDataProperty : status,
//                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
          ValueListProperty : 'code',
        }]
      },
      //Common.ValueListWithFixedValues : true
    )
  };
  
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    UI.PresentationVariant #pvFlightDate : {
      SortOrder      : [{
        Property   : FlightDate,
//                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        Descending : true
      }],
      Visualizations : ['@UI.Chart#chartFlightDate']
    },
    UI.Chart #chartFlightDate            : {
      Title               : 'Bookings over FlightDate',
      ChartType           : #Line,
      DynamicMeasures : [
        '@Analytics.AggregatedProperty#countBookings',
      ],
      Dimensions          : [FlightDate],
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      MeasureAttributes   : [{
        DynamicMeasure : '@Analytics.AggregatedProperty#countBookings',
        Role      : #Axis1,
      }],
      DimensionAttributes : [{
        Dimension : FlightDate,
//                  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        Role      : #Category
      }]
    }
  ) {
    FlightDate @Common.ValueList #vlFlightDate : {
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      CollectionPath               : 'Bookings',
      PresentationVariantQualifier : 'pvFlightDate',
      Parameters                   : [{
        $Type             : 'Common.ValueListParameterInOut',
        LocalDataProperty : FlightDate,
//                          ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        ValueListProperty : 'FlightDate'
      }]
    };
  };
  
  
  
  //
  // KPI
  //
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    UI.KPI #myKPI1 : {
      DataPoint : {
        Value            : FlightPrice,
//                         ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
        Title            : 'TOT',
        Description      : '{i18n>Total Price}',
        CriticalityCalculation : {
          ImprovementDirection: #Maximize,
          AcceptanceRangeLowValue: 26000000,
          ToleranceRangeLowValue:  24000000,
          DeviationRangeLowValue:  22000000
        }
      },
      Detail : {
        DefaultPresentationVariant : {
          Visualizations : [
            '@UI.Chart#kpi1'
          ],
        },
      },
      SelectionVariant : {
        SelectOptions : [{
          PropertyName : FlightPrice,
//                       ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
          Ranges       : [{
            Sign   : #E,
            Option : #EQ,
            Low    : 0,
          }, ],
        }],
      }
    },
    UI.Chart #kpi1 : {
      ChartType         : #Line,
      Measures          : [FlightPrice],
//                         ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      Dimensions        : [FlightDate],
//                         ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      MeasureAttributes : [{
        Measure : FlightPrice,
//                ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
        Role    : #Axis1
      }],
      DimensionAttributes : [{
        Dimension : FlightDate,
//                  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        Role      : #Category
      }]
    },
  );
  
  
  
  //
  // Detail page
  //
  annotate service.Bookings with @UI : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    Identification : [
      { Value : CombinedID },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
    ],
    HeaderInfo : {
      TypeName       : '{i18n>Bookings}',
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      TypeNamePlural : '{i18n>Bookings}',
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      Title          : { Value : CombinedID },
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
      Description    : { Value : CombinedID }
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
    },
    Facets : [{
      $Type  : 'UI.CollectionFacet',
      Label  : '{i18n>BookingDetails}',
//                    ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingDetails.
      ID     : 'Booking',
      Facets : [{
        $Type  : 'UI.ReferenceFacet',
        ID     : 'TravelData',
        Target : '@UI.FieldGroup#TravelInformation',
        Label  : '{i18n>Travel}'
//                      ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travel.
      }, {
        $Type  : 'UI.ReferenceFacet',
        ID     : 'BookingData',
        Target : '@UI.FieldGroup#BookingInformation',
        Label  : '{i18n>Booking}'
//                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
      }, {
        $Type  : 'UI.ReferenceFacet',
        ID     : 'FlightData',
        Target : '@UI.FieldGroup#FlightInformation',
        Label  : '{i18n>Flight}'
//                      ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Flight.
      }]
    }],
    FieldGroup #TravelInformation : { Data : [
      { Value : to_Travel.TravelID,
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
        Label : '{i18n>TravelID}'            },
//                     ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelID.
      { Value : to_Travel.Description        },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
      { Value : to_Travel.to_Agency.Name,    },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
      { Value : to_Travel.CustomerName,      },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#CustomerName.
      { Value : to_Travel.TravelStatus.code,
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                     ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
        Label : '{i18n>Status}'              },    // why does the label not come from below?
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Status.
    ]},
    FieldGroup #BookingInformation : { Data : [
      { Value : BookingID,
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
        Label : '{i18n>BookingID}'        },
//                     ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingID.
      { Value : BookingDate               },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : FlightDate,               },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      { Value : FlightPrice               },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      { Value : status,
//              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
        Label : '{i18n>Status}'           },
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Status.
    ]},
    FieldGroup #FlightInformation : { Data : [
      { Value : airline,                  },
//              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      { Value : to_Carrier.AirlinePicURL, },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
      { Value : ConnectionID              },
//              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      // Java doesn't work with these association paths
      // { Value : to_Flight.PlaneType       },
      // { Value : to_Flight.to_Connection.DepartureAirport.AirportID,
      //   Label: '{i18n>DepartureAirport}'          },
      // { Value : to_Flight.to_Connection.DestinationAirport.AirportID,
      //   Label: '{i18n>ArrivalAirport}'            },
      // { Value : to_Flight.to_Connection.Distance, },
  
      // Workaround:
      { Value : PlaneType       },
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#PlaneType.
      { Value : DepAirport,     },
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepAirport.
      { Value : DestAirport     },
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestAirport.
      { Value : Distance,       },
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#Distance.
    ]},
  };
  
  // determines the order of visual filters
  annotate service.Bookings with @UI.SelectionFields : [
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
    FlightDate,
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
    status,
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
    airline
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
  ];
  
