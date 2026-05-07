# --- STAGE 1: Build the Application ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only the project file to restore dependencies (improves build speed)
COPY ["BlazorFullStack.csproj", "./"]
RUN dotnet restore

# Copy the rest of the source code and build it
COPY . .
RUN dotnet publish "BlazorFullStack.csproj" -c Release -o /app/publish /p:UseAppHost=false

# --- STAGE 2: Run the Application ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create a folder for the SQLite database file
# This is crucial so we can mount a volume to it later
RUN mkdir -p /app/data && chown -R hwapp /app/data

COPY --from=build /app/publish .

# Set the environment variable for your C# code to find the DB
ENV CONNECTIONSTRINGS__DEFAULTCONNECTION="Data Source=/app/data/app.db"

ENTRYPOINT ["dotnet", "BlazorFullStack.dll"]