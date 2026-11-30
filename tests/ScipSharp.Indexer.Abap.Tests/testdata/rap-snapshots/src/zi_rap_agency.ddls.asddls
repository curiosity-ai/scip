*⌄ enclosing_range_start scip-abap abap rap . ZI_RAP_AGENCY#
 @AbapCatalog.sqlViewName: 'ZIRAPAGENCYV'
 @EndUserText.label: 'Agency'
 define view ZI_RAP_Agency
*            ^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_AGENCY#
*                          kind Struct
*                          display_name ZI_RAP_Agency
*                          documentation
*                          > ```cds
*                          > define view ZI_RAP_Agency
*                          > ```
*                          documentation
*                          > Agency
*                          > 
*                          > SQL view `ZIRAPAGENCYV`
   as select from zrap_aagency
*                 ^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_AAGENCY#
 {
   key agency_id as AgencyID,
*      ^^^^^^^^^ reference scip-abap abap rap . ZRAP_AAGENCY#AGENCY_ID.
*                   ^^^^^^^^ definition scip-abap abap rap . ZI_RAP_AGENCY#AGENCYID.
*                            kind Field
*                            display_name AgencyID
*                            documentation
*                            > ```cds
*                            > key agency_id as AgencyID
*                            > ```
*                            relationship scip-abap abap rap . ZRAP_AAGENCY#AGENCY_ID. reference
       name      as Name,
*      ^^^^ reference scip-abap abap rap . ZRAP_AAGENCY#NAME.
*                   ^^^^ definition scip-abap abap rap . ZI_RAP_AGENCY#NAME.
*                        kind Field
*                        display_name Name
*                        documentation
*                        > ```cds
*                        > name as Name
*                        > ```
*                        documentation
*                        > Type: c LENGTH 80
*                        relationship scip-abap abap rap . ZRAP_AAGENCY#NAME. reference
       country
*      ^^^^^^^ definition scip-abap abap rap . ZI_RAP_AGENCY#COUNTRY.
*              kind Field
*              display_name country
*              documentation
*              > ```cds
*              > country
*              > ```
*              documentation
*              > Type: c LENGTH 3
*              relationship scip-abap abap rap . ZRAP_AAGENCY#COUNTRY. reference
*      ^^^^^^^ reference scip-abap abap rap . ZRAP_AAGENCY#COUNTRY.
 }
 where country <> ''
*      ^^^^^^^ reference scip-abap abap rap . ZRAP_AAGENCY#COUNTRY.
*                  ⌃ enclosing_range_end scip-abap abap rap . ZI_RAP_AGENCY#
 
