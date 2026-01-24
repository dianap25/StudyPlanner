# PZSP-IPS




# Project launch

# Backend
cd IPS
#
ASPNETCORE_ENVIRONMENT=Development
#
dotnet build
#
dotnet run --urls "https://localhost:5001"

#
Home page (Back)
https://localhost:5001/


# Frontend
cd frontend
#
npm run dev
#
http://localhost:5173


# Database

Server: 144.24.192.175,1433
#
Connection info: appsettings.json -> back

# Formatting (Backend)
dotnet format
#
dotnet build

# Usos login
Enter proper values of ConsumerKey and ConsumerSecret in appsettings.json
#
You can acquire your own keys here https://apps.usos.pw.edu.pl/developers/


#  Docker - VM

#
Change to your IP/domain name in the IPS/IPS/appsettings.json file and in the Caddyfile
#
docker compose build
#
docker compose up
#

front: https://localhost (or your IP adress)
