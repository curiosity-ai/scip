 CLASS lhc_Travel DEFINITION INHERITING FROM cl_abap_behavior_handler.
*      ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#
*                 kind Class
*                 display_name lhc_Travel
*                 documentation
*                 > ```abap
*                 > CLASS lhc_Travel DEFINITION INHERITING FROM cl_abap_behavior_handler.
*                 > ```
*                 relationship scip-abap abap . . CL_ABAP_BEHAVIOR_HANDLER# implementation reference
*                                            ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_BEHAVIOR_HANDLER#
   PRIVATE SECTION.
     METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION
*            ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
*                                        kind Method
*                                        display_name get_instance_authorizations
*                                        documentation
*                                        > ```abap
*                                        > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                        > ```
       IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                ^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                     > ```
*                             ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                      kind Parameter
*                                                      display_name requested_authorizations
*                                                      documentation
*                                                      > ```abap
*                                                      > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                                      > ```
*                                                          ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
*                                                                        ^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(RESULT)
*                                                                               kind Parameter
*                                                                               display_name result
*                                                                               documentation
*                                                                               > ```abap
*                                                                               > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                                                               > ```
 
     METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION
*            ^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
*                                      kind Method
*                                      display_name get_global_authorizations
*                                      documentation
*                                      > ```abap
*                                      > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                                      > ```
       IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                        ^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(FAILED)
*                               kind Parameter
*                               display_name failed
*                               documentation
*                               > ```abap
*                               > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                               > ```
*                        ^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(MAPPED)
*                               kind Parameter
*                               display_name mapped
*                               documentation
*                               > ```abap
*                               > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                               > ```
*                        ^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REPORTED)
*                                 kind Parameter
*                                 display_name reported
*                                 documentation
*                                 > ```abap
*                                 > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                                 > ```
*                        ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                 kind Parameter
*                                                 display_name requested_authorizations
*                                                 documentation
*                                                 > ```abap
*                                                 > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                                                 > ```
*                                                     ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
*                                                                   ^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                                                                          kind Parameter
*                                                                          display_name result
*                                                                          documentation
*                                                                          > ```abap
*                                                                          > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                                                                          > ```
 
     METHODS is_create_granted
*            ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().
*                              kind Method
*                              display_name is_create_granted
*                              documentation
*                              > ```abap
*                              > METHODS is_create_granted RETURNING VALUE(create_granted) TYPE abap_bool.
*                              > ```
       RETURNING VALUE(create_granted) TYPE abap_bool.
*                      ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().(CREATE_GRANTED)
*                                     kind Parameter
*                                     display_name create_granted
*                                     documentation
*                                     > ```abap
*                                     > METHODS is_create_granted RETURNING VALUE(create_granted) TYPE abap_bool.
*                                     > ```
 
     METHODS is_update_granted
*            ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().
*                              kind Method
*                              display_name is_update_granted
*                              documentation
*                              > ```abap
*                              > METHODS is_update_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(update_granted) TYPE abap_bool.
*                              > ```
       IMPORTING iv_overall_status     TYPE /dmo/overall_status OPTIONAL
*                ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(IV_OVERALL_STATUS)
*                                  kind Parameter
*                                  display_name iv_overall_status
*                                  documentation
*                                  > ```abap
*                                  > METHODS is_update_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(update_granted) TYPE abap_bool.
*                                  > ```
*                                           ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/OVERALL_STATUS`#
       RETURNING VALUE(update_granted) TYPE abap_bool.
*                      ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(UPDATE_GRANTED)
*                                     kind Parameter
*                                     display_name update_granted
*                                     documentation
*                                     > ```abap
*                                     > METHODS is_update_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(update_granted) TYPE abap_bool.
*                                     > ```
 
     METHODS is_delete_granted
*            ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().
*                              kind Method
*                              display_name is_delete_granted
*                              documentation
*                              > ```abap
*                              > METHODS is_delete_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(delete_granted) TYPE abap_bool.
*                              > ```
       IMPORTING iv_overall_status     TYPE /dmo/overall_status OPTIONAL
*                ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(IV_OVERALL_STATUS)
*                                  kind Parameter
*                                  display_name iv_overall_status
*                                  documentation
*                                  > ```abap
*                                  > METHODS is_delete_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(delete_granted) TYPE abap_bool.
*                                  > ```
*                                           ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/OVERALL_STATUS`#
       RETURNING VALUE(delete_granted) TYPE abap_bool.
*                      ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(DELETE_GRANTED)
*                                     kind Parameter
*                                     display_name delete_granted
*                                     documentation
*                                     > ```abap
*                                     > METHODS is_delete_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(delete_granted) TYPE abap_bool.
*                                     > ```
 
 ENDCLASS.
 
 CLASS lhc_Travel IMPLEMENTATION.
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#
*  ⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
   METHOD get_global_authorizations.
*         ^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
*                                   kind Method
*                                   display_name get_global_authorizations
*                                   documentation
*                                   > ```abap
*                                   > METHODS get_global_authorizations FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result.
*                                   > ```
     IF requested_authorizations-%create = if_abap_behv=>mk-on.
*       ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                          ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       IF is_create_granted( ) = abap_true.
*         ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().
         result-%create = if_abap_behv=>auth-allowed.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                         ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       ELSE.
         result-%create = if_abap_behv=>auth-unauthorized.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                         ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
         APPEND VALUE #( %msg    = NEW /dmo/cm_flight_messages( textid   = /dmo/cm_flight_messages=>not_authorized
*                                      ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
*                                                                          ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                severity = if_abap_behv_message=>severity-error )
*                                                                          ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                         %global = if_abap_behv=>mk-on ) TO reported-travel.
*                                  ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                           ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REPORTED)
*                                                                    ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
       ENDIF.
     ENDIF.
 
     " Edit is treated like update
     IF    requested_authorizations-%update      = if_abap_behv=>mk-on
*          ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                  ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
        OR requested_authorizations-%action-Edit = if_abap_behv=>mk-on.
*          ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                           ^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#EDIT().
*                                                  ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       IF is_update_granted( ) = abap_true.
*         ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().
         result-%update      = if_abap_behv=>auth-allowed.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                              ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
         result-%action-Edit = if_abap_behv=>auth-allowed.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                       ^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#EDIT().
*                              ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       ELSE.
         result-%update      = if_abap_behv=>auth-unauthorized.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                              ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
         result-%action-Edit = if_abap_behv=>auth-unauthorized.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                       ^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#EDIT().
*                              ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
         APPEND VALUE #( %msg    = NEW /dmo/cm_flight_messages( textid   = /dmo/cm_flight_messages=>not_authorized
*                                      ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
*                                                                          ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                severity = if_abap_behv_message=>severity-error )
*                                                                          ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                         %global = if_abap_behv=>mk-on ) TO reported-travel.
*                                  ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                           ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REPORTED)
*                                                                    ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
       ENDIF.
     ENDIF.
 
     IF requested_authorizations-%delete = if_abap_behv=>mk-on.
*       ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                          ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       IF is_delete_granted( ) = abap_true.
*         ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().
         result-%delete = if_abap_behv=>auth-allowed.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                         ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       ELSE.
         result-%delete = if_abap_behv=>auth-unauthorized.
*        ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                         ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
         APPEND VALUE #( %msg    = NEW /dmo/cm_flight_messages( textid   = /dmo/cm_flight_messages=>not_authorized
*                                      ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
*                                                                          ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                severity = if_abap_behv_message=>severity-error )
*                                                                          ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                         %global = if_abap_behv=>mk-on ) TO reported-travel.
*                                  ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                           ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REPORTED)
*                                                                    ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
       ENDIF.
     ENDIF.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
 
*  ⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
   METHOD get_instance_authorizations.
*         ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
*                                     kind Method
*                                     display_name get_instance_authorizations
*                                     documentation
*                                     > ```abap
*                                     > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                     > ```
     DATA update_requested TYPE abap_bool.
*         ^^^^^^^^^^^^^^^^ definition local 0
*                          kind Variable
*                          display_name update_requested
*                          documentation
*                          > ```abap
*                          > DATA update_requested TYPE abap_bool.
*                          > ```
     DATA delete_requested TYPE abap_bool.
*         ^^^^^^^^^^^^^^^^ definition local 1
*                          kind Variable
*                          display_name delete_requested
*                          documentation
*                          > ```abap
*                          > DATA delete_requested TYPE abap_bool.
*                          > ```
     DATA update_granted   TYPE abap_bool.
*         ^^^^^^^^^^^^^^ definition local 2
*                        kind Variable
*                        display_name update_granted
*                        documentation
*                        > ```abap
*                        > DATA update_granted TYPE abap_bool.
*                        > ```
     DATA delete_granted   TYPE abap_bool.
*         ^^^^^^^^^^^^^^ definition local 3
*                        kind Variable
*                        display_name delete_granted
*                        documentation
*                        > ```abap
*                        > DATA delete_granted TYPE abap_bool.
*                        > ```
 
     READ ENTITIES OF /DMO/R_TravelTP_CD IN LOCAL MODE
*                     ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
          ENTITY Travel
*                ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
          FIELDS ( OverallStatus )
*                  ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#OVERALLSTATUS.
          WITH CORRESPONDING #( keys )
*                               ^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(KEYS)
          RESULT DATA(travels)
*                     ^^^^^^^ definition local 4
*                             kind Variable
*                             display_name travels
*                             documentation
*                             > ```abap
*                             > READ ENTITIES OF /DMO/R_TravelTP_CD IN LOCAL MODE ENTITY Travel FIELDS ( OverallStatus ) WITH CORRESPONDING #( keys ) RESULT DATA(travels) FAILED failed.
*                             > ```
          FAILED failed.
 
     IF travels IS INITIAL.
*       ^^^^^^^ reference local 4
       RETURN.
     ENDIF.
 
     update_requested = COND #( WHEN requested_authorizations-%update      = if_abap_behv=>mk-on
*    ^^^^^^^^^^^^^^^^ reference local 0
*                                    ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                                            ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                                  OR requested_authorizations-%action-Edit = if_abap_behv=>mk-on
*                                    ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                                     ^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#EDIT().
*                                                                            ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                                THEN abap_true
                                ELSE abap_false ).
 
     delete_requested = COND #( WHEN requested_authorizations-%delete = if_abap_behv=>mk-on
*    ^^^^^^^^^^^^^^^^ reference local 1
*                                    ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                                       ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                                THEN abap_true
                                ELSE abap_false ).
 
     LOOP AT travels INTO DATA(travel).
*            ^^^^^^^ reference local 4
*                              ^^^^^^ definition local 5
*                                     kind Variable
*                                     display_name travel
*                                     documentation
*                                     > ```abap
*                                     > LOOP AT travels INTO DATA(travel).
*                                     > ```
 
       IF update_requested = abap_true.
*         ^^^^^^^^^^^^^^^^ reference local 0
         update_granted = is_update_granted( travel-OverallStatus ).
*        ^^^^^^^^^^^^^^ reference local 2
*                         ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().
*                                            ^^^^^^ reference local 5
*                                                   ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#OVERALLSTATUS.
         IF update_granted = abap_false.
*           ^^^^^^^^^^^^^^ reference local 2
           APPEND VALUE #( %tky = travel-%tky
*                                 ^^^^^^ reference local 5
                           %msg = NEW /dmo/cm_flight_messages( textid   = /dmo/cm_flight_messages=>not_authorized
*                                     ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
*                                                                         ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                               severity = if_abap_behv_message=>severity-error ) )
*                                                                         ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                  TO reported-travel.
         ENDIF.
       ENDIF.
 
       IF delete_requested = abap_true.
*         ^^^^^^^^^^^^^^^^ reference local 1
         delete_granted = is_delete_granted( travel-OverallStatus ).
*        ^^^^^^^^^^^^^^ reference local 3
*                         ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().
*                                            ^^^^^^ reference local 5
*                                                   ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#OVERALLSTATUS.
         IF delete_granted = abap_false.
*           ^^^^^^^^^^^^^^ reference local 3
           APPEND VALUE #( %tky = travel-%tky
*                                 ^^^^^^ reference local 5
                           %msg = NEW /dmo/cm_flight_messages( textid   = /dmo/cm_flight_messages=>not_authorized
*                                     ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
*                                                                         ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                               severity = if_abap_behv_message=>severity-error ) )
*                                                                         ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                  TO reported-travel.
         ENDIF.
       ENDIF.
 
       DATA(upd_auth) = COND #( WHEN update_granted = abap_true
*           ^^^^^^^^ definition local 6
*                    kind Variable
*                    display_name upd_auth
*                    documentation
*                    > ```abap
*                    > DATA(upd_auth) = COND #( WHEN update_granted = abap_true THEN if_abap_behv=>auth-allowed ELSE if_abap_behv=>auth-unauthorized ).
*                    > ```
*                                    ^^^^^^^^^^^^^^ reference local 2
                                THEN if_abap_behv=>auth-allowed
*                                    ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                                ELSE if_abap_behv=>auth-unauthorized ).
*                                    ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       DATA(del_auth) = COND #( WHEN delete_granted = abap_true
*           ^^^^^^^^ definition local 7
*                    kind Variable
*                    display_name del_auth
*                    documentation
*                    > ```abap
*                    > DATA(del_auth) = COND #( WHEN delete_granted = abap_true THEN if_abap_behv=>auth-allowed ELSE if_abap_behv=>auth-unauthorized ).
*                    > ```
*                                    ^^^^^^^^^^^^^^ reference local 3
                                THEN if_abap_behv=>auth-allowed
*                                    ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                                ELSE if_abap_behv=>auth-unauthorized ).
*                                    ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
       APPEND VALUE #( %tky         = travel-%tky
*                                     ^^^^^^ reference local 5
                       %update      = upd_auth
*                                     ^^^^^^^^ reference local 6
                       %action-Edit = upd_auth
*                              ^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#EDIT().
*                                     ^^^^^^^^ reference local 6
                       %delete      = del_auth ) TO result.
*                                     ^^^^^^^^ reference local 7
*                                                   ^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(RESULT)
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
 
*  ⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().
   METHOD is_create_granted.
*         ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().
*                           kind Method
*                           display_name is_create_granted
*                           documentation
*                           > ```abap
*                           > METHODS is_create_granted RETURNING VALUE(create_granted) TYPE abap_bool.
*                           > ```
     AUTHORITY-CHECK OBJECT '/DMO/TR_CD'
*                            ^^^^^^^^^^ reference scip-abap abap refscen-flight . SUSO/`/DMO/TR_CD`#
                     ID '/DMO/OAST' DUMMY
*                        ^^^^^^^^^ reference scip-abap abap refscen-flight . AUTH/`/DMO/OAST`#
                     ID 'ACTVT'     FIELD '01'.
*                        ^^^^^ reference scip-abap abap . . AUTH/ACTVT#
     create_granted = COND #( WHEN sy-subrc = 0 THEN abap_true ELSE abap_false ).
*    ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().(CREATE_GRANTED)
 
     " Simulation for full authorization
     "(not to be used in productive code)
     create_granted = abap_true.
*    ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().(CREATE_GRANTED)
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_CREATE_GRANTED().
 
*  ⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().
   METHOD is_update_granted.
*         ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().
*                           kind Method
*                           display_name is_update_granted
*                           documentation
*                           > ```abap
*                           > METHODS is_update_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(update_granted) TYPE abap_bool.
*                           > ```
     " For instance authorization
     IF iv_overall_status IS SUPPLIED.
*       ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(IV_OVERALL_STATUS)
       AUTHORITY-CHECK OBJECT '/DMO/TR_CD'
*                              ^^^^^^^^^^ reference scip-abap abap refscen-flight . SUSO/`/DMO/TR_CD`#
                       ID '/DMO/OAST' FIELD iv_overall_status
*                          ^^^^^^^^^ reference scip-abap abap refscen-flight . AUTH/`/DMO/OAST`#
*                                           ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(IV_OVERALL_STATUS)
                       ID 'ACTVT'     FIELD '02'.
*                          ^^^^^ reference scip-abap abap . . AUTH/ACTVT#
       update_granted = COND #( WHEN sy-subrc = 0 THEN abap_true ELSE abap_false ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(UPDATE_GRANTED)
 
       " Simulation for full authorization
       "(not to be used in productive code)
       update_granted = abap_true.
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(UPDATE_GRANTED)
 
     " For global authorization
     ELSE.
       AUTHORITY-CHECK OBJECT '/DMO/TR_CD'
*                              ^^^^^^^^^^ reference scip-abap abap refscen-flight . SUSO/`/DMO/TR_CD`#
                       ID '/DMO/OAST' DUMMY
*                          ^^^^^^^^^ reference scip-abap abap refscen-flight . AUTH/`/DMO/OAST`#
                       ID 'ACTVT'     FIELD '02'.
*                          ^^^^^ reference scip-abap abap . . AUTH/ACTVT#
       update_granted = COND #( WHEN sy-subrc = 0 THEN abap_true ELSE abap_false ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(UPDATE_GRANTED)
 
       " Simulation for full authorization
       "(not to be used in productive code)
       update_granted = abap_true.
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().(UPDATE_GRANTED)
     ENDIF.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_UPDATE_GRANTED().
 
*  ⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().
   METHOD is_delete_granted.
*         ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().
*                           kind Method
*                           display_name is_delete_granted
*                           documentation
*                           > ```abap
*                           > METHODS is_delete_granted IMPORTING iv_overall_status TYPE /dmo/overall_status OPTIONAL RETURNING VALUE(delete_granted) TYPE abap_bool.
*                           > ```
     " For instance authorization
     IF iv_overall_status IS SUPPLIED.
*       ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(IV_OVERALL_STATUS)
       AUTHORITY-CHECK OBJECT '/DMO/TR_CD'
*                              ^^^^^^^^^^ reference scip-abap abap refscen-flight . SUSO/`/DMO/TR_CD`#
                       ID '/DMO/OAST' FIELD iv_overall_status
*                          ^^^^^^^^^ reference scip-abap abap refscen-flight . AUTH/`/DMO/OAST`#
*                                           ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(IV_OVERALL_STATUS)
                       ID 'ACTVT'     FIELD '06'.
*                          ^^^^^ reference scip-abap abap . . AUTH/ACTVT#
       delete_granted = COND #( WHEN sy-subrc = 0 THEN abap_true ELSE abap_false ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(DELETE_GRANTED)
 
       " Simulation for full authorization
       "(not to be used in productive code)
       delete_granted = abap_true.
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(DELETE_GRANTED)
 
     " For global authorization
     ELSE.
       AUTHORITY-CHECK OBJECT '/DMO/TR_CD'
*                              ^^^^^^^^^^ reference scip-abap abap refscen-flight . SUSO/`/DMO/TR_CD`#
                       ID '/DMO/OAST' DUMMY
*                          ^^^^^^^^^ reference scip-abap abap refscen-flight . AUTH/`/DMO/OAST`#
                       ID 'ACTVT'     FIELD '06'.
*                          ^^^^^ reference scip-abap abap . . AUTH/ACTVT#
       delete_granted = COND #( WHEN sy-subrc = 0 THEN abap_true ELSE abap_false ).
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(DELETE_GRANTED)
 
       " Simulation for full authorization
       "(not to be used in productive code)
       delete_granted = abap_true.
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().(DELETE_GRANTED)
     ENDIF.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/BP_R_TRAVELTP_CD`/LHC_TRAVEL#IS_DELETE_GRANTED().
 
 ENDCLASS.
 
