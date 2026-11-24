# Car Service

Course project for **Web Application Development**: an ASP.NET Core 8 **Razor Pages** application for a car repair
workshop. It keeps the customers, their cars, the mechanics and every repair with the parts used.

**Stack:** ASP.NET Core 8 Razor Pages · Entity Framework Core 8 (SQLite) · ASP.NET Core Identity · Bootstrap 5

## Run it

```bash
cd car-service
dotnet run
```

Open <http://localhost:5080>. On the first start the database `carservice.db` is created with test data.
To start again from the test data, stop the app (Ctrl + C), delete `carservice.db` and run `dotnet run`.

| Account | Password | Role |
|---|---|---|
| admin@carservice.bg | Admin123! | Admin: add, edit and delete everything |
| ivan.petrov@mail.bg | User123! | User: view data, own cars in "My garage" |

New accounts made with **Register** get the **User** role automatically.

## Requirements coverage

| Requirement | Where |
|---|---|
| Database with 4–5 tables, entity model | `Models/` (Customer, Car, Mechanic, Repair, Part), `Data/ApplicationDbContext.cs` |
| Menu to all pages, links on the Index page | Top navigation bar; tiles on the home page |
| Login, pages without login, pages for registered users, 2 roles | Identity; Mechanics and Home are public; Customers, Cars, Repairs, My garage need login; create / edit / delete need the Admin role |
| CRUD pages | Index, Details, Create, Edit, Delete for Customers, Cars, Mechanics, Repairs; Create, Edit, Delete for Parts |
| Master-detail | Customer → cars; Car → repairs; Mechanic → repairs; Repair → parts (add, edit, remove) |
| Sorting, filtering, paging | Every list: click a column title to sort, search box + select filters, page links |
| Select lists | Owner, car, mechanic, fuel, specialty, status, city |
| Design | Own theme (`wwwroot/css/site.css`), Bootstrap 5, Bootstrap Icons |

## Online version (Render)

`Dockerfile` builds and runs the app; `render.yaml` is the Render Blueprint (free web service).
The online database is created again with the test data on every restart.
