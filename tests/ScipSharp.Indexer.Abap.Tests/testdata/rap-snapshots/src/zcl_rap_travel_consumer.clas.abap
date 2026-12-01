 CLASS zcl_rap_travel_consumer DEFINITION PUBLIC FINAL CREATE PUBLIC.
*      ^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#
*                              kind Class
*                              display_name zcl_rap_travel_consumer
*                              documentation
*                              > ```abap
*                              > CLASS zcl_rap_travel_consumer DEFINITION PUBLIC FINAL CREATE PUBLIC.
*                              > ```
   PUBLIC SECTION.
     TYPES tt_create TYPE TABLE FOR CREATE zi_rap_travel.
*          ^^^^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#TT_CREATE#
*                    kind Type
*                    display_name tt_create
*                    documentation
*                    > ```abap
*                    > TYPES tt_create TYPE TABLE FOR CREATE zi_rap_travel.
*                    > ```
*                                          ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     TYPES tt_travels TYPE STANDARD TABLE OF zi_rap_travel WITH DEFAULT KEY.
*          ^^^^^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#TT_TRAVELS#
*                     kind Type
*                     display_name tt_travels
*                     documentation
*                     > ```abap
*                     > TYPES tt_travels TYPE STANDARD TABLE OF zi_rap_travel WITH DEFAULT KEY.
*                     > ```
*                                            ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     METHODS accept IMPORTING iv_travel_id TYPE zi_rap_travel-travelid.
*            ^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#ACCEPT().
*                   kind Method
*                   display_name accept
*                   documentation
*                   > ```abap
*                   > METHODS accept IMPORTING iv_travel_id TYPE zi_rap_travel-travelid.
*                   > ```
*                             ^^^^^^^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#ACCEPT().(IV_TRAVEL_ID)
*                                          kind Parameter
*                                          display_name iv_travel_id
*                                          documentation
*                                          > ```abap
*                                          > METHODS accept IMPORTING iv_travel_id TYPE zi_rap_travel-travelid.
*                                          > ```
*                                               ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                             ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
     METHODS list RETURNING VALUE(rt_travels) TYPE tt_travels.
*            ^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().
*                 kind Method
*                 display_name list
*                 documentation
*                 > ```abap
*                 > METHODS list RETURNING VALUE(rt_travels) TYPE tt_travels.
*                 > ```
*                                 ^^^^^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().(RT_TRAVELS)
*                                            kind Parameter
*                                            display_name rt_travels
*                                            documentation
*                                            > ```abap
*                                            > METHODS list RETURNING VALUE(rt_travels) TYPE tt_travels.
*                                            > ```
*                                                  ^^^^^^^^^^ reference scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#TT_TRAVELS#
 ENDCLASS.
 
 CLASS zcl_rap_travel_consumer IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#ACCEPT().
   METHOD accept.
*         ^^^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#ACCEPT().
*                kind Method
*                display_name accept
*                documentation
*                > ```abap
*                > METHODS accept IMPORTING iv_travel_id TYPE zi_rap_travel-travelid.
*                > ```
     MODIFY ENTITIES OF zi_rap_travel
*                       ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
         EXECUTE acceptTravel FROM VALUE #( ( TravelID = iv_travel_id ) )
*                ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#ACCEPTTRAVEL().
*                                             ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
*                                                        ^^^^^^^^^^^^ reference scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#ACCEPT().(IV_TRAVEL_ID)
       FAILED DATA(failed)
*                  ^^^^^^ definition local 16
*                         kind Variable
*                         display_name failed
*                         documentation
*                         > ```abap
*                         > MODIFY ENTITIES OF zi_rap_travel ENTITY Travel EXECUTE acceptTravel FROM VALUE #( ( TravelID = iv_travel_id ) ) FAILED DATA(failed) REPORTED DATA(reported).
*                         > ```
       REPORTED DATA(reported).
*                    ^^^^^^^^ definition local 17
*                             kind Variable
*                             display_name reported
*                             documentation
*                             > ```abap
*                             > MODIFY ENTITIES OF zi_rap_travel ENTITY Travel EXECUTE acceptTravel FROM VALUE #( ( TravelID = iv_travel_id ) ) FAILED DATA(failed) REPORTED DATA(reported).
*                             > ```
     IF failed-travel IS NOT INITIAL.
*       ^^^^^^ reference local 16
*              ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       DATA ls_read TYPE STRUCTURE FOR READ RESULT zi_rap_travel.
*           ^^^^^^^ definition local 18
*                   kind Variable
*                   display_name ls_read
*                   documentation
*                   > ```abap
*                   > DATA ls_read TYPE STRUCTURE FOR READ RESULT zi_rap_travel.
*                   > ```
*                                                  ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ls_read-%data-Description = failed-travel[ 1 ]-%tky-TravelID.
*      ^^^^^^^ reference local 18
*                    ^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#DESCRIPTION.
*                                  ^^^^^^ reference local 16
*                                         ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                          ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
     ENDIF.
     COMMIT ENTITIES RESPONSE OF zi_rap_travel FAILED DATA(commit_failed).
*                                ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                          ^^^^^^^^^^^^^ definition local 19
*                                                                        kind Variable
*                                                                        display_name commit_failed
*                                                                        documentation
*                                                                        > ```abap
*                                                                        > COMMIT ENTITIES RESPONSE OF zi_rap_travel FAILED DATA(commit_failed).
*                                                                        > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#ACCEPT().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().
   METHOD list.
*         ^^^^ definition scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().
*              kind Method
*              display_name list
*              documentation
*              > ```abap
*              > METHODS list RETURNING VALUE(rt_travels) TYPE tt_travels.
*              > ```
     DATA lt_agencies TYPE STANDARD TABLE OF zirapagencyv WITH DEFAULT KEY.
*         ^^^^^^^^^^^ definition local 20
*                     kind Variable
*                     display_name lt_agencies
*                     documentation
*                     > ```abap
*                     > DATA lt_agencies TYPE STANDARD TABLE OF zirapagencyv WITH DEFAULT KEY.
*                     > ```
*                                            ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#
     SELECT * FROM zi_rap_travel INTO TABLE @rt_travels.
*                  ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                            ^^^^^^^^^^ reference scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().(RT_TRAVELS)
     SELECT travelid, agencyid FROM zi_rap_travel WHERE overallstatus = 'A' INTO CORRESPONDING FIELDS OF TABLE @rt_travels.
*           ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
*                     ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#AGENCYID.
*                                   ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                       ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS.
*                                                                                                               ^^^^^^^^^^ reference scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().(RT_TRAVELS)
     SELECT t~travel_id FROM zrap_atravel AS t INTO TABLE @DATA(lt_ids).
*             ^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#TRAVEL_ID.
*                            ^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#
*                                                               ^^^^^^ definition local 21
*                                                                      kind Variable
*                                                                      display_name lt_ids
*                                                                      documentation
*                                                                      > ```abap
*                                                                      > SELECT t~travel_id FROM zrap_atravel AS t INTO TABLE @DATA(lt_ids).
*                                                                      > ```
     SELECT * FROM zirapagencyv INTO TABLE @lt_agencies.
*                  ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#
*                                           ^^^^^^^^^^^ reference local 20
     LOOP AT rt_travels INTO DATA(ls_travel).
*            ^^^^^^^^^^ reference scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().(RT_TRAVELS)
*                                 ^^^^^^^^^ definition local 22
*                                           kind Variable
*                                           display_name ls_travel
*                                           documentation
*                                           > ```abap
*                                           > LOOP AT rt_travels INTO DATA(ls_travel).
*                                           > ```
       ls_travel-description = ls_travel-agencyid.
*      ^^^^^^^^^ reference local 22
*                ^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#DESCRIPTION.
*                              ^^^^^^^^^ reference local 22
*                                        ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#AGENCYID.
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZCL_RAP_TRAVEL_CONSUMER#LIST().
 
 ENDCLASS.
 
