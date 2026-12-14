# Foodplanner API

The Foodplanner API is a backend service for the GIRAF Foodplanner application, providing a robust system to manage meal plans and user roles. Built with **ASP.NET Core**, the API connects to a **PostgreSQL database** and exposes endpoints for seamless integration with the Flutter-based frontend.

## Features

- **User Management**: Role-based access control for teachers and parents.
- **Meal Planning**: Endpoints for creating, updating, and managing meal plans.
- **Database Integration**: Utilizes PostgreSQL for reliable data storage.
- **Database Migration**: Utilizes FlutentMigrator for scalable data storage.
- **RESTful API**: Follows REST principles for easy integration and development.

## Technologies Used

- **Framework**: ASP.NET Core
- **Database**: PostgreSQL
- **Authentication**: JWT (JSON Web Token)
- **Containerization**: Docker (optional)

## Project Structure

```plaintext
src/
├── contracts/                              # CORE contracts
├── Development/                            # Development tools and utilities
│   └── DummyData/                          # Development database seeders
│       ├── CoreMock/                       # CoreMock dummy data seeders
│       └── Foodplanner/                    # Foodplanner dummy data seeders
├── docker-compose-example.yml              # Docker compose example file
├── Dockerfile
├── FoodplannerApi/                         # Contains main functionality
│   ├── appsettings.json
│   ├── Controller/                         # API controllers for handling HTTP requests
│   └── Program.cs                          # Building the application
├── FoodplannerDataAccessSql/               # Data access layer
│   ├── Account/                            # Account repository
│   ├── Chat/                               # Chat repository
│   ├── Codes/                              # Codes repository
│   ├── CorePostgreSQLConnectionFactory.cs  # Creating connection CORE mock DB.
│   ├── DapperExecutor.cs                   # Handles PostgreSQL database operations
│   ├── Image/                              # Image repository
│   ├── Lunchbox/                           # Lunchbox repository
│   ├── Migrations/                         # Database migrations
│   ├── PostgreSQLConnectionFactory.cs      # Creating connection Foodplanner DB.
│   ├── Tags/                               # Tags repository
│   └── Tts/                                # TTS repository
├── FoodplannerModels/                      # Model layer
│   ├── DTOs/                               # DTOs models
│   ├── Entities/                           # Entities models
│   └── Interfaces/                         # Interfaces models
├── FoodplannerServices/                    # Service layer
│   ├── Account/                            # Account service
│   ├── Auth/                               # Auth service
│   ├── Chat/                               # Chat service
│   ├── Codes/                              # Codes service
│   ├── DelayService.cs                     # Delay/timer service
│   ├── ExternalApi/                        # External API service (CORE and AI)
│   ├── Hubs/                               # Hub service
│   ├── Image/                              # Image service
│   ├── Lunchbox/                           # Lunchbox service
│   ├── Secret/                             # Secret service
│   └── Tags/                               # Tags service
├── README.md
└── Test/                                   # Tests
```

## Migrations

When making changes to the database, such as making tables or making new relations a new migration should be added defining this change.

Migration files are versioned, which enables rollback to a previous database version. Version names are sequently rising starting at 1, meaning the next migration should have version 2 and so on. Documentation is found on https://fluentmigrator.github.io/articles/intro.html.

New migrations are added by including a new file in the [Migrations folder](https://github.com/aau-giraf/foodplanner-api/tree/staging/FoodplannerDataAccessSql/Migrations) and the class must inherit `Migration`. Important is to implement `up` and `down` methods which must be each others reverse.

## Getting Started

### Prerequisites

Ensure you have the following installed:

- [ASP.NET Core SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Docker](https://www.docker.com) (optional, for containerized deployment)

### Installation

1. Clone the repository:

```bash
git clone https://github.com/aau-giraf/foodplanner-api.git
```

2. Navigate to the project directory:

```bash
cd foodplanner-api/FoodplannerApi
```

3. Install dependencies:

```bash
dotnet restore
```

**If you are looking for server setup, look in the bottom of the README**

### Running the API Locally

1. Setup development environment:

Create a new JSON file called `appsettings.Development.json` in the same directory as `appsettings.json` (foodplanner-api/FoodplannerApi), containing the following properties.

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Infisical": {
    "ClientId": "<ClientId>",
    "ClientSecret": "<ClientSecret>",
    "Workspace": "<Workspace>",

    "DB_HOST": "localhost",
    "DB_PORT": "7654",
    "DB_NAME": "giraf",
    "DB_USER": "postgres",
    "DB_PASS": "postgres",

    "CORE_DB_HOST": "localhost",
    "CORE_DB_PORT": "7655",
    "CORE_DB_NAME": "giraf_core_mock",
    "CORE_DB_USER": "postgres",
    "CORE_DB_PASS": "postgres",

    "JWT_SECRET": "local-development-secret-key-123",
    "BACKEND_PORT": "8080",
    "PIXABAY_API_KEY": "<PixaBayApiKey>", // Get the Pixabay API key from https://pixabay.com/api/docs/
    "PIXABAY_API_URL": "https://pixabay.com/api/",
    "AI_BASE_URL": "<AI's IP-address>",
    "CORE_BASE_URL": "<CORE's IP-address>"
  }
}
```

2. Have docker installed. Create a new file called `docker-compose.yml`, in the root directory, and copy the content from the `docker-compose-example.yml` file into it. 

3. Change directory to the folder containing the yml file:

   ```bash
   cd PATH TO YOUR FOLDER.
   ```

4. Run the docker compose file using the following command:
   ```bash
   docker compose -f docker-compose.yml up -d
   ```

6. Navigate to the project directory:

   ```bash
   cd foodplanner-api/FoodplannerApi
   ```

7. Start the API locally:

   ```bash
   dotnet run
   ```
  
## Database Documentation

> [!NOTE]
> **_Adminer are interfaces to alter PostgreSQL database. (You can also use pgAdmin or any other tools for the database)_** <br>
> **Adminer**: http://localhost:8000/ <br>
#### Foodplanner DB login credentials
> **System**: PostgreSQL<br>
> **Server**: postgres<br>
> **Username**: postgres<br>
> **Password**: postgres<br>
> **Database**: giraf<br>
#### CoreMock DB login credentials
> **System**: PostgreSQL<br>
> **Server**: core-postgres<br>
> **Username**: postgres<br>
> **Password**: postgres<br>
> **Database**: giraf_core_mock<br>

## API Documentation

The API is documented using Swagger, available at:

- http://localhost:8080/swagger/index.html

## Testing
Before running the tests, Docker Desktop must be running, the Docker Compose files most be set up. The application must not be running while the tests are being executed, as this may cause conflicts between the application and testing environments.

Some tests may fail depending on the machine's configuration. This particularly applies to the Pact contract tests between CORE and Foodplanner, as the current Pact setup requires an x64 architecture.

Navigate to the `Test` directory.

```bash
cd foodplanner-api/Test
```

Run all tests with:

```bash
dotnet test
```

Run all Unit tests with:

```bash
dotnet test --filter "Category=Unit"
```

Run all Integration tests with:

```bash
dotnet test --filter "Category=Integration"
```

Run all End-to-End tests with:

```bash
dotnet test --filter "Category=E2E"
```

## Dummy Data

The project includes a dummy data generator located in `Development/DummyData`, which can populate both the CoreMock and Foodplanner databases with predefined test data for development purposes.

### Prerequisites

Before generating dummy data, the following requirements must be met:

1. The application must be configured to run locally, with `appsettings.Development.json` providing the necessary local database configuration through the Infisical settings.
2. The PostgreSQL Docker containers must be running.
3. The backend application must have been started at least once to initialize both databases and apply the required migrations through FluentMigrator.

Once the databases have been initialized, the backend application does not need to remain running while generating dummy data. However, the PostgreSQL containers must remain active.

### Database Requirements

The dummy data generator is currently designed to work with clean databases, as some seeders rely on predefined IDs and relationships between records.

If either database already contains data, the generated IDs may not match the expected values, potentially causing foreign key constraint violations.

To ensure a clean database, the existing development database data can be removed by resetting the PostgreSQL storage used by the Docker containers.

The relevant directories in the current local setup are:

- `core-postgres`
- `postgres`

**Warning:** Removing these directories will permanently delete any database data stored within them. Stop the relevant containers before removing their data, and ensure that the directories are the actual storage locations used by Docker.

After resetting the databases, restart the Docker containers and run the backend application again to recreate the database schemas through FluentMigrator.

**Note:** PostgreSQL auto-increment sequences are not necessarily reset when records are deleted or transactions are rolled back. Therefore, a database with no records is not necessarily equivalent to a newly initialized database.

### Running the Dummy Data Generator

The dummy data generator can be executed from the repository root using the following commands:

**Generate data for both databases (default):**

```bash
dotnet run --project Development/DummyData
```

Alternatively, explicitly specify the `all` argument:

```bash
dotnet run --project Development/DummyData -- all
```

**Generate data for the Foodplanner database only:**

```bash
dotnet run --project Development/DummyData -- foodplanner
```

**Generate data for the CoreMock database only:**

```bash
dotnet run --project Development/DummyData -- core
```

The generator can only be executed in the `Development` environment.

### Adding or Modifying Dummy Data

All dummy data definitions are located within the `Development/DummyData` directory.

The generator is divided into two main directories:

- `CoreMock/` — Contains seeders for users, classrooms, children, relationships, images, and other CoreMock data.
- `Foodplanner/` — Contains seeders for meals, ingredients, packed items, and other Foodplanner data.

Each seeder is responsible for inserting predefined records into its corresponding database tables.

To add or modify dummy data, locate the relevant seeder and update its predefined data. New seeders must be registered in either `CoreMockSeeder.cs` or `FoodplannerSeeder.cs` to be executed.

The order of execution is important, as records referenced by foreign keys must be inserted before their dependent records.

### Transactions and Error Handling

The generator uses PostgreSQL transactions to ensure that database operations are handled consistently.

When generating dummy data:

- All seeders for a selected database execute within a single transaction.
- If every seeder completes successfully, the transaction is committed.
- If a seeder fails, the transaction is rolled back, preventing partial data insertion within that database.
- When using `all`, the CoreMock and Foodplanner databases are processed in separate transactions. A successful CoreMock transaction is not rolled back if Foodplanner subsequently fails.

**Important:** Although failed transactions are rolled back, PostgreSQL auto-increment sequences may still advance. Since some seeders currently depend on predefined IDs, a failed execution may require resetting the affected development database before attempting another run.

### Inserted Dummy Users
#### Parent user
> **Email**: parent@example.com<br>
> **Password**: 1234<br>
#### Admin user
> **Email**: admin@example.com<br>
> **Password**: 1234<br>
#### Teacher user
> **Email**: teacher@example.com<br>
> **Password**: 1234<br>

# Contributing

Contributions are welcome! Follow these steps:

1. Create a branch for your feature or bugfix:

```bash
git checkout -b feature-name
```

2. Commit your changes:

```bash
git commit -m "Add feature name"
```

3. Push to the branch:

```bash
git push origin feature-name
```

4. Open a pull request to the staging branch, test it, and then create a new pull request for main.

# Rules for Endpoints

All endpoints must follow the base format:

`api/[controller]/[action]`

The `[controller]` and `[action]` are placeholders identifying the controller and the method handling the HTTP request.

Additional route parameters may be appended when necessary:

`api/[controller]/[action]/{parameter}`

- **[controller]:** The name of the controller handling the HTTP requests.
- **[action]:** The method or operation being performed.
- **{parameter}:** A value required by the endpoint, typically an entity's primary key, but other values may be used when appropriate.

Endpoints may contain multiple route parameters if required by the operation.

## Naming Convention

Controller and action names must use **PascalCase**.

Action names should clearly describe the operation being performed and, when necessary, the entity or condition involved.

## Operations on a Specific Entity

Endpoints performing Get, Update, or Delete operations on a specific entity must include the identifier in the URL path.

The identifier will typically be the entity's primary key, represented by `/{id}`. However, other identifiers or parameters may be used when appropriate and should be named descriptively.

Examples:

- `api/Admin/Get/{id}`
- `api/Admin/Update/{id}`
- `api/Admin/Delete/{id}`
- `api/Admin/GetByUsername/{username}`

## Retrieving All Data

Endpoints retrieving all entities of a given type without additional conditions must use the action name `GetAll`.

Example:

`api/Classrooms/GetAll`

For controllers that provide multiple endpoints retrieving different entity types, the action name must specify which entity is being retrieved.

Examples:

- `api/Admin/GetAllUsers`
- `api/Admin/GetAllChildren`

## Operations with Specific Conditions

Endpoints performing operations with specific conditions must clearly describe the condition or operation in the action name.

Examples:

- `api/Admin/GetNotArchived`
- `api/SubIngredientRelation/UpdateOrder`

This ensures that the purpose of each endpoint can be understood from its URL.

## Parameter Passing

Parameters must primarily be passed through either **route parameters** or the **request body**, depending on their purpose.

### Route Parameters

Route parameters should be used for identifying the entity or resource involved in an operation, or for passing simple values that form part of the endpoint's path.

These parameters will typically represent primary keys, but other identifiers or values may be used when appropriate.

Examples:

- `api/Admin/Get/{id}`
- `api/Admin/GetByUsername/{username}`
- `api/SubIngredientRelation/Get/{parentId}/{childId}`

### Request Body

The request body should be used when an operation requires additional data, particularly when creating or updating entities.

For example, an endpoint such as:

`api/Admin/Update/{id}`

May use the route parameter to identify the entity being updated, while the request body contains the updated data.

### Query Parameters

The use of query parameters should generally be avoided to maintain consistency across the API.

Whenever possible, parameters should instead be passed through the URL path or request body, depending on the operation.

Exceptions may be made when query parameters are more appropriate for the endpoint's functionality.

# Server Setup
**This setup guide was created before seperating the database into two seperate databases, and making connections to the CORE and AI applications, so its highly likely that it does not work.**

The server will consist of docker containers such as a staging and production API, PostgreSQL database. It will integrate with GitHub actions to streamline development and automaticly update Staging and Production API to follow newest releases.
To set this up correctly please follow these steps.

1. First step is to figure out where to host the server. A great place is AAU's own hosting platform https://strato-new.claaudia.aau.dk here the most important thing is to pick a server running Ubuntu.

> [!IMPORTANT]
> If Strato is decided then remember to open all the ports that are expected to be used. This can be done in Security Groups under the Network section. These ports could be 5432, 8080, and 8081.

2. Install the following on the server:

- [Docker](https://docs.docker.com/engine/install/ubuntu/)
- [Cron](https://www.digitalocean.com/community/tutorials/how-to-use-cron-to-automate-tasks-ubuntu-1804)

3. Rename the file called `docker-compose-example.yml` to `docker-compose.yml` and update the credentials

   Go ahead and run the docker compose file using the following command:

   ```bash
   docker compose -f docker-compose.yml up
   ```

   This will create an container containing PostgreSQL for data storage.

4. Connect to the newly created PostgreSQL container using your prefered PostgreSQL database tool ex. [pgAdmin](https://www.pgadmin.org/download/).

> [!TIP]
> **Host name/address**: This is your server-ip<br>
> **Port**: 5432 unless changed in docker-compose.yml<br>
> **Username**: The one you wrote in docker-compose.yml<br>
> **Password**: The one you wrote in docker-compose.yml

    When connected go ahead and create two new databases called `giraf_foodplanner_db_stage` and `giraf_foodplanner_db_prod` You dont have to create any new tables these will be automaticly generated when the dotnet application runs.

6. Create a new file called `docker-auto-deploy.sh` and open it using the following command.

   ```bash
     touch docker-auto-deploy.sh
     nano docker-auto-deploy.sh
   ```

   Paste the following code into the file. **Remember to update the variables with your own information.**

   ```bash
   # Variables

   DOCKER_IMAGE="<docker-hub-name>/foodplanner-api" # Replace with your Docker image name
   CONTAINER_NAME="foodplanner-api" # Name of your running container
   LAST_IMAGE_FILE="/var/tmp/last_image_version_stage.txt" # File to store the last pulled image version
   LAST_IMAGE_FILE_PROD="/var/tmp/last_image_version_prod.txt"

   CLIENT_ID="<client-id>"
   CLIENT_SECRET="<client-secret>"
   WORKSPACE="<workspace>"

   # Function to pull and deploy

   pull_and_deploy() {
   echo "New image found, pulling and deploying..."
   sudo docker pull $DOCKER_IMAGE:staging

       # Stop the existing container
       sudo docker stop $CONTAINER_NAME-stage
       sudo docker rm $CONTAINER_NAME-stage

       # Start a new container with the updated image
       sudo docker run -d --name $CONTAINER_NAME-stage -p 8080:8080 -e CLIENT_ID=$CLIENT_ID -e CLIENT_SECRET=$CLIENT_SECRET -e WORKSPACE=$WORKSPACE -e ASPNETCORE_ENVIRONMENT=Staging  $DOCKER_IMAGE:staging

       # Store the new image digest in the file
       echo $LATEST_DIGEST > $LAST_IMAGE_FILE
       echo "Deployment successful."

   }

   pull_and_deploy_prod() {
   echo "New image found, pulling and deploying..."
   sudo docker pull $DOCKER_IMAGE:prod

       # Stop the existing container
       sudo docker stop $CONTAINER_NAME-prod
       sudo docker rm $CONTAINER_NAME-prod

       # Start a new container with the updated image
       sudo docker run -d --name $CONTAINER_NAME-prod -p 8081:8080 -e CLIENT_ID=$CLIENT_ID -e CLIENT_SECRET=$CLIENT_SECRET -e WORKSPACE=$WORKSPACE -e ASPNETCORE_ENVIRONMENT=Production $DOCKER_IMAGE:prod

       # Store the new image digest in the file
       echo $LATEST_DIGEST_PROD > $LAST_IMAGE_FILE_PROD
       echo "Deployment successful."

   }

   # Get the current latest image digest from Docker Hub

   LATEST_DIGEST=$(curl -s https://hub.docker.com/v2/repositories/$DOCKER_IMAGE/tags/staging/ | jq -r '.images[0].digest')
   LATEST_DIGEST_PROD=$(curl -s https://hub.docker.com/v2/repositories/$DOCKER_IMAGE/tags/prod/ | jq -r '.images[0].digest')

   # For staging

   # Check if the last image version file exists

   if [ ! -f "$LAST_IMAGE_FILE" ]; then
   echo "No previous image found, pulling the latest version..."
   pull_and_deploy
   else # Read the last pulled image digest
   LAST_DIGEST=$(cat $LAST_IMAGE_FILE)

       # Compare the latest digest with the last pulled one
       if [ "$LATEST_DIGEST" != "$LAST_DIGEST" ]; then
           pull_and_deploy
       else
           echo "No new image found."
       fi

       fi

   # For production

   if [ ! -f "$LAST_IMAGE_FILE_PROD" ]; then
   echo "No previous image found, pulling the latest version..."
   pull_and_deploy_prod
   else

   # Read the last pulled image digest

   LAST_DIGEST_PROD=$(cat $LAST_IMAGE_FILE_PROD)

   # Compare the latest digest with the last pulled one

   if [ "$LATEST_DIGEST_PROD" != "$LAST_DIGEST_PROD" ]; then
   pull_and_deploy_prod
   else
   echo "No new image found."
   fi
   fi

   ```

7. Last but not least, we need to set up a cron job to run the `docker-auto-deploy.sh` script periodically.
   Open Cron using the following command

```bash
cronjob -e
```

Then add the following line to the end of the file.

```bash
* * * * * $HOME/docker-auto-deploy.sh >> $HOME/docker-deploy.log 2>&1
```

This will run the bash script once every minute and write the output to `docker-deploy.log`