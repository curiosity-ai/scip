  using { AdminService } from '@capire/bookstore';
//        ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Genres Tree View
  //
  
  // Tell Fiori about the structure of the hierarchy
  annotate AdminService.Genres with @Aggregation.RecursiveHierarchy #GenresHierarchy : {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
    ParentNavigationProperty : parent, // navigates to a node's parent
//                             ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#parent.
    NodeProperty             : ID, // identifies a node, usually the key
//                             ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
  };
  
  // Fiori expects the following to be defined explicitly, even though they're always the same
  extend AdminService.Genres with @(
//       ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
    // The columns expected by Fiori to be present in hierarchy entities
    Hierarchy.RecursiveHierarchy #GenresHierarchy : {
      LimitedDescendantCount : LimitedDescendantCount,
//                             ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
      DistanceFromRoot       : DistanceFromRoot,
//                             ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
      DrillState             : DrillState,
//                             ^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
      LimitedRank            : LimitedRank
//                             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
    },
    // Disallow filtering on these properties from Fiori UIs
    Capabilities.FilterRestrictions.NonFilterableProperties: [
      'LimitedDescendantCount',
      'DistanceFromRoot',
      'DrillState',
      'LimitedRank'
    ],
    // Disallow sorting on these properties from Fiori UIs
    Capabilities.SortRestrictions.NonSortableProperties    : [
      'LimitedDescendantCount',
      'DistanceFromRoot',
      'DrillState',
      'LimitedRank'
    ],
  ) columns { // Ensure we can query these fields from database
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
    null as LimitedDescendantCount : Int16,
//          ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
//                                 kind Field
//                                 display_name LimitedDescendantCount
//                                 signature_documentation
//                                 > null as LimitedDescendantCount
//                                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                 relationship scip-cap npm @sap/cds . cds/Int16# type_definition
//                                   ^^^^^ reference scip-cap npm @sap/cds . cds/Int16#
//                               ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
    null as DistanceFromRoot       : Int16,
//          ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
//                           kind Field
//                           display_name DistanceFromRoot
//                           signature_documentation
//                           > null as DistanceFromRoot
//                           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                           relationship scip-cap npm @sap/cds . cds/Int16# type_definition
//                                   ^^^^^ reference scip-cap npm @sap/cds . cds/Int16#
//                         ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
    null as DrillState             : String,
//          ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
//                     kind Field
//                     display_name DrillState
//                     signature_documentation
//                     > null as DrillState
//                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                     relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
    null as LimitedRank            : Int16,
//          ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
//                      kind Field
//                      display_name LimitedRank
//                      signature_documentation
//                      > null as LimitedRank
//                      enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                      relationship scip-cap npm @sap/cds . cds/Int16# type_definition
//                                   ^^^^^ reference scip-cap npm @sap/cds . cds/Int16#
//                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
  };
  
