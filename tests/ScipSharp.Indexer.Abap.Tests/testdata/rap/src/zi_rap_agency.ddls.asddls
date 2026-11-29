@AbapCatalog.sqlViewName: 'ZIRAPAGENCYV'
@EndUserText.label: 'Agency'
define view ZI_RAP_Agency
  as select from zrap_aagency
{
  key agency_id as AgencyID,
      name      as Name,
      country
}
where country <> ''
