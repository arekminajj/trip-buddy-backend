# TripBuddy Backend

Backend service of the Ideas and computer engineering course project.


## Installation
1. Clone the repository:
   ```sh
   git clone https://github.com/arekminajj/trip-buddy-backend.git
   cd trip-buddy-backend
   ```

2. Install dependencies:
    ```sh
    dotnet restore
    ```
3. Configure the database connection:
   Add the ConnectionStrings for your PostgreSQL database in the appsettings.json file. For example:
   ```sh
      "ConnectionStrings": {
         "DefaultConnection": "Host=your_host;Database=your_db;Username=your_user;Password=your_password"
      }
    ```

5. Run the server
    ```sh
    dotnet run
    ```
