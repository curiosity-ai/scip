@AccessControl.authorizationCheck: #CHECK
@EndUserText.label: 'Travel'
define root view entity ZI_RAP_Travel
  as select from zrap_atravel as Travel
  composition [0..*] of ZI_RAP_Booking as _Booking
  association [0..1] to ZI_RAP_Agency as _Agency on $projection.AgencyID = _Agency.AgencyID
  association [0..1] to I_Currency as _Currency on $projection.CurrencyCode = _Currency.Currency
{
  key travel_id as TravelID,
      agency_id as AgencyID,
      customer_id as CustomerID,
      begin_date as BeginDate,
      end_date as EndDate,
      @Semantics.amount.currencyCode: 'CurrencyCode'
      total_price as TotalPrice,
      currency_code as CurrencyCode,
      @EndUserText.label: 'Travel description'
      description as Description,
      overall_status as OverallStatus,
      @Semantics.systemDateTime.localInstanceLastChangedAt: true
      Travel.last_changed_at as LastChangedAt,
      case overall_status when 'A' then 3 when 'X' then 1 else 2 end as StatusCriticality,
      /* associations */
      _Booking,
      _Agency,
      _Currency
}
