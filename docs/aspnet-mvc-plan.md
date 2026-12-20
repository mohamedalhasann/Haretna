# Haretna ASP.NET plan

Start with the MVC project in `Haretna.zip`. Use the [React demo](../frontend/src/App.jsx) for the layout and the [Phase 2 doc](P2-202410877.docx) for the course requirements. The zip already has the controllers, SQL Server migrations, and login pages.

## Home first

1. Add the ASP.NET source to the repo and make sure it builds. Leave out `bin`, `obj`, and local credentials.
2. Keep `HomeController.Index` public. Use `Views/Home/Index.cshtml` to explain what Haretna is and what users can do.
3. Keep English and Arabic, and check the layout on a phone.

## Controllers

- `IssueReportsController`: show reports and filter by category, neighborhood, or status. Handle adding, editing, and deleting reports.
- `VolunteerActivitiesController`: manage activities and link each activity to a report.
- `VolunteersController` and `VolunteerParticipationsController`: keep volunteer records and track who joined each activity and how many hours they worked.
- `NeighborhoodsController` and `CategoriesController`: manage the lists used by reports and filters.
- `UserRolesController`: admins can give or remove the `Coordinator` role. The user keeps their `Resident` role.

The existing Identity pages handle login and registration. New users start as `Resident` and can browse. `Admin` and `Coordinator` can add, edit, and delete records. Check roles on the form page and when it gets submitted.

## After Home

The Phase 2 pages use the models and SQL Server migrations from `Haretna.zip`. Set `ConnectionStrings:DefaultConnection`, `Admin:Email`, and `Admin:Password` in User Secrets for `aspnet/Haretna/Haretna.csproj`. Apply the migrations with `dotnet ef database update --project aspnet/Haretna` before starting the app with that connection.
