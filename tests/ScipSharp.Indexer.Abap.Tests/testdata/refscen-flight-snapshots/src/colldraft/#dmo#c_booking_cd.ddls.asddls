*⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/C_BOOKING_CD`#
 @AccessControl.authorizationCheck: #MANDATORY
 @EndUserText.label: 'Booking Projection View with CollDraft'
 
 @Metadata.ignorePropagatedAnnotations: true
 @Metadata.allowExtensions: true
 
 define view entity /DMO/C_Booking_CD as select from /dmo/a_book_cd
*                   ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKING_CD`#
*                                     kind Struct
*                                     display_name /DMO/C_Booking_CD
*                                     documentation
*                                     > ```cds
*                                     > define view entity /DMO/C_Booking_CD
*                                     > ```
*                                     documentation
*                                     > Booking Projection View with CollDraft
*                                                    ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#
 //  as projection on /DMO/R_Booking_CD
 {
 key booking_uuid as BookingUuid
*    ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_UUID.
*                    ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKING_CD`#BOOKINGUUID.
*                                kind Field
*                                display_name BookingUuid
*                                documentation
*                                > ```cds
*                                > key booking_uuid as BookingUuid
*                                > ```
*                                relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_UUID. reference
 }
*⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/C_BOOKING_CD`#
 
