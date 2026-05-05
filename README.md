# ☁️ Cloud Data Management (Azure Cosmos DB)

> [!NOTE]
> This project was developed step by step during the **Cloud Data Management** course as a way to learn and apply the concepts in practice.

A C# Windows Forms application designed to interact with Azure Cosmos DB. This project demonstrates various operations including database/container management, data querying, and CRUD operations on different data models (Students, Movies, Disks, and Businesses).

## ✨ Features

- **Azure Cosmos DB Integration**: Full connectivity using the `Microsoft.Azure.Cosmos` SDK.
- **Dynamic Resource Management**:
  - Create Databases and Containers (Tables) directly from the UI.
  - Automatic check for existing resources.
- **Advanced Querying**:
  - Count total databases and containers in the cloud.
  - Filter databases by name prefix.
  - Find containers with names longer than a specific length.
- **Data Operations**:
  - Import data from local JSON files.
  - Insert, Replace, and Delete items in Azure Cosmos DB.
  - Support for multiple models: `Student`, `Movie`, `Disk`, and `Business`.
- **Environment Support**: Toggle between Local Emulator and Azure Portal environments via configuration.

## 🛠️ Technology Stack

- **Language**: C#
- **Framework**: .NET Framework 4.7.2
- **Database**: Azure Cosmos DB (NoSQL)
- **Library**: `Microsoft.Azure.Cosmos` SDK

## 📁 Project Structure

```text
azure-cosmos-db-manager/
├── Jsons/               # Local sample data files
│   ├── Business1.json
│   ├── Disks1.json
│   └── Students1.json
├── Models/              # Data Transfer Objects (DTOs)
│   ├── Actor.cs
│   ├── Business.cs
│   ├── Disk.cs
│   ├── Movie.cs
│   └── Student.cs
├── App.config.example   # Azure Credentials & Settings
├── Cloud.csproj         # Project Configuration
├── Cloud.sln            # Solution file
├── Form1.cs             # Main Logic & UI Event Handlers
└── Program.cs           # Application Entry Point
```

### 🔑 Key Components Summary

- `Form1.cs`: Main application logic and UI event handling.
- `Models/`: Contains data structures (`Student.cs`, `Movie.cs`, `Disk.cs`, `Business.cs`).
- `Jsons/`: Local sample data files used for testing.
- `App.config.example`: Application settings (URI, Primary Key, User details).

## 🚀 Setup & Configuration

> [!IMPORTANT]
> This project uses an `App.config` file to store sensitive Azure credentials. **Never upload your actual Primary Key to a public repository.**

### 📦 Prerequisites

- Visual Studio 2019 or later.
- An Azure account with Cosmos DB set up OR the [Azure Cosmos DB Emulator](https://learn.microsoft.com/en-us/azure/cosmos-db/local-emulator) installed.

### 📥 Installation

1. Clone the repository.
2. Open `Cloud.sln` in Visual Studio.
3. Restore NuGet packages.
4. Configure your connection in `App.config`.

### ⚙️ Configuration

Update the `<appSettings>` section in `App.config`:

```xml
<appSettings>
    <add key="ID" value="YOUR_ID"/>
    <add key="Name" value="YOUR_NAME"/>
    <add key="ConnectionSource" value="Azure Portal"/> <!-- Or "Emulator" -->
    <add key="URI" value="YOUR_AZURE_COSMOS_URI"/>
    <add key="PrimaryKey" value="YOUR_PRIMARY_KEY"/>
</appSettings>
```

---

_May your queries be fast and your data always in orbit!_ ☁️🚀
