# Haretna ASP.NET plan

Start with the MVC project in `Haretna.zip`. Use the [React demo](../frontend/src/App.jsx) for the layout and the [Phase 2 doc](P2-202410877.docx) for the course requirements. The zip already has the controllers, SQL Server migrations, and login pages.

## Home first

1. Add the ASP.NET source to the repo and make sure it builds. Leave out `bin`, `obj`, and local credentials.
2. Keep `HomeController.Index` public. Replace the welcome page in `Views/Home/Index.cshtml` with the Haretna home page. Use sample counts and map pins for now.
3. Keep English and Arabic, and check the layout on a phone. The issue board button and map pins go to Reports. A pin should open Reports filtered to that neighborhood after login.

## Controllers

- `IssueReportsController`: show reports and filter by category, neighborhood, or status. Handle adding, editing, and deleting reports.
- `VolunteerActivitiesController`: manage activities and link each activity to a report.
- `VolunteersController` and `VolunteerParticipationsController`: keep volunteer records and track who joined each activity and how many hours they worked.
- `NeighborhoodsController` and `CategoriesController`: manage the lists used by reports and filters.
- `UserRolesController`: admins can give or remove the `Coordinator` role. The user keeps their `Resident` role.

The existing Identity pages handle login and registration. New users start as `Resident` and can browse. `Admin` and `Coordinator` can add, edit, and delete records. Check roles on the form page and when it gets submitted.

## After Home

Do Issues, then Events, then Impact. Work out who can join events before adding the join button. Once the Impact numbers come from the database, use those for the Home counts too.
