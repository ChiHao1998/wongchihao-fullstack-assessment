## Running the Project with Docker Compose

### Prerequisites
- [Docker](https://docs.docker.com/engine/install/) and [Docker Compose](https://docs.docker.com/compose/install/) installed
- Docker daemon running

### Start the project
```bash
docker compose up -d
```
This will start:
- **MSSQL** database on port 1433 (container: `employee-leave-request-mssql`)
- **API** on port 5073 (container: `employee-leave-request-api`)
- **Frontend** on port 80 (container: `employee-leave-request-frontend`)

### Stop the project
```bash
docker compose down
```
This will stop and remove all containers. Note: data volumes persist unless explicitly removed with -v options.

### Database access
- SQL Server is reachable on `localhost:1433` with:
  - Username: `sa`
  - Password: `Passw0rd123`
  - Database: `EmployeeLeaveRequest`
