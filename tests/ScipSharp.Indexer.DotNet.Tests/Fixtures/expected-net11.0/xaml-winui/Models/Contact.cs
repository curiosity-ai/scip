  namespace WinUIApp.Models;
//          ^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/
//                   ^^^^^^ reference scip-dotnet nuget . . Models/

  public sealed class Contact
//                    ^^^^^^^ definition scip-dotnet nuget . . Models/Contact#
//                            documentation ```cs\nclass Contact\n```
  {
      public string Name { get; set; } = "";
//                  ^^^^ definition scip-dotnet nuget . . Models/Contact#Name.
//                       documentation ```cs\npublic string Contact.Name { get; set; }\n```

      public string Email { get; set; } = "";
//                  ^^^^^ definition scip-dotnet nuget . . Models/Contact#Email.
//                        documentation ```cs\npublic string Contact.Email { get; set; }\n```
  }
