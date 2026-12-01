  using AnalyticsService as service from '../../srv/analytics-service';
//      ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                          ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#FlightPrice`.
    Aggregation.CustomAggregate #FlightPrice : 'Edm.Decimal',
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . CustomAggregate.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#FlightPrice`.
//                              kind Property
//                              display_name @CustomAggregate#FlightPrice
//                              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                              documentation
//                              > Annotation `@Org.OData.Aggregation.V1.CustomAggregate#FlightPrice`
//                              relationship scip-odata odata AnalyticsService . Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#FlightPrice`. reference
//                              relationship scip-odata odata Org.OData.Aggregation.V1 . CustomAggregate. reference
//                                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#FlightPrice`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#CurrencyCode_code`.
    Aggregation.CustomAggregate #CurrencyCode_code : 'Edm.String',
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . CustomAggregate.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#CurrencyCode_code`.
//                              kind Property
//                              display_name @CustomAggregate#CurrencyCode_code
//                              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                              documentation
//                              > Annotation `@Org.OData.Aggregation.V1.CustomAggregate#CurrencyCode_code`
//                              relationship scip-odata odata AnalyticsService . Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#CurrencyCode_code`. reference
//                              relationship scip-odata odata Org.OData.Aggregation.V1 . CustomAggregate. reference
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.CustomAggregate#CurrencyCode_code`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Common.SemanticKey : [ID],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                     kind Property
//                     display_name @SemanticKey
//                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                     relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.Common.v1.SemanticKey`. reference
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                        ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Common.v1.SemanticKey`.
  ) {
    ID                @ID : 'ID';
//  ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
    FlightPrice       @Aggregation.default: #SUM;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    CurrencyCode_code @Aggregation.default: #MAX;
//  ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CurrencyCode_code.
  };
  
//                               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.ApplySupported`.
  annotate service.Bookings with @Aggregation.ApplySupported : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . ApplySupported.
//                                ^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.ApplySupported`.
//                                                           kind Property
//                                                           display_name @ApplySupported
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                           documentation
//                                                           > Annotation `@Org.OData.Aggregation.V1.ApplySupported`
//                                                           relationship scip-odata odata AnalyticsService . Bookings#`@Org.OData.Aggregation.V1.ApplySupported`. reference
//                                                           relationship scip-odata odata Org.OData.Aggregation.V1 . ApplySupported. reference
    Transformations : [
//  ^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . ApplySupportedType#Transformations.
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
//  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . ApplySupportedType#GroupableProperties.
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
//  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . ApplySupportedType#AggregatableProperties.
      {Property : status      },
//     ^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . AggregatablePropertyType#Property.
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      {Property : FlightPrice },
//     ^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . AggregatablePropertyType#Property.
//                ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      {Property : ID          },
//     ^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . AggregatablePropertyType#Property.
//                ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
    ],
  };
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@Org.OData.Aggregation.V1.ApplySupported`.
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
    Analytics.AggregatedProperty #countBookings :
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//                               kind Property
//                               display_name @AggregatedProperty#countBookings
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`
//                               relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`. reference
//                               relationship scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty. reference
    {
      Name                 : 'countBookings',
//    ^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#Name.
      AggregationMethod    : 'countdistinct',
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregationMethod.
      AggregatableProperty : ID,
//    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregatableProperty.
//                           ^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#ID.
      @Common.Label        : '{i18n>Bookings}'
//     ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`.
    Analytics.AggregatedProperty #minPrice :
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`.
//                               kind Property
//                               display_name @AggregatedProperty#minPrice
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`
//                               relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`. reference
//                               relationship scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty. reference
    {
      Name                 : 'minPrice',
//    ^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#Name.
      AggregationMethod    : 'min',
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregationMethod.
      AggregatableProperty : FlightPrice,
//    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregatableProperty.
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @Common.Label        : '{i18n>MinPrice}'
//     ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:MinPrice.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#maxPrice`.
    Analytics.AggregatedProperty #maxPrice :
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#maxPrice`.
//                               kind Property
//                               display_name @AggregatedProperty#maxPrice
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Analytics.v1.AggregatedProperty#maxPrice`
//                               relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#maxPrice`. reference
//                               relationship scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty. reference
    {
      Name                 : 'maxPrice',
//    ^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#Name.
      AggregationMethod    : 'max',
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregationMethod.
      AggregatableProperty : FlightPrice,
//    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregatableProperty.
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @Common.Label        : '{i18n>MaxPrice}'
//     ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:MaxPrice.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#maxPrice`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#avgPrice`.
    Analytics.AggregatedProperty #avgPrice :
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#avgPrice`.
//                               kind Property
//                               display_name @AggregatedProperty#avgPrice
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Analytics.v1.AggregatedProperty#avgPrice`
//                               relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#avgPrice`. reference
//                               relationship scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty. reference
    {
      Name                 : 'avgPrice',
//    ^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#Name.
      AggregationMethod    : 'average',
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregationMethod.
      AggregatableProperty : FlightPrice,
//    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedPropertyType#AggregatableProperty.
//                           ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @Common.Label        : '{i18n>AvgPrice}'
//     ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AvgPrice.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#avgPrice`.
    // measure "sum of prices" is available by default (but name/label doesn't indicate summing -> ?)
    // Analytics.AggregatedProperty #sumPrice :
    //  {
    //   Name                 : 'sumPrice',
    //   AggregationMethod    : 'sum',
    //   AggregatableProperty : FlightPrice,
    //   @Common.Label        : '{i18n>TotalPrice}'
    // }
  );
  
  
//                               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.LineItem`.
  annotate service.Bookings with @UI.LineItem : [
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//                                ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.LineItem`.
//                                            kind Property
//                                            display_name @LineItem
//                                            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                            documentation
//                                            > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//                                            relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//                                            relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
    {
      Value          : TravelID,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#TravelID.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      @HTML5.CssDefaults: {width:'8em'},
//     ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
    }, {
      Value          : BookingID,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
      Label          : '{i18n>Booking}',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      @HTML5.CssDefaults: {width:'8em'},
//     ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
    }, {
      Value          : airline,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      @HTML5.CssDefaults: {width:'14em'},
//     ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
    }, {
      Value          : ConnectionID,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      @HTML5.CssDefaults: {width:'8em'},
//     ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
    }, {
      Value          : FlightDate,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
    }, {
      Value          : FlightPrice,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      @HTML5.CssDefaults: {width:'12em'},
//     ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
    }, {
      Value          : status,
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      @UI.Importance : #High,
//     ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Importance.
//                      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImportanceType#High.
      @HTML5.CssDefaults: {width:'8em'},
//     ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaults.
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.HTML5.v1 . CssDefaultsType#width.
    }
  ];
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.LineItem`.
  
  
//                               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart`.
  annotate service.Bookings with @UI.Chart : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
//                                ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart`.
//                                         kind Property
//                                         display_name @Chart
//                                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                         documentation
//                                         > Annotation `@com.sap.vocabularies.UI.v1.Chart`
//                                         relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Chart`. reference
//                                         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Chart. reference
    Title               : '{i18n>Bookings}',
//  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Title.
//                               ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
    ChartType           : #Column,
//  ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#ChartType.
//                         ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartType#Column.
    DynamicMeasures : [
//  ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DynamicMeasures.
      '@Analytics.AggregatedProperty#minPrice',
//     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`.
//      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
      '@Analytics.AggregatedProperty#maxPrice',
//     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#maxPrice`.
//      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
      '@Analytics.AggregatedProperty#avgPrice'
//     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#avgPrice`.
//      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
    ],
    Dimensions          : [airline],
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Dimensions.
//                         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
    MeasureAttributes   : [{
//  ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#MeasureAttributes.
      DynamicMeasure : '@Analytics.AggregatedProperty#minPrice',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#DynamicMeasure.
//                      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#minPrice`.
//                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
      Role    : #Axis1
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#Role.
//               ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureRoleType#Axis1.
    }],
    DimensionAttributes : [{
//  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DimensionAttributes.
      Dimension : airline,
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Dimension.
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      Role      : #Category
//    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Role.
//                 ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionRoleType#Category.
    }],
  };
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart`.
//                               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
  annotate service.Bookings with @UI.PresentationVariant : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//                                ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
//                                                       kind Property
//                                                       display_name @PresentationVariant
//                                                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                       documentation
//                                                       > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant`
//                                                       relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant`. reference
//                                                       relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
    GroupBy : [  // default grouping in table
//  ^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#GroupBy.
      airline,
//    ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      status
//    ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
    ],
    Total : [    // default aggregation in table
//  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Total.
      FlightPrice
//    ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    ],
    Visualizations : [
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
      '@UI.Chart',
//     ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart`.
//      ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
      '@UI.LineItem',
//     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.LineItem`.
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
    ]
  };
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant`.
  
  
  //
  // Visual Filters
  //
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvAirline`.
    UI.PresentationVariant #pvAirline : {
//  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//  ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvAirline`.
//                         kind Property
//                         display_name @PresentationVariant#pvAirline
//                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                         documentation
//                         > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant#pvAirline`
//                         relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvAirline`. reference
//                         relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      Visualizations : ['@UI.Chart#chartAirline']
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
//                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartAirline`.
//                        ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvAirline`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartAirline`.
    UI.Chart #chartAirline : {
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartAirline`.
//           kind Property
//           display_name @Chart#chartAirline
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.Chart#chartAirline`
//           relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartAirline`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Chart. reference
      ChartType           : #Bar,
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#ChartType.
//                           ^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartType#Bar.
      DynamicMeasures : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DynamicMeasures.
        '@Analytics.AggregatedProperty#countBookings',
//       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
      ],
      Dimensions          : [airline],
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Dimensions.
//                           ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      MeasureAttributes   : [{
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#MeasureAttributes.
        DynamicMeasure : '@Analytics.AggregatedProperty#countBookings',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#DynamicMeasure.
//                        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
        Role      : #Axis1,
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#Role.
//                   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureRoleType#Axis1.
      }],
      DimensionAttributes : [{
//    ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DimensionAttributes.
        Dimension : airline,
//      ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Dimension.
//                  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
        Role      : #Category
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Role.
//                   ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionRoleType#Category.
      }],
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartAirline`.
  ) {
    airline @(
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList#vlAirline`.
      Common.ValueList #vlAirline : {
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//    ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList#vlAirline`.
//                     kind Property
//                     display_name @ValueList#vlAirline
//                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.ValueList#vlAirline`
//                     relationship scip-odata odata AnalyticsService . Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList#vlAirline`. reference
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
        CollectionPath               : 'Bookings',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
        PresentationVariantQualifier : 'pvAirline',
//      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#PresentationVariantQualifier.
        Parameters                   : [{
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
          $Type             : 'Common.ValueListParameterInOut',
//                             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
          LocalDataProperty : airline,
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
          ValueListProperty : 'airline'
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        }]
      },
//    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList#vlAirline`.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList`.
      Common.ValueList : {
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//    ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList`.
//                     kind Property
//                     display_name @ValueList
//                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                     relationship scip-odata odata AnalyticsService . Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList`. reference
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
        CollectionPath : 'Airline',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
        Parameters : [{
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
          $Type             : 'Common.ValueListParameterInOut',
//                             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
          LocalDataProperty : airline,
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
          ValueListProperty : 'AirlineID',
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        }, {
            $Type : 'Common.ValueListParameterDisplayOnly',
//                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
            ValueListProperty : 'Name',
//          ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
        }]
      }
//    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.`@com.sap.vocabularies.Common.v1.ValueList`.
    )
  };
  
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvStatus`.
    UI.PresentationVariant #pvStatus : {
//  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//  ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvStatus`.
//                         kind Property
//                         display_name @PresentationVariant#pvStatus
//                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                         documentation
//                         > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant#pvStatus`
//                         relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvStatus`. reference
//                         relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      Visualizations : ['@UI.Chart#chartStatus']
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
//                       ^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartStatus`.
//                        ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvStatus`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartStatus`.
    UI.Chart #chartStatus : {
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartStatus`.
//           kind Property
//           display_name @Chart#chartStatus
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.Chart#chartStatus`
//           relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartStatus`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Chart. reference
      ChartType           : #Bar,
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#ChartType.
//                           ^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartType#Bar.
      DynamicMeasures : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DynamicMeasures.
        '@Analytics.AggregatedProperty#countBookings',
//       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
      ],
      Dimensions          : [status],
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Dimensions.
//                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
      MeasureAttributes   : [{
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#MeasureAttributes.
        DynamicMeasure : '@Analytics.AggregatedProperty#countBookings',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#DynamicMeasure.
//                        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
        Role      : #Axis1,
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#Role.
//                   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureRoleType#Axis1.
      }],
      DimensionAttributes : [{
//    ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DimensionAttributes.
        Dimension : status,
//      ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Dimension.
//                  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
        Role      : #Category
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Role.
//                   ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionRoleType#Category.
      }]
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartStatus`.
  ) {
    status @(
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList#vlStatus`.
      Common.ValueList #vlStatus : {
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//    ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList#vlStatus`.
//                     kind Property
//                     display_name @ValueList#vlStatus
//                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.ValueList#vlStatus`
//                     relationship scip-odata odata AnalyticsService . Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList#vlStatus`. reference
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
        CollectionPath               : 'Bookings',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
        PresentationVariantQualifier : 'pvStatus',
//      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#PresentationVariantQualifier.
        Parameters                   : [{
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
          $Type             : 'Common.ValueListParameterInOut',
//                             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
          LocalDataProperty : status,
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
          ValueListProperty : 'status'
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        }]
      },
//    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList#vlStatus`.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList`.
      Common.ValueList : {
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//    ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList`.
//                     kind Property
//                     display_name @ValueList
//                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                     relationship scip-odata odata AnalyticsService . Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList`. reference
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
        CollectionPath : 'BookingStatus',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
        Parameters : [{
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
          $Type : 'Common.ValueListParameterInOut',
//                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
          LocalDataProperty : status,
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
          ValueListProperty : 'code',
//        ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
        }]
      },
//    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.`@com.sap.vocabularies.Common.v1.ValueList`.
      //Common.ValueListWithFixedValues : true
    )
  };
  
  
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvFlightDate`.
    UI.PresentationVariant #pvFlightDate : {
//  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//  ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvFlightDate`.
//                         kind Property
//                         display_name @PresentationVariant#pvFlightDate
//                         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                         documentation
//                         > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant#pvFlightDate`
//                         relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvFlightDate`. reference
//                         relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
      SortOrder      : [{
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#SortOrder.
        Property   : FlightDate,
//      ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Property.
//                   ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        Descending : true
//      ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SortOrderType#Descending.
      }],
      Visualizations : ['@UI.Chart#chartFlightDate']
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
//                       ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartFlightDate`.
//                        ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.PresentationVariant#pvFlightDate`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartFlightDate`.
    UI.Chart #chartFlightDate            : {
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartFlightDate`.
//           kind Property
//           display_name @Chart#chartFlightDate
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.Chart#chartFlightDate`
//           relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartFlightDate`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Chart. reference
      Title               : 'Bookings over FlightDate',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Title.
      ChartType           : #Line,
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#ChartType.
//                           ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartType#Line.
      DynamicMeasures : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DynamicMeasures.
        '@Analytics.AggregatedProperty#countBookings',
//       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
      ],
      Dimensions          : [FlightDate],
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Dimensions.
//                           ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      MeasureAttributes   : [{
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#MeasureAttributes.
        DynamicMeasure : '@Analytics.AggregatedProperty#countBookings',
//      ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#DynamicMeasure.
//                        ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.Analytics.v1.AggregatedProperty#countBookings`.
//                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Analytics.v1 . AggregatedProperty.
        Role      : #Axis1,
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#Role.
//                   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureRoleType#Axis1.
      }],
      DimensionAttributes : [{
//    ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DimensionAttributes.
        Dimension : FlightDate,
//      ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Dimension.
//                  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        Role      : #Category
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Role.
//                   ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionRoleType#Category.
      }]
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#chartFlightDate`.
  ) {
//             ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.ValueList#vlFlightDate`.
    FlightDate @Common.ValueList #vlFlightDate : {
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//              ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//              ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.ValueList#vlFlightDate`.
//                               kind Property
//                               display_name @ValueList#vlFlightDate
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Common.v1.ValueList#vlFlightDate`
//                               relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
      CollectionPath               : 'Bookings',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
      PresentationVariantQualifier : 'pvFlightDate',
//    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#PresentationVariantQualifier.
      Parameters                   : [{
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
        $Type             : 'Common.ValueListParameterInOut',
//                           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
        LocalDataProperty : FlightDate,
//      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                          ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        ValueListProperty : 'FlightDate'
//      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
      }]
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.ValueList#vlFlightDate`.
  };
  
  
  
  //
  // KPI
  //
  annotate service.Bookings with @(
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.KPI#myKPI1`.
    UI.KPI #myKPI1 : {
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . KPI.
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.KPI#myKPI1`.
//         kind Property
//         display_name @KPI#myKPI1
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.KPI#myKPI1`
//         relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.KPI#myKPI1`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . KPI. reference
      DataPoint : {
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . KPIType#DataPoint.
        Value            : FlightPrice,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataPointType#Value.
//                         ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
        Title            : 'TOT',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataPointType#Title.
        Description      : '{i18n>Total Price}',
//      ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataPointType#Description.
        CriticalityCalculation : {
//      ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataPointType#CriticalityCalculation.
          ImprovementDirection: #Maximize,
//        ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CriticalityCalculationType#ImprovementDirection.
//                               ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ImprovementDirectionType#Maximize.
          AcceptanceRangeLowValue: 26000000,
//        ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CriticalityCalculationType#AcceptanceRangeLowValue.
          ToleranceRangeLowValue:  24000000,
//        ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CriticalityCalculationType#ToleranceRangeLowValue.
          DeviationRangeLowValue:  22000000
//        ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CriticalityCalculationType#DeviationRangeLowValue.
        }
      },
      Detail : {
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . KPIType#Detail.
        DefaultPresentationVariant : {
//      ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . KPIDetailType#DefaultPresentationVariant.
          Visualizations : [
//        ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#Visualizations.
            '@UI.Chart#kpi1'
//           ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#kpi1`.
//            ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
          ],
        },
      },
      SelectionVariant : {
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . KPIType#SelectionVariant.
        SelectOptions : [{
//      ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionVariantType#SelectOptions.
          PropertyName : FlightPrice,
//        ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectOptionType#PropertyName.
//                       ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
          Ranges       : [{
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectOptionType#Ranges.
            Sign   : #E,
//          ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionRangeType#Sign.
//                    ^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionRangeSignType#E.
            Option : #EQ,
//          ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionRangeType#Option.
//                    ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionRangeOptionType#EQ.
            Low    : 0,
//          ^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionRangeType#Low.
          }, ],
        }],
      }
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.KPI#myKPI1`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#kpi1`.
    UI.Chart #kpi1 : {
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Chart.
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#kpi1`.
//           kind Property
//           display_name @Chart#kpi1
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.Chart#kpi1`
//           relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Chart#kpi1`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Chart. reference
      ChartType         : #Line,
//    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#ChartType.
//                         ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartType#Line.
      Measures          : [FlightPrice],
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Measures.
//                         ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      Dimensions        : [FlightDate],
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#Dimensions.
//                         ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      MeasureAttributes : [{
//    ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#MeasureAttributes.
        Measure : FlightPrice,
//      ^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#Measure.
//                ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
        Role    : #Axis1
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureAttributeType#Role.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartMeasureRoleType#Axis1.
      }],
      DimensionAttributes : [{
//    ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDefinitionType#DimensionAttributes.
        Dimension : FlightDate,
//      ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Dimension.
//                  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
        Role      : #Category
//      ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionAttributeType#Role.
//                   ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ChartDimensionRoleType#Category.
      }]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Chart#kpi1`.
  );
  
  
  
  //
  // Detail page
  //
  annotate service.Bookings with @UI : {
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification : [
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Identification`. reference
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
      { Value : CombinedID },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Bookings}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      TypeNamePlural : '{i18n>Bookings}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Bookings.
      Title          : { Value : CombinedID },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
      Description    : { Value : CombinedID }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#CombinedID.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets : [{
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.Facets`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      $Type  : 'UI.CollectionFacet',
//              ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#
      Label  : '{i18n>BookingDetails}',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Label.
//                    ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingDetails.
      ID     : 'Booking',
//    ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#ID.
      Facets : [{
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CollectionFacet#Facets.
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        ID     : 'TravelData',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Target : '@UI.FieldGroup#TravelInformation',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelInformation`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
        Label  : '{i18n>Travel}'
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                      ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travel.
      }, {
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        ID     : 'BookingData',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Target : '@UI.FieldGroup#BookingInformation',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#BookingInformation`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
        Label  : '{i18n>Booking}'
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
      }, {
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        ID     : 'FlightData',
//      ^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#ID.
        Target : '@UI.FieldGroup#FlightInformation',
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#FlightInformation`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
        Label  : '{i18n>Flight}'
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                      ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Flight.
      }]
    }],
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelInformation`.
    FieldGroup #TravelInformation : { Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelInformation`.
//             kind Property
//             display_name @FieldGroup#TravelInformation
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#TravelInformation`
//             relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelInformation`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                                    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value : to_Travel.TravelID,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
        Label : '{i18n>TravelID}'            },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelID.
      { Value : to_Travel.Description        },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
      { Value : to_Travel.to_Agency.Name,    },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
      { Value : to_Travel.CustomerName,      },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Travels#CustomerName.
      { Value : to_Travel.TravelStatus.code,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                     ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
        Label : '{i18n>Status}'              },    // why does the label not come from below?
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Status.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#TravelInformation`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#BookingInformation`.
    FieldGroup #BookingInformation : { Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#BookingInformation`.
//             kind Property
//             display_name @FieldGroup#BookingInformation
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#BookingInformation`
//             relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#BookingInformation`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                                     ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value : BookingID,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
        Label : '{i18n>BookingID}'        },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingID.
      { Value : BookingDate               },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
      { Value : FlightDate,               },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
      { Value : FlightPrice               },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
      { Value : status,
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
        Label : '{i18n>Status}'           },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Status.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#BookingInformation`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#FlightInformation`.
    FieldGroup #FlightInformation : { Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#FlightInformation`.
//             kind Property
//             display_name @FieldGroup#FlightInformation
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#FlightInformation`
//             relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#FlightInformation`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                                    ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value : airline,                  },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
      { Value : to_Carrier.AirlinePicURL, },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
      { Value : ConnectionID              },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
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
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#PlaneType.
      { Value : DepAirport,     },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DepAirport.
      { Value : DestAirport     },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#DestAirport.
      { Value : Distance,       },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#Distance.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.FieldGroup#FlightInformation`.
  };
  
  // determines the order of visual filters
//                               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.SelectionFields`.
  annotate service.Bookings with @UI.SelectionFields : [
//         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/
//                 ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//                                ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                                                   kind Property
//                                                   display_name @SelectionFields
//                                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#
//                                                   documentation
//                                                   > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                                                   relationship scip-odata odata AnalyticsService . Bookings#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                                                   relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
    FlightDate,
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
    status,
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#status.
    airline
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#airline.
  ];
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 AnalyticsService/Bookings#`@com.sap.vocabularies.UI.v1.SelectionFields`.
  
