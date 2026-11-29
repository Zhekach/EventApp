# EventApp

ASP.NET app to manage events
Run the app with `dotnet run --project EventApp .

Run tests with `dotnet test --project EventApp .

## HTTP API

The current service is in-memory. ID is new at every app launch.

The `{id}` route parameter must be a GUID. POST and PUT requests must send a JSON body
with the `Content-Type: application/json` header.

| Method | Route          | Description                                                    | Successful response                      | Expected errors                                                                                                                                                  |
| ------ | -------------- | -------------------------------------------------------------- | ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| GET    | `/events`      | Lists events with optional filters and pagination.             | `200 OK` with a page of matching events. | `400 Bad Request` for invalid query parameters.                                                                                                                  |
| GET    | `/events/{id}` | Returns the event with the specified ID.                       | `200 OK` with an event.                  | `400 Bad Request` for an invalid GUID; `404 Not Found` if the event does not exist.                                                                              |
| POST   | `/events`      | Creates an event from the request body.                        | `201 Created` with no response body.     | `400 Bad Request` for invalid request data; `415 Unsupported Media Type` for an unsupported body format.                                                         |
| PUT    | `/events/{id}` | Updates the title, dates and description of an existing event. | `200 OK` with no response body.          | `400 Bad Request` for an invalid GUID or request data; `404 Not Found` if the event does not exist; `415 Unsupported Media Type` for an unsupported body format. |
| DELETE | `/events/{id}` | Deletes the event with the specified ID.                       | `200 OK` with no response body.          | `400 Bad Request` for an invalid GUID; `404 Not Found` if the event does not exist.                                                                              |

POST and PUT use the same request body:

```json
{
  "title": "Conference",
  "startAt": "2026-10-09T12:00:00+03:00",
  "endAt": "2026-10-09T14:00:00+03:00",
  "description": "Event description"
}
```

The title must contain 2–100 characters and cannot be blank. `endAt` must be later than
`startAt`. Each event in a GET response includes `guid`, `title`, `startAt`, `endAt` and
`description`; use `guid` as the `{id}` parameter for subsequent requests.

### Filtering events

All query parameters for `GET /events` are optional.

- `title` matches part of the event title, ignoring case.
- `from` is the earliest allowed `startAt`, inclusive.
- `to` is the latest allowed `endAt`, inclusive.
- `page` is the page number, starting at 1 (default `1`).
- `pageSize` is the number of events per page (default `10`).

The filters can be combined. Use ISO 8601 dates and times for `from` and `to`.

The response contains `totalEventsCount` (the number of matches before pagination),
`currentEvents`, `currentPageNumber` and `currentPageEventsCount`. If the page has
no results, `currentEvents` is `[]`.

### Error responses

The events endpoints use Problem Details JSON (`Content-Type: application/problem+json`)
for errors such as invalid input (`400`) and a missing event (`404`). Validation errors
include an `errors` object with messages grouped by field. ASP.NET Core responses can
also include `type`, `title` and `traceId`.

The global error handler returns `500` with a generic message for an unexpected exception.

```json
{
  "status": 500,
  "detail": "Произошла внутренняя ошибка сервера."
}
```

An unmatched route can return `404` with an empty body.
