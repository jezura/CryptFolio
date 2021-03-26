#MOIS Project

##Requirements
- Install [Node.js](https://nodejs.org/dist/v15.11.0/node-v15.11.0-x64.msi)

#EF terminal console dotnet commands

- dotnet tool install --global dotnet-ef (instalace entity frameworku)
- dotnet ef
- dotnet ef migrations add InitialCreate (vytvori migraci podle)
- dotnet ef database update InitialCreate (updatnuti migrace do DB)
- dotnet ef migrations remove (vymazani migrace)
