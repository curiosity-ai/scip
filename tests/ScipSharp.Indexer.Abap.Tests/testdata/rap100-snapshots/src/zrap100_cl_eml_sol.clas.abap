 CLASS zrap100_cl_eml_SOL DEFINITION
*      ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#
*                         kind Class
*                         display_name zrap100_cl_eml_SOL
*                         documentation
*                         > ```abap
*                         > CLASS zrap100_cl_eml_SOL DEFINITION PUBLIC FINAL CREATE PUBLIC .
*                         > ```
*                         relationship scip-abap abap . . IF_OO_ADT_CLASSRUN# implementation reference
   PUBLIC
   FINAL
   CREATE PUBLIC .
 
   PUBLIC SECTION.
     INTERFACES if_oo_adt_classrun.
*               ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN#
 
   PROTECTED SECTION.
   PRIVATE SECTION.
     CONSTANTS:
       is_draft  TYPE if_abap_behv=>t_xflag VALUE if_abap_behv=>mk-on,  "draft: '01'
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#IS_DRAFT.
*               kind Constant
*               display_name is_draft
*               documentation
*               > ```abap
*               > CONSTANTS is_draft TYPE if_abap_behv=>t_xflag VALUE if_abap_behv=>mk-on,
*               > ```
*                     ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                 ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       is_active TYPE if_abap_behv=>t_xflag VALUE if_abap_behv=>mk-off. "active: '00'
*      ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#IS_ACTIVE.
*                kind Constant
*                display_name is_active
*                documentation
*                > ```abap
*                > CONSTANTS is_active TYPE if_abap_behv=>t_xflag VALUE if_abap_behv=>mk-off.
*                > ```
*                     ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                 ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
 
     CLASS-DATA:
       travel_id      TYPE /dmo/travel_id,        "travel id
*      ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
*                kind StaticField
*                display_name travel_id
*                documentation
*                > ```abap
*                > CLASS-DATA travel_id TYPE /dmo/travel_id,
*                > ```
*                          ^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/TRAVEL_ID`#
       instance_state TYPE if_abap_behv=>t_xflag, "instance state (draft or active)
*      ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
*                     kind StaticField
*                     display_name instance_state
*                     documentation
*                     > ```abap
*                     > CLASS-DATA instance_state TYPE if_abap_behv=>t_xflag,
*                     > ```
*                          ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       console_output TYPE REF TO if_oo_adt_classrun_out.
*      ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                     kind StaticField
*                     display_name console_output
*                     documentation
*                     > ```abap
*                     > CLASS-DATA console_output TYPE REF TO if_oo_adt_classrun_out.
*                     > ```
*                                 ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#
 
     METHODS:
       read_travel,
*      ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#READ_TRAVEL().
*                  kind Method
*                  display_name read_travel
*                  documentation
*                  > ```abap
*                  > METHODS read_travel,
*                  > ```
       update_travel,
*      ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#UPDATE_TRAVEL().
*                    kind Method
*                    display_name update_travel
*                    documentation
*                    > ```abap
*                    > METHODS update_travel,
*                    > ```
       create_travel,
*      ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CREATE_TRAVEL().
*                    kind Method
*                    display_name create_travel
*                    documentation
*                    > ```abap
*                    > METHODS create_travel,
*                    > ```
       delete_travel,
*      ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DELETE_TRAVEL().
*                    kind Method
*                    display_name delete_travel
*                    documentation
*                    > ```abap
*                    > METHODS delete_travel,
*                    > ```
       activate_travel_draft,
*      ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#ACTIVATE_TRAVEL_DRAFT().
*                            kind Method
*                            display_name activate_travel_draft
*                            documentation
*                            > ```abap
*                            > METHODS activate_travel_draft,
*                            > ```
       discard_travel_draft.
*      ^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DISCARD_TRAVEL_DRAFT().
*                           kind Method
*                           display_name discard_travel_draft
*                           documentation
*                           > ```abap
*                           > METHODS discard_travel_draft.
*                           > ```
 
 ENDCLASS.
 
 
 CLASS zrap100_cl_eml_SOL IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#`IF_OO_ADT_CLASSRUN~MAIN`().
   METHOD if_oo_adt_classrun~main.
*                            ^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#`IF_OO_ADT_CLASSRUN~MAIN`().
*                                 kind Method
*                                 display_name if_oo_adt_classrun~main
*                                 relationship scip-abap abap . . IF_OO_ADT_CLASSRUN#MAIN(). implementation reference
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " [Legende for operation execution]
     "  READ: 1 | UPDATE: 2 | CREATE: 3 | DELETE: 4 |
     "  ACTIVATE draft: 5 | DISCARD draft: 6 | ALL: 55
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     "set console output instance
     console_output = out.
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
 
     "specify the operation to be executed
     DATA(execute) = 1.
*         ^^^^^^^ definition local 47
*                 kind Variable
*                 display_name execute
*                 documentation
*                 > ```abap
*                 > DATA(execute) = 1.
*                 > ```
 
     "READ a Travel BO entity instance
     IF execute = 1 OR execute = 55.
*       ^^^^^^^ reference local 47
*                      ^^^^^^^ reference local 47
       travel_id      = '00000001'.
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
       instance_state = is_active.
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
*                       ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#IS_ACTIVE.
       read_travel( ).
*      ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#READ_TRAVEL().
     ENDIF.
 
     "UPDATE a Travel BO entity instance
     IF execute = 2 OR execute = 55.
*       ^^^^^^^ reference local 47
*                      ^^^^^^^ reference local 47
       travel_id      = '00000000'.
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
       instance_state = is_active.
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
*                       ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#IS_ACTIVE.
       update_travel( ).
*      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#UPDATE_TRAVEL().
     ENDIF.
 
     "CREATE a Travel BO entity instance
     IF execute = 3 OR execute = 55.
*       ^^^^^^^ reference local 47
*                      ^^^^^^^ reference local 47
       instance_state = is_active.
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
*                       ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#IS_ACTIVE.
       create_travel( ).
*      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CREATE_TRAVEL().
     ENDIF.
 
     "DELETE a Travel BO entity instance
     IF execute = 4 OR execute = 55.
*       ^^^^^^^ reference local 47
*                      ^^^^^^^ reference local 47
       travel_id      = '00000000'.
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
       instance_state = is_active.
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
*                       ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#IS_ACTIVE.
       delete_travel( ).
*      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DELETE_TRAVEL().
     ENDIF.
 
     "ACTIVATE a draft Travel BO entity instance
     IF execute = 5 OR execute = 55.
*       ^^^^^^^ reference local 47
*                      ^^^^^^^ reference local 47
       travel_id      = '00000000'.
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
       activate_travel_draft( ).
*      ^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#ACTIVATE_TRAVEL_DRAFT().
     ENDIF.
 
     "DISCARD a draft Travel BO entity instance
     IF execute = 6 OR execute = 55.
*       ^^^^^^^ reference local 47
*                      ^^^^^^^ reference local 47
       travel_id      = '00000000'.
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
       discard_travel_draft( ).
*      ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DISCARD_TRAVEL_DRAFT().
     ENDIF.
 
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#`IF_OO_ADT_CLASSRUN~MAIN`().
 
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#READ_TRAVEL().
   METHOD read_travel.
*         ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#READ_TRAVEL().
*                     kind Method
*                     display_name read_travel
*                     documentation
*                     > ```abap
*                     > METHODS read_travel,
*                     > ```
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " Exercise 9.2: Read a travel BO entity instance
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     "declare internal table using derived type
     DATA travels TYPE TABLE FOR READ IMPORT ZRAP100_R_TravelTP_SOL.
*         ^^^^^^^ definition local 48
*                 kind Variable
*                 display_name travels
*                 documentation
*                 > ```abap
*                 > DATA travels TYPE TABLE FOR READ IMPORT ZRAP100_R_TravelTP_SOL.
*                 > ```
*                                            ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
     "fill in data for READ request
     travels = VALUE #( ( TravelID = travel_id  %is_draft = instance_state ) ).
*    ^^^^^^^ reference local 48
*                         ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                                    ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
*                                                           ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
 
     "read from transactional buffer
     READ ENTITIES OF ZRAP100_R_TravelTP_SOL
*                     ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         ALL FIELDS
 *        FIELDS ( AgencyID CustomerID BeginDate Description )
         WITH travels
*             ^^^^^^^ reference local 48
     RESULT DATA(lt_travels_read)
*                ^^^^^^^^^^^^^^^ definition local 49
*                                kind Variable
*                                display_name lt_travels_read
*                                documentation
*                                > ```abap
*                                > READ ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel ALL FIELDS WITH travels RESULT DATA(lt_travels_read) FAILED DATA(failed) REPORTED DATA(reported).
*                                > ```
     FAILED DATA(failed)
*                ^^^^^^ definition local 50
*                       kind Variable
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > READ ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel ALL FIELDS WITH travels RESULT DATA(lt_travels_read) FAILED DATA(failed) REPORTED DATA(reported).
*                       > ```
     REPORTED DATA(reported).
*                  ^^^^^^^^ definition local 51
*                           kind Variable
*                           display_name reported
*                           documentation
*                           > ```abap
*                           > READ ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel ALL FIELDS WITH travels RESULT DATA(lt_travels_read) FAILED DATA(failed) REPORTED DATA(reported).
*                           > ```
 
     "console output
     console_output->write( |Exercise 9.2: READ a Travel BO entity instance | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
     console_output->write( lt_travels_read ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                           ^^^^^^^^^^^^^^^ reference local 49
     IF failed IS NOT INITIAL.
*       ^^^^^^ reference local 50
       console_output->write( |- Cause for failed read = { failed-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                          ^^^^^^ reference local 50
*                                                                 ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENDIF.
     console_output->write( |--------------------------------------------- | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#READ_TRAVEL().
 
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#UPDATE_TRAVEL().
   METHOD update_travel.
*         ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#UPDATE_TRAVEL().
*                       kind Method
*                       display_name update_travel
*                       documentation
*                       > ```abap
*                       > METHODS update_travel,
*                       > ```
     """""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " Exercise 9.3: Update a travel BO entity instance
     """""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     "update the transactional buffer
     MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         UPDATE FIELDS ( Description )
*                        ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
           WITH VALUE #( ( %is_draft   = instance_state
*                                        ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
                           TravelID    = travel_id
*                          ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                                        ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
                           Description = | Vacation { cl_abap_context_info=>get_system_time( ) } |
*                          ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
*                                                     ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                                           ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_TIME().
                       ) )
       FAILED DATA(failed)
*                  ^^^^^^ definition local 52
*                         kind Variable
*                         display_name failed
*                         documentation
*                         > ```abap
*                         > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel UPDATE FIELDS ( Description ) WITH VALUE #( ( %is_draft = instance_state TravelID = travel_id Description = | Vacation { cl_abap_context_info=>get_system_time( ) } | ) ) FAILED DATA(failed) REPORTED DATA(reported).
*                         > ```
       REPORTED DATA(reported).
*                    ^^^^^^^^ definition local 53
*                             kind Variable
*                             display_name reported
*                             documentation
*                             > ```abap
*                             > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel UPDATE FIELDS ( Description ) WITH VALUE #( ( %is_draft = instance_state TravelID = travel_id Description = | Vacation { cl_abap_context_info=>get_system_time( ) } | ) ) FAILED DATA(failed) REPORTED DATA(reported).
*                             > ```
 
     "persist the transactional buffer
 *    COMMIT ENTITIES
 *      RESPONSE OF ZRAP100_R_TravelTP_SOL
 *      FAILED DATA(failed_commit)
 *      REPORTED DATA(reported_commit).
 
     "console output
     console_output->write( |Exercise 9.3: UPDATE a Travel BO entity instance| ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
     console_output->write( |- TravelID = { travel_id } / Description was updated | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                           ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
     IF failed IS NOT INITIAL.
*       ^^^^^^ reference local 52
       console_output->write( |- Cause for failed update = { failed-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                            ^^^^^^ reference local 52
*                                                                   ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 *    ELSEIF failed_commit IS NOT INITIAL.
 *      console_output->write( |- Cause for failed commit = { failed_commit-travel[ 1 ]-%fail-cause } | ).
     ENDIF.
     console_output->write( |--------------------------------------------- | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#UPDATE_TRAVEL().
 
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CREATE_TRAVEL().
   METHOD create_travel.
*         ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CREATE_TRAVEL().
*                       kind Method
*                       display_name create_travel
*                       documentation
*                       > ```abap
*                       > METHODS create_travel,
*                       > ```
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " Exercise 9.4: Create a travel BO entity instance
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     "create in the transactional buffer
     MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         CREATE FIELDS ( CustomerID AgencyID BeginDate EndDate Description )
*                        ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                   ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
*                                            ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                                      ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                                              ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
           WITH VALUE #( ( %cid        = 'create_travel'
                           %is_draft   = instance_state
*                                        ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
                           CustomerID  = '15'
*                          ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
                           AgencyID    = '070042'
*                          ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
                           BeginDate   = cl_abap_context_info=>get_system_date( )
*                          ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                        ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                              ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
                           EndDate     = cl_abap_context_info=>get_system_date( ) + 10
*                          ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                        ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                              ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
                           Description = | ABAP DevDays { cl_abap_context_info=>get_system_time(  ) } |
*                          ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
*                                                         ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                                               ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_TIME().
                       ) )
 
 *      "execute action `rejectTravel`
 *        ENTITY travel
 *        EXECUTE rejectTravel
 *        FROM VALUE #( ( %cid_ref = 'create_travel' %is_draft = instance_state ) )
 
       MAPPED DATA(mapped)
*                  ^^^^^^ definition local 54
*                         kind Variable
*                         display_name mapped
*                         documentation
*                         > ```abap
*                         > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY travel CREATE FIELDS ( CustomerID AgencyID BeginDate EndDate Description ) WITH VALUE #( ( %cid = 'create_travel' %is_draft = instance_state CustomerID = '15' AgencyID = '070042' BeginDate = cl_abap_context_info=>get_system_date( ) EndDate = cl_abap_context_info=>get_system_date( ) + 10 Description = | ABAP DevDays { cl_abap_context_info=>get_system …
*                         > ```
       FAILED DATA(failed)
*                  ^^^^^^ definition local 55
*                         kind Variable
*                         display_name failed
*                         documentation
*                         > ```abap
*                         > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY travel CREATE FIELDS ( CustomerID AgencyID BeginDate EndDate Description ) WITH VALUE #( ( %cid = 'create_travel' %is_draft = instance_state CustomerID = '15' AgencyID = '070042' BeginDate = cl_abap_context_info=>get_system_date( ) EndDate = cl_abap_context_info=>get_system_date( ) + 10 Description = | ABAP DevDays { cl_abap_context_info=>get_system …
*                         > ```
       REPORTED DATA(reported).
*                    ^^^^^^^^ definition local 56
*                             kind Variable
*                             display_name reported
*                             documentation
*                             > ```abap
*                             > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY travel CREATE FIELDS ( CustomerID AgencyID BeginDate EndDate Description ) WITH VALUE #( ( %cid = 'create_travel' %is_draft = instance_state CustomerID = '15' AgencyID = '070042' BeginDate = cl_abap_context_info=>get_system_date( ) EndDate = cl_abap_context_info=>get_system_date( ) + 10 Description = | ABAP DevDays { cl_abap_context_info=>get_system …
*                             > ```
 
     "persist changes
     COMMIT ENTITIES
       RESPONSE OF ZRAP100_R_TravelTP_SOL
*                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       FAILED DATA(failed_commit)
*                  ^^^^^^^^^^^^^ definition local 57
*                                kind Variable
*                                display_name failed_commit
*                                documentation
*                                > ```abap
*                                > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                > ```
       REPORTED DATA(reported_commit).
*                    ^^^^^^^^^^^^^^^ definition local 58
*                                    kind Variable
*                                    display_name reported_commit
*                                    documentation
*                                    > ```abap
*                                    > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                    > ```
 
     "console output
     console_output->write( |Exercise 9.4: CREATE a new Travel BO entity instance| ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
     console_output->write( mapped-travel ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                           ^^^^^^ reference local 54
*                                  ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     IF failed IS NOT INITIAL.
*       ^^^^^^ reference local 55
       console_output->write( |- Cause for failed create: { failed-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                           ^^^^^^ reference local 55
*                                                                  ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ELSEIF failed_commit IS NOT INITIAL.
*           ^^^^^^^^^^^^^ reference local 57
       console_output->write( |- Cause for failed commit: { failed_commit-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                           ^^^^^^^^^^^^^ reference local 57
*                                                                         ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENDIF.
     console_output->write( |--------------------------------------------- | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CREATE_TRAVEL().
 
 
* ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DELETE_TRAVEL().
  METHOD delete_travel.
*        ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DELETE_TRAVEL().
*                      kind Method
*                      display_name delete_travel
*                      documentation
*                      > ```abap
*                      > METHODS delete_travel,
*                      > ```
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " Exercise 9.5: Delete a travel BO entity instance
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     "delete in the transactional buffer
     MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         DELETE FROM
           VALUE
              #( ( TravelID = travel_id  %is_draft   = instance_state ) )
*                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                             ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
*                                                      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#INSTANCE_STATE.
      FAILED DATA(failed)
*                 ^^^^^^ definition local 59
*                        kind Variable
*                        display_name failed
*                        documentation
*                        > ```abap
*                        > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY travel DELETE FROM VALUE #( ( TravelID = travel_id %is_draft = instance_state ) ) FAILED DATA(failed) REPORTED DATA(reported).
*                        > ```
      REPORTED DATA(reported).
*                   ^^^^^^^^ definition local 60
*                            kind Variable
*                            display_name reported
*                            documentation
*                            > ```abap
*                            > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY travel DELETE FROM VALUE #( ( TravelID = travel_id %is_draft = instance_state ) ) FAILED DATA(failed) REPORTED DATA(reported).
*                            > ```
 
     "persist changes
     COMMIT ENTITIES
       RESPONSE OF ZRAP100_R_TravelTP_SOL
*                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       FAILED     DATA(failed_commit)
*                      ^^^^^^^^^^^^^ definition local 61
*                                    kind Variable
*                                    display_name failed_commit
*                                    documentation
*                                    > ```abap
*                                    > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                    > ```
       REPORTED   DATA(reported_commit).
*                      ^^^^^^^^^^^^^^^ definition local 62
*                                      kind Variable
*                                      display_name reported_commit
*                                      documentation
*                                      > ```abap
*                                      > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                      > ```
 
     "console output
     console_output->write( |Exercise 9.5: DELETE a Travel BO entity instance | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
     console_output->write( |- TravelID = { travel_id } | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                           ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
     IF failed IS NOT INITIAL.
*       ^^^^^^ reference local 59
       console_output->write( |- Cause for failed delete: { failed-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                           ^^^^^^ reference local 59
*                                                                  ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ELSEIF failed_commit IS NOT INITIAL.
*           ^^^^^^^^^^^^^ reference local 61
       console_output->write( |- Cause for failed commit: { failed_commit-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                           ^^^^^^^^^^^^^ reference local 61
*                                                                         ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENDIF.
     console_output->write( |--------------------------------------------- | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DELETE_TRAVEL().
 
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#ACTIVATE_TRAVEL_DRAFT().
   METHOD activate_travel_draft.
*         ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#ACTIVATE_TRAVEL_DRAFT().
*                               kind Method
*                               display_name activate_travel_draft
*                               documentation
*                               > ```abap
*                               > METHODS activate_travel_draft,
*                               > ```
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " Exercise 9.6: Activate a draft travel BO entity instance
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
 
     "activate travel instance in the transactional buffer
     MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         EXECUTE Activate FROM
*                ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ACTIVATE().
         VALUE #( ( %cid = 'activate_draft_travel'  %key-TravelID = travel_id ) )
*                                                        ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                                                                   ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
      MAPPED DATA(mapped)
*                 ^^^^^^ definition local 63
*                        kind Variable
*                        display_name mapped
*                        documentation
*                        > ```abap
*                        > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel EXECUTE Activate FROM VALUE #( ( %cid = 'activate_draft_travel' %key-TravelID = travel_id ) ) MAPPED DATA(mapped) FAILED DATA(failed) REPORTED DATA(reported).
*                        > ```
      FAILED DATA(failed)
*                 ^^^^^^ definition local 64
*                        kind Variable
*                        display_name failed
*                        documentation
*                        > ```abap
*                        > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel EXECUTE Activate FROM VALUE #( ( %cid = 'activate_draft_travel' %key-TravelID = travel_id ) ) MAPPED DATA(mapped) FAILED DATA(failed) REPORTED DATA(reported).
*                        > ```
      REPORTED DATA(reported).
*                   ^^^^^^^^ definition local 65
*                            kind Variable
*                            display_name reported
*                            documentation
*                            > ```abap
*                            > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel EXECUTE Activate FROM VALUE #( ( %cid = 'activate_draft_travel' %key-TravelID = travel_id ) ) MAPPED DATA(mapped) FAILED DATA(failed) REPORTED DATA(reported).
*                            > ```
 
     "persist changes
     COMMIT ENTITIES
       RESPONSE OF ZRAP100_R_TravelTP_SOL
*                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       FAILED DATA(failed_commit)
*                  ^^^^^^^^^^^^^ definition local 66
*                                kind Variable
*                                display_name failed_commit
*                                documentation
*                                > ```abap
*                                > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                > ```
       REPORTED DATA(reported_commit).
*                    ^^^^^^^^^^^^^^^ definition local 67
*                                    kind Variable
*                                    display_name reported_commit
*                                    documentation
*                                    > ```abap
*                                    > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                    > ```
 
     "console output
     console_output->write( |Exercise 9.6: ACTIVATE a draft Travel BO entity instance | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
     console_output->write( |- TravelID = { travel_id } | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                           ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
     IF failed IS NOT INITIAL.
*       ^^^^^^ reference local 64
       console_output->write( |- Cause for failed activate: { failed-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                             ^^^^^^ reference local 64
*                                                                    ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ELSEIF failed_commit IS NOT INITIAL.
*           ^^^^^^^^^^^^^ reference local 66
       console_output->write( |- Cause for failed commit: { failed_commit-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                           ^^^^^^^^^^^^^ reference local 66
*                                                                         ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENDIF.
     console_output->write( |--------------------------------------------- | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#ACTIVATE_TRAVEL_DRAFT().
 
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DISCARD_TRAVEL_DRAFT().
   METHOD discard_travel_draft.
*         ^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DISCARD_TRAVEL_DRAFT().
*                              kind Method
*                              display_name discard_travel_draft
*                              documentation
*                              > ```abap
*                              > METHODS discard_travel_draft.
*                              > ```
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     " Exercise 9.7: Discard a draft travel BO entity instance
     """"""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
     "activate travel instance in the transactional buffer
     MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         EXECUTE Discard FROM
*                ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DISCARD().
         VALUE #( ( %key-TravelID = travel_id ) )
*                        ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                                   ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
      MAPPED DATA(mapped)
*                 ^^^^^^ definition local 68
*                        kind Variable
*                        display_name mapped
*                        documentation
*                        > ```abap
*                        > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel EXECUTE Discard FROM VALUE #( ( %key-TravelID = travel_id ) ) MAPPED DATA(mapped) FAILED DATA(failed) REPORTED DATA(reported).
*                        > ```
      FAILED DATA(failed)
*                 ^^^^^^ definition local 69
*                        kind Variable
*                        display_name failed
*                        documentation
*                        > ```abap
*                        > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel EXECUTE Discard FROM VALUE #( ( %key-TravelID = travel_id ) ) MAPPED DATA(mapped) FAILED DATA(failed) REPORTED DATA(reported).
*                        > ```
      REPORTED DATA(reported).
*                   ^^^^^^^^ definition local 70
*                            kind Variable
*                            display_name reported
*                            documentation
*                            > ```abap
*                            > MODIFY ENTITIES OF ZRAP100_R_TravelTP_SOL ENTITY Travel EXECUTE Discard FROM VALUE #( ( %key-TravelID = travel_id ) ) MAPPED DATA(mapped) FAILED DATA(failed) REPORTED DATA(reported).
*                            > ```
 
     "persist changes
     COMMIT ENTITIES
       RESPONSE OF ZRAP100_R_TravelTP_SOL
*                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       FAILED DATA(failed_commit)
*                  ^^^^^^^^^^^^^ definition local 71
*                                kind Variable
*                                display_name failed_commit
*                                documentation
*                                > ```abap
*                                > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                > ```
       REPORTED DATA(reported_commit).
*                    ^^^^^^^^^^^^^^^ definition local 72
*                                    kind Variable
*                                    display_name reported_commit
*                                    documentation
*                                    > ```abap
*                                    > COMMIT ENTITIES RESPONSE OF ZRAP100_R_TravelTP_SOL FAILED DATA(failed_commit) REPORTED DATA(reported_commit).
*                                    > ```
 
     "console output
     console_output->write( |Exercise 9.7: DISCARD a draft Travel BO entity instance | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
     console_output->write( |- TravelID = { travel_id } | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                           ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#TRAVEL_ID.
     IF failed IS NOT INITIAL.
*       ^^^^^^ reference local 69
       console_output->write( |- Cause for failed discard: { failed-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                            ^^^^^^ reference local 69
*                                                                   ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ELSEIF failed_commit IS NOT INITIAL.
*           ^^^^^^^^^^^^^ reference local 71
       console_output->write( |- Cause for failed commit: { failed_commit-travel[ 1 ]-%fail-cause } | ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                      ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
*                                                           ^^^^^^^^^^^^^ reference local 71
*                                                                         ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENDIF.
     console_output->write( |--------------------------------------------- | ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_CL_EML_SOL#CONSOLE_OUTPUT.
*                    ^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN_OUT#WRITE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_CL_EML_SOL#DISCARD_TRAVEL_DRAFT().
 
 ENDCLASS.
 
