 CLASS lhc_travel DEFINITION INHERITING FROM cl_abap_behavior_handler.
*      ^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#
*                 kind Class
*                 display_name lhc_travel
*                 documentation
*                 > ```abap
*                 > CLASS lhc_travel DEFINITION INHERITING FROM cl_abap_behavior_handler.
*                 > ```
*                 relationship scip-abap abap . . CL_ABAP_BEHAVIOR_HANDLER# implementation reference
*                                            ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_BEHAVIOR_HANDLER#
   PRIVATE SECTION.
     METHODS get_instance_features FOR INSTANCE FEATURES
*            ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
*                                  kind Method
*                                  display_name get_instance_features
*                                  documentation
*                                  > ```abap
*                                  > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                                  > ```
       IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                ^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                     > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                         > ```
*                             ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(REQUESTED_FEATURES)
*                                                kind Parameter
*                                                display_name requested_features
*                                                documentation
*                                                > ```abap
*                                                > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                                                > ```
*                                                    ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                                  ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(RESULT)
*                                                                         kind Parameter
*                                                                         display_name result
*                                                                         documentation
*                                                                         > ```abap
*                                                                         > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                                                                         > ```
     METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION
*            ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
*                                        kind Method
*                                        display_name get_instance_authorizations
*                                        documentation
*                                        > ```abap
*                                        > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                        > ```
       IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                ^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                     > ```
*                             ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                                      kind Parameter
*                                                      display_name requested_authorizations
*                                                      documentation
*                                                      > ```abap
*                                                      > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                                      > ```
*                                                          ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                                        ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().(RESULT)
*                                                                               kind Parameter
*                                                                               display_name result
*                                                                               documentation
*                                                                               > ```abap
*                                                                               > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                                                               > ```
     METHODS earlynumbering_create FOR NUMBERING
*            ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
*                                  kind Method
*                                  display_name earlynumbering_create
*                                  documentation
*                                  > ```abap
*                                  > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel.
*                                  > ```
       IMPORTING entities FOR CREATE Travel.
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(ENTITIES)
*                         kind Parameter
*                         display_name entities
*                         documentation
*                         > ```abap
*                         > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel.
*                         > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel.
*                         > ```
*                                    ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     METHODS acceptTravel FOR MODIFY
*            ^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().
*                         kind Method
*                         display_name acceptTravel
*                         documentation
*                         > ```abap
*                         > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                         > ```
*                         relationship scip-abap abap rap . ZI_RAP_TRAVEL#ACCEPTTRAVEL(). implementation reference
       IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                ^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                     > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                         > ```
*                                ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                       ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#ACCEPTTRAVEL().
*                                                           ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(RESULT)
*                                                                  kind Parameter
*                                                                  display_name result
*                                                                  documentation
*                                                                  > ```abap
*                                                                  > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                                                                  > ```
     METHODS deductDiscount FOR MODIFY
*            ^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().
*                           kind Method
*                           display_name deductDiscount
*                           documentation
*                           > ```abap
*                           > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                           > ```
*                           relationship scip-abap abap rap . ZI_RAP_TRAVEL#DEDUCTDISCOUNT(). implementation reference
       IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                ^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                     > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                         > ```
*                                ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                       ^^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#DEDUCTDISCOUNT().
*                                                             ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().(RESULT)
*                                                                    kind Parameter
*                                                                    display_name result
*                                                                    documentation
*                                                                    > ```abap
*                                                                    > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                                                                    > ```
     METHODS setInitialStatus FOR DETERMINE ON MODIFY
*            ^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().
*                             kind Method
*                             display_name setInitialStatus
*                             documentation
*                             > ```abap
*                             > METHODS setInitialStatus FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setInitialStatus.
*                             > ```
*                             relationship scip-abap abap rap . ZI_RAP_TRAVEL#SETINITIALSTATUS(). implementation reference
       IMPORTING keys FOR Travel~setInitialStatus.
*                ^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS setInitialStatus FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setInitialStatus.
*                     > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS setInitialStatus FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setInitialStatus.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS setInitialStatus FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setInitialStatus.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS setInitialStatus FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setInitialStatus.
*                         > ```
*                         ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                ^^^^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#SETINITIALSTATUS().
     METHODS validateDates FOR VALIDATE ON SAVE
*            ^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().
*                          kind Method
*                          display_name validateDates
*                          documentation
*                          > ```abap
*                          > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                          > ```
*                          relationship scip-abap abap rap . ZI_RAP_TRAVEL#VALIDATEDATES(). implementation reference
       IMPORTING keys FOR Travel~validateDates.
*                ^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(KEYS)
*                     kind Parameter
*                     display_name keys
*                     documentation
*                     > ```abap
*                     > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                     > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                         > ```
*                         ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#VALIDATEDATES().
     METHODS earlynumbering_cba_booking FOR NUMBERING
*            ^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().
*                                       kind Method
*                                       display_name earlynumbering_cba_booking
*                                       documentation
*                                       > ```abap
*                                       > METHODS earlynumbering_cba_booking FOR NUMBERING IMPORTING entities FOR CREATE Travel\_Booking.
*                                       > ```
       IMPORTING entities FOR CREATE Travel\_Booking.
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().(FAILED)
*                       kind Parameter
*                       display_name failed
*                       documentation
*                       > ```abap
*                       > METHODS earlynumbering_cba_booking FOR NUMBERING IMPORTING entities FOR CREATE Travel\_Booking.
*                       > ```
*                ^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().(MAPPED)
*                       kind Parameter
*                       display_name mapped
*                       documentation
*                       > ```abap
*                       > METHODS earlynumbering_cba_booking FOR NUMBERING IMPORTING entities FOR CREATE Travel\_Booking.
*                       > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().(ENTITIES)
*                         kind Parameter
*                         display_name entities
*                         documentation
*                         > ```abap
*                         > METHODS earlynumbering_cba_booking FOR NUMBERING IMPORTING entities FOR CREATE Travel\_Booking.
*                         > ```
*                ^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().(REPORTED)
*                         kind Parameter
*                         display_name reported
*                         documentation
*                         > ```abap
*                         > METHODS earlynumbering_cba_booking FOR NUMBERING IMPORTING entities FOR CREATE Travel\_Booking.
*                         > ```
*                                    ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                           ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_BOOKING.
 ENDCLASS.
 
 CLASS lhc_travel IMPLEMENTATION.
*      ^^^^^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
   METHOD get_instance_features.
*         ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
*                               kind Method
*                               display_name get_instance_features
*                               documentation
*                               > ```abap
*                               > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                               > ```
     READ ENTITIES OF zi_rap_travel IN LOCAL MODE
*                     ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
         FIELDS ( OverallStatus ) WITH CORRESPONDING #( keys )
*                 ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS.
*                                                       ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 0
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF zi_rap_travel IN LOCAL MODE ENTITY Travel FIELDS ( OverallStatus ) WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
     result = VALUE #( FOR travel IN travels ( %tky = travel-%tky ) ).
*    ^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(RESULT)
*                          ^^^^^^ definition local 1
*                                 kind Variable
*                                 display_name travel
*                                 documentation
*                                 > ```abap
*                                 > result = VALUE #( FOR travel IN travels ( %tky = travel-%tky ) ).
*                                 > ```
*                                    ^^^^^^^ reference local 0
*                                                     ^^^^^^ reference local 1
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
   METHOD get_instance_authorizations.
*         ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
*                                     kind Method
*                                     display_name get_instance_authorizations
*                                     documentation
*                                     > ```abap
*                                     > METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
*                                     > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#GET_INSTANCE_AUTHORIZATIONS().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
   METHOD earlynumbering_create.
*         ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
*                               kind Method
*                               display_name earlynumbering_create
*                               documentation
*                               > ```abap
*                               > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel.
*                               > ```
     DATA travel TYPE STRUCTURE FOR CREATE zi_rap_travel.
*         ^^^^^^ definition local 2
*                kind Variable
*                display_name travel
*                documentation
*                > ```abap
*                > DATA travel TYPE STRUCTURE FOR CREATE zi_rap_travel.
*                > ```
*                                          ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     LOOP AT entities INTO travel.
*            ^^^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(ENTITIES)
*                          ^^^^^^ reference local 2
       APPEND VALUE #( %cid = travel-%cid TravelID = '00000001' ) TO mapped-travel.
*                             ^^^^^^ reference local 2
*                                         ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
*                                                                    ^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(MAPPED)
*                                                                           ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().
   METHOD acceptTravel.
*         ^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().
*                      kind Method
*                      display_name acceptTravel
*                      documentation
*                      > ```abap
*                      > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                      > ```
*                      relationship scip-abap abap rap . ZI_RAP_TRAVEL#ACCEPTTRAVEL(). implementation reference
     MODIFY ENTITIES OF zi_rap_travel IN LOCAL MODE
*                       ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
         UPDATE FIELDS ( OverallStatus )
*                        ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS.
         WITH VALUE #( FOR key IN keys ( %tky = key-%tky OverallStatus = 'A' ) ).
*                          ^^^ definition local 4
*                              kind Variable
*                              display_name key
*                              documentation
*                              > ```abap
*                              > MODIFY ENTITIES OF zi_rap_travel IN LOCAL MODE ENTITY Travel UPDATE FIELDS ( OverallStatus ) WITH VALUE #( FOR key IN keys ( %tky = key-%tky OverallStatus = 'A' ) ).
*                              > ```
*                                 ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(KEYS)
*                                               ^^^ reference local 4
*                                                        ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS.
     READ ENTITIES OF zi_rap_travel IN LOCAL MODE
*                     ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ENTITY Travel ALL FIELDS WITH CORRESPONDING #( keys )
*             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                     ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 3
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF zi_rap_travel IN LOCAL MODE ENTITY Travel ALL FIELDS WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
     result = VALUE #( FOR travel IN travels ( %tky = travel-%tky %param = travel ) ).
*    ^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().(RESULT)
*                          ^^^^^^ definition local 5
*                                 kind Variable
*                                 display_name travel
*                                 documentation
*                                 > ```abap
*                                 > result = VALUE #( FOR travel IN travels ( %tky = travel-%tky %param = travel ) ).
*                                 > ```
*                                    ^^^^^^^ reference local 3
*                                                     ^^^^^^ reference local 5
*                                                                          ^^^^^^ reference local 5
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#ACCEPTTRAVEL().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().
   METHOD deductDiscount.
*         ^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().
*                        kind Method
*                        display_name deductDiscount
*                        documentation
*                        > ```abap
*                        > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                        > ```
*                        relationship scip-abap abap rap . ZI_RAP_TRAVEL#DEDUCTDISCOUNT(). implementation reference
     DATA updates TYPE TABLE FOR UPDATE zi_rap_travel.
*         ^^^^^^^ definition local 6
*                 kind Variable
*                 display_name updates
*                 documentation
*                 > ```abap
*                 > DATA updates TYPE TABLE FOR UPDATE zi_rap_travel.
*                 > ```
*                                       ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     LOOP AT keys INTO DATA(key).
*            ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().(KEYS)
*                           ^^^ definition local 7
*                               kind Variable
*                               display_name key
*                               documentation
*                               > ```abap
*                               > LOOP AT keys INTO DATA(key).
*                               > ```
       APPEND VALUE #( %tky = key-%tky %control-TotalPrice = if_abap_behv=>mk-on ) TO updates.
*                             ^^^ reference local 7
*                                               ^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TOTALPRICE.
*                                                            ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                                     ^^^^^^^ reference local 6
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#DEDUCTDISCOUNT().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().
   METHOD setInitialStatus.
*         ^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().
*                          kind Method
*                          display_name setInitialStatus
*                          documentation
*                          > ```abap
*                          > METHODS setInitialStatus FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setInitialStatus.
*                          > ```
*                          relationship scip-abap abap rap . ZI_RAP_TRAVEL#SETINITIALSTATUS(). implementation reference
     READ ENTITIES OF zi_rap_travel IN LOCAL MODE
*                     ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ENTITY Travel BY \_Booking
*             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                        ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_BOOKING.
         FIELDS ( BookingDate ) WITH CORRESPONDING #( keys )
*                 ^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGDATE.
*                                                     ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().(KEYS)
       RESULT DATA(bookings).
*                  ^^^^^^^^ definition local 8
*                           kind Variable
*                           display_name bookings
*                           documentation
*                           > ```abap
*                           > READ ENTITIES OF zi_rap_travel IN LOCAL MODE ENTITY Travel BY \_Booking FIELDS ( BookingDate ) WITH CORRESPONDING #( keys ) RESULT DATA(bookings).
*                           > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#SETINITIALSTATUS().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().
   METHOD validateDates.
*         ^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().
*                       kind Method
*                       display_name validateDates
*                       documentation
*                       > ```abap
*                       > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                       > ```
*                       relationship scip-abap abap rap . ZI_RAP_TRAVEL#VALIDATEDATES(). implementation reference
     DATA failed_travel TYPE TABLE FOR FAILED EARLY zi_rap_travel.
*         ^^^^^^^^^^^^^ definition local 9
*                       kind Variable
*                       display_name failed_travel
*                       documentation
*                       > ```abap
*                       > DATA failed_travel TYPE TABLE FOR FAILED EARLY zi_rap_travel.
*                       > ```
*                                                   ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     CLEAR failed_travel.
*          ^^^^^^^^^^^^^ reference local 9
     READ ENTITIES OF zi_rap_travel IN LOCAL MODE
*                     ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       ENTITY Travel FIELDS ( BeginDate EndDate ) WITH CORRESPONDING #( keys )
*             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                             ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
*                                       ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#ENDDATE.
*                                                                       ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 10
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF zi_rap_travel IN LOCAL MODE ENTITY Travel FIELDS ( BeginDate EndDate ) WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
     LOOP AT travels ASSIGNING FIELD-SYMBOL(<travel>) WHERE BeginDate IS NOT INITIAL.
*            ^^^^^^^ reference local 10
*                                           ^^^^^^^^ definition local 11
*                                                    kind Variable
*                                                    display_name <travel>
*                                                    documentation
*                                                    > ```abap
*                                                    > LOOP AT travels ASSIGNING FIELD-SYMBOL(<travel>) WHERE BeginDate IS NOT INITIAL.
*                                                    > ```
*                                                           ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
       APPEND VALUE #( %tky = <travel>-%tky ) TO failed-travel.
*                             ^^^^^^^^ reference local 11
*                                                ^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                                                       ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
       APPEND VALUE #( %tky               = <travel>-%tky
*                                           ^^^^^^^^ reference local 11
                       %element-BeginDate = if_abap_behv=>mk-on ) TO reported-travel.
*                               ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
*                                           ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                    ^^^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                                                                             ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
     ENDLOOP.
     READ TABLE travels INTO DATA(first) WITH KEY TravelID = keys[ 1 ]-%tky-TravelID.
*               ^^^^^^^ reference local 10
*                                 ^^^^^ definition local 12
*                                       kind Variable
*                                       display_name first
*                                       documentation
*                                       > ```abap
*                                       > READ TABLE travels INTO DATA(first) WITH KEY TravelID = keys[ 1 ]-%tky-TravelID.
*                                       > ```
*                                                 ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
*                                                            ^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().(KEYS)
*                                                                           ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
     DATA(control) = VALUE zi_rap_travel-travelid( ).
*         ^^^^^^^ definition local 13
*                 kind Variable
*                 display_name control
*                 documentation
*                 > ```abap
*                 > DATA(control) = VALUE zi_rap_travel-travelid( ).
*                 > ```
*                          ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                        ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#VALIDATEDATES().
 
*  ⌄ enclosing_range_start scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().
   METHOD earlynumbering_cba_booking.
*         ^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().
*                                    kind Method
*                                    display_name earlynumbering_cba_booking
*                                    documentation
*                                    > ```abap
*                                    > METHODS earlynumbering_cba_booking FOR NUMBERING IMPORTING entities FOR CREATE Travel\_Booking.
*                                    > ```
     LOOP AT entities INTO DATA(entity).
*            ^^^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().(ENTITIES)
*                               ^^^^^^ definition local 14
*                                      kind Variable
*                                      display_name entity
*                                      documentation
*                                      > ```abap
*                                      > LOOP AT entities INTO DATA(entity).
*                                      > ```
       LOOP AT entity-%target INTO DATA(booking).
*              ^^^^^^ reference local 14
*                                       ^^^^^^^ definition local 15
*                                               kind Variable
*                                               display_name booking
*                                               documentation
*                                               > ```abap
*                                               > LOOP AT entity-%target INTO DATA(booking).
*                                               > ```
         APPEND VALUE #( %cid      = booking-%cid
*                                    ^^^^^^^ reference local 15
                         %key-TravelID = entity-%key-TravelID
*                             ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#TRAVELID.
*                                        ^^^^^^ reference local 14
*                                                    ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
                         BookingID = booking-BookingID ) TO mapped-booking.
*                        ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGID.
*                                    ^^^^^^^ reference local 15
*                                            ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGID.
*                                                           ^^^^^^ reference scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().(MAPPED)
*                                                                  ^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#
       ENDLOOP.
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap . ZBP_I_RAP_TRAVEL/LHC_TRAVEL#EARLYNUMBERING_CBA_BOOKING().
 
 ENDCLASS.
 
