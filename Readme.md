run this command to scaffold the database context and models from the existing database :


````
dotnet ef dbcontext scaffold "Server=.;Database=WarehouseManagementSystem;User Id=sa;Password=sasa@123;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Shared/Model --context-dir Shared -c AppDbContext -f
````

Install the following NuGet packages if you haven't already:
```
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Design

```



