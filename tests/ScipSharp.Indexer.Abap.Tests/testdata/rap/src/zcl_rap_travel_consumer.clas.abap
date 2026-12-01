CLASS zcl_rap_travel_consumer DEFINITION PUBLIC FINAL CREATE PUBLIC.
  PUBLIC SECTION.
    TYPES tt_create TYPE TABLE FOR CREATE zi_rap_travel.
    TYPES tt_travels TYPE STANDARD TABLE OF zi_rap_travel WITH DEFAULT KEY.
    METHODS accept IMPORTING iv_travel_id TYPE zi_rap_travel-travelid.
    METHODS list RETURNING VALUE(rt_travels) TYPE tt_travels.
ENDCLASS.

CLASS zcl_rap_travel_consumer IMPLEMENTATION.

  METHOD accept.
    MODIFY ENTITIES OF zi_rap_travel
      ENTITY Travel
        EXECUTE acceptTravel FROM VALUE #( ( TravelID = iv_travel_id ) )
      FAILED DATA(failed)
      REPORTED DATA(reported).
    IF failed-travel IS NOT INITIAL.
      DATA ls_read TYPE STRUCTURE FOR READ RESULT zi_rap_travel.
      ls_read-%data-Description = failed-travel[ 1 ]-%tky-TravelID.
    ENDIF.
    COMMIT ENTITIES RESPONSE OF zi_rap_travel FAILED DATA(commit_failed).
  ENDMETHOD.

  METHOD list.
    DATA lt_agencies TYPE STANDARD TABLE OF zirapagencyv WITH DEFAULT KEY.
    SELECT * FROM zi_rap_travel INTO TABLE @rt_travels.
    SELECT travelid, agencyid FROM zi_rap_travel WHERE overallstatus = 'A' INTO CORRESPONDING FIELDS OF TABLE @rt_travels.
    SELECT t~travel_id FROM zrap_atravel AS t INTO TABLE @DATA(lt_ids).
    SELECT * FROM zirapagencyv INTO TABLE @lt_agencies.
    LOOP AT rt_travels INTO DATA(ls_travel).
      ls_travel-description = ls_travel-agencyid.
    ENDLOOP.
  ENDMETHOD.

ENDCLASS.
