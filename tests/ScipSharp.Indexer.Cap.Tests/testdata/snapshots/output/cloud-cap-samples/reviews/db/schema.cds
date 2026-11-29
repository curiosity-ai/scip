//⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/
  namespace sap.capire.reviews;
//          ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/
//                             kind Namespace
//                             display_name reviews
//                            ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/
  using { User } from '@sap/cds/common';
//        ^^^^ reference scip-cap npm @sap/cds . User#
  
  // Reviewed subjects can be any entity that is uniquely identified
  // by a single key element such as a UUID
//⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/ReviewedSubject#
  type ReviewedSubject : String(111);
//     ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/ReviewedSubject#
//                     kind TypeAlias
//                     display_name ReviewedSubject
//                     signature_documentation
//                     > type ReviewedSubject : String(111)
//                     relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                  ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/ReviewedSubject#
  
//⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
  entity Reviews {
//       ^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//               kind Class
//               display_name Reviews
//               signature_documentation
//               > entity Reviews
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#ID.
    key ID   : UUID;
//      ^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : UUID
//         enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//         relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//             ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#ID.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#subject.
    subject  : ReviewedSubject;
//  ^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#subject.
//          kind Field
//          display_name subject
//          signature_documentation
//          > subject : ReviewedSubject
//          enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//          relationship scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/ReviewedSubject# type_definition
//             ^^^^^^^^^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/ReviewedSubject#
//                           ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#subject.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#reviewer.
    reviewer : User;
//  ^^^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#reviewer.
//           kind Field
//           display_name reviewer
//           signature_documentation
//           > reviewer : User
//           enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//           relationship scip-cap npm @sap/cds . User# type_definition
//             ^^^^ reference scip-cap npm @sap/cds . User#
//                ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#reviewer.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#rating.
    rating   : Rating;
//  ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#rating.
//         kind Field
//         display_name rating
//         signature_documentation
//         > rating : Rating
//         enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//         relationship scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating# type_definition
//             ^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//                  ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#rating.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#title.
    title    : String(111);
//  ^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#title.
//        kind Field
//        display_name title
//        signature_documentation
//        > title : String(111)
//        enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                       ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#title.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#text.
    text     : String(1111);
//  ^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#text.
//       kind Field
//       display_name text
//       signature_documentation
//       > text : String(1111)
//       enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                        ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#text.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#date.
    date     : DateTime;
//  ^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#date.
//       kind Field
//       display_name date
//       signature_documentation
//       > date : DateTime
//       enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//       relationship scip-cap npm @sap/cds . cds/DateTime# type_definition
//             ^^^^^^^^ reference scip-cap npm @sap/cds . cds/DateTime#
//                    ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#date.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#likes.
    likes    : Composition of many Likes on likes.review = $self;
//  ^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#likes.
//        kind Field
//        display_name likes
//        signature_documentation
//        > likes : Composition of many Likes on likes.review = $self
//        enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//        relationship scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes# type_definition
//                                 ^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#
//                                          ^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#likes.
//                                                ^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#review.
//                                                             ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#likes.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#liked.
    liked    : Integer default 0; // counter for likes as helpful review (count of all _likes belonging to this review)
//  ^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#liked.
//        kind Field
//        display_name liked
//        signature_documentation
//        > liked : Integer
//        enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//        relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                             ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#liked.
  }
//⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
  
//⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
  type Rating : Integer enum {
//     ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//            kind Enum
//            display_name Rating
//            signature_documentation
//            > type Rating : Integer enum { Best = 5; Good = 4; Avg = 3; Poor = 2; Worst = 1; }
//            relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//              ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Best.
    Best  = 5;
//  ^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Best.
//       kind EnumMember
//       display_name Best
//       signature_documentation
//       > Best = 5
//       enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Best.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Good.
    Good  = 4;
//  ^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Good.
//       kind EnumMember
//       display_name Good
//       signature_documentation
//       > Good = 4
//       enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Good.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Avg.
    Avg   = 3;
//  ^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Avg.
//      kind EnumMember
//      display_name Avg
//      signature_documentation
//      > Avg = 3
//      enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Avg.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Poor.
    Poor  = 2;
//  ^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Poor.
//       kind EnumMember
//       display_name Poor
//       signature_documentation
//       > Poor = 2
//       enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Poor.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Worst.
    Worst = 1;
//  ^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Worst.
//        kind EnumMember
//        display_name Worst
//        signature_documentation
//        > Worst = 1
//        enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
//          ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#Worst.
  }
//⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Rating#
  
//⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#
  entity Likes {
//       ^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#
//             kind Class
//             display_name Likes
//             signature_documentation
//             > entity Likes
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#review.
    key review : Association to Reviews;
//      ^^^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#review.
//             kind Field
//             display_name review
//             signature_documentation
//             > review : Association to Reviews
//             enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#
//             relationship scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews# type_definition
//                              ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
//                                    ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#review.
//  ⌄ enclosing_range_start scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#user.
    key user   : User;
//      ^^^^ definition scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#user.
//           kind Field
//           display_name user
//           signature_documentation
//           > user : User
//           enclosing_symbol scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#
//           relationship scip-cap npm @sap/cds . User# type_definition
//               ^^^^ reference scip-cap npm @sap/cds . User#
//                  ⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#user.
  }
//⌃ enclosing_range_end scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Likes#
  
  // Auto-fill reviewers and review dates
  annotate Reviews with {
//         ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#
    reviewer @cds.on:{insert:$user};
//  ^^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#reviewer.
    date     @cds.on:{insert:$now,update:$now};
//  ^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#date.
  }
  
