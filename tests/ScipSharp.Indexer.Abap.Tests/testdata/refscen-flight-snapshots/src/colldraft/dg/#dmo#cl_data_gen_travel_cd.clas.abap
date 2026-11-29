 CLASS /dmo/cl_data_gen_travel_cd DEFINITION
*      ^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/CL_DATA_GEN_TRAVEL_CD`#
*                                 kind Class
*                                 display_name /dmo/cl_data_gen_travel_cd
*                                 documentation
*                                 > ```abap
*                                 > CLASS /dmo/cl_data_gen_travel_cd DEFINITION PUBLIC FINAL CREATE PUBLIC .
*                                 > ```
*                                 relationship scip-abap abap . . IF_BADI_INTERFACE# implementation reference
*                                 relationship scip-abap abap . . `/DMO/IF_DATA_GENERATION_BADI`# implementation reference
   PUBLIC
   FINAL
   CREATE PUBLIC .
 
   PUBLIC SECTION.
 
     INTERFACES if_badi_interface .
*               ^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_BADI_INTERFACE#
     INTERFACES /dmo/if_data_generation_badi .
*               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/IF_DATA_GENERATION_BADI`#
   PROTECTED SECTION.
   PRIVATE SECTION.
 ENDCLASS.
 
 
 
 CLASS /dmo/cl_data_gen_travel_cd IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/CL_DATA_GEN_TRAVEL_CD`#
 
 
   METHOD /dmo/if_data_generation_badi~data_generation.
     lcl_travel_gen_cd=>get_instance( )->create( out ).
*    ^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/CL_DATA_GEN_TRAVEL_CD`/LCL_TRAVEL_GEN_CD#
     lcl_booking_gen_cd=>get_instance( )->create( out ).
   ENDMETHOD.
 ENDCLASS.
 
