REPORT zstruct_demo.

DATA: BEGIN OF gs_cfg,
        active TYPE abap_bool,
        level  TYPE i,
      END OF gs_cfg.
DATA gv_name TYPE zshape_row-name.
CONSTANTS: BEGIN OF gc_mode,
             fast TYPE c LENGTH 1 VALUE 'F',
           END OF gc_mode.

START-OF-SELECTION.
  gs_cfg-active = abap_true.
  gs_cfg-level = 2.
  IF gs_cfg-level > 1.
    gv_name = gc_mode-fast.
  ENDIF.
