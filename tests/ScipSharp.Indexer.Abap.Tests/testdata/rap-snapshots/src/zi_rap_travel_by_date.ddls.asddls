*⌄ enclosing_range_start scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#
 @EndUserText.label: 'Travels on a date'
 define view entity ZI_RAP_Travel_By_Date
*                   ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#
*                                         kind Struct
*                                         display_name ZI_RAP_Travel_By_Date
*                                         documentation
*                                         > ```cds
*                                         > define view entity ZI_RAP_Travel_By_Date
*                                         > ```
*                                         documentation
*                                         > Travels on a date
   with parameters
     p_date : abap.dats
*    ^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#(P_DATE)
*           kind Parameter
*           display_name p_date
*           documentation
*           > ```cds
*           > p_date : abap.dats
*           > ```
   as select from ZI_RAP_Travel as t
*                 ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
 {
   key t.TravelID,
*        ^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#TRAVELID.
*                 kind Field
*                 display_name TravelID
*                 documentation
*                 > ```cds
*                 > key t.TravelID
*                 > ```
*                 documentation
*                 > Type: n LENGTH 8
*                 relationship scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID. reference
*        ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
       t.BeginDate,
*        ^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#BEGINDATE.
*                  kind Field
*                  display_name BeginDate
*                  documentation
*                  > ```cds
*                  > t.BeginDate
*                  > ```
*                  documentation
*                  > Type: d
*                  relationship scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE. reference
*        ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
       t._Agency.Name as AgencyName,
*        ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY.
*                ^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#NAME.
*                        ^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#AGENCYNAME.
*                                   kind Field
*                                   display_name AgencyName
*                                   documentation
*                                   > ```cds
*                                   > t._Agency.Name as AgencyName
*                                   > ```
*                                   relationship scip-abap abap rap . ZI_RAP_AGENCY#NAME. reference
       $parameters.p_date as KeyDate
*                  ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#(P_DATE)
*                            ^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#KEYDATE.
*                                    kind Field
*                                    display_name KeyDate
*                                    documentation
*                                    > ```cds
*                                    > $parameters.p_date as KeyDate
*                                    > ```
*                                    documentation
*                                    > Type: d
*                                    relationship scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#(P_DATE) reference
 }
 where t.BeginDate <= $parameters.p_date
*        ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
*                                 ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#(P_DATE)
   and t.EndDate   >= $parameters.p_date
*        ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#ENDDATE.
*                                 ^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#(P_DATE)
*                                      ⌃ enclosing_range_end scip-abap abap rap . ZI_RAP_TRAVEL_BY_DATE#
 
