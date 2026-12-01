CLASS lhc_travel DEFINITION INHERITING FROM cl_abap_behavior_handler.
  PRIVATE SECTION.
    METHODS get_instance_features FOR INSTANCE FEATURES
      IMPORTING keys REQUEST requested_features FOR Travel RESULT result.
    METHODS get_instance_authorizations FOR INSTANCE AUTHORIZATION
      IMPORTING keys REQUEST requested_authorizations FOR Travel RESULT result.
    METHODS earlynumbering_create FOR NUMBERING
      IMPORTING entities FOR CREATE Travel.
    METHODS acceptTravel FOR MODIFY
      IMPORTING keys FOR ACTION Travel~acceptTravel RESULT result.
    METHODS deductDiscount FOR MODIFY
      IMPORTING keys FOR ACTION Travel~deductDiscount RESULT result.
    METHODS setInitialStatus FOR DETERMINE ON MODIFY
      IMPORTING keys FOR Travel~setInitialStatus.
    METHODS validateDates FOR VALIDATE ON SAVE
      IMPORTING keys FOR Travel~validateDates.
    METHODS earlynumbering_cba_booking FOR NUMBERING
      IMPORTING entities FOR CREATE Travel\_Booking.
ENDCLASS.

CLASS lhc_travel IMPLEMENTATION.

  METHOD get_instance_features.
    READ ENTITIES OF zi_rap_travel IN LOCAL MODE
      ENTITY Travel
        FIELDS ( OverallStatus ) WITH CORRESPONDING #( keys )
      RESULT DATA(travels).
    result = VALUE #( FOR travel IN travels ( %tky = travel-%tky ) ).
  ENDMETHOD.

  METHOD get_instance_authorizations.
  ENDMETHOD.

  METHOD earlynumbering_create.
    DATA travel TYPE STRUCTURE FOR CREATE zi_rap_travel.
    LOOP AT entities INTO travel.
      APPEND VALUE #( %cid = travel-%cid TravelID = '00000001' ) TO mapped-travel.
    ENDLOOP.
  ENDMETHOD.

  METHOD acceptTravel.
    MODIFY ENTITIES OF zi_rap_travel IN LOCAL MODE
      ENTITY Travel
        UPDATE FIELDS ( OverallStatus )
        WITH VALUE #( FOR key IN keys ( %tky = key-%tky OverallStatus = 'A' ) ).
    READ ENTITIES OF zi_rap_travel IN LOCAL MODE
      ENTITY Travel ALL FIELDS WITH CORRESPONDING #( keys )
      RESULT DATA(travels).
    result = VALUE #( FOR travel IN travels ( %tky = travel-%tky %param = travel ) ).
  ENDMETHOD.

  METHOD deductDiscount.
    DATA updates TYPE TABLE FOR UPDATE zi_rap_travel.
    LOOP AT keys INTO DATA(key).
      APPEND VALUE #( %tky = key-%tky %control-TotalPrice = if_abap_behv=>mk-on ) TO updates.
    ENDLOOP.
  ENDMETHOD.

  METHOD setInitialStatus.
    READ ENTITIES OF zi_rap_travel IN LOCAL MODE
      ENTITY Travel BY \_Booking
        FIELDS ( BookingDate ) WITH CORRESPONDING #( keys )
      RESULT DATA(bookings).
  ENDMETHOD.

  METHOD validateDates.
    DATA failed_travel TYPE TABLE FOR FAILED EARLY zi_rap_travel.
    CLEAR failed_travel.
    READ ENTITIES OF zi_rap_travel IN LOCAL MODE
      ENTITY Travel FIELDS ( BeginDate EndDate ) WITH CORRESPONDING #( keys )
      RESULT DATA(travels).
    LOOP AT travels ASSIGNING FIELD-SYMBOL(<travel>) WHERE BeginDate IS NOT INITIAL.
      APPEND VALUE #( %tky = <travel>-%tky ) TO failed-travel.
      APPEND VALUE #( %tky               = <travel>-%tky
                      %element-BeginDate = if_abap_behv=>mk-on ) TO reported-travel.
    ENDLOOP.
    READ TABLE travels INTO DATA(first) WITH KEY TravelID = keys[ 1 ]-%tky-TravelID.
    DATA(control) = VALUE zi_rap_travel-travelid( ).
  ENDMETHOD.

  METHOD earlynumbering_cba_booking.
    LOOP AT entities INTO DATA(entity).
      LOOP AT entity-%target INTO DATA(booking).
        APPEND VALUE #( %cid      = booking-%cid
                        %key-TravelID = entity-%key-TravelID
                        BookingID = booking-BookingID ) TO mapped-booking.
      ENDLOOP.
    ENDLOOP.
  ENDMETHOD.

ENDCLASS.
