# CatChat SignalR Chat App

CatChat app was something I created so that I could start to delve into how
SignalR and a real-time full-stack application works.

It's a chat application designed to provide a responsive and secure communication experience. The project combines an Angular client with an ASP.NET Core server, using SignalR to deliver messages and room updates instantly through persistent connections.

## Features

- Secure account authentication with JSON Web Tokens (JWT)
- Real-time chat messaging through SignalR
- Multiple chat rooms with live participant activity
- User profiles, profile images, and customizable details
- Message history stored in SQL Server
- RESTful API endpoints for authentication, profiles, rooms, and messages

## Technology

The client is built with Angular, TypeScript, RxJS, and the Microsoft SignalR client. The server uses ASP.NET Core, Entity Framework Core, SignalR, and SQL Server. Password handling and token creation are kept in separate services.

## Local Setup

1. Copy `Catchat.Server/appsettings.example.json` to `Catchat.Server/appsettings.json`.
2. Add the local SQL Server connection string and a secure JWT key.
3. Run `dotnet run --project Catchat.Server` to start the API.
4. Run `npm install` and `npm start` from `Catchat.Client` to start the Angular application.

The Angular development server runs at `http://localhost:4200`. Local configuration and credentials are intentionally excluded from source control.
