REPORT zdyn_report.

CONSTANTS gc_form TYPE string VALUE 'SHOW'.
CONSTANTS: BEGIN OF gc_prog,
             name  TYPE string VALUE 'ZDYN_REPORT',
             group TYPE string VALUE 'SAPLZDYN_FG',
           END OF gc_prog.
DATA gv_counter TYPE i.
DATA gv_form TYPE string VALUE 'FG_FORM'.
DATA gv_name TYPE string.
TYPES: BEGIN OF ty_local,
         id TYPE i,
       END OF ty_local.

CLASS lcl_local DEFINITION.
  PUBLIC SECTION.
    CLASS-METHODS hello.
ENDCLASS.

CLASS lcl_local IMPLEMENTATION.
  METHOD hello.
  ENDMETHOD.
ENDCLASS.

START-OF-SELECTION.
  DATA lo TYPE REF TO object.
  DATA lr TYPE REF TO data.
  FIELD-SYMBOLS <fs> TYPE any.

  " local classes and types of the program
  CREATE OBJECT lo TYPE ('LCL_LOCAL').
  CALL METHOD ('LCL_LOCAL')=>('HELLO').
  CREATE DATA lr TYPE ('TY_LOCAL-ID').
  CREATE DATA lr TYPE REF TO ('\PROGRAM=ZDYN_REPORT\CLASS=LCL_LOCAL').
  ASSIGN ('GV_COUNTER') TO <fs>.

  " forms of this and of other programs
  PERFORM ('SHOW').
  PERFORM (gc_form).
  PERFORM show IN PROGRAM zdyn_report.
  PERFORM (gv_form) IN PROGRAM saplzdyn_fg IF FOUND.
  PERFORM fg_form IN PROGRAM (gc_prog-group).
  PERFORM fg_form(saplzdyn_fg).
  PERFORM ('FG_FORM') IN PROGRAM ('SAPLZDYN_FG').
  PERFORM ext_form IN PROGRAM zext_prog IF FOUND.
  PERFORM (gv_name) IN PROGRAM (gv_name) IF FOUND.
  SUBMIT (gc_prog-name) AND RETURN.
  CALL FUNCTION 'Z_DYN_FM'.

  " assigned twice: not known
  gv_name = 'SHOW'.
  gv_name = 'FG_FORM'.

FORM show.
ENDFORM.
