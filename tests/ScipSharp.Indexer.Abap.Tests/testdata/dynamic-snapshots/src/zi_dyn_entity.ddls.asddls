*⌄ enclosing_range_start scip-abap abap dynamic . ZI_DYN_ENTITY#
 @EndUserText.label: 'Dynamic entity'
 define view entity ZI_DYN_ENTITY
*                   ^^^^^^^^^^^^^ definition scip-abap abap dynamic . ZI_DYN_ENTITY#
*                                 kind Struct
*                                 display_name ZI_DYN_ENTITY
*                                 documentation
*                                 > ```cds
*                                 > define view entity ZI_DYN_ENTITY
*                                 > ```
*                                 documentation
*                                 > Dynamic entity
   as select from zdyn_table
*                 ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
 {
   key field1 as Field1,
*      ^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#FIELD1.
*                ^^^^^^ definition scip-abap abap dynamic . ZI_DYN_ENTITY#FIELD1.
*                       kind Field
*                       display_name Field1
*                       documentation
*                       > ```cds
*                       > key field1 as Field1
*                       > ```
*                       documentation
*                       > Type: i
*                       relationship scip-abap abap dynamic . ZDYN_TABLE#FIELD1. reference
       field2 as Field2
*      ^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#FIELD2.
*                ^^^^^^ definition scip-abap abap dynamic . ZI_DYN_ENTITY#FIELD2.
*                       kind Field
*                       display_name Field2
*                       documentation
*                       > ```cds
*                       > field2 as Field2
*                       > ```
*                       documentation
*                       > Type: string
*                       relationship scip-abap abap dynamic . ZDYN_TABLE#FIELD2. reference
 }
*⌃ enclosing_range_end scip-abap abap dynamic . ZI_DYN_ENTITY#
 
