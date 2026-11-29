@EndUserText.label: 'Travel projection'
@Metadata.allowExtensions: true
@ObjectModel.semanticKey: ['TravelID']
define root view entity ZC_RAP_Travel
  provider contract transactional_query
  as projection on ZI_RAP_Travel
{
  key TravelID,
      @ObjectModel.text.element: ['AgencyName']
      @Consumption.valueHelpDefinition: [{ entity: { name: 'ZI_RAP_Agency', element: 'AgencyID' } }]
      AgencyID,
      _Agency.Name as AgencyName,
      CustomerID,
      BeginDate,
      EndDate,
      TotalPrice,
      CurrencyCode,
      Description,
      OverallStatus,
      LastChangedAt,
      _Booking : redirected to composition child ZC_RAP_Booking,
      _Agency
}
