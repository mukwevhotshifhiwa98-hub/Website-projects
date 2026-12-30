 \# TracePoint Investigations — Digital Detective System



\*\*Student Name:\*\* \[Tshifhiwa Mukwevho]

\*\*Student Number:\*\* \[202352147]

\*\*Module:\*\* NWED622 — Web Development II

\*\*Assignment:\*\* Operation Digital Detective

\*\*Due Date:\*\* 08/10/2026



\---



\## 1. Application Description



A full-stack web application for the fictional private investigation company \*\*TracePoint Investigations\*\*. The system allows an investigator to:



\- View the case "The Missing Prototype"

\- View all suspects and all evidence

\- Examine individual pieces of evidence

\- Select a suspect and enter an investigation conclusion

\- Submit the investigation (stored in the database)

\- View confirmation that the investigation was submitted



The React frontend communicates exclusively with the ASP.NET Core Web API via HTTP/JSON. The API uses Entity Framework Core for primary data operations and Dapper for the joined investigation lookup.



\---



\## 2. Technologies Used



| Layer | Technology |

|---|---|

| Backend | ASP.NET Core Web API (.NET 8) |

| Controllers | ASP.NET Core Controllers with attribute routing |

| ORM | Entity Framework Core 8 |

| Alternate Data Access | Dapper 2.1 |

| Database | SQL Server LocalDB |

| Frontend | React 18 |

| Routing | React Router DOM v6 |

| HTTP Client | Axios |

| Frontend Tests | Jest + React Testing Library |

| Backend Tests | xUnit + WebApplicationFactory |



\---



\## 3. API Endpoints



| Method | Route | Purpose |

|---|---|---|

| GET | `/api/cases` | List all cases |

| GET | `/api/cases/{id:int}` | Get a specific case |

| GET | `/api/suspects` | List all suspects |

| GET | `/api/suspects/{id:int}` | Get a specific suspect |

| GET | `/api/evidence` | List all evidence |

| GET | `/api/evidence/{id:int}` | Get a specific piece of evidence |

| POST | `/api/investigations` | Submit investigation (EF Core) |

| GET | `/api/investigations` | List investigations with suspect name (\*\*Dapper JOIN\*\*) |



\---



\## 4. Database Setup



The database is created automatically on application startup via `db.Database.Migrate()` in `Program.cs`. The EF Core migrations seed the initial case, 3 suspects, and 5 evidence items.



Manual setup:

If automatic migration fails, or you want to rebuild from scratch:

```bash
cd TracePointAPI1
dotnet ef database update
```

\## 5. Instructions for Running the API

### Prerequisites

- Visual Studio 2022 (or VS Code with C# extension)
- .NET 8 SDK
- SQL Server LocalDB

### Step 1 — Open the solution

```
File → Open → Project/Solution
Browse to: StudentNumber_Surname/TracePointAPI1/TracePointAPI1.sln
```

### Step 2 — Restore NuGet packages

Visual Studio will do this automatically on first open. If not:

```bash
cd TracePointAPI1
dotnet restore
```

### Step 3 — Run the API

**From Visual Studio:**

- Press **F5** (or click the green Play button)

**From Developer PowerShell:**

```bash
cd TracePointAPI1
dotnet run
```

### Step 4 — Confirm it is running

The console should print:

```
Now listening on: https://localhost:7122
Now listening on: http://localhost:5032
Application started. Press Ctrl+C to shut down.
```

Swagger UI opens automatically at:

```
https://localhost:7122/swagger
```
\## 6. Instructions for Running React

### Prerequisites

- **Node.js LTS** (v18 or higher) — download from https://nodejs.org
- **npm** (comes with Node.js)
- The API must be **running** (see Section 6)

### Step 1 — Open a terminal

In Visual Studio: **View → Terminal** (or press `` Ctrl + ` ``)

Or open a standalone PowerShell window.

### Step 2 — Navigate to the client folder

```bash
cd TracePointClient
```

### Step 3 — Install dependencies (only first time)

```bash
npm install
```

This downloads all dependencies listed in `package.json`, including:

- React
- React Router DOM
- Axios
- Jest + React Testing Library

Wait for `added N packages`.

### Step 4 — Verify the API URL

The React app reads the API URL from a `.env` file. Open it:

```bash
notepad .env
```

It must contain:

```
REACT_APP_API_URL=https://localhost:7122/api
```

If your API runs on a different port, change the number to match your `launchSettings.json`.

Save and close.

### Step 5 — Start the development server

```bash
npm start
```

The console will print:

```
Compiled successfully!

You can now view tracepoint-client in the browser.

  Local:            http://localhost:3000
  On Your Network:  http://192.168.x.x:3000
```

The browser opens automatically at `http://localhost:3000`.


\## 8. Testing Instructions

### A. Frontend Unit Tests

**Location:** `TracePointClient/src/__tests__/InvestigationPage.test.jsx`

**Covers:**

1. An investigation cannot be submitted if no suspect is selected
2. An investigation cannot be submitted if the conclusion is empty
3. A valid investigation calls the API and displays the success message

**Run the tests:**

```bash
cd TracePointClient
npm test
```

At the interactive prompt:

- Press **`a`** to run all tests
- Press **`q`** to quit the watcher

**Expected output:**

```
PASS  src/__tests__/InvestigationPage.test.jsx
  InvestigationPage — form validation
    ✓ cannot submit without selecting a suspect
    ✓ cannot submit with empty conclusion
    ✓ valid investigation calls API and shows success

Test Suites: 1 passed, 1 total
Tests:       3 passed, 3 total
```

**Run non-interactively (single pass):**

```bash
npm test -- --watchAll=false
```

**Run with coverage report:**

```bash
npm test -- --coverage --watchAll=false
```



