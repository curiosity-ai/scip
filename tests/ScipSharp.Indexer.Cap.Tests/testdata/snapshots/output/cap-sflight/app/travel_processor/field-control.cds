  using TravelService from '../../srv/travel-service';
//      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
  
  //
  // annotations that control the behavior of fields and actions
  //
  
  
  using { sap.fe.cap.travel.TravelStatus } from '../../db/schema';
//        ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//            ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//               ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//                   ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                          ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
  
  // As we use field control based on travel status for many elements, we do the computation in a calculated element
  // right here instead of repeating the same expression in multiple annotations
  extend TravelStatus with {  
//       ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
    // can't use UInt8 (which would automatically be mapped to Edm.Byte) because it's not supported on H2
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                   ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Inapplicable.
//                                                                     ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.ReadOnly.
//                                                                                   ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Optional.
//                                                                                                 ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Mandatory.
    fieldControl: Int16 @odata.Type:'Edm.Byte' enum {Inapplicable = 0; ReadOnly = 1; Optional = 3; Mandatory = 7;}
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//               kind Field
//               display_name fieldControl
//               signature_documentation
//               > fieldControl: Int16
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
//               relationship scip-cap npm @sap/cds . cds/Int16# type_definition
//                ^^^^^ reference scip-cap npm @sap/cds . cds/Int16#
//                                                   ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Inapplicable.
//                                                                kind EnumMember
//                                                                display_name Inapplicable
//                                                                signature_documentation
//                                                                > Inapplicable = 0
//                                                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                     ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.ReadOnly.
//                                                                              kind EnumMember
//                                                                              display_name ReadOnly
//                                                                              signature_documentation
//                                                                              > ReadOnly = 1
//                                                                              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                                   ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Optional.
//                                                                                            kind EnumMember
//                                                                                            display_name Optional
//                                                                                            signature_documentation
//                                                                                            > Optional = 3
//                                                                                            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                                                 ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Mandatory.
//                                                                                                           kind EnumMember
//                                                                                                           display_name Mandatory
//                                                                                                           signature_documentation
//                                                                                                           > Mandatory = 7
//                                                                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Inapplicable.
//                                                                                ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.ReadOnly.
//                                                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Optional.
//                                                                                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Mandatory.
      = (code = #Accepted ? #ReadOnly : #Mandatory );
//       ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//               ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
//                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.ReadOnly.
//                                       ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.Mandatory.
//                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
  }
  
  
  annotate TravelService.Travel with @(Common : {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects`.
    SideEffects: {
//  ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects`.
//              kind Property
//              display_name @SideEffects
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//              documentation
//              > Annotation `@com.sap.vocabularies.Common.v1.SideEffects`
//              relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.Common.v1.SideEffects`. reference
//              relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
      SourceProperties: [BookingFee],
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#SourceProperties.
//                       ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
      TargetProperties: ['TotalPrice', 'GreenFee', 'TreesPlanted']
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetProperties.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects#GoGreen`.
    SideEffects #GoGreen:{
//  ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects#GoGreen`.
//              kind Property
//              display_name @SideEffects#GoGreen
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//              documentation
//              > Annotation `@com.sap.vocabularies.Common.v1.SideEffects#GoGreen`
//              relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.Common.v1.SideEffects#GoGreen`. reference
//              relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
      SourceProperties: [GoGreen],
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#SourceProperties.
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
      TargetProperties: ['TotalPrice', 'GreenFee', 'TreesPlanted']
//    ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetProperties.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects#GoGreen`.
  }){
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.`@com.sap.vocabularies.Common.v1.FieldControl`.
    BookingFee  @Common.FieldControl  : TravelStatus.fieldControl;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//               ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//               ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                   kind Property
//                                   display_name @FieldControl
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//                                   documentation
//                                   > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.`@com.sap.vocabularies.Common.v1.FieldControl`.
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
    BeginDate   @Common.FieldControl  : TravelStatus.fieldControl;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//               ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//               ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                   kind Property
//                                   display_name @FieldControl
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//                                   documentation
//                                   > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
    EndDate     @Common.FieldControl  : TravelStatus.fieldControl;
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//               ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//               ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                   kind Property
//                                   display_name @FieldControl
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//                                   documentation
//                                   > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Agency   @Common.FieldControl  : TravelStatus.fieldControl;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//               ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//               ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                   kind Property
//                                   display_name @FieldControl
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                   documentation
//                                   > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.FieldControl`.
//              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Customer @Common.FieldControl  : TravelStatus.fieldControl;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//               ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//               ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                   kind Property
//                                   display_name @FieldControl
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                   documentation
//                                   > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                   ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.FieldControl`.
  
  } actions {
    rejectTravel @(
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().`@Org.OData.Core.V1.OperationAvailable`.
      Core.OperationAvailable : ($self.TravelStatus.code != #Canceled),
//    ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . OperationAvailable.
//    ^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().`@Org.OData.Core.V1.OperationAvailable`.
//                            kind Property
//                            display_name @OperationAvailable
//                            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().
//                            documentation
//                            > Annotation `@Org.OData.Core.V1.OperationAvailable`
//                            relationship scip-odata odata Org.OData.Core.V1 . OperationAvailable. reference
//                            relationship scip-odata odata TravelService . rejectTravel().`@Org.OData.Core.V1.OperationAvailable`. reference
//                                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Canceled.
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().`@Org.OData.Core.V1.OperationAvailable`.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().`@com.sap.vocabularies.Common.v1.SideEffects`.
      Common.SideEffects.TargetProperties : ['in/TravelStatus_code'],
//    ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//    ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().`@com.sap.vocabularies.Common.v1.SideEffects`.
//                       kind Property
//                       display_name @SideEffects
//                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.SideEffects`
//                       relationship scip-odata odata TravelService . rejectTravel().`@com.sap.vocabularies.Common.v1.SideEffects`. reference
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
//                       ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetProperties.
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().`@com.sap.vocabularies.Common.v1.SideEffects`.
    );
    acceptTravel @(
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().`@Org.OData.Core.V1.OperationAvailable`.
      Core.OperationAvailable : ($self.TravelStatus.code != #Accepted),
//    ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . OperationAvailable.
//    ^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().`@Org.OData.Core.V1.OperationAvailable`.
//                            kind Property
//                            display_name @OperationAvailable
//                            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().
//                            documentation
//                            > Annotation `@Org.OData.Core.V1.OperationAvailable`
//                            relationship scip-odata odata Org.OData.Core.V1 . OperationAvailable. reference
//                            relationship scip-odata odata TravelService . acceptTravel().`@Org.OData.Core.V1.OperationAvailable`. reference
//                                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                           ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().`@Org.OData.Core.V1.OperationAvailable`.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().`@com.sap.vocabularies.Common.v1.SideEffects`.
      Common.SideEffects.TargetProperties : ['in/TravelStatus_code'],
//    ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//    ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().`@com.sap.vocabularies.Common.v1.SideEffects`.
//                       kind Property
//                       display_name @SideEffects
//                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.SideEffects`
//                       relationship scip-odata odata TravelService . acceptTravel().`@com.sap.vocabularies.Common.v1.SideEffects`. reference
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
//                       ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetProperties.
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().`@com.sap.vocabularies.Common.v1.SideEffects`.
    );
    deductDiscount @(
//  ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().`@Org.OData.Core.V1.OperationAvailable`.
      Core.OperationAvailable : ($self.TravelStatus.code = #Open),
//    ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . OperationAvailable.
//    ^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().`@Org.OData.Core.V1.OperationAvailable`.
//                            kind Property
//                            display_name @OperationAvailable
//                            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
//                            documentation
//                            > Annotation `@Org.OData.Core.V1.OperationAvailable`
//                            relationship scip-odata odata Org.OData.Core.V1 . OperationAvailable. reference
//                            relationship scip-odata odata TravelService . deductDiscount().`@Org.OData.Core.V1.OperationAvailable`. reference
//                                     ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                          ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().`@Org.OData.Core.V1.OperationAvailable`.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().`@com.sap.vocabularies.Common.v1.SideEffects`.
      Common.SideEffects.TargetProperties : ['in/TotalPrice', 'in/BookingFee'],
//    ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//    ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().`@com.sap.vocabularies.Common.v1.SideEffects`.
//                       kind Property
//                       display_name @SideEffects
//                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.SideEffects`
//                       relationship scip-odata odata TravelService . deductDiscount().`@com.sap.vocabularies.Common.v1.SideEffects`. reference
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
//                       ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetProperties.
//                                                                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().`@com.sap.vocabularies.Common.v1.SideEffects`.
    );
  }
  
  annotate TravelService.Travel @(
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects#ReactonItemCreationOrDeletion`.
      Common.SideEffects#ReactonItemCreationOrDeletion : {
//    ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//    ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects#ReactonItemCreationOrDeletion`.
//                       kind Property
//                       display_name @SideEffects#ReactonItemCreationOrDeletion
//                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.SideEffects#ReactonItemCreationOrDeletion`
//                       relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.Common.v1.SideEffects#ReactonItemCreationOrDeletion`. reference
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
          SourceEntities : [
//        ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#SourceEntities.
              to_Booking
//            ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Booking.
          ],
         TargetProperties : ['TotalPrice'
//       ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetProperties.
         ]
      }
//    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SideEffects#ReactonItemCreationOrDeletion`.
  );
  
//                                    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.CreateHidden`.
  annotate TravelService.Booking with @UI.CreateHidden : (to_Travel.TravelStatus.code != #Open);
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                     ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . CreateHidden.
//                                     ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.CreateHidden`.
//                                                     kind Property
//                                                     display_name @CreateHidden
//                                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                                     documentation
//                                                     > Annotation `@com.sap.vocabularies.UI.v1.CreateHidden`
//                                                     relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.CreateHidden`. reference
//                                                     relationship scip-odata odata com.sap.vocabularies.UI.v1 . CreateHidden. reference
//                                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                               ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                                                        ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.CreateHidden`.
//                                    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.DeleteHidden`.
  annotate TravelService.Booking with @UI.DeleteHidden : (to_Travel.TravelStatus.code != #Open);
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                     ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DeleteHidden.
//                                     ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.DeleteHidden`.
//                                                     kind Property
//                                                     display_name @DeleteHidden
//                                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                                     documentation
//                                                     > Annotation `@com.sap.vocabularies.UI.v1.DeleteHidden`
//                                                     relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.UI.v1.DeleteHidden`. reference
//                                                     relationship scip-odata odata com.sap.vocabularies.UI.v1 . DeleteHidden. reference
//                                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                               ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                                                        ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//                                                                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.UI.v1.DeleteHidden`.
  
  annotate TravelService.Booking {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.`@Org.OData.Core.V1.Computed`.
    BookingDate   @Core.Computed;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
//                 ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                 ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.`@Org.OData.Core.V1.Computed`.
//                               kind Property
//                               display_name @Computed
//                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
//                               documentation
//                               > Annotation `@Org.OData.Core.V1.Computed`
//                               relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.`@Org.OData.Core.V1.Computed`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.`@com.sap.vocabularies.Common.v1.FieldControl`.
    ConnectionID  @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
    FlightDate    @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.`@com.sap.vocabularies.Common.v1.FieldControl`.
    FlightPrice   @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.FieldControl`.
    BookingStatus @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Carrier    @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Customer   @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.FieldControl`.
  };
  
  annotate TravelService.Booking with @(
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@Org.OData.Capabilities.V1.NavigationRestrictions`.
    Capabilities.NavigationRestrictions : {
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . NavigationRestrictions.
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@Org.OData.Capabilities.V1.NavigationRestrictions`.
//                                      kind Property
//                                      display_name @NavigationRestrictions
//                                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                      documentation
//                                      > Annotation `@Org.OData.Capabilities.V1.NavigationRestrictions`
//                                      relationship scip-odata odata Org.OData.Capabilities.V1 . NavigationRestrictions. reference
//                                      relationship scip-odata odata TravelService . Booking#`@Org.OData.Capabilities.V1.NavigationRestrictions`. reference
      RestrictedProperties : [
//    ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . NavigationRestrictionsType#RestrictedProperties.
        {
          NavigationProperty : to_BookSupplement,
//        ^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . NavigationPropertyRestriction#NavigationProperty.
//                             ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_BookSupplement.
          InsertRestrictions : {
//        ^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . NavigationPropertyRestriction#InsertRestrictions.
            Insertable : (to_Travel.TravelStatus.code = #Open)
//          ^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictionsType#Insertable.
//                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                               ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                       ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
          },
          DeleteRestrictions : {
//        ^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . NavigationPropertyRestriction#DeleteRestrictions.
            Deletable : (to_Travel.TravelStatus.code = #Open)
//          ^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictionsType#Deletable.
//                       ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                                                      ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
          }
        }
      ]
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@Org.OData.Capabilities.V1.NavigationRestrictions`.
  );
  
  
  annotate TravelService.BookingSupplement {
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.`@com.sap.vocabularies.Common.v1.FieldControl`.
    Price         @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Supplement @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Booking    @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.`@com.sap.vocabularies.Common.v1.FieldControl`.
    to_Travel     @Common.FieldControl  : to_Travel.TravelStatus.fieldControl;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                 ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                 ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                                     kind Property
//                                     display_name @FieldControl
//                                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                                     documentation
//                                     > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                                        ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#fieldControl.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.`@com.sap.vocabularies.Common.v1.FieldControl`.
  };
  
