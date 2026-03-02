# Blood Bank & Exchange System

A full-stack blood bank management and inter-hospital blood exchange platform that enables real-time blood inventory tracking, donor management, donation camp scheduling, and automated cross-hospital blood requests.


## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [MySQL](https://www.mysql.com/)
- [Redis](https://redis.io/)

### Backend Setup

1. Clone the repository
2. Copy the example config and fill in your values:
   ```bash
   cp backend/src/BloodBank.API/appsettings.example.json backend/src/BloodBank.API/appsettings.json
   ```
3. Update `appsettings.json` with your:
   - MySQL connection string
   - JWT secret key
   - Gmail SMTP credentials
   - Twilio credentials
4. Run database migrations:
   ```bash
   cd backend
   dotnet ef database update --project src/BloodBank.Infrastructure --startup-project src/BloodBank.API
   ```
5. Start the backend:
   ```bash
   dotnet run --project src/BloodBank.API
   ```
   API runs at `https://localhost:7000` | Swagger at `/swagger`

### Frontend Setup

1. Navigate to the frontend folder:
   ```bash
   cd frontend
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Create a `.env.local` file:
   ```env
   NEXT_PUBLIC_API_URL=https://localhost:7000/api
   NEXT_PUBLIC_SIGNALR_URL=https://localhost:7000
   ```
4. Start the development server:
   ```bash
   npm run dev
   ```
   App runs at `http://localhost:3000`

