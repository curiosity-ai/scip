  using { AdminService } from '@capire/bookstore';
//        ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Genres Tree View
  //
  
  // Tell Fiori about the structure of the hierarchy
//                                  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Aggregation.V1.RecursiveHierarchy#GenresHierarchy`.
  annotate AdminService.Genres with @Aggregation.RecursiveHierarchy #GenresHierarchy : {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . RecursiveHierarchy.
//                                   ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Aggregation.V1.RecursiveHierarchy#GenresHierarchy`.
//                                                                  kind Property
//                                                                  display_name @RecursiveHierarchy#GenresHierarchy
//                                                                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                                                  documentation
//                                                                  > Annotation `@Org.OData.Aggregation.V1.RecursiveHierarchy#GenresHierarchy`
//                                                                  relationship scip-odata odata AdminService . Genres#`@Org.OData.Aggregation.V1.RecursiveHierarchy#GenresHierarchy`. reference
//                                                                  relationship scip-odata odata Org.OData.Aggregation.V1 . RecursiveHierarchy. reference
    ParentNavigationProperty : parent, // navigates to a node's parent
//  ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . RecursiveHierarchyType#ParentNavigationProperty.
//                             ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#parent.
    NodeProperty             : ID, // identifies a node, usually the key
//  ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Aggregation.V1 . RecursiveHierarchyType#NodeProperty.
//                             ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
  };
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Aggregation.V1.RecursiveHierarchy#GenresHierarchy`.
  
  // Fiori expects the following to be defined explicitly, even though they're always the same
  extend AdminService.Genres with @(
//       ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
    // The columns expected by Fiori to be present in hierarchy entities
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@com.sap.vocabularies.Hierarchy.v1.RecursiveHierarchy#GenresHierarchy`.
    Hierarchy.RecursiveHierarchy #GenresHierarchy : {
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Hierarchy.v1 . RecursiveHierarchy.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@com.sap.vocabularies.Hierarchy.v1.RecursiveHierarchy#GenresHierarchy`.
//                               kind Property
//                               display_name @RecursiveHierarchy#GenresHierarchy
//                               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                               documentation
//                               > Annotation `@com.sap.vocabularies.Hierarchy.v1.RecursiveHierarchy#GenresHierarchy`
//                               relationship scip-odata odata AdminService . Genres#`@com.sap.vocabularies.Hierarchy.v1.RecursiveHierarchy#GenresHierarchy`. reference
//                               relationship scip-odata odata com.sap.vocabularies.Hierarchy.v1 . RecursiveHierarchy. reference
      LimitedDescendantCount : LimitedDescendantCount,
//    ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Hierarchy.v1 . RecursiveHierarchyType#LimitedDescendantCount.
//                             ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
      DistanceFromRoot       : DistanceFromRoot,
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Hierarchy.v1 . RecursiveHierarchyType#DistanceFromRoot.
//                             ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
      DrillState             : DrillState,
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Hierarchy.v1 . RecursiveHierarchyType#DrillState.
//                             ^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
      LimitedRank            : LimitedRank
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Hierarchy.v1 . RecursiveHierarchyType#LimitedRank.
//                             ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@com.sap.vocabularies.Hierarchy.v1.RecursiveHierarchy#GenresHierarchy`.
    // Disallow filtering on these properties from Fiori UIs
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Capabilities.V1.FilterRestrictions`.
    Capabilities.FilterRestrictions.NonFilterableProperties: [
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterRestrictions.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Capabilities.V1.FilterRestrictions`.
//                                  kind Property
//                                  display_name @FilterRestrictions
//                                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                  documentation
//                                  > Annotation `@Org.OData.Capabilities.V1.FilterRestrictions`
//                                  relationship scip-odata odata AdminService . Genres#`@Org.OData.Capabilities.V1.FilterRestrictions`. reference
//                                  relationship scip-odata odata Org.OData.Capabilities.V1 . FilterRestrictions. reference
//                                  ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterRestrictionsType#NonFilterableProperties.
      'LimitedDescendantCount',
//     ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
      'DistanceFromRoot',
//     ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
      'DrillState',
//     ^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
      'LimitedRank'
//     ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Capabilities.V1.FilterRestrictions`.
    // Disallow sorting on these properties from Fiori UIs
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Capabilities.V1.SortRestrictions`.
    Capabilities.SortRestrictions.NonSortableProperties    : [
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . SortRestrictions.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Capabilities.V1.SortRestrictions`.
//                                kind Property
//                                display_name @SortRestrictions
//                                enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                documentation
//                                > Annotation `@Org.OData.Capabilities.V1.SortRestrictions`
//                                relationship scip-odata odata AdminService . Genres#`@Org.OData.Capabilities.V1.SortRestrictions`. reference
//                                relationship scip-odata odata Org.OData.Capabilities.V1 . SortRestrictions. reference
//                                ^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . SortRestrictionsType#NonSortableProperties.
      'LimitedDescendantCount',
//     ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedDescendantCount.
      'DistanceFromRoot',
//     ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DistanceFromRoot.
      'DrillState',
//     ^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#DrillState.
      'LimitedRank'
//     ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@Org.OData.Capabilities.V1.SortRestrictions`.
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
//                                 relationship scip-odata odata AdminService . Genres#LimitedDescendantCount. reference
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
//                           relationship scip-odata odata AdminService . Genres#DistanceFromRoot. reference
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
//                     relationship scip-odata odata AdminService . Genres#DrillState. reference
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
//                      relationship scip-odata odata AdminService . Genres#LimitedRank. reference
//                                   ^^^^^ reference scip-cap npm @sap/cds . cds/Int16#
//                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#LimitedRank.
  };
  
