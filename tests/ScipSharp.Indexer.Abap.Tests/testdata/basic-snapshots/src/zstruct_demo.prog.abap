 REPORT zstruct_demo.
*       ^^^^^^^^^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/
*                    kind Namespace
*                    display_name ZSTRUCT_DEMO
 
 DATA: BEGIN OF gs_cfg,
*               ^^^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.
*                      kind Variable
*                      display_name gs_cfg
*                      documentation
*                      > ```abap
*                      > DATA BEGIN OF gs_cfg,
*                      > ```
         active TYPE abap_bool,
*        ^^^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.ACTIVE.
*               kind Field
*               display_name active
*               documentation
*               > ```abap
*               > DATA active TYPE abap_bool,
*               > ```
         level  TYPE i,
*        ^^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.LEVEL.
*              kind Field
*              display_name level
*              documentation
*              > ```abap
*              > DATA level TYPE i,
*              > ```
       END OF gs_cfg.
 DATA gv_name TYPE zshape_row-name.
*     ^^^^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/GV_NAME.
*             kind Variable
*             display_name gv_name
*             documentation
*             > ```abap
*             > DATA gv_name TYPE zshape_row-name.
*             > ```
*                  ^^^^^^^^^^ reference scip-abap abap basic . ZSHAPE_ROW#
*                             ^^^^ reference scip-abap abap basic . ZSHAPE_ROW#NAME.
 CONSTANTS: BEGIN OF gc_mode,
*                    ^^^^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/GC_MODE.
*                            kind Constant
*                            display_name gc_mode
*                            documentation
*                            > ```abap
*                            > CONSTANTS BEGIN OF gc_mode,
*                            > ```
              fast TYPE c LENGTH 1 VALUE 'F',
*             ^^^^ definition scip-abap abap basic . ZSTRUCT_DEMO/GC_MODE.FAST.
*                  kind Constant
*                  display_name fast
*                  documentation
*                  > ```abap
*                  > CONSTANTS fast TYPE c LENGTH 1 VALUE 'F',
*                  > ```
            END OF gc_mode.
 
 START-OF-SELECTION.
   gs_cfg-active = abap_true.
*  ^^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.
*         ^^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.ACTIVE.
   gs_cfg-level = 2.
*  ^^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.
*         ^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.LEVEL.
   IF gs_cfg-level > 1.
*     ^^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.
*            ^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GS_CFG.LEVEL.
     gv_name = gc_mode-fast.
*    ^^^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GV_NAME.
*              ^^^^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GC_MODE.
*                      ^^^^ reference scip-abap abap basic . ZSTRUCT_DEMO/GC_MODE.FAST.
   ENDIF.
 
