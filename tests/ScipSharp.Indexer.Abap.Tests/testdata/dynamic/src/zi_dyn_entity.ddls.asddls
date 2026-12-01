@EndUserText.label: 'Dynamic entity'
define view entity ZI_DYN_ENTITY
  as select from zdyn_table
{
  key field1 as Field1,
      field2 as Field2
}
