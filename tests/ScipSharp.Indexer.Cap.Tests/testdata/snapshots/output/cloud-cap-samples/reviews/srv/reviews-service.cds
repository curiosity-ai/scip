  using { sap.capire.reviews as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/
//                   ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/
//                              ^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/
  
//⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/
  service ReviewsService @(path:'/reviews') {
//        ^^^^^^^^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//                       kind Interface
//                       display_name ReviewsService
//                       signature_documentation
//                       > service ReviewsService @(path:'/reviews')
  
    // Sync API
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
    entity Reviews as projection on my.Reviews excluding { likes }
//         ^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//                 kind Class
//                 display_name Reviews
//                 signature_documentation
//                 > entity Reviews as projection on my.Reviews excluding { likes }
//                 enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//                 relationship scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews# reference
//                 relationship scip-odata odata ReviewsService . EntityContainer#Reviews. reference
//                 relationship scip-odata odata ReviewsService . Reviews# reference
//                                  ^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/
//                                     ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//                                                         ^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#likes.
//                                                               ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().
//               ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().(review)
    action like (review: type of Reviews:ID);
//         ^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().
//              kind Method
//              display_name like
//              signature_documentation
//              > action like (review: type of Reviews:ID)
//              enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//              relationship scip-odata odata ReviewsService . like(). reference
//               ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().(review)
//                      kind Parameter
//                      display_name review
//                      signature_documentation
//                      > review: type of Reviews:ID
//                      enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().
//                               ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//                                       ^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#ID.
//                                        ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().(review)
//                                          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/like().
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().
//                 ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().(review)
    action unlike (review: type of Reviews:ID);
//         ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().
//                kind Method
//                display_name unlike
//                signature_documentation
//                > action unlike (review: type of Reviews:ID)
//                enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//                relationship scip-odata odata ReviewsService . unlike(). reference
//                 ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().(review)
//                        kind Parameter
//                        display_name review
//                        signature_documentation
//                        > review: type of Reviews:ID
//                        enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().
//                                 ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//                                         ^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#ID.
//                                          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().(review)
//                                            ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/unlike().
  
    // Async API
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#
    event reviewed : {
//        ^^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#
//                 kind Event
//                 display_name reviewed
//                 signature_documentation
//                 > event reviewed : { subject : type of Reviews:subject; count : Integer; rating : Decimal; }
//                 enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//    ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#subject.
      subject : type of Reviews:subject;
//    ^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#subject.
//            kind Field
//            display_name subject
//            signature_documentation
//            > subject : type of Reviews:subject
//            enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#
//                      ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//                              ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#subject.
//                                    ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#subject.
//    ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#count.
      count   : Integer;
//    ^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#count.
//          kind Field
//          display_name count
//          signature_documentation
//          > count : Integer
//          enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#
//          relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//              ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                    ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#count.
//    ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#rating.
      rating  : Decimal;
//    ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#rating.
//           kind Field
//           display_name rating
//           signature_documentation
//           > rating : Decimal
//           enclosing_symbol scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#
//           relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//              ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                    ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#rating.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/reviewed#
  
    // Input validation
    annotate Reviews with {
//           ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
      subject  @mandatory;
//    ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#subject.
//              ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
      title    @mandatory;
//    ^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#title.
//              ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
      rating   @assert.range;
//    ^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#rating.
//              ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Minimum.
//              ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Maximum.
    }
  
  }
//⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 ReviewsService/
  
  
  // Access control restrictions
  annotate ReviewsService.Reviews with @restrict:[
//         ^^^^^^^^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//                        ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
    { grant:'READ',   to:'any' },                 // everybody can read reviews
    { grant:'CREATE', to:'authenticated-user' },  // users must login to add reviews
    { grant:'UPDATE', to:'authenticated-user', where:'reviewer=$user' },
    { grant:'DELETE', to:'admin' },
  ];
  
  annotate ReviewsService with @restrict:[
//         ^^^^^^^^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/
    { grant:'like', to:'identified-user' },
    { grant:'unlike', to:'identified-user', where:'user=$user' },
  ];
  
