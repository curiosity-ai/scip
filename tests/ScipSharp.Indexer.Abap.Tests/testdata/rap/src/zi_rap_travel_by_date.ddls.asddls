@EndUserText.label: 'Travels on a date'
define view entity ZI_RAP_Travel_By_Date
  with parameters
    p_date : abap.dats
  as select from ZI_RAP_Travel as t
{
  key t.TravelID,
      t.BeginDate,
      t._Agency.Name as AgencyName,
      $parameters.p_date as KeyDate
}
where t.BeginDate <= $parameters.p_date
  and t.EndDate   >= $parameters.p_date
