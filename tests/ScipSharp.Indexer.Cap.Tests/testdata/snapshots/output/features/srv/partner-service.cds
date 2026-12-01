  using { API_PARTNER as external } from './external/partner';
//        ^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/
//                       ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/
  using { Ratings } from '@ext/ratings';
//        ^^^^^^^ reference scip-cap npm @ext/ratings . Ratings#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 PartnerService/
  service PartnerService {
//        ^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 PartnerService/
//                       kind Interface
//                       display_name PartnerService
//                       signature_documentation
//                       > service PartnerService
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 PartnerService/Partners#
    entity Partners as projection on external.Partners {
//         ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 PartnerService/Partners#
//                  kind Class
//                  display_name Partners
//                  signature_documentation
//                  > entity Partners as projection on external.Partners { key PartnerID as ID, Name, to_Address.City as city }
//                  enclosing_symbol scip-cap npm @test/features 1.2.3 PartnerService/
//                  relationship scip-cap npm @test/features 1.2.3 API_PARTNER/Partners# reference
//                  relationship scip-odata odata PartnerService . EntityContainer#Partners. reference
//                  relationship scip-odata odata PartnerService . Partners# reference
//                                   ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/
//                                            ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/Partners#
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 PartnerService/Partners#ID.
      key PartnerID as ID,
//        ^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/Partners#PartnerID.
//                     ^^ definition scip-cap npm @test/features 1.2.3 PartnerService/Partners#ID.
//                        kind Field
//                        display_name ID
//                        signature_documentation
//                        > key PartnerID as ID
//                        enclosing_symbol scip-cap npm @test/features 1.2.3 PartnerService/Partners#
//                        relationship scip-cap npm @test/features 1.2.3 API_PARTNER/Partners#PartnerID. reference
//                        relationship scip-odata odata PartnerService . Partners#ID. reference
//                      ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 PartnerService/Partners#ID.
      Name,
//    ^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/Partners#Name.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 PartnerService/Partners#city.
      to_Address.City as city
//    ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/Partners#to_Address.
//               ^^^^ reference scip-cap npm @test/features 1.2.3 API_PARTNER/Addresses#City.
//                       ^^^^ definition scip-cap npm @test/features 1.2.3 PartnerService/Partners#city.
//                            kind Field
//                            display_name city
//                            signature_documentation
//                            > to_Address.City as city
//                            enclosing_symbol scip-cap npm @test/features 1.2.3 PartnerService/Partners#
//                            relationship scip-cap npm @test/features 1.2.3 API_PARTNER/Addresses#City. reference
//                            relationship scip-odata odata PartnerService . Partners#city. reference
//                          ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 PartnerService/Partners#city.
    };
//   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 PartnerService/Partners#
  
    /** Ratings come from a package that is not installed. */
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 PartnerService/Rated#
    entity Rated as projection on Ratings {
//         ^^^^^ definition scip-cap npm @test/features 1.2.3 PartnerService/Rated#
//               kind Class
//               display_name Rated
//               signature_documentation
//               > entity Rated as projection on Ratings { key ID, stars }
//               enclosing_symbol scip-cap npm @test/features 1.2.3 PartnerService/
//               documentation
//               > Ratings come from a package that is not installed.
//               relationship scip-cap npm @ext/ratings . Ratings# reference
//               relationship scip-odata odata PartnerService . EntityContainer#Rated. reference
//               relationship scip-odata odata PartnerService . Rated# reference
//                                ^^^^^^^ reference scip-cap npm @ext/ratings . Ratings#
      key ID,
//        ^^ reference scip-cap npm @ext/ratings . Ratings#ID.
      stars
//    ^^^^^ reference scip-cap npm @ext/ratings . Ratings#stars.
    };
//   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 PartnerService/Rated#
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 PartnerService/
  
