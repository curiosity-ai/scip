*⌄ enclosing_range_start scip-abap abap dynamic . Z_DYN_FM().
 FUNCTION z_dyn_fm.
*         ^^^^^^^^ definition scip-abap abap dynamic . Z_DYN_FM().
*                  kind Function
*                  display_name z_dyn_fm
*                  documentation
*                  > ```abap
*                  > FUNCTION z_dyn_fm.
*                  > ```
   PERFORM fg_form.
*          ^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/FG_FORM().
   PERFORM ('FG_FORM').
*            ^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/FG_FORM().
 ENDFUNCTION.
*           ⌃ enclosing_range_end scip-abap abap dynamic . Z_DYN_FM().
 
