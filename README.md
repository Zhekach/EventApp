# EventApp

ASP.NET app to manage events
Run the app from the repository root with `dotnet run --project EventApp --launch-profile http`.
Open Swagger UI at `http://localhost:5230/swagger/index.html`.

Run tests with `dotnet test`.

## HTTP API

Events and bookings are stored in memory and cleared when the app restarts.

The `{id}` route parameter must be a GUID. Requests to create or update an event must send a JSON body
with the `Content-Type: application/json` header.

| Method | Route          | Description                                                    | Successful response                      | Expected errors                                                                                                                                                  |
| ------ | -------------- | -------------------------------------------------------------- | ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| GET    | `/events`      | Lists events with optional filters and pagination.             | `200 OK` with a page of matching events. | `400 Bad Request` for invalid query parameters.                                                                                                                  |
| GET    | `/events/{id}` | Returns the event with the specified ID.                       | `200 OK` with an event.                  | `400 Bad Request` for an invalid GUID; `404 Not Found` if the event does not exist.                                                                              |
| POST   | `/events`      | Creates an event from the request body.                        | `201 Created` with the created event and a `Location` header. | `400 Bad Request` for invalid request data; `415 Unsupported Media Type` for an unsupported body format. |
| PUT    | `/events/{id}` | Updates the title, dates and description of an existing event. | `200 OK` with no response body.          | `400 Bad Request` for an invalid GUID or request data; `404 Not Found` if the event does not exist; `415 Unsupported Media Type` for an unsupported body format. |
| DELETE | `/events/{id}` | Deletes the event with the specified ID.                       | `200 OK` with no response body.          | `400 Bad Request` for an invalid GUID; `404 Not Found` if the event does not exist.                                                                              |
| POST   | `/events/{id}/book` | Books the event. Send an empty request body. | `202 Accepted` with the booking and its URL in the `Location` header. | `400` for an invalid GUID, `404` if the event does not exist. |
| GET    | `/bookings/{id}` | Gets a booking by its booking ID. | `200 OK` with the current booking. | `400` for an invalid GUID, `404` if the booking does not exist. |

`POST /events` and `PUT /events/{id}` accept the same JSON body.

```json
{
  "title": "Conference",
  "startAt": "2026-10-09T12:00:00+03:00",
  "endAt": "2026-10-09T14:00:00+03:00",
  "description": "Event description"
}
```

The title must contain 2–100 characters and cannot be blank. `endAt` must be later than
`startAt`. The description is optional and defaults to an empty string.

Each event in a response includes `id`, `title`, `startAt`, `endAt` and `description`.
Use `id` as the route parameter for subsequent requests. After a successful POST, send
a GET request to the URL in the `Location` header to retrieve the created event.

### Bookings

Each booking has its own `id` (GUID). The `eventId` is the GUID of the event being booked.
`createdAt` is the time the booking was made, in UTC. The `status` starts as `Pending`
and `processedAt` stays `null` until the booking is confirmed or rejected.

The background service takes one booking at a time from the queue. If the queue is empty
it checks again in 5 seconds. For each booking it waits 10 seconds to simulate an external
call, then saves the `Confirmed` status and the UTC time in `processedAt`. The model also
supports `Rejected` for a declined booking. The worker currently confirms all pending bookings.

#### Try it in Swagger

1. Use `POST /events` with the Conference example above and copy the event's `id`.
2. Paste that ID into `POST /events/{id}/book` and execute it. The response shows
   `Pending`. Copy the booking's `id` from the response this time.
3. Use that ID in `GET /bookings/{id}`. If its still `Pending`, wait a few seconds and
   try again. Once the worker finishes, you'll see `Confirmed` and a value for `processedAt`.

### Filtering events

All query parameters for `GET /events` are optional.

- `title` matches part of the event title, ignoring case.
- `from` is the earliest allowed `startAt`, inclusive.
- `to` is the latest allowed `endAt`, inclusive.
- `page` is the page number, starting at 1 (default `1`).
- `pageSize` is the number of events per page, from 1 to 100 (default `10`).

The filters can be combined. Use ISO 8601 dates and times for `from` and `to`.

Search by title and earliest start date, returning up to five events.

```http
GET http://localhost:5230/events?title=dotnet&from=2026-12-01&page=1&pageSize=5
```

Find events that start and finish within a date range.

```http
GET http://localhost:5230/events?from=2026-12-01&to=2026-12-15T18:00:00&page=1&pageSize=10
```

The response contains `totalEventsCount` (the number of matches before pagination),
`currentEvents`, `currentPageNumber` and `currentPageEventsCount`. If the page has
no results, `currentEvents` is `[]`.

### Error responses

The events endpoints use Problem Details JSON (`Content-Type: application/problem+json`)
for invalid input (`400`), a missing event (`404`) or an unsupported body format (`415`).
Request validation errors include an `errors` object with messages grouped by field.
Problem Details responses include `type`, `title`, `status` and `traceId`.

`GET /events?pageSize=101` returns `400 Bad Request` because the maximum page size is 100.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "pageSize": [
      "The field pageSize must be between 1 and 100."
    ]
  },
  "traceId": "00-8ef3cdbe74352e6d989675818a0065ec-964b5d753d23da37-00"
}
```

The global error handler returns `400` with a `detail` message when it catches an event
validation exception. It returns `500` with a generic message for an unexpected exception.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "An error occurred while processing your request.",
  "status": 500,
  "detail": "Произошла внутренняя ошибка сервера.",
  "traceId": "0HNQE6GF9BBOF"
}
```

An unmatched route can return `404` with an empty body.
