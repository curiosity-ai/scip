 CLASS LHC_TRAVEL DEFINITION INHERITING FROM CL_ABAP_BEHAVIOR_HANDLER.
*      ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#
*                 kind Class
*                 display_name LHC_TRAVEL
*                 documentation
*                 > ```abap
*                 > CLASS LHC_TRAVEL DEFINITION INHERITING FROM CL_ABAP_BEHAVIOR_HANDLER.
*                 > ```
*                 relationship scip-abap abap . . CL_ABAP_BEHAVIOR_HANDLER# implementation reference
*                                            ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_BEHAVIOR_HANDLER#
   PRIVATE SECTION.
 
   CONSTANTS:
   BEGIN OF travel_status,
*           ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                         kind Constant
*                         display_name travel_status
*                         documentation
*                         > ```abap
*                         > CONSTANTS BEGIN OF travel_status,
*                         > ```
     open     TYPE c LENGTH 1 VALUE 'O', "Open
*    ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.OPEN.
*         kind Constant
*         display_name open
*         documentation
*         > ```abap
*         > CONSTANTS open TYPE c LENGTH 1 VALUE 'O',
*         > ```
     accepted TYPE c LENGTH 1 VALUE 'A', "Accepted
*    ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.ACCEPTED.
*             kind Constant
*             display_name accepted
*             documentation
*             > ```abap
*             > CONSTANTS accepted TYPE c LENGTH 1 VALUE 'A',
*             > ```
     rejected TYPE c LENGTH 1 VALUE 'X', "Rejected
*    ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.REJECTED.
*             kind Constant
*             display_name rejected
*             documentation
*             > ```abap
*             > CONSTANTS rejected TYPE c LENGTH 1 VALUE 'X',
*             > ```
   END OF travel_status.
 
     METHODS:
       GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION
*      ^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
*                                kind Method
*                                display_name GET_GLOBAL_AUTHORIZATIONS
*                                documentation
*                                > ```abap
*                                > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                                > ```
         IMPORTING
            REQUEST requested_authorizations FOR Travel
*                   ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(FAILED)
*                          kind Parameter
*                          display_name failed
*                          documentation
*                          > ```abap
*                          > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                          > ```
*                   ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(MAPPED)
*                          kind Parameter
*                          display_name mapped
*                          documentation
*                          > ```abap
*                          > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                          > ```
*                   ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REPORTED)
*                            kind Parameter
*                            display_name reported
*                            documentation
*                            > ```abap
*                            > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                            > ```
*                   ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(REQUESTED_AUTHORIZATIONS)
*                                            kind Parameter
*                                            display_name requested_authorizations
*                                            documentation
*                                            > ```abap
*                                            > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                                            > ```
*                                                ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         RESULT result,
*               ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().(RESULT)
*                      kind Parameter
*                      display_name result
*                      documentation
*                      > ```abap
*                      > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                      > ```
       earlynumbering_create FOR NUMBERING
*      ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
*                            kind Method
*                            display_name earlynumbering_create
*                            documentation
*                            > ```abap
*                            > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel,
*                            > ```
             IMPORTING entities FOR CREATE Travel,
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel,
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel,
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(ENTITIES)
*                               kind Parameter
*                               display_name entities
*                               documentation
*                               > ```abap
*                               > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel,
*                               > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel,
*                               > ```
*                                          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       setStatusToOpen FOR DETERMINE ON MODIFY
*      ^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().
*                      kind Method
*                      display_name setStatusToOpen
*                      documentation
*                      > ```abap
*                      > METHODS setStatusToOpen FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setStatusToOpen,
*                      > ```
*                      relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#SETSTATUSTOOPEN(). implementation reference
             IMPORTING keys FOR Travel~setStatusToOpen,
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS setStatusToOpen FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setStatusToOpen,
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS setStatusToOpen FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setStatusToOpen,
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS setStatusToOpen FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setStatusToOpen,
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS setStatusToOpen FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setStatusToOpen,
*                               > ```
*                               ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                      ^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#SETSTATUSTOOPEN().
       validateCustomer FOR VALIDATE ON SAVE
*      ^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().
*                       kind Method
*                       display_name validateCustomer
*                       documentation
*                       > ```abap
*                       > METHODS validateCustomer FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateCustomer.
*                       > ```
*                       relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#VALIDATECUSTOMER(). implementation reference
             IMPORTING keys FOR Travel~validateCustomer.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS validateCustomer FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateCustomer.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS validateCustomer FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateCustomer.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS validateCustomer FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateCustomer.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS validateCustomer FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateCustomer.
*                               > ```
*                               ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                      ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#VALIDATECUSTOMER().
 
           METHODS validateDates FOR VALIDATE ON SAVE
*                  ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().
*                                kind Method
*                                display_name validateDates
*                                documentation
*                                > ```abap
*                                > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                                > ```
*                                relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#VALIDATEDATES(). implementation reference
             IMPORTING keys FOR Travel~validateDates.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                               > ```
*                               ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#VALIDATEDATES().
           METHODS deductDiscount FOR MODIFY
*                  ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().
*                                 kind Method
*                                 display_name deductDiscount
*                                 documentation
*                                 > ```abap
*                                 > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                                 > ```
*                                 relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DEDUCTDISCOUNT(). implementation reference
             IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                               > ```
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                             ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DEDUCTDISCOUNT().
*                                                                   ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(RESULT)
*                                                                          kind Parameter
*                                                                          display_name result
*                                                                          documentation
*                                                                          > ```abap
*                                                                          > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                                                                          > ```
           METHODS copyTravel FOR MODIFY
*                  ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().
*                             kind Method
*                             display_name copyTravel
*                             documentation
*                             > ```abap
*                             > METHODS copyTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~copyTravel.
*                             > ```
*                             relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#COPYTRAVEL(). implementation reference
             IMPORTING keys FOR ACTION Travel~copyTravel.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS copyTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~copyTravel.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS copyTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~copyTravel.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS copyTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~copyTravel.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS copyTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~copyTravel.
*                               > ```
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                             ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#COPYTRAVEL().
           METHODS acceptTravel FOR MODIFY
*                  ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().
*                               kind Method
*                               display_name acceptTravel
*                               documentation
*                               > ```abap
*                               > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                               > ```
*                               relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ACCEPTTRAVEL(). implementation reference
             IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                               > ```
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                             ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ACCEPTTRAVEL().
*                                                                 ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(RESULT)
*                                                                        kind Parameter
*                                                                        display_name result
*                                                                        documentation
*                                                                        > ```abap
*                                                                        > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                                                                        > ```
 
           METHODS rejectTravel FOR MODIFY
*                  ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().
*                               kind Method
*                               display_name rejectTravel
*                               documentation
*                               > ```abap
*                               > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                               > ```
*                               relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#REJECTTRAVEL(). implementation reference
             IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                               > ```
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                             ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#REJECTTRAVEL().
*                                                                 ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(RESULT)
*                                                                        kind Parameter
*                                                                        display_name result
*                                                                        documentation
*                                                                        > ```abap
*                                                                        > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                                                                        > ```
           METHODS get_instance_features FOR INSTANCE FEATURES
*                  ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
*                                        kind Method
*                                        display_name get_instance_features
*                                        documentation
*                                        > ```abap
*                                        > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                                        > ```
             IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                      ^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(KEYS)
*                           kind Parameter
*                           display_name keys
*                           documentation
*                           > ```abap
*                           > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                           > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(FAILED)
*                             kind Parameter
*                             display_name failed
*                             documentation
*                             > ```abap
*                             > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                             > ```
*                      ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(MAPPED)
*                             kind Parameter
*                             display_name mapped
*                             documentation
*                             > ```abap
*                             > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                             > ```
*                      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(REPORTED)
*                               kind Parameter
*                               display_name reported
*                               documentation
*                               > ```abap
*                               > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                               > ```
*                                   ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(REQUESTED_FEATURES)
*                                                      kind Parameter
*                                                      display_name requested_features
*                                                      documentation
*                                                      > ```abap
*                                                      > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                                                      > ```
*                                                          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                                                        ^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(RESULT)
*                                                                               kind Parameter
*                                                                               display_name result
*                                                                               documentation
*                                                                               > ```abap
*                                                                               > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                                                                               > ```
 ENDCLASS.
 
 CLASS LHC_TRAVEL IMPLEMENTATION.
*      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
   METHOD GET_GLOBAL_AUTHORIZATIONS.
*         ^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
*                                   kind Method
*                                   display_name GET_GLOBAL_AUTHORIZATIONS
*                                   documentation
*                                   > ```abap
*                                   > METHODS GET_GLOBAL_AUTHORIZATIONS FOR GLOBAL AUTHORIZATION IMPORTING REQUEST requested_authorizations FOR Travel RESULT result,
*                                   > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_GLOBAL_AUTHORIZATIONS().
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
   METHOD earlynumbering_create.
*         ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
*                               kind Method
*                               display_name earlynumbering_create
*                               documentation
*                               > ```abap
*                               > METHODS earlynumbering_create FOR NUMBERING IMPORTING entities FOR CREATE Travel,
*                               > ```
   DATA:
   entity           TYPE STRUCTURE FOR CREATE ZRAP100_R_TravelTP_sol,
*  ^^^^^^ definition local 4
*         kind Variable
*         display_name entity
*         documentation
*         > ```abap
*         > DATA entity TYPE STRUCTURE FOR CREATE ZRAP100_R_TravelTP_sol,
*         > ```
*                                             ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
   travel_id_max    TYPE /dmo/travel_id,
*  ^^^^^^^^^^^^^ definition local 5
*                kind Variable
*                display_name travel_id_max
*                documentation
*                > ```abap
*                > DATA travel_id_max TYPE /dmo/travel_id,
*                > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/TRAVEL_ID`#
   " change to abap_false if you get the ABAP Runtime error 'BEHAVIOR_ILLEGAL_STATEMENT'
   use_number_range TYPE abap_bool VALUE abap_false.
*  ^^^^^^^^^^^^^^^^ definition local 6
*                   kind Variable
*                   display_name use_number_range
*                   documentation
*                   > ```abap
*                   > DATA use_number_range TYPE abap_bool VALUE abap_false.
*                   > ```
 
 "Ensure Travel ID is not set yet (idempotent)- must be checked when BO is draft-enabled
 LOOP AT entities INTO entity WHERE TravelID IS NOT INITIAL.
*        ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(ENTITIES)
*                      ^^^^^^ reference local 4
*                                   ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
   APPEND CORRESPONDING #( entity ) TO mapped-travel.
*                          ^^^^^^ reference local 4
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(MAPPED)
*                                             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 ENDLOOP.
 
 DATA(entities_wo_travelid) = entities.
*     ^^^^^^^^^^^^^^^^^^^^ definition local 7
*                          kind Variable
*                          display_name entities_wo_travelid
*                          documentation
*                          > ```abap
*                          > DATA(entities_wo_travelid) = entities.
*                          > ```
*                             ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(ENTITIES)
 "Remove the entries with an existing Travel ID
 DELETE entities_wo_travelid WHERE TravelID IS NOT INITIAL.
*       ^^^^^^^^^^^^^^^^^^^^ reference local 7
*                                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
   IF use_number_range = abap_true.
*     ^^^^^^^^^^^^^^^^ reference local 6
   "Get numbers
   TRY.
       cl_numberrange_runtime=>number_get(
*      ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_NUMBERRANGE_RUNTIME#
*                              ^^^^^^^^^^ reference scip-abap abap . . CL_NUMBERRANGE_RUNTIME#NUMBER_GET().
         EXPORTING
           nr_range_nr       = '01'
           object            = '/DMO/TRV_M'
           quantity          = CONV #( lines( entities_wo_travelid ) )
*                                             ^^^^^^^^^^^^^^^^^^^^ reference local 7
         IMPORTING
           number            = DATA(number_range_key)
*                                   ^^^^^^^^^^^^^^^^ definition local 8
*                                                    kind Variable
*                                                    display_name number_range_key
*                                                    documentation
*                                                    > ```abap
*                                                    > cl_numberrange_runtime=>number_get( EXPORTING nr_range_nr = '01' object = '/DMO/TRV_M' quantity = CONV #( lines( entities_wo_travelid ) ) IMPORTING number = DATA(number_range_key) returncode = DATA(number_range_return_code) returned_quantity = DATA(number_range_returned_quantity) ).
*                                                    > ```
           returncode        = DATA(number_range_return_code)
*                                   ^^^^^^^^^^^^^^^^^^^^^^^^ definition local 9
*                                                            kind Variable
*                                                            display_name number_range_return_code
*                                                            documentation
*                                                            > ```abap
*                                                            > cl_numberrange_runtime=>number_get( EXPORTING nr_range_nr = '01' object = '/DMO/TRV_M' quantity = CONV #( lines( entities_wo_travelid ) ) IMPORTING number = DATA(number_range_key) returncode = DATA(number_range_return_code) returned_quantity = DATA(number_range_returned_quantity) ).
*                                                            > ```
           returned_quantity = DATA(number_range_returned_quantity)
*                                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition local 10
*                                                                  kind Variable
*                                                                  display_name number_range_returned_quantity
*                                                                  documentation
*                                                                  > ```abap
*                                                                  > cl_numberrange_runtime=>number_get( EXPORTING nr_range_nr = '01' object = '/DMO/TRV_M' quantity = CONV #( lines( entities_wo_travelid ) ) IMPORTING number = DATA(number_range_key) returncode = DATA(number_range_return_code) returned_quantity = DATA(number_range_returned_quantity) ).
*                                                                  > ```
       ).
     CATCH cx_number_ranges INTO DATA(lx_number_ranges).
*          ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CX_NUMBER_RANGES#
*                                     ^^^^^^^^^^^^^^^^ definition local 11
*                                                      kind Variable
*                                                      display_name lx_number_ranges
*                                                      documentation
*                                                      > ```abap
*                                                      > CATCH cx_number_ranges INTO DATA(lx_number_ranges).
*                                                      > ```
       LOOP AT entities_wo_travelid INTO entity.
*              ^^^^^^^^^^^^^^^^^^^^ reference local 7
*                                        ^^^^^^ reference local 4
         APPEND VALUE #(  %cid      = entity-%cid
*                                     ^^^^^^ reference local 4
                          %key      = entity-%key
*                                     ^^^^^^ reference local 4
                          %is_draft = entity-%is_draft
*                                     ^^^^^^ reference local 4
                          %msg      = lx_number_ranges
*                                     ^^^^^^^^^^^^^^^^ reference local 11
                       ) TO reported-travel.
*                           ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(REPORTED)
*                                    ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         APPEND VALUE #(  %cid      = entity-%cid
*                                     ^^^^^^ reference local 4
                          %key      = entity-%key
*                                     ^^^^^^ reference local 4
                          %is_draft = entity-%is_draft
*                                     ^^^^^^ reference local 4
                       ) TO failed-travel.
*                           ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(FAILED)
*                                  ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENDLOOP.
       EXIT.
   ENDTRY.
 
   "determine the first free travel ID from the number range
   travel_id_max = number_range_key - number_range_returned_quantity.
*  ^^^^^^^^^^^^^ reference local 5
*                  ^^^^^^^^^^^^^^^^ reference local 8
*                                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference local 10
 ELSE.
   "determine the first free travel ID without number range
   "Get max travel ID from active table
   SELECT SINGLE FROM zrap100_atravsol FIELDS MAX( travel_id ) AS travelID INTO @travel_id_max.
*                     ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#
*                                                  ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#TRAVEL_ID.
*                                                                                ^^^^^^^^^^^^^ reference local 5
   "Get max travel ID from draft table
   SELECT SINGLE FROM zrap100_dtravsol FIELDS MAX( travelid ) INTO @DATA(max_travelid_draft).
*                     ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_DTRAVSOL#
*                                                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_DTRAVSOL#TRAVELID.
*                                                                        ^^^^^^^^^^^^^^^^^^ definition local 12
*                                                                                           kind Variable
*                                                                                           display_name max_travelid_draft
*                                                                                           documentation
*                                                                                           > ```abap
*                                                                                           > SELECT SINGLE FROM zrap100_dtravsol FIELDS MAX( travelid ) INTO @DATA(max_travelid_draft).
*                                                                                           > ```
   IF max_travelid_draft > travel_id_max.
*     ^^^^^^^^^^^^^^^^^^ reference local 12
*                          ^^^^^^^^^^^^^ reference local 5
     travel_id_max = max_travelid_draft.
*    ^^^^^^^^^^^^^ reference local 5
*                    ^^^^^^^^^^^^^^^^^^ reference local 12
   ENDIF.
 ENDIF.
   "Set Travel ID for new instances w/o ID
 LOOP AT entities_wo_travelid INTO entity.
*        ^^^^^^^^^^^^^^^^^^^^ reference local 7
*                                  ^^^^^^ reference local 4
  travel_id_max += 1.
* ^^^^^^^^^^^^^ reference local 5
  entity-TravelID = travel_id_max.
* ^^^^^^ reference local 4
*        ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                   ^^^^^^^^^^^^^ reference local 5
 
  APPEND VALUE #( %cid      = entity-%cid
*                             ^^^^^^ reference local 4
                  %key      = entity-%key
*                             ^^^^^^ reference local 4
                  %is_draft = entity-%is_draft
*                             ^^^^^^ reference local 4
                ) TO mapped-travel.
*                    ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().(MAPPED)
*                           ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 ENDLOOP.
 
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#EARLYNUMBERING_CREATE().
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().
   METHOD setStatusToOpen.
*         ^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().
*                         kind Method
*                         display_name setStatusToOpen
*                         documentation
*                         > ```abap
*                         > METHODS setStatusToOpen FOR DETERMINE ON MODIFY IMPORTING keys FOR Travel~setStatusToOpen,
*                         > ```
*                         relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#SETSTATUSTOOPEN(). implementation reference
   "Read travel instances of the transferred keys
 READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                 ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
  ENTITY Travel
*        ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
    FIELDS ( OverallStatus )
*            ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
    WITH CORRESPONDING #( keys )
*                         ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().(KEYS)
  RESULT DATA(travels)
*             ^^^^^^^ definition local 13
*                     kind Variable
*                     display_name travels
*                     documentation
*                     > ```abap
*                     > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel FIELDS ( OverallStatus ) WITH CORRESPONDING #( keys ) RESULT DATA(travels) FAILED DATA(read_failed).
*                     > ```
  FAILED DATA(read_failed).
*             ^^^^^^^^^^^ definition local 14
*                         kind Variable
*                         display_name read_failed
*                         documentation
*                         > ```abap
*                         > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel FIELDS ( OverallStatus ) WITH CORRESPONDING #( keys ) RESULT DATA(travels) FAILED DATA(read_failed).
*                         > ```
 
 "If overall travel status is already set, do nothing, i.e. remove such instances
 DELETE travels WHERE OverallStatus IS NOT INITIAL.
*       ^^^^^^^ reference local 13
*                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
 CHECK travels IS NOT INITIAL.
*      ^^^^^^^ reference local 13
 
 "else set overall travel status to open ('O')
 MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
   ENTITY Travel
*         ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     UPDATE SET FIELDS
     WITH VALUE #( FOR travel IN travels ( %tky    = travel-%tky
*                      ^^^^^^ definition local 16
*                             kind Variable
*                             display_name travel
*                             documentation
*                             > ```abap
*                             > MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel UPDATE SET FIELDS WITH VALUE #( FOR travel IN travels ( %tky = travel-%tky OverallStatus = travel_status-open ) ) REPORTED DATA(update_reported).
*                             > ```
*                                ^^^^^^^ reference local 13
*                                                    ^^^^^^ reference local 16
                                           OverallStatus = travel_status-open ) )
*                                          ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                          ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                                        ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.OPEN.
 REPORTED DATA(update_reported).
*              ^^^^^^^^^^^^^^^ definition local 15
*                              kind Variable
*                              display_name update_reported
*                              documentation
*                              > ```abap
*                              > MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel UPDATE SET FIELDS WITH VALUE #( FOR travel IN travels ( %tky = travel-%tky OverallStatus = travel_status-open ) ) REPORTED DATA(update_reported).
*                              > ```
 
 "Set the changing parameter
 reported = CORRESPONDING #( DEEP update_reported ).
*^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().(REPORTED)
*                                 ^^^^^^^^^^^^^^^ reference local 15
 
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#SETSTATUSTOOPEN().
 
 **********************************************************************
 * Validation: Check the validity of the entered customer data
 **********************************************************************
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().
   METHOD validateCustomer.
*         ^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().
*                          kind Method
*                          display_name validateCustomer
*                          documentation
*                          > ```abap
*                          > METHODS validateCustomer FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateCustomer.
*                          > ```
*                          relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#VALIDATECUSTOMER(). implementation reference
       "read relevant travel instance data
       READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
        FIELDS ( CustomerID )
*                ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
        WITH CORRESPONDING #( keys )
*                             ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 17
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel FIELDS ( CustomerID ) WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
 
       DATA customers TYPE SORTED TABLE OF /dmo/customer WITH UNIQUE KEY customer_id.
*           ^^^^^^^^^ definition local 18
*                     kind Variable
*                     display_name customers
*                     documentation
*                     > ```abap
*                     > DATA customers TYPE SORTED TABLE OF /dmo/customer WITH UNIQUE KEY customer_id.
*                     > ```
*                                          ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#
 
       "optimization of DB select: extract distinct non-initial customer IDs
       customers = CORRESPONDING #( travels DISCARDING DUPLICATES MAPPING customer_id = customerID EXCEPT * ).
*      ^^^^^^^^^ reference local 18
*                                   ^^^^^^^ reference local 17
*                                                                         ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#CUSTOMER_ID.
*                                                                                       ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
       DELETE customers WHERE customer_id IS INITIAL.
*             ^^^^^^^^^ reference local 18
*                             ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#CUSTOMER_ID.
       IF customers IS NOT INITIAL.
*         ^^^^^^^^^ reference local 18
 
         "check if customer ID exists
         SELECT FROM /dmo/customer FIELDS customer_id
*                    ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#
                                   FOR ALL ENTRIES IN @customers
*                                                      ^^^^^^^^^ reference local 18
                                   WHERE customer_id = @customers-customer_id
*                                                       ^^^^^^^^^ reference local 18
           INTO TABLE @DATA(valid_customers).
*                           ^^^^^^^^^^^^^^^ definition local 19
*                                           kind Variable
*                                           display_name valid_customers
*                                           documentation
*                                           > ```abap
*                                           > SELECT FROM /dmo/customer FIELDS customer_id FOR ALL ENTRIES IN @customers WHERE customer_id = @customers-customer_id INTO TABLE @DATA(valid_customers).
*                                           > ```
       ENDIF.
 
       "raise msg for non existing and initial customer id
       LOOP AT travels INTO DATA(travel).
*              ^^^^^^^ reference local 17
*                                ^^^^^^ definition local 20
*                                       kind Variable
*                                       display_name travel
*                                       documentation
*                                       > ```abap
*                                       > LOOP AT travels INTO DATA(travel).
*                                       > ```
 
         APPEND VALUE #(  %tky                 = travel-%tky
*                                                ^^^^^^ reference local 20
                          %state_area          = 'VALIDATE_CUSTOMER'
                        ) TO reported-travel.
*                            ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(REPORTED)
*                                     ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
         IF travel-CustomerID IS  INITIAL.
*           ^^^^^^ reference local 20
*                  ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
           APPEND VALUE #( %tky = travel-%tky ) TO failed-travel.
*                                 ^^^^^^ reference local 20
*                                                  ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(FAILED)
*                                                         ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
           APPEND VALUE #( %tky                = travel-%tky
*                                                ^^^^^^ reference local 20
                           %state_area         = 'VALIDATE_CUSTOMER'
                           %msg                = NEW /dmo/cm_flight_messages(
*                                                    ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                   textid   = /dmo/cm_flight_messages=>enter_customer_id
*                                                                             ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                   severity = if_abap_behv_message=>severity-error )
*                                                                             ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                           %element-CustomerID = if_abap_behv=>mk-on
*                                   ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                                ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                         ) TO reported-travel.
*                             ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(REPORTED)
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
         ELSEIF travel-CustomerID IS NOT INITIAL AND NOT line_exists( valid_customers[ customer_id = travel-CustomerID ] ).
*               ^^^^^^ reference local 20
*                      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                                                     ^^^^^^^^^^^^^^^ reference local 19
*                                                                                                    ^^^^^^ reference local 20
*                                                                                                           ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
           APPEND VALUE #(  %tky = travel-%tky ) TO failed-travel.
*                                  ^^^^^^ reference local 20
*                                                   ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(FAILED)
*                                                          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
           APPEND VALUE #(  %tky                = travel-%tky
*                                                 ^^^^^^ reference local 20
                            %state_area         = 'VALIDATE_CUSTOMER'
                            %msg                = NEW /dmo/cm_flight_messages(
*                                                     ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                   customer_id = travel-customerid
*                                                                                ^^^^^^ reference local 20
*                                                                                       ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
                                                                   textid      = /dmo/cm_flight_messages=>customer_unkown
*                                                                                ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                   severity    = if_abap_behv_message=>severity-error )
*                                                                                ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                            %element-CustomerID = if_abap_behv=>mk-on
*                                    ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                                 ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                         ) TO reported-travel.
*                             ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().(REPORTED)
*                                      ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         ENDIF.
 
       ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATECUSTOMER().
 
 **********************************************************************
 * Validation: Check the validity of begin and end dates
 **********************************************************************
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().
   METHOD validateDates.
*         ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().
*                       kind Method
*                       display_name validateDates
*                       documentation
*                       > ```abap
*                       > METHODS validateDates FOR VALIDATE ON SAVE IMPORTING keys FOR Travel~validateDates.
*                       > ```
*                       relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#VALIDATEDATES(). implementation reference
 
     READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                     ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         FIELDS (  BeginDate EndDate TravelID )
*                  ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                            ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                    ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
         WITH CORRESPONDING #( keys )
*                              ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 21
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel FIELDS ( BeginDate EndDate TravelID ) WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
 
     LOOP AT travels INTO DATA(travel).
*            ^^^^^^^ reference local 21
*                              ^^^^^^ definition local 22
*                                     kind Variable
*                                     display_name travel
*                                     documentation
*                                     > ```abap
*                                     > LOOP AT travels INTO DATA(travel).
*                                     > ```
 
       APPEND VALUE #(  %tky               = travel-%tky
*                                            ^^^^^^ reference local 22
                        %state_area        = 'VALIDATE_DATES' ) TO reported-travel.
*                                                                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                                                                           ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
       IF travel-BeginDate IS INITIAL.
*         ^^^^^^ reference local 22
*                ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
         APPEND VALUE #( %tky = travel-%tky ) TO failed-travel.
*                               ^^^^^^ reference local 22
*                                                ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                                                       ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
         APPEND VALUE #( %tky               = travel-%tky
*                                             ^^^^^^ reference local 22
                         %state_area        = 'VALIDATE_DATES'
                          %msg              = NEW /dmo/cm_flight_messages(
*                                                 ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 textid   = /dmo/cm_flight_messages=>enter_begin_date
*                                                                           ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 severity = if_abap_behv_message=>severity-error )
*                                                                           ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                       %element-BeginDate = if_abap_behv=>mk-on ) TO reported-travel.
*                               ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                           ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                    ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                                                                             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENDIF.
       IF travel-BeginDate < cl_abap_context_info=>get_system_date( ) AND travel-BeginDate IS NOT INITIAL.
*         ^^^^^^ reference local 22
*                ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                            ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                  ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
*                                                                         ^^^^^^ reference local 22
*                                                                                ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
         APPEND VALUE #( %tky               = travel-%tky ) TO failed-travel.
*                                             ^^^^^^ reference local 22
*                                                              ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                                                                     ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
         APPEND VALUE #( %tky               = travel-%tky
*                                             ^^^^^^ reference local 22
                         %state_area        = 'VALIDATE_DATES'
                          %msg              = NEW /dmo/cm_flight_messages(
*                                                 ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 begin_date = travel-BeginDate
*                                                                             ^^^^^^ reference local 22
*                                                                                    ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
                                                                 textid     = /dmo/cm_flight_messages=>begin_date_on_or_bef_sysdate
*                                                                             ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 severity   = if_abap_behv_message=>severity-error )
*                                                                             ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                         %element-BeginDate = if_abap_behv=>mk-on ) TO reported-travel.
*                                 ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                                                                               ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENDIF.
       IF travel-EndDate IS INITIAL.
*         ^^^^^^ reference local 22
*                ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
         APPEND VALUE #( %tky = travel-%tky ) TO failed-travel.
*                               ^^^^^^ reference local 22
*                                                ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                                                       ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
         APPEND VALUE #( %tky               = travel-%tky
*                                             ^^^^^^ reference local 22
                         %state_area        = 'VALIDATE_DATES'
                          %msg                = NEW /dmo/cm_flight_messages(
*                                                   ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 textid   = /dmo/cm_flight_messages=>enter_end_date
*                                                                           ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                severity = if_abap_behv_message=>severity-error )
*                                                                          ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                         %element-EndDate   = if_abap_behv=>mk-on ) TO reported-travel.
*                                 ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                                                                               ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENDIF.
       IF travel-EndDate < travel-BeginDate AND travel-BeginDate IS NOT INITIAL
*         ^^^^^^ reference local 22
*                ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                          ^^^^^^ reference local 22
*                                 ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                               ^^^^^^ reference local 22
*                                                      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
                                            AND travel-EndDate IS NOT INITIAL.
*                                               ^^^^^^ reference local 22
*                                                      ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
         APPEND VALUE #( %tky = travel-%tky ) TO failed-travel.
*                               ^^^^^^ reference local 22
*                                                ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(FAILED)
*                                                       ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
         APPEND VALUE #( %tky               = travel-%tky
*                                             ^^^^^^ reference local 22
                         %state_area        = 'VALIDATE_DATES'
                         %msg               = NEW /dmo/cm_flight_messages(
*                                                 ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 textid     = /dmo/cm_flight_messages=>begin_date_bef_end_date
*                                                                             ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                                 begin_date = travel-BeginDate
*                                                                             ^^^^^^ reference local 22
*                                                                                    ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
                                                                 end_date   = travel-EndDate
*                                                                             ^^^^^^ reference local 22
*                                                                                    ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
                                                                 severity   = if_abap_behv_message=>severity-error )
*                                                                             ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                         %element-BeginDate = if_abap_behv=>mk-on
*                                 ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                         %element-EndDate   = if_abap_behv=>mk-on ) TO reported-travel.
*                                 ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().(REPORTED)
*                                                                               ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENDIF.
     ENDLOOP.
 
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#VALIDATEDATES().
 
 **************************************************************************
 * Instance-bound non-factory action with parameter `deductDiscount`:
 * Deduct the specified discount from the booking fee (BookingFee)
 **************************************************************************
*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().
 METHOD deductDiscount.
*       ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().
*                      kind Method
*                      display_name deductDiscount
*                      documentation
*                      > ```abap
*                      > METHODS deductDiscount FOR MODIFY IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
*                      > ```
*                      relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DEDUCTDISCOUNT(). implementation reference
   DATA travels_for_update TYPE TABLE FOR UPDATE ZRAP100_R_TravelTP_sol.
*       ^^^^^^^^^^^^^^^^^^ definition local 23
*                          kind Variable
*                          display_name travels_for_update
*                          documentation
*                          > ```abap
*                          > DATA travels_for_update TYPE TABLE FOR UPDATE ZRAP100_R_TravelTP_sol.
*                          > ```
*                                                ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
   DATA(keys_with_valid_discount) = keys.
*       ^^^^^^^^^^^^^^^^^^^^^^^^ definition local 24
*                                kind Variable
*                                display_name keys_with_valid_discount
*                                documentation
*                                > ```abap
*                                > DATA(keys_with_valid_discount) = keys.
*                                > ```
*                                   ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(KEYS)
 
   " check and handle invalid discount values
   LOOP AT keys_with_valid_discount ASSIGNING FIELD-SYMBOL(<key_with_valid_discount>)
*          ^^^^^^^^^^^^^^^^^^^^^^^^ reference local 24
*                                                          ^^^^^^^^^^^^^^^^^^^^^^^^^ definition local 25
*                                                                                    kind Variable
*                                                                                    display_name <key_with_valid_discount>
*                                                                                    documentation
*                                                                                    > ```abap
*                                                                                    > LOOP AT keys_with_valid_discount ASSIGNING FIELD-SYMBOL(<key_with_valid_discount>) WHERE %param-discount_percent IS INITIAL OR %param-discount_percent > 100 OR %param-discount_percent <= 0.
*                                                                                    > ```
     WHERE %param-discount_percent IS INITIAL OR %param-discount_percent > 100 OR %param-discount_percent <= 0.
 
     " report invalid discount value appropriately
     APPEND VALUE #( %tky                       = <key_with_valid_discount>-%tky ) TO failed-travel.
*                                                 ^^^^^^^^^^^^^^^^^^^^^^^^^ reference local 25
*                                                                                     ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(FAILED)
*                                                                                            ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
     APPEND VALUE #( %tky                       = <key_with_valid_discount>-%tky
*                                                 ^^^^^^^^^^^^^^^^^^^^^^^^^ reference local 25
                     %msg                       = NEW /dmo/cm_flight_messages(
*                                                     ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                       textid = /dmo/cm_flight_messages=>discount_invalid
*                                                               ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CM_FLIGHT_MESSAGES`#
                                                       severity = if_abap_behv_message=>severity-error )
*                                                                 ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV_MESSAGE#
                     %element-TotalPrice        = if_abap_behv=>mk-on
*                             ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE.
*                                                 ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                     %op-%action-deductDiscount = if_abap_behv=>mk-on
*                                                 ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                   ) TO reported-travel.
*                       ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(REPORTED)
*                                ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
     " remove invalid discount value
     DELETE keys_with_valid_discount.
*           ^^^^^^^^^^^^^^^^^^^^^^^^ reference local 24
   ENDLOOP.
 
   " check and go ahead with valid discount values
   CHECK keys_with_valid_discount IS NOT INITIAL.
*        ^^^^^^^^^^^^^^^^^^^^^^^^ reference local 24
 
   " read relevant travel instance data (only booking fee)
   READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENTITY Travel
*           ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       FIELDS ( BookingFee )
*               ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
       WITH CORRESPONDING #( keys_with_valid_discount )
*                            ^^^^^^^^^^^^^^^^^^^^^^^^ reference local 24
     RESULT DATA(travels).
*                ^^^^^^^ definition local 26
*                        kind Variable
*                        display_name travels
*                        documentation
*                        > ```abap
*                        > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel FIELDS ( BookingFee ) WITH CORRESPONDING #( keys_with_valid_discount ) RESULT DATA(travels).
*                        > ```
 
   LOOP AT travels ASSIGNING FIELD-SYMBOL(<travel>).
*          ^^^^^^^ reference local 26
*                                         ^^^^^^^^ definition local 27
*                                                  kind Variable
*                                                  display_name <travel>
*                                                  documentation
*                                                  > ```abap
*                                                  > LOOP AT travels ASSIGNING FIELD-SYMBOL(<travel>).
*                                                  > ```
     DATA percentage TYPE decfloat16.
*         ^^^^^^^^^^ definition local 28
*                    kind Variable
*                    display_name percentage
*                    documentation
*                    > ```abap
*                    > DATA percentage TYPE decfloat16.
*                    > ```
     DATA(discount_percent) = keys_with_valid_discount[ key draft %tky = <travel>-%tky ]-%param-discount_percent.
*         ^^^^^^^^^^^^^^^^ definition local 29
*                          kind Variable
*                          display_name discount_percent
*                          documentation
*                          > ```abap
*                          > DATA(discount_percent) = keys_with_valid_discount[ key draft %tky = <travel>-%tky ]-%param-discount_percent.
*                          > ```
*                             ^^^^^^^^^^^^^^^^^^^^^^^^ reference local 24
*                                                                        ^^^^^^^^ reference local 27
     percentage =  discount_percent / 100 .
*    ^^^^^^^^^^ reference local 28
*                  ^^^^^^^^^^^^^^^^ reference local 29
     DATA(reduced_fee) = <travel>-BookingFee * ( 1 - percentage ) .
*         ^^^^^^^^^^^ definition local 30
*                     kind Variable
*                     display_name reduced_fee
*                     documentation
*                     > ```abap
*                     > DATA(reduced_fee) = <travel>-BookingFee * ( 1 - percentage ) .
*                     > ```
*                        ^^^^^^^^ reference local 27
*                                 ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
*                                                    ^^^^^^^^^^ reference local 28
 
     APPEND VALUE #( %tky       = <travel>-%tky
*                                 ^^^^^^^^ reference local 27
                     BookingFee = reduced_fee
*                    ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
*                                 ^^^^^^^^^^^ reference local 30
                   ) TO travels_for_update.
*                       ^^^^^^^^^^^^^^^^^^ reference local 23
   ENDLOOP.
 
   " update data with reduced fee
   MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                     ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENTITY Travel
*           ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       UPDATE FIELDS ( BookingFee )
*                      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
       WITH travels_for_update.
*           ^^^^^^^^^^^^^^^^^^ reference local 23
 
   " read changed data for action result
   READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
     ENTITY Travel
*           ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ALL FIELDS WITH
       CORRESPONDING #( travels )
*                       ^^^^^^^ reference local 26
     RESULT DATA(travels_with_discount).
*                ^^^^^^^^^^^^^^^^^^^^^ definition local 31
*                                      kind Variable
*                                      display_name travels_with_discount
*                                      documentation
*                                      > ```abap
*                                      > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY Travel ALL FIELDS WITH CORRESPONDING #( travels ) RESULT DATA(travels_with_discount).
*                                      > ```
 
   " set action result
   result = VALUE #( FOR travel IN travels_with_discount ( %tky   = travel-%tky
*  ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().(RESULT)
*                        ^^^^^^ definition local 32
*                               kind Variable
*                               display_name travel
*                               documentation
*                               > ```abap
*                               > result = VALUE #( FOR travel IN travels_with_discount ( %tky = travel-%tky %param = travel ) ).
*                               > ```
*                                  ^^^^^^^^^^^^^^^^^^^^^ reference local 31
*                                                                   ^^^^^^ reference local 32
                                                           %param = travel ) ).
*                                                                   ^^^^^^ reference local 32
 ENDMETHOD.
*         ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#DEDUCTDISCOUNT().
 
 **************************************************************************
 * Instance-bound factory action `copyTravel`:
 * Copy an existing travel instance
 **************************************************************************
*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().
 METHOD copyTravel.
*       ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().
*                  kind Method
*                  display_name copyTravel
*                  documentation
*                  > ```abap
*                  > METHODS copyTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~copyTravel.
*                  > ```
*                  relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#COPYTRAVEL(). implementation reference
    DATA:
       travels       TYPE TABLE FOR CREATE zrap100_r_traveltp_sol\\travel.
*      ^^^^^^^ definition local 33
*              kind Variable
*              display_name travels
*              documentation
*              > ```abap
*              > DATA travels TYPE TABLE FOR CREATE zrap100_r_traveltp_sol\\travel.
*              > ```
 
    " remove travel instances with initial %cid (i.e., not set by caller API)
    READ TABLE keys WITH KEY %cid = '' INTO DATA(key_with_inital_cid).
*              ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(KEYS)
*                                                ^^^^^^^^^^^^^^^^^^^ definition local 34
*                                                                    kind Variable
*                                                                    display_name key_with_inital_cid
*                                                                    documentation
*                                                                    > ```abap
*                                                                    > READ TABLE keys WITH KEY %cid = '' INTO DATA(key_with_inital_cid).
*                                                                    > ```
    ASSERT key_with_inital_cid IS INITIAL.
*          ^^^^^^^^^^^^^^^^^^^ reference local 34
 
    " read the data from the travel instances to be copied
    READ ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE
*                    ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ALL FIELDS WITH CORRESPONDING #( keys )
*                                       ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(KEYS)
    RESULT DATA(travel_read_result)
*               ^^^^^^^^^^^^^^^^^^ definition local 35
*                                  kind Variable
*                                  display_name travel_read_result
*                                  documentation
*                                  > ```abap
*                                  > READ ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE ENTITY travel ALL FIELDS WITH CORRESPONDING #( keys ) RESULT DATA(travel_read_result) FAILED failed.
*                                  > ```
    FAILED failed.
*          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(FAILED)
 
    LOOP AT travel_read_result ASSIGNING FIELD-SYMBOL(<travel>).
*           ^^^^^^^^^^^^^^^^^^ reference local 35
*                                                     ^^^^^^^^ definition local 36
*                                                              kind Variable
*                                                              display_name <travel>
*                                                              documentation
*                                                              > ```abap
*                                                              > LOOP AT travel_read_result ASSIGNING FIELD-SYMBOL(<travel>).
*                                                              > ```
       " fill in travel container for creating new travel instance
       APPEND VALUE #( %cid      = keys[ KEY entity %key = <travel>-%key ]-%cid
*                                  ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(KEYS)
*                                                          ^^^^^^^^ reference local 36
                      %is_draft = keys[ KEY entity %key = <travel>-%key ]-%param-%is_draft
*                                 ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(KEYS)
*                                                         ^^^^^^^^ reference local 36
                      %data     = CORRESPONDING #( <travel> EXCEPT TravelID )
*                                                  ^^^^^^^^ reference local 36
*                                                                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
                   )
       TO travels ASSIGNING FIELD-SYMBOL(<new_travel>).
*         ^^^^^^^ reference local 33
*                                        ^^^^^^^^^^^^ definition local 37
*                                                     kind Variable
*                                                     display_name <new_travel>
*                                                     documentation
*                                                     > ```abap
*                                                     > APPEND VALUE #( %cid = keys[ KEY entity %key = <travel>-%key ]-%cid %is_draft = keys[ KEY entity %key = <travel>-%key ]-%param-%is_draft %data = CORRESPONDING #( <travel> EXCEPT TravelID ) ) TO travels ASSIGNING FIELD-SYMBOL(<new_travel>).
*                                                     > ```
 
       " adjust the copied travel instance data
       "" BeginDate must be on or after system date
       <new_travel>-BeginDate     = cl_abap_context_info=>get_system_date( ).
*      ^^^^^^^^^^^^ reference local 37
*                   ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                   ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                         ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
       "" EndDate must be after BeginDate
       <new_travel>-EndDate       = cl_abap_context_info=>get_system_date( ) + 30.
*      ^^^^^^^^^^^^ reference local 37
*                   ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                   ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                                         ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
       "" OverallStatus of new instances must be set to open ('O')
       <new_travel>-OverallStatus = travel_status-open.
*      ^^^^^^^^^^^^ reference local 37
*                   ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                   ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                 ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.OPEN.
    ENDLOOP.
 
    " create new BO instance
    MODIFY ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE
*                      ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       CREATE FIELDS ( AgencyID CustomerID BeginDate EndDate BookingFee
*                      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
*                               ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                          ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                                    ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                                            ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
                         TotalPrice CurrencyCode OverallStatus Description )
*                        ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE.
*                                   ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
*                                                ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                              ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
          WITH travels
*              ^^^^^^^ reference local 33
       MAPPED DATA(mapped_create).
*                  ^^^^^^^^^^^^^ definition local 38
*                                kind Variable
*                                display_name mapped_create
*                                documentation
*                                > ```abap
*                                > MODIFY ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE ENTITY travel CREATE FIELDS ( AgencyID CustomerID BeginDate EndDate BookingFee TotalPrice CurrencyCode OverallStatus Description ) WITH travels MAPPED DATA(mapped_create).
*                                > ```
 
    " set the new BO instances
    mapped-travel   =  mapped_create-travel .
*   ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().(MAPPED)
*          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                      ^^^^^^^^^^^^^ reference local 38
*                                    ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 ENDMETHOD.
*         ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#COPYTRAVEL().
 
 *************************************************************************************
 * Instance-bound non-factory action: Set the overall travel status to 'A' (accepted)
 *************************************************************************************
*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().
 METHOD acceptTravel.
*       ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().
*                    kind Method
*                    display_name acceptTravel
*                    documentation
*                    > ```abap
*                    > METHODS acceptTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
*                    > ```
*                    relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ACCEPTTRAVEL(). implementation reference
    " modify travel instance
    MODIFY ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE
*                      ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       UPDATE FIELDS ( OverallStatus )
*                      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
       WITH VALUE #( FOR key IN keys ( %tky          = key-%tky
*                        ^^^ definition local 40
*                            kind Variable
*                            display_name key
*                            documentation
*                            > ```abap
*                            > MODIFY ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE ENTITY Travel UPDATE FIELDS ( OverallStatus ) WITH VALUE #( FOR key IN keys ( %tky = key-%tky OverallStatus = travel_status-accepted ) ) FAILED failed REPORTED reported.
*                            > ```
*                               ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(KEYS)
*                                                      ^^^ reference local 40
                                        OverallStatus = travel_status-accepted ) )  " 'A'
*                                       ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                       ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                                     ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.ACCEPTED.
    FAILED failed
*          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(FAILED)
    REPORTED reported.
*            ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(REPORTED)
 
    " read changed data for action result
    READ ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE
*                    ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ALL FIELDS WITH
       CORRESPONDING #( keys )
*                       ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 39
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE ENTITY Travel ALL FIELDS WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
 
    " set the action result parameter
    result = VALUE #( FOR travel IN travels ( %tky   = travel-%tky
*   ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().(RESULT)
*                         ^^^^^^ definition local 41
*                                kind Variable
*                                display_name travel
*                                documentation
*                                > ```abap
*                                > result = VALUE #( FOR travel IN travels ( %tky = travel-%tky %param = travel ) ).
*                                > ```
*                                   ^^^^^^^ reference local 39
*                                                      ^^^^^^ reference local 41
                                             %param = travel ) ).
*                                                     ^^^^^^ reference local 41
 ENDMETHOD.
*         ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#ACCEPTTRAVEL().
 
 
 *************************************************************************************
 * Instance-bound non-factory action: Set the overall travel status to 'X' (rejected)
 *************************************************************************************
*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().
 METHOD rejectTravel.
*       ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().
*                    kind Method
*                    display_name rejectTravel
*                    documentation
*                    > ```abap
*                    > METHODS rejectTravel FOR MODIFY IMPORTING keys FOR ACTION Travel~rejectTravel RESULT result.
*                    > ```
*                    relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#REJECTTRAVEL(). implementation reference
    " modify travel instance(s)
    MODIFY ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE
*                      ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       UPDATE FIELDS ( OverallStatus )
*                      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
       WITH VALUE #( FOR key IN keys ( %tky          = key-%tky
*                        ^^^ definition local 43
*                            kind Variable
*                            display_name key
*                            documentation
*                            > ```abap
*                            > MODIFY ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE ENTITY Travel UPDATE FIELDS ( OverallStatus ) WITH VALUE #( FOR key IN keys ( %tky = key-%tky OverallStatus = travel_status-rejected ) ) FAILED failed REPORTED reported.
*                            > ```
*                               ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(KEYS)
*                                                      ^^^ reference local 43
                                        OverallStatus = travel_status-rejected ) )  " 'X'
*                                       ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                       ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                                     ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.REJECTED.
    FAILED failed
*          ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(FAILED)
    REPORTED reported.
*            ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(REPORTED)
 
    " read changed data for action result
    READ ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE
*                    ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY Travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ALL FIELDS WITH
       CORRESPONDING #( keys )
*                       ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(KEYS)
       RESULT DATA(travels).
*                  ^^^^^^^ definition local 42
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF zrap100_r_traveltp_sol IN LOCAL MODE ENTITY Travel ALL FIELDS WITH CORRESPONDING #( keys ) RESULT DATA(travels).
*                          > ```
 
    " set the action result parameter
    result = VALUE #( FOR travel IN travels ( %tky   = travel-%tky
*   ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().(RESULT)
*                         ^^^^^^ definition local 44
*                                kind Variable
*                                display_name travel
*                                documentation
*                                > ```abap
*                                > result = VALUE #( FOR travel IN travels ( %tky = travel-%tky %param = travel ) ).
*                                > ```
*                                   ^^^^^^^ reference local 42
*                                                      ^^^^^^ reference local 44
                                             %param = travel ) ).
*                                                     ^^^^^^ reference local 44
 ENDMETHOD.
*         ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#REJECTTRAVEL().
 
 
 **************************************************************************
 * Instance-based dynamic feature control
 **************************************************************************
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
   METHOD get_instance_features.
*         ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
*                               kind Method
*                               display_name get_instance_features
*                               documentation
*                               > ```abap
*                               > METHODS get_instance_features FOR INSTANCE FEATURES IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
*                               > ```
   " read relevant travel instance data
     READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE
*                     ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
       ENTITY travel
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
         FIELDS ( TravelID OverallStatus )
*                 ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                          ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
         WITH CORRESPONDING #( keys )
*                              ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(KEYS)
       RESULT DATA(travels)
*                  ^^^^^^^ definition local 45
*                          kind Variable
*                          display_name travels
*                          documentation
*                          > ```abap
*                          > READ ENTITIES OF ZRAP100_R_TravelTP_sol IN LOCAL MODE ENTITY travel FIELDS ( TravelID OverallStatus ) WITH CORRESPONDING #( keys ) RESULT DATA(travels) FAILED failed.
*                          > ```
       FAILED failed.
*             ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(FAILED)
 
     " evaluate the conditions, set the operation state, and set result parameter
     result = VALUE #( FOR travel IN travels
*    ^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().(RESULT)
*                          ^^^^^^ definition local 46
*                                 kind Variable
*                                 display_name travel
*                                 documentation
*                                 > ```abap
*                                 > result = VALUE #( FOR travel IN travels ( %tky = travel-%tky %features-%update = COND #( WHEN travel-OverallStatus = travel_status-accepted THEN if_abap_behv=>fc-o-disabled ELSE if_abap_behv=>fc-o-enabled ) %features-%delete = COND #( WHEN travel-OverallStatus = travel_status-open THEN if_abap_behv=>fc-o-enabled ELSE if_abap_behv=>fc-o-disabled ) %action-deductDiscount = COND #( WHEN travel-Overal …
*                                 > ```
*                                    ^^^^^^^ reference local 45
                       ( %tky                   = travel-%tky
*                                                 ^^^^^^ reference local 46
 
                         %features-%update      = COND #( WHEN travel-OverallStatus = travel_status-accepted
*                                                              ^^^^^^ reference local 46
*                                                                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                                                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                                                                   ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.ACCEPTED.
                                                         THEN if_abap_behv=>fc-o-disabled ELSE if_abap_behv=>fc-o-enabled   )
*                                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                                              ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                         %features-%delete      = COND #( WHEN travel-OverallStatus = travel_status-open
*                                                              ^^^^^^ reference local 46
*                                                                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                                                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                                                                   ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.OPEN.
                                                         THEN if_abap_behv=>fc-o-enabled ELSE if_abap_behv=>fc-o-disabled   )
*                                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                                             ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
 *                        %action-Edit           = COND #( WHEN travel-OverallStatus = travel_status-accepted
 *                                                         THEN if_abap_behv=>fc-o-disabled ELSE if_abap_behv=>fc-o-enabled   )
 *                        %action-acceptTravel   = COND #( WHEN travel-OverallStatus = travel_status-accepted
 *                                                          THEN if_abap_behv=>fc-o-disabled ELSE if_abap_behv=>fc-o-enabled   )
 *                        %action-rejectTravel   = COND #( WHEN travel-OverallStatus = travel_status-rejected
 *                                                          THEN if_abap_behv=>fc-o-disabled ELSE if_abap_behv=>fc-o-enabled   )
                         %action-deductDiscount = COND #( WHEN travel-OverallStatus = travel_status-open
*                                ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DEDUCTDISCOUNT().
*                                                              ^^^^^^ reference local 46
*                                                                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                                                     ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.
*                                                                                                   ^^^^ reference scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#TRAVEL_STATUS.OPEN.
                                                           THEN if_abap_behv=>fc-o-enabled ELSE if_abap_behv=>fc-o-disabled   )
*                                                               ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
*                                                                                               ^^^^^^^^^^^^ reference scip-abap abap . . IF_ABAP_BEHV#
                     ) ).
 
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_BP_TRAVELTP_SOL/LHC_TRAVEL#GET_INSTANCE_FEATURES().
 
 ENDCLASS.
 
