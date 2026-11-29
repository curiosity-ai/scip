@EndUserText.label: 'Booking'
define view entity ZI_RAP_Booking
  as select from zrap_abooking
  association to parent ZI_RAP_Travel as _Travel on $projection.TravelID = _Travel.TravelID
{
  key travel_id as TravelID,
  key booking_id as BookingID,
      booking_date as BookingDate,
      carrier_id as CarrierID,
      @Semantics.amount.currencyCode: 'CurrencyCode'
      flight_price as FlightPrice,
      currency_code as CurrencyCode,
      _Travel
}
