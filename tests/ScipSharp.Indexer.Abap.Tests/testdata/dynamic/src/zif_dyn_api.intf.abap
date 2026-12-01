INTERFACE zif_dyn_api PUBLIC.
  CONSTANTS c_class TYPE string VALUE 'ZCL_DYN_TARGET'.
  CONSTANTS: BEGIN OF c_names,
               method TYPE string VALUE 'MAKE',
               table  TYPE string VALUE 'ZDYN_TABLE',
             END OF c_names.
  TYPES ty_id TYPE i.
  METHODS do_it.
ENDINTERFACE.
