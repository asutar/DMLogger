# 🪵 DMLogger

> A lightweight, thread-safe, multi-target logging library for **.NET Framework** (C#).  
> Drop in one file. Configure via XML. Log everywhere.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=flat-square)
![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)
![Thread Safe](https://img.shields.io/badge/Thread-Safe-brightgreen?style=flat-square)

---

## ✨ Features

| Feature | Details |
|---|---|
| 📄 **File Logging** | Writes to `.txt` with automatic size-based rotation |
| 🗄️ **Database Logging** | Inserts into SQL Server table |
| 📧 **Email Alerts** | Sends via SMTP (e.g. Gmail) |
| 🌐 **REST API Push** | HTTP POST to any endpoint |
| 🖥️ **Windows Event Viewer** | Writes to Windows Application log |
| 🔢 **5 Log Levels** | `DEBUG` → `INFO` → `WARN` → `ERROR` → `FATAL` |
| ⚡ **Async Queue** | Background thread — never blocks your app |
| 💥 **Exception Support** | Full stack trace + inner exception capture |
| ⚙️ **XML Config** | All settings in `Logger.config`, zero code changes |
| 📦 **Zero Dependencies** | Uses only the .NET standard library |

---

## 📋 Requirements

- .NET Framework **4.7.2** or higher
- Visual Studio 2019+ *(recommended)*
- SQL Server *(optional — only for database target)*

---

## 🚀 Quick Start

### 1. Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/DMLogger.git
```

### 2. Add to your project

Copy **`Logger.cs`** into your project.  
Copy **`Logger.config`** to your project root and set:

> File Properties → **Copy to Output Directory** → `Always`

### 3. Start logging

```csharp
Logger.Instance.Info("Application started");
Logger.Instance.Info("User {0} logged in", username);
Logger.Instance.Warn("Disk space below 10%");
Logger.Instance.Error("Payment failed for order {0}", orderId);
Logger.Instance.Fatal("Database connection lost");

// Exception with full stack trace
try
{
    int result = 10 / 0;
}
catch (Exception ex)
{
    Logger.Instance.Error(ex, "Calculation failed");
}
```

That's it. Logs appear in `Logs/log.txt` by default.

---

## ⚙️ Configuration (`Logger.config`)

All behavior is controlled by `Logger.config` — no recompile needed.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<logger>
  <settings>
    <!-- Minimum level to log: DEBUG | INFO | WARN | ERROR | FATAL -->
    <logLevel value="DEBUG" />
  </settings>

  <targets>

    <!-- FILE (enabled by default) -->
    <file enabled="true"
          path="Logs/log.txt"
          maxSizeMB="5" />

    <!-- DATABASE (SQL Server) -->
    <database enabled="false"
              connectionString="Server=.;Database=YourDB;Trusted_Connection=True;"
              table="Logs"
              messageColumn="Message"
              dateColumn="CreatedDate" />

    <!-- EMAIL (SMTP) -->
    <email enabled="false"
           from="sender@example.com"
           to="admin@example.com"
           smtp="smtp.gmail.com"
           port="587"
           username="your@gmail.com"
           password="your_app_password" />

    <!-- REST API -->
    <api enabled="false"
         url="https://yourapi.com/log" />

    <!-- WINDOWS EVENT VIEWER -->
    <eventviewer enabled="false"
                 source="MyApp" />

  </targets>
</logger>
```

Set `enabled="false"` for any target you don't need.

---

## 📝 API Reference

### Log Methods

```csharp
Logger.Instance.Debug("Debug message");
Logger.Instance.Info("Info message");
Logger.Instance.Warn("Warning message");
Logger.Instance.Error("Error message");
Logger.Instance.Fatal("Fatal message");

// With format arguments
Logger.Instance.Info("User {0} logged in from {1}", username, ipAddress);

// Exception overload
Logger.Instance.Error(Exception ex, string context = "");
```

### Log Levels

Levels are ordered: `DEBUG < INFO < WARN < ERROR < FATAL`

Setting `logLevel` to `WARN` will log only `WARN`, `ERROR`, and `FATAL`. Lower levels are silently ignored.

| Level | Use For |
|---|---|
| `DEBUG` | Development diagnostics, variable states |
| `INFO` | Normal app events (start, login, actions) |
| `WARN` | Unexpected but recoverable situations |
| `ERROR` | Caught exceptions, operation failures |
| `FATAL` | Crash-level failures, unrecoverable states |

---

## 📁 Project Structure

```
DMLogger/
├── README.md
├── LICENSE
├── .gitignore
├── DMLogger.sln
└── DMLogger/
    ├── Logger.cs              ← Core library (copy this into your project)
    ├── Logger.config          ← XML configuration
    ├── Program.cs             ← Demo / usage examples
    ├── App.config
    └── Properties/
        └── AssemblyInfo.cs
```

---

## 📄 Sample Log Output

```
2026-04-03 12:18:53 [INFO] Application started
2026-04-03 12:18:53 [INFO] User Amar logged in
2026-04-03 12:18:54 [ERROR] Calculation failed
Message: Attempted to divide by zero.
StackTrace:    at DMLogger.Program.Main(String[] args) in Program.cs:line 20
```

---

## 🗃️ Database Setup (Optional)

Create this table in SQL Server before enabling the database target:

```sql
CREATE TABLE Logs (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Message     NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE()
);
```

Then update `connectionString`, `table`, `messageColumn`, and `dateColumn` in `Logger.config`.

---

## 📧 Gmail SMTP Setup (Optional)

To use Gmail for email alerts:

1. Enable **2-Step Verification** on your Google account
2. Go to **Google Account → Security → App Passwords**
3. Generate an app password
4. Paste it in `Logger.config` under `password`

> ⚠️ Never commit real credentials to a public repository. Use environment variables or a secrets manager in production.

---

## 🔄 Log File Rotation

When `log.txt` exceeds `maxSizeMB`, it is archived automatically:

```
Logs/log.txt              ← active file
Logs/log_<timestamp>.txt  ← archived file
```

Old archives are kept indefinitely — delete them manually or add a cleanup job.

---

## 🧵 How Thread Safety Works

All `Logger.Instance.X()` calls enqueue messages into a `BlockingCollection<string>`.  
A single background `Task` dequeues and dispatches them one by one.  
This means logging is **non-blocking** and **safe to call from any thread or parallel context**.

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Commit your changes: `git commit -m "Add: my feature"`
4. Push: `git push origin feature/my-feature`
5. Open a Pull Request

---

## 📄 License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

## 👤 Author

Made by **Amar** — feel free to open issues or submit pull requests!
