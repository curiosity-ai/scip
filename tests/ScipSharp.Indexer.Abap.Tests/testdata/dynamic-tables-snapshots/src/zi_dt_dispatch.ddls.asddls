*⌄ enclosing_range_start scip-abap abap dynamic-tables . ZI_DT_DISPATCH#
 @EndUserText.label: 'Dispatch'
 define view entity ZI_DT_DISPATCH
*                   ^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZI_DT_DISPATCH#
*                                  kind Struct
*                                  display_name ZI_DT_DISPATCH
*                                  documentation
*                                  > ```cds
*                                  > define view entity ZI_DT_DISPATCH
*                                  > ```
*                                  documentation
*                                  > Dispatch
   as select from zdispatch
*                 ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
 {
   key event         as Event,
*      ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                       ^^^^^ definition scip-abap abap dynamic-tables . ZI_DT_DISPATCH#EVENT.
*                             kind Field
*                             display_name Event
*                             documentation
*                             > ```cds
*                             > key event as Event
*                             > ```
*                             documentation
*                             > Type: c LENGTH 30
*                             relationship scip-abap abap dynamic-tables . ZDISPATCH#EVENT. reference
       handler_class as HandlerClass
*      ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                       ^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZI_DT_DISPATCH#HANDLERCLASS.
*                                    kind Field
*                                    display_name HandlerClass
*                                    documentation
*                                    > ```cds
*                                    > handler_class as HandlerClass
*                                    > ```
*                                    documentation
*                                    > Type: c LENGTH 30
*                                    relationship scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS. reference
 }
*⌃ enclosing_range_end scip-abap abap dynamic-tables . ZI_DT_DISPATCH#
 
