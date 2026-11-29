@EndUserText.label: 'Flights (custom entity)'
@ObjectModel.query.implementedBy: 'ABAP:ZCL_RAP_FLIGHT_QUERY'
define custom entity ZCE_RAP_Flights
{
  key CarrierID  : /dmo/carrier_id;
  key ConnectionID : abap.numc(4);
      Price      : abap.curr(16,2);
      _Travel    : association to ZI_RAP_Travel on _Travel.TravelID = $projection.CarrierID;
}
