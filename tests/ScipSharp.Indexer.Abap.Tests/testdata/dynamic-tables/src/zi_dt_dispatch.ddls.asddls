@EndUserText.label: 'Dispatch'
define view entity ZI_DT_DISPATCH
  as select from zdispatch
{
  key event         as Event,
      handler_class as HandlerClass
}
