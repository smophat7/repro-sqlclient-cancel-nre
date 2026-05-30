This repository demonstrates a bug in the [Microsoft.Data.SqlClient](https://www.nuget.org/packages/microsoft.data.sqlclient) NuGet package.

The three C# projects in this repository are identical except that they use different versions of Microsoft.Data.SqlClient. The project for v6.1.5 works fine, but the projects for v7.0.0 and v7.1.0-preview1.26124.5 encounter a runtime exception.
