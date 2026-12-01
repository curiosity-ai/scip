 "! @testing BDEF:ZRAP100_R_TravelTP_sol
 CLASS zrap100_tc_travel_eml_sol DEFINITION
*      ^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#
*                                kind Class
*                                display_name zrap100_tc_travel_eml_sol
*                                documentation
*                                > ```abap
*                                > "! @testing BDEF:ZRAP100_R_TravelTP_sol
*                                > CLASS zrap100_tc_travel_eml_sol DEFINITION PUBLIC FINAL CREATE PUBLIC FOR TESTING RISK LEVEL HARMLESS DURATION SHORT.
*                                > ```
   PUBLIC
   FINAL
   CREATE PUBLIC
   FOR TESTING
   RISK LEVEL HARMLESS
   DURATION SHORT.
 
 
   PUBLIC SECTION.
   PROTECTED SECTION.
   PRIVATE SECTION.
     CLASS-DATA:
       cds_test_environment TYPE REF TO if_cds_test_environment,
*      ^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CDS_TEST_ENVIRONMENT.
*                           kind StaticField
*                           display_name cds_test_environment
*                           documentation
*                           > ```abap
*                           > CLASS-DATA cds_test_environment TYPE REF TO if_cds_test_environment,
*                           > ```
*                                       ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_CDS_TEST_ENVIRONMENT#
       sql_test_environment TYPE REF TO if_osql_test_environment,
*      ^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                           kind StaticField
*                           display_name sql_test_environment
*                           documentation
*                           > ```abap
*                           > CLASS-DATA sql_test_environment TYPE REF TO if_osql_test_environment,
*                           > ```
*                                       ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#
       begin_date           TYPE /dmo/begin_date,
*      ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#BEGIN_DATE.
*                 kind StaticField
*                 display_name begin_date
*                 documentation
*                 > ```abap
*                 > CLASS-DATA begin_date TYPE /dmo/begin_date,
*                 > ```
*                                ^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/BEGIN_DATE`#
       end_date             TYPE /dmo/end_date,
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#END_DATE.
*               kind StaticField
*               display_name end_date
*               documentation
*               > ```abap
*               > CLASS-DATA end_date TYPE /dmo/end_date,
*               > ```
*                                ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/END_DATE`#
       agency_mock_data     TYPE STANDARD TABLE OF /dmo/agency,
*      ^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#AGENCY_MOCK_DATA.
*                       kind StaticField
*                       display_name agency_mock_data
*                       documentation
*                       > ```abap
*                       > CLASS-DATA agency_mock_data TYPE STANDARD TABLE OF /dmo/agency,
*                       > ```
*                                                  ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/AGENCY`#
       customer_mock_data   TYPE STANDARD TABLE OF /dmo/customer,
*      ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CUSTOMER_MOCK_DATA.
*                         kind StaticField
*                         display_name customer_mock_data
*                         documentation
*                         > ```abap
*                         > CLASS-DATA customer_mock_data TYPE STANDARD TABLE OF /dmo/customer,
*                         > ```
*                                                  ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#
       carrier_mock_data    TYPE STANDARD TABLE OF /dmo/carrier,
*      ^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CARRIER_MOCK_DATA.
*                        kind StaticField
*                        display_name carrier_mock_data
*                        documentation
*                        > ```abap
*                        > CLASS-DATA carrier_mock_data TYPE STANDARD TABLE OF /dmo/carrier,
*                        > ```
*                                                  ^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CARRIER`#
       flight_mock_data     TYPE STANDARD TABLE OF /dmo/flight.
*      ^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#FLIGHT_MOCK_DATA.
*                       kind StaticField
*                       display_name flight_mock_data
*                       documentation
*                       > ```abap
*                       > CLASS-DATA flight_mock_data TYPE STANDARD TABLE OF /dmo/flight.
*                       > ```
*                                                  ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/FLIGHT`#
 
     CLASS-METHODS:
       class_setup,    " setup test double framework
*      ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_SETUP().
*                  kind StaticMethod
*                  display_name class_setup
*                  documentation
*                  > ```abap
*                  > CLASS-METHODS class_setup,
*                  > ```
       class_teardown. " stop test doubles
*      ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_TEARDOWN().
*                     kind StaticMethod
*                     display_name class_teardown
*                     documentation
*                     > ```abap
*                     > CLASS-METHODS class_teardown.
*                     > ```
     METHODS:
       setup,          " reset test doubles
*      ^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SETUP().
*            kind Method
*            display_name setup
*            documentation
*            > ```abap
*            > METHODS setup,
*            > ```
       teardown.       " rollback any changes
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#TEARDOWN().
*               kind Method
*               display_name teardown
*               documentation
*               > ```abap
*               > METHODS teardown.
*               > ```
 
     METHODS:
       " CUT: create with action call and commit
       create_with_action FOR TESTING RAISING cx_static_check.
*      ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CREATE_WITH_ACTION().
*                         kind Method
*                         display_name create_with_action
*                         documentation
*                         > ```abap
*                         > METHODS create_with_action FOR TESTING RAISING cx_static_check.
*                         > ```
*                                             ^^^^^^^^^^^^^^^ reference scip-abap abap . . CX_STATIC_CHECK#
 
 ENDCLASS.
 
 
 
 CLASS zrap100_tc_travel_eml_sol IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_SETUP().
   METHOD class_setup.
*         ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_SETUP().
*                     kind StaticMethod
*                     display_name class_setup
*                     documentation
*                     > ```abap
*                     > CLASS-METHODS class_setup,
*                     > ```
     " create the test doubles for the underlying CDS entities
     cds_test_environment = cl_cds_test_environment=>create_for_multiple_cds(
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CDS_TEST_ENVIRONMENT.
*                           ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_CDS_TEST_ENVIRONMENT#
*                                                    ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_CDS_TEST_ENVIRONMENT#CREATE_FOR_MULTIPLE_CDS().
                       i_for_entities = VALUE #(
                         ( i_for_entity = 'ZRAP100_R_TravelTP_sol' ) ) ).
 
     " create test doubles for additional used tables.
     sql_test_environment = cl_osql_test_environment=>create(
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                           ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_OSQL_TEST_ENVIRONMENT#
*                                                     ^^^^^^ reference scip-abap abap . . CL_OSQL_TEST_ENVIRONMENT#CREATE().
     i_dependency_list = VALUE #( ( '/DMO/AGENCY' )
                                  ( '/DMO/CUSTOMER' )
                                  ( '/DMO/CARRIER' )
                                  ( '/DMO/FLIGHT' ) ) ).
 
     " prepare the test data
     begin_date = cl_abap_context_info=>get_system_date( ) + 10.
*    ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#BEGIN_DATE.
*                 ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                       ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
     end_date   = cl_abap_context_info=>get_system_date( ) + 30.
*    ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#END_DATE.
*                 ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#
*                                       ^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CONTEXT_INFO#GET_SYSTEM_DATE().
 
     agency_mock_data   = VALUE #( ( agency_id = '070041' name = 'Agency 070041' ) ).
*    ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#AGENCY_MOCK_DATA.
*                                    ^^^^^^^^^ reference scip-abap abap . . `/DMO/AGENCY`#AGENCY_ID.
*                                                         ^^^^ reference scip-abap abap . . `/DMO/AGENCY`#NAME.
     customer_mock_data = VALUE #( ( customer_id = '000093' last_name = 'Customer 000093' ) ).
*    ^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CUSTOMER_MOCK_DATA.
*                                    ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#CUSTOMER_ID.
*                                                           ^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#LAST_NAME.
     carrier_mock_data  = VALUE #( ( carrier_id = '123' name = 'carrier 123' ) ).
*    ^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CARRIER_MOCK_DATA.
*                                    ^^^^^^^^^^ reference scip-abap abap . . `/DMO/CARRIER`#CARRIER_ID.
*                                                       ^^^^ reference scip-abap abap . . `/DMO/CARRIER`#NAME.
     flight_mock_data   = VALUE #( ( carrier_id = '123' connection_id = '9876' flight_date = begin_date
*    ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#FLIGHT_MOCK_DATA.
*                                    ^^^^^^^^^^ reference scip-abap abap . . `/DMO/FLIGHT`#CARRIER_ID.
*                                                       ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/FLIGHT`#CONNECTION_ID.
*                                                                              ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/FLIGHT`#FLIGHT_DATE.
*                                                                                            ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#BEGIN_DATE.
                                     price = '2000' currency_code = 'EUR' ) ).
*                                    ^^^^^ reference scip-abap abap . . `/DMO/FLIGHT`#PRICE.
*                                                   ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/FLIGHT`#CURRENCY_CODE.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_SETUP().
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_TEARDOWN().
   METHOD class_teardown.
*         ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_TEARDOWN().
*                        kind StaticMethod
*                        display_name class_teardown
*                        documentation
*                        > ```abap
*                        > CLASS-METHODS class_teardown.
*                        > ```
     " remove test doubles
     cds_test_environment->destroy(  ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CDS_TEST_ENVIRONMENT.
*                          ^^^^^^^ reference scip-abap abap . . IF_CDS_TEST_ENVIRONMENT#DESTROY().
     sql_test_environment->destroy(  ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                          ^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#DESTROY().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CLASS_TEARDOWN().
 
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CREATE_WITH_ACTION().
   METHOD create_with_action.
*         ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CREATE_WITH_ACTION().
*                            kind Method
*                            display_name create_with_action
*                            documentation
*                            > ```abap
*                            > METHODS create_with_action FOR TESTING RAISING cx_static_check.
*                            > ```
     " create a complete composition: Travel (root)
     MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol
*                       ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
      ENTITY Travel
*            ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
      CREATE FIELDS ( AgencyID CustomerID BeginDate EndDate Description TotalPrice BookingFee CurrencyCode )
*                     ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
*                              ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                         ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                                   ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                                           ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
*                                                                       ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE.
*                                                                                  ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
*                                                                                             ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
        WITH VALUE #( (  %cid = 'ROOT1'
                         AgencyID      = agency_mock_data[ 1 ]-agency_id
*                        ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
*                                        ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#AGENCY_MOCK_DATA.
*                                                              ^^^^^^^^^ reference scip-abap abap . . `/DMO/AGENCY`#AGENCY_ID.
                         CustomerID    = customer_mock_data[ 1 ]-customer_id
*                        ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                        ^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CUSTOMER_MOCK_DATA.
*                                                                ^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER`#CUSTOMER_ID.
                         BeginDate     = begin_date
*                        ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                                        ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#BEGIN_DATE.
                         EndDate       = end_date
*                        ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                                        ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#END_DATE.
                         Description   = 'TestTravel 1'
*                        ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
                         TotalPrice    = '1100'
*                        ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE.
                         BookingFee    = '20'
*                        ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
                         CurrencyCode  = 'EUR'
*                        ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
                      ) )
 
      " execute action `acceptTravel`
      ENTITY Travel
*            ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
        EXECUTE acceptTravel
*               ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ACCEPTTRAVEL().
          FROM VALUE #( ( %cid_ref = 'ROOT1' ) )
 
     " execute action `deductDiscount`
      ENTITY Travel
*            ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
        EXECUTE deductDiscount
*               ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DEDUCTDISCOUNT().
          FROM VALUE #( ( %cid_ref = 'ROOT1'
                          %param-discount_percent = '20' ) )   "=> 20%
 
      " result parameters
      MAPPED   DATA(mapped)
*                   ^^^^^^ definition local 73
*                          kind Variable
*                          display_name mapped
*                          documentation
*                          > ```abap
*                          > MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol ENTITY Travel CREATE FIELDS ( AgencyID CustomerID BeginDate EndDate Description TotalPrice BookingFee CurrencyCode ) WITH VALUE #( ( %cid = 'ROOT1' AgencyID = agency_mock_data[ 1 ]-agency_id CustomerID = customer_mock_data[ 1 ]-customer_id BeginDate = begin_date EndDate = end_date Description = 'TestTravel 1' TotalPrice = '1100' BookingFee = '20' CurrencyC …
*                          > ```
      FAILED   DATA(failed)
*                   ^^^^^^ definition local 74
*                          kind Variable
*                          display_name failed
*                          documentation
*                          > ```abap
*                          > MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol ENTITY Travel CREATE FIELDS ( AgencyID CustomerID BeginDate EndDate Description TotalPrice BookingFee CurrencyCode ) WITH VALUE #( ( %cid = 'ROOT1' AgencyID = agency_mock_data[ 1 ]-agency_id CustomerID = customer_mock_data[ 1 ]-customer_id BeginDate = begin_date EndDate = end_date Description = 'TestTravel 1' TotalPrice = '1100' BookingFee = '20' CurrencyC …
*                          > ```
      REPORTED DATA(reported).
*                   ^^^^^^^^ definition local 75
*                            kind Variable
*                            display_name reported
*                            documentation
*                            > ```abap
*                            > MODIFY ENTITIES OF ZRAP100_R_TravelTP_sol ENTITY Travel CREATE FIELDS ( AgencyID CustomerID BeginDate EndDate Description TotalPrice BookingFee CurrencyCode ) WITH VALUE #( ( %cid = 'ROOT1' AgencyID = agency_mock_data[ 1 ]-agency_id CustomerID = customer_mock_data[ 1 ]-customer_id BeginDate = begin_date EndDate = end_date Description = 'TestTravel 1' TotalPrice = '1100' BookingFee = '20' CurrencyC …
*                            > ```
 
     " expect no failures and messages
     cl_abap_unit_assert=>assert_initial( msg = 'failed'   act = failed ).
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_INITIAL().
*                                                                ^^^^^^ reference local 74
     cl_abap_unit_assert=>assert_initial( msg = 'reported' act = reported ).
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_INITIAL().
*                                                                ^^^^^^^^ reference local 75
 
     " expect a newly created record in mapped tables
     cl_abap_unit_assert=>assert_not_initial( msg = 'mapped-travel'  act = mapped-travel ).
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_NOT_INITIAL().
*                                                                          ^^^^^^ reference local 73
*                                                                                 ^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
     " persist changes into the database (using the test doubles)
     COMMIT ENTITIES RESPONSES
       FAILED   DATA(commit_failed)
*                    ^^^^^^^^^^^^^ definition local 76
*                                  kind Variable
*                                  display_name commit_failed
*                                  documentation
*                                  > ```abap
*                                  > COMMIT ENTITIES RESPONSES FAILED DATA(commit_failed) REPORTED DATA(commit_reported).
*                                  > ```
       REPORTED DATA(commit_reported).
*                    ^^^^^^^^^^^^^^^ definition local 77
*                                    kind Variable
*                                    display_name commit_reported
*                                    documentation
*                                    > ```abap
*                                    > COMMIT ENTITIES RESPONSES FAILED DATA(commit_failed) REPORTED DATA(commit_reported).
*                                    > ```
 
     " no failures expected
     cl_abap_unit_assert=>assert_initial( msg = 'commit_failed'   act = commit_failed ).
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_INITIAL().
*                                                                       ^^^^^^^^^^^^^ reference local 76
     cl_abap_unit_assert=>assert_initial( msg = 'commit_reported' act = commit_reported ).
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_INITIAL().
*                                                                       ^^^^^^^^^^^^^^^ reference local 77
 
     " read the data from the persisted travel entity (using the test doubles)
     SELECT * FROM ZRAP100_R_TravelTP_sol INTO TABLE @DATA(lt_travel). "#EC CI_NOORDER
*                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                                          ^^^^^^^^^ definition local 78
*                                                                    kind Variable
*                                                                    display_name lt_travel
*                                                                    documentation
*                                                                    > ```abap
*                                                                    > SELECT * FROM ZRAP100_R_TravelTP_sol INTO TABLE @DATA(lt_travel).
*                                                                    > ```
     "#EC CI_ALL_FIELDS_NEEDED
     "#EC CI_NOWHERE
     " assert the existence of the persisted travel entity
     cl_abap_unit_assert=>assert_not_initial( msg = 'travel from db' act = lt_travel ).
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_NOT_INITIAL().
*                                                                          ^^^^^^^^^ reference local 78
     " assert the generation of a travel ID (key) at creation
     cl_abap_unit_assert=>assert_not_initial( msg = 'travel-id' act = lt_travel[ 1 ]-TravelID ). "#EC CI_NOORDER
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_NOT_INITIAL().
*                                                                     ^^^^^^^^^ reference local 78
*                                                                                    ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
     " assert that the action has changed the overall status
     cl_abap_unit_assert=>assert_equals( msg = 'overall status' exp = 'A' act = lt_travel[ 1 ]-OverallStatus ). "#EC CI_NOORDER
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_EQUALS().
*                                                                               ^^^^^^^^^ reference local 78
*                                                                                              ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
     " assert the discounted booking_fee
     cl_abap_unit_assert=>assert_equals( msg = 'discounted booking_fee' exp = '16' act = lt_travel[ 1 ]-BookingFee ). "#EC CI_NOORDER
*    ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#
*                         ^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_UNIT_ASSERT#ASSERT_EQUALS().
*                                                                                        ^^^^^^^^^ reference local 78
*                                                                                                       ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
 
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CREATE_WITH_ACTION().
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SETUP().
   METHOD setup.
*         ^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SETUP().
*               kind Method
*               display_name setup
*               documentation
*               > ```abap
*               > METHODS setup,
*               > ```
     " clear the test doubles per test
     cds_test_environment->clear_doubles(  ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CDS_TEST_ENVIRONMENT.
*                          ^^^^^^^^^^^^^ reference scip-abap abap . . IF_CDS_TEST_ENVIRONMENT#CLEAR_DOUBLES().
     sql_test_environment->clear_doubles(  ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                          ^^^^^^^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#CLEAR_DOUBLES().
     " insert test data into test doubles
     sql_test_environment->insert_test_data( agency_mock_data   ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                          ^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#INSERT_TEST_DATA().
*                                            ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#AGENCY_MOCK_DATA.
     sql_test_environment->insert_test_data( customer_mock_data ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                          ^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#INSERT_TEST_DATA().
*                                            ^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CUSTOMER_MOCK_DATA.
     sql_test_environment->insert_test_data( carrier_mock_data  ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                          ^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#INSERT_TEST_DATA().
*                                            ^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#CARRIER_MOCK_DATA.
     sql_test_environment->insert_test_data( flight_mock_data   ).
*    ^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SQL_TEST_ENVIRONMENT.
*                          ^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OSQL_TEST_ENVIRONMENT#INSERT_TEST_DATA().
*                                            ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#FLIGHT_MOCK_DATA.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#SETUP().
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#TEARDOWN().
   METHOD teardown.
*         ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#TEARDOWN().
*                  kind Method
*                  display_name teardown
*                  documentation
*                  > ```abap
*                  > METHODS teardown.
*                  > ```
     " clean up any involved entity
     ROLLBACK ENTITIES.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_TC_TRAVEL_EML_SOL#TEARDOWN().
 
 
 ENDCLASS.
 
