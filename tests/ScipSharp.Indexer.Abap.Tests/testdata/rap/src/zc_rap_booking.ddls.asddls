@EndUserText.label: 'Booking projection'
define view entity ZC_RAP_Booking
  as projection on ZI_RAP_Booking
{
  key TravelID,
  key BookingID,
      BookingDate,
      CarrierID,
      FlightPrice,
      CurrencyCode,
      _Travel : redirected to parent ZC_RAP_Travel
}
