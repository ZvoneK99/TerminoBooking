# TerminoBooking

An appointment booking system for small service businesses such as hair salons, physiotherapy and chiropractic studios, built with C# and .NET 10.

> 🚧 **Work in progress.** The domain model, its business rules and the booking use cases are in place and covered by unit tests, and data is stored in PostgreSQL through EF Core. The API and frontend are next.

## What it does

Businesses offer **services** (for example a 30-minute haircut), their **staff members** have **working hours** and **time blocks** (breaks, days off), and **clients** book **appointments**. The system makes sure bookings follow the business rules, so a staff member can never be booked twice at the same time, outside their working hours or during a break.

## Use cases

| Use case | What it does |
|---|---|
| `BookAppointment` | Books an appointment after checking that the client, staff member and service exist and that the staff member is free |
| `CancelAppointment` | Cancels an appointment, following the 24-hour cancellation rule |
| `GetAvailableSlots` | Lists every free start time for a service on a given day, in 15-minute steps within working hours |

## Business rules

| Rule | Where |
|---|---|
| A service has a name, a duration between 0 and 8 hours, and a non-negative price | `Service` |
| Working hours must start before they end, and a staff member has at most one set of working hours per weekday | `WorkingHours`, `StaffMember` |
| Staff members and clients must have a name | `StaffMember`, `Client` |
| A client must have a valid email address; the phone number is optional | `Client` |
| An appointment cannot start in the past | `Appointment` |
| An appointment's end time is calculated from the service duration, never entered by hand | `Appointment` |
| Two appointments overlap only if they actually share time; back-to-back bookings (10:00–10:30 and 10:30–11:00) are allowed | `Appointment.OverlapsWith` |
| An appointment can be cancelled up to 24 hours before it starts, and only while it is confirmed | `Appointment.Cancel` |
| A cancelled appointment frees its time slot immediately | `Appointment.OverlapsWith` |
| Only a confirmed appointment that has started can be marked as completed or as a no-show | `Appointment.Complete`, `Appointment.MarkAsNoShow` |
| An appointment must fit entirely within the staff member's working hours for that day | `WorkingHours.Covers` |
| Breaks, holidays and other time blocks make the staff member unavailable | `TimeBlock`, `StaffSchedule` |

### Design decisions

- **Entities protect their own rules.** Every class validates its data in the constructor and exposes properties with private setters, so an invalid object cannot exist. State changes such as cancelling go through methods that check the rules first.
- **Time is passed in, not read from the clock.** Entities receive the current time as a parameter, and the Application layer gets it from an `IClock` interface instead of calling `DateTime.Now`. Tests use a fake clock, so they behave the same no matter when they run.
- **Values that can be derived are derived.** The appointment end time and its initial status are set by the appointment itself, not by the caller.
- **One place decides availability.** `StaffSchedule` combines working hours, appointments and time blocks, and both booking and slot search use it, so they can never disagree.
- **The Application layer does not know about the database.** It depends only on repository interfaces. Its tests use simple in-memory fakes, and the real database implementation lives in the Infrastructure project.
- **The database mapping stays out of the domain.** Entities have no EF Core attributes; table names, column types, keys and indexes are configured in separate `IEntityTypeConfiguration` classes. Working hours are stored as part of the staff member (an owned type), keyed by staff member and weekday, so the database also refuses two sets of hours for the same day.

### Known limitations

- Times are stored in the business's local time. Time zones per business will come with multi-tenancy.
- Two simultaneous bookings for the same slot are not yet protected against; this is planned at the database level.

## Tech stack

- C# / .NET 10
- PostgreSQL 18, running in Docker for local development
- Entity Framework Core 10 with Npgsql, code-first migrations
- xUnit for unit tests

## Project structure

```
src/
  TerminoBooking.Domain/        Entities, value objects and business rules
  TerminoBooking.Application/   Use cases and the interfaces they need (repositories, clock)
  TerminoBooking.Infrastructure/ EF Core DbContext, mappings, migrations and repositories
tests/
  TerminoBooking.UnitTests/     Unit tests for the domain and the use cases
```

## Running the tests

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test
```

## Running the database locally

Requires [Docker](https://www.docker.com/). Start PostgreSQL in a container (the password is for local development only):

```bash
docker run --name terminobooking-db -e POSTGRES_PASSWORD=termino_dev -e POSTGRES_DB=terminobooking -p 5432:5432 -v terminobooking-pgdata:/var/lib/postgresql -d postgres:18
```

Then create the tables by applying the migrations:

```bash
dotnet tool restore
dotnet ef database update --project src/TerminoBooking.Infrastructure
```

To use a different database, set the `TERMINOBOOKING_CONNECTION_STRING` environment variable before running `dotnet ef`.

## Roadmap

- [x] Domain model: services, working hours, staff members, clients, appointments
- [x] Appointment validation and overlap detection
- [x] Cancellation rules (up to 24 hours before the appointment)
- [x] Time blocks for breaks and holidays
- [x] Application layer: booking, cancelling and finding free slots
- [x] PostgreSQL with EF Core, running in Docker
- [ ] REST API with JWT authentication and roles
- [ ] Multiple businesses with isolated data (multi-tenancy)
- [ ] Safe handling of simultaneous bookings for the same slot
- [ ] Email reminders the day before an appointment
- [ ] Client history: cancellations and no-shows
- [ ] Integration tests and CI with GitHub Actions
- [ ] Google Calendar sync
- [ ] Web frontend
