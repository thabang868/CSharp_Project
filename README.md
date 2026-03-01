# Candidate Management System (CMS)

> **Gijima ICT  ·  Enterprise Talent & Internship Management Platform**
> Built to PhD-level engineering standards — clean architecture, role-based security, real-time data sync, and Azure OpenAI integration.

---

## Overview

The **Candidate Management System (CMS)** is a full-featured Windows Forms desktop application for managing interns (candidates), supervisors (managers), projects, and departments at Gijima ICT. It integrates **Azure OpenAI (gpt-4o-mini)** for an intelligent role-aware AI assistant, an AI Innovation Hub showcasing GenAI use cases, a private direct messaging system, and real-time live data synchronisation across all users — regardless of geographic location (all 9 South African provinces and worldwide).

---

## Technology Stack

| Layer | Technology |
|---|---|
| UI Framework | Windows Forms (.NET Framework 4.7.2, C# 8.0) |
| Database | PostgreSQL 14+ via Npgsql 6.0.11 |
| AI / GenAI | Azure OpenAI — gpt-4o-mini (chat completions) |
| JSON | Newtonsoft.Json 13.0.3 |
| Password Security | PBKDF2 + SHA-512 (100,000 iterations, per-user salt) |
| Build | MSBuild 17 (Visual Studio 2022 Preview) |
| Charts | System.Windows.Forms.DataVisualization |

---

## Architecture

```
InternManagementSystem/
├── .env                         # Azure OpenAI credentials (excluded from git)
├── App.config                   # DB connection string, SMTP settings
├── Program.cs                   # Application entry point
│
├── Models/                      # Domain entities
│   ├── User.cs                  # Includes approval workflow fields
│   ├── Intern.cs                # Candidate profile
│   ├── Staff.cs                 # Manager profile
│   ├── Department.cs
│   ├── Project.cs               # Project assignment model
│   ├── ProjectTask.cs           # Kanban task model
│   ├── Message.cs               # Direct + broadcast messages
│   └── Conversation.cs          # Conversation thread model (NEW)
│
├── Data/                        # Repository pattern
│   ├── DatabaseManager.cs       # Singleton connection pool + auto-migrations
│   ├── UserRepository.cs        # Auth, approvals, audit log, broadcast helpers
│   ├── InternRepository.cs
│   ├── StaffRepository.cs
│   ├── DepartmentRepository.cs
│   ├── ProjectRepository.cs
│   ├── MessageRepository.cs     # Direct messaging, conversations, threads, broadcasts
│   └── ProjectTaskRepository.cs
│
├── Services/
│   ├── AuthService.cs           # Login / logout
│   ├── AppSession.cs            # Static session context (CurrentUser, IsAdmin, ...)
│   ├── EmailService.cs          # SMTP OTP email verification
│   ├── EnvConfig.cs             # Reads .env file for Azure OpenAI credentials
│   └── AzureOpenAIService.cs    # Azure OpenAI chat completions HTTP wrapper
│
├── Utilities/
│   ├── PasswordHelper.cs        # PBKDF2 hashing utility
│   └── AppTheme.cs              # Design tokens: colours, fonts, spacing
│
└── UI/
    ├── Controls/
    │   ├── ModernButton.cs       # Owner-drawn rounded button (7 variants)
    │   ├── ModernTextBox.cs
    │   └── StatCard.cs
    └── Forms/
        ├── LoginForm.cs
        ├── MainDashboardForm.cs / .Designer.cs
        ├── FloatingChatbotForm.cs      ← CMS-AI movable chatbot (singleton)
        ├── AddEditInternDialog.cs
        ├── AddEditStaffDialog.cs
        ├── AddEditProjectDialog.cs
        ├── GrantAccessDialog.cs
        ├── GrantCandidateAccessDialog.cs
        ├── ChangeCredentialsDialog.cs
        ├── ComposeMessageDialog.cs     ← New message compose form
        ├── BroadcastMessageDialog.cs
        └── VerifyEmailDialog.cs
```

---

## Roles & Access

### Admin
Full system access — all navigation items, all action buttons, all data.

### Manager
Role-based access controlled by access levels (ReadOnly / ReadExecute / WriteModify / FullControl). Sees Dashboard, Candidates, Managers, Departments, Reports, Messages, AI Hub, and more depending on access level.

### Candidate
Read-only access to key panels. **No action buttons** (Add, Edit, Delete, Grant Access) are shown. Candidates can only view data, send/receive messages, manage their Kanban tasks, and use the AI Hub.

**Candidate sidebar:**
| Nav Item | Access |
|---|---|
| Dashboard | View-only (stats, charts, activity) |
| Candidates | Own profile only (read-only) |
| Managers | View-only (no action buttons) |
| Messages | Full (send, receive, reply) |
| My Projects | Full (Kanban board — Doing / Done) |
| AI Hub | Full (all 6 AI demos + insights) |

---

## Features

### Core Modules

| Feature | Description |
|---|---|
| **Candidate Management** | Register, email-verify, admin-approve, edit, assign to department & supervisor |
| **Manager Management** | Admin creates accounts, assigns access level (ReadOnly / WriteModify / ReadExecute / FullControl) |
| **Department Management** | Full CRUD; link supervisors to departments |
| **Project Assignment** | Assign projects with Agile/Waterfall/Scrum type, priority flag, start/due dates, progress tracking |
| **Project Approval** | Admin/Manager with full rights can approve projects — sets status to Completed, updates dashboard counter |
| **Kanban Board** | Candidates view "Doing" / "Done" task columns; flag sidebar (Red/Yellow/Green) |
| **Private Direct Messaging** | Bi-directional conversations between candidates and managers; conversation list with avatar, preview, unread badge; threaded view with day separators |
| **Broadcast Messaging** | Bulk messages to All Candidates / All Managers / Specific Dept / All Users with priority level |
| **Email Verification** | SMTP OTP sent on registration; account remains pending until admin approves |
| **Technology Toolbox** | 55 tools across 4 levels (Junior/Intermediate/Senior/Executive) inside the Departments panel |

### Admin-Exclusive Features

| Feature | Description |
|---|---|
| **Registration Approval Queue** | Two-step activation: email verified → admin Approve / Reject / Request Correction |
| **Full Audit Trail** | All system events with search, date-range filter, and CSV export |
| **Meeting Readiness Board** | Dashboard: Red (Overdue) · Yellow (Present next meeting) · Green (Celebrate) |
| **Risk Alerts Panel** | Candidates with multiple Red-flag projects in the last 14 days |
| **DB Schema Viewer** | Toggle: **ER Diagram** (relational / conceptual) ↔ **Star Schema** (OLAP / data warehouse) |

### AI & GenAI Features

| Feature | Description |
|---|---|
| **CMS-AI Chatbot** | Singleton floating icon (bottom-right corner); role-aware: Admin / Manager / Candidate |
| **Multi-turn Conversations** | Full conversation history passed to Azure OpenAI for context-aware replies |
| **AI Innovation Hub** | 6 use-case cards + live "Get Today's AI Insights" from gpt-4o-mini — available to **all roles** |
| **Real-time Live Sync** | 30-second polling: stats refresh, approval badge update, last-seen tracking |

---

## Private Direct Messaging System

The messaging system provides secure, private bi-directional communication:

```
┌──────────────────────┬───────────────────────────────────────┐
│   CONVERSATIONS      │  Thread: Daniel Lukayi                │
│                      │  Daniel.Lukayi@gijima.com · Manager   │
│  ┌──────────────┐   ├───────────────────────────────────────┤
│  │ DL           │   │  ── 28 Feb 2026 ──                    │
│  │ Daniel Lukayi│   │                                       │
│  │ Hey, how i.. │   │  Daniel Lukayi (Manager)    10:22 AM  │
│  │ 2h ago    (1)│   │  Hey, how is the project going?       │
│  └──────────────┘   │                                       │
│                      │          You    10:25 AM              │
│  ┌──────────────┐   │  Going well, almost done with the     │
│  │ VM           │   │  data analysis module.                │
│  │ Vishal M.    │   │                                       │
│  │ Welcome t.. │   ├───────────────────────────────────────┤
│  │ 1d ago       │   │  [Type your reply...]        [Send ↑] │
│  └──────────────┘   │                                       │
│                      │                                       │
│  [✏ Compose]  [📢]  │                                       │
└──────────────────────┴───────────────────────────────────────┘
```

**Key features:**
- Conversation list with avatar circles, name, email, preview, time, unread badge
- Threaded view with day separators and right/left alignment (mine vs theirs)
- Role-coloured sender labels
- Candidates message managers/admins; managers/admins message candidates
- Each user sees only their own private conversations
- Compose new messages via the Compose dialog
- Broadcasts appear naturally in conversation threads with a broadcast prefix

---

## CMS-AI Floating Chatbot

After login, a coloured circular icon appears in the **bottom-right corner** of the screen. Only **one instance** exists per application session (singleton pattern).

```
┌─────────────────────────────────┐
│  CMS-AI  Assistant         [✕]  │  ← Header (drag to move)
│  Powered by Azure OpenAI        │
├─────────────────────────────────┤
│  [14:22]  CMS-AI               │
│  Hello! I'm CMS-AI. How can    │
│  I help you today?              │
│                                 │
│  [14:23]  You                   │
│  How do I approve a candidate?  │
│                                 │
│  [14:23]  CMS-AI               │
│  Navigate to Approvals in the   │
│  sidebar...                     │
├─────────────────────────────────┤
│  [Type your question...]  [Send]│
└─────────────────────────────────┘
```

**Behaviour:**
- Drag the icon to any screen position
- Click icon → expand to full chat panel (390x560px)
- Click **X** → collapse back to icon (never disappears)
- Press **Enter** to send; **Shift+Enter** for newline

**Role-aware system prompts:**
- **Admin** — full system knowledge, data insights, admin workflow guidance
- **Manager** — team management, project oversight, performance coaching
- **Candidate** — Kanban navigation, task tracking, internship guidance

---

## AI Innovation Hub

Accessible via **AI Hub** in the sidebar — available to **all roles** (Admin, Manager, and Candidate).

### Use Case Cards

| # | Use Case | Technology |
|---|---|---|
| 1 | AI-Powered Candidate Matching | Azure OpenAI semantic matching |
| 2 | Daily GenAI Tech Brief | Azure OpenAI news summarisation |
| 3 | Conversational HR Assistant | Natural-language HR Q&A chatbot |
| 4 | Performance Prediction Engine | ML model risk scoring |
| 5 | AI Marketing Intelligence | GenAI job-posting generation |
| 6 | Global Candidate Reach | Multi-province, multi-country AI sourcing |

### Live AI Insights

Click **"Get Today's AI Insights"** to receive a real-time curated report from **gpt-4o-mini** covering:
- Top GenAI innovations in HR and workforce development
- Latest LLM advancements (GPT-4o, Gemini, Claude, Llama)
- Practical AI tools for everyday enterprise use
- Marketing and recruitment AI trends

---

## Dashboard

The dashboard displays key performance metrics in real time:

| Stat Card | Data Source |
|---|---|
| **Active Candidates** | Count of interns with status "Active" |
| **Active Managers** | Count of active staff/manager records |
| **Departments** | Total department count |
| **Completed** | Count of **approved projects** (status = 'Completed') — updates immediately when admin/manager approves a project |

Additional dashboard panels:
- **Recent Activity** — audit log of latest system events
- **Candidates by Division** — pie chart
- **Candidates & Managers per Department** — bar chart
- **Meeting Readiness Board** — Red / Yellow / Green columns (admin only)
- **Risk Alerts** — flagged candidates (admin only)

---

## Multi-Location Real-Time Support

The system is designed to serve users **across all locations** simultaneously:

- All users connect to the **same PostgreSQL database server** — host it on a cloud VM or internal network accessible via VPN
- **30-second live polling** refreshes stats, approval badge counts, and unread messages
- **Session activity log**: every login records the username, machine name, and timestamp
- **Audit trail** allows admin to see who logged in, from where, and what actions they took
- **last_login timestamp** updated on login and every 30 seconds of active session

> For multi-province deployments: host PostgreSQL on Azure Database for PostgreSQL or AWS RDS with public endpoint + SSL.

---

## Getting Started (Free & Self-Hosted)

You can download and run this system **completely free** with:
- Free PostgreSQL database (open-source, self-hosted)
- Free SMTP email service (Gmail, Mailtrap, or any SMTP provider)
- Free AI features using **local LLM** (no Azure OpenAI needed) — **optional**
- Windows Forms UI (runs on any Windows machine)

---

## Step-by-Step Installation & Setup

### **STEP 1: Download the System**

#### Option A: Using Git (Recommended)
```bash
# Open PowerShell or Command Prompt and run:
git clone https://github.com/yourusername/InternManagementSystem.git
cd InternManagementSystem
```

#### Option B: Download as ZIP
1. Download the ZIP file from GitHub: [InternManagementSystem.zip](https://github.com/yourusername/InternManagementSystem)
2. Extract the folder to a location like: `C:\Users\YourName\Desktop\InternManagementSystem`
3. Open PowerShell and navigate there:
   ```bash
   cd C:\Users\YourName\Desktop\InternManagementSystem
   ```

---

### **STEP 2: Install Prerequisites (Free)**

#### 2.1 Install .NET Framework 4.7.2
1. Download from: https://dotnet.microsoft.com/download/dotnet-framework/net472
2. Run the installer and follow the prompts
3. Restart your computer

**Verify installation:**
```bash
dotnet --version
```

#### 2.2 Install PostgreSQL 14+ (Free, Open-Source)
1. Download from: https://www.postgresql.org/download/
2. Run the installer
3. **Important during setup:**
   - Port: `5432` (default)
   - Username: `postgres`
   - Password: Choose something strong, e.g., `SecurePass123!`
   - Keep this password safe — you'll need it in Step 4

4. After installation, open **pgAdmin 4** (comes with PostgreSQL):
   - URL: http://localhost:5050
   - Login with the email/password you set during PostgreSQL installation

**Verify PostgreSQL is running:**
```bash
# Open PowerShell as Administrator and run:
Get-Service -Name postgresql-x64-*
```
Should show **Running** status.

#### 2.3 Install Visual Studio Community (Free)
1. Download from: https://visualstudio.microsoft.com/downloads/
2. Choose **Visual Studio Community** (free)
3. Run the installer
4. Select workloads:
   - **.NET desktop development**
   - **Desktop development with C++** (optional)
5. Click **Install** and wait for completion (~20-30 min)

**Alternative (Command-line only):**
If you don't want the full Visual Studio IDE, install just the build tools:
```bash
# Download: https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022
# Or use Chocolatey:
choco install visualstudio2022-workload-nativedesktop
```

---

### **STEP 3: Create the PostgreSQL Database**

#### Method A: Using pgAdmin (GUI - Easiest)
1. Open pgAdmin 4: http://localhost:5050
2. Right-click **Databases** → **Create → Database**
3. Name: `InternDB`
4. Owner: `postgres`
5. Click **Save**

#### Method B: Using psql (Command-line)
```bash
# Open PowerShell and run:
psql -U postgres -h localhost

# At the psql prompt, run:
CREATE DATABASE "InternDB" OWNER postgres;
\q
```

**Verify the database was created:**
```bash
psql -U postgres -h localhost -l
# You should see "InternDB" in the list
```

---

### **STEP 4: Configure Database Connection**

1. Open the project folder in Visual Studio:
   - File → Open → Folder (select `C:\...\InternManagementSystem`)
   - Or double-click `InternManagementSystem.sln`

2. Open `App.config` in the editor (it's in the root folder)

3. Find the `<connectionStrings>` section and update it:

```xml
<connectionStrings>
  <add name="PostgresConnection"
       connectionString="Host=localhost;Port=5432;Database=InternDB;Username=postgres;Password=SecurePass123!;Pooling=true;MinPoolSize=5;MaxPoolSize=20;"
       providerName="Npgsql.EntityFramework"/>
</connectionStrings>
```

Replace `SecurePass123!` with the PostgreSQL password you set in **STEP 2.2**.

**Example with PostgreSQL remote server (AWS RDS / Azure Database):**
```xml
<add name="PostgresConnection"
     connectionString="Host=mydb.postgres.database.azure.com;Port=5432;Database=InternDB;Username=postgres@mydb;Password=YourPassword;Pooling=true;SSL Mode=Require;"
     providerName="Npgsql.EntityFramework"/>
```

---

### **STEP 5: Configure Email Service (For Registration Verification)**

Edit `App.config` and find the `<appSettings>` section:

#### Option A: Using Gmail (Free)
```xml
<add key="EmailSmtpHost" value="smtp.gmail.com"/>
<add key="EmailSmtpPort" value="587"/>
<add key="EmailSmtpUsername" value="your-email@gmail.com"/>
<add key="EmailSmtpPassword" value="your-app-password"/>  <!-- Not your Gmail password! -->
<add key="EmailFromAddress" value="your-email@gmail.com"/>
<add key="EmailEnableSSL" value="true"/>
```

**Get Gmail App Password:**
1. Go to https://myaccount.google.com
2. Enable **2-Step Verification** (if not already enabled)
3. Go to **Security** → **App passwords**
4. Select **Mail** and **Windows Computer**
5. Copy the 16-character password and paste it above

#### Option B: Using Mailtrap (Free, 500 emails/month)
```xml
<add key="EmailSmtpHost" value="live.smtp.mailtrap.io"/>
<add key="EmailSmtpPort" value="587"/>
<add key="EmailSmtpUsername" value="username@mailtrap.io"/>  <!-- From Mailtrap dashboard -->
<add key="EmailSmtpPassword" value="your-mailtrap-password"/>
<add key="EmailFromAddress" value="noreply@internmanagement.local"/>
<add key="EmailEnableSSL" value="true"/>
```

Sign up free at: https://mailtrap.io

#### Option C: Using SendGrid (Free tier)
```xml
<add key="EmailSmtpHost" value="smtp.sendgrid.net"/>
<add key="EmailSmtpPort" value="587"/>
<add key="EmailSmtpUsername" value="apikey"/>
<add key="EmailSmtpPassword" value="SG.xxxxxxxxxxxx"/>  <!-- SendGrid API key -->
<add key="EmailFromAddress" value="noreply@yourdomain.com"/>
<add key="EmailEnableSSL" value="true"/>
```

Sign up free at: https://sendgrid.com

---

### **STEP 6: Configure Azure OpenAI (Optional - For AI Chatbot)**

The AI chatbot is **optional**. You can run the system without it.

#### Option A: Using Azure OpenAI (Recommended if you have an Azure account)

1. Create an Azure OpenAI resource:
   - Go to https://portal.azure.com
   - Create a new **Azure OpenAI** resource
   - Deploy a **gpt-4o-mini** model

2. Create `.env` file in the project root:
   ```
   AZURE_OPENAI_API_KEY=your-api-key-here
   AZURE_OPENAI_ENDPOINT=https://your-resource-name.openai.azure.com/
   AZURE_DEPLOYMENT_NAME=gpt-4o-mini
   AZURE_OPENAI_API_VERSION=2024-12-01-preview
   ```

3. Verify: The `.env` file is automatically copied to `bin\Debug\` at build time.

#### Option B: Using Free OpenAI API (With free trial credits)

1. Sign up at https://platform.openai.com
2. Create an API key
3. Update `.env`:
   ```
   AZURE_OPENAI_API_KEY=sk-proj-xxxxx
   AZURE_OPENAI_ENDPOINT=https://api.openai.com/v1
   AZURE_DEPLOYMENT_NAME=gpt-4o-mini
   AZURE_OPENAI_API_VERSION=2024-12-01-preview
   ```

#### Option C: Run Without AI (Free, No API Key Needed)

If you don't want to use AI features, simply:
1. Don't create the `.env` file
2. The chatbot will show: "AI not configured"
3. Rest of the system works normally

---

### **STEP 7: Restore NuGet Packages**

The application needs external libraries. Download them:

```bash
# In PowerShell, in the project folder:
cd C:\Users\YourName\Desktop\InternManagementSystem

# Restore packages:
dotnet restore InternManagementSystem.csproj
```

Or in Visual Studio:
- Click **Build** → **Restore NuGet Packages**

---

### **STEP 8: Build the Application**

```bash
# In PowerShell:
cd C:\Users\YourName\Desktop\InternManagementSystem

# Build for Debug:
dotnet build -c Debug

# Or use Visual Studio:
# Press Ctrl + Shift + B
```

or navigate to the project and open in Visual Studio and select Build from main menu.

---

### **STEP 9: Run the Application**

#### Option A: From Visual Studio
1. Press **F5** or click **Debug** → **Start Debugging**
2. The app launches in a window

#### Option B: From PowerShell
```bash
cd C:\Users\YourName\Desktop\InternManagementSystem\bin\Debug
.\InternManagementSystem.exe
```

#### Option C: Create Desktop Shortcut (for daily use)
1. Right-click Desktop → **New** → **Shortcut**
2. Target: `C:\Users\YourName\Desktop\InternManagementSystem\bin\Debug\InternManagementSystem.exe`
3. Name: `CMS - Candidate Management System`
4. Click **Finish**
5. Double-click the shortcut to launch

---

### **STEP 10: Initialize the Database (Auto)**

On first run, the application automatically:
1. Connects to PostgreSQL
2. Creates all 7 tables (users, interns, staff, departments, projects, project_tasks, messages)
3. Creates all indices and foreign keys
4. Inserts default admin user: `thabang` / `Connected@2025`

**Check the database was created:**
```bash
# In PowerShell:
psql -U postgres -h localhost -d InternDB

# At psql prompt:
\dt              # List all tables
SELECT * FROM "user" LIMIT 5;  # Show sample users
\q
```

---

## Connection Reference (All Services)

### **1. PostgreSQL Database**

**Development (Local):**
```
Host:     localhost
Port:     5432
Database: InternDB
Username: postgres
Password: [Your PostgreSQL Password]
```

**Production (Azure Database for PostgreSQL):**
```
Host:     myserver.postgres.database.azure.com
Port:     5432
Database: InternDB
Username: postgres@myserver
Password: [Your Strong Password]
SSL Mode: Require
```

**Connection String in App.config:**
```xml
<add name="PostgresConnection"
     connectionString="Host=localhost;Port=5432;Database=InternDB;Username=postgres;Password=YourPassword;Pooling=true;MinPoolSize=5;MaxPoolSize=20;"
     providerName="Npgsql.EntityFramework"/>
```

**Connection Class:** [Data/DatabaseManager.cs](Data/DatabaseManager.cs)

---

### **2. SMTP Email Service**

Used for OTP registration verification and broadcast messages.

**Configuration in App.config:**
```xml
<appSettings>
  <add key="EmailSmtpHost" value="smtp.gmail.com"/>
  <add key="EmailSmtpPort" value="587"/>
  <add key="EmailSmtpUsername" value="your-email@gmail.com"/>
  <add key="EmailSmtpPassword" value="app-specific-password"/>
  <add key="EmailFromAddress" value="your-email@gmail.com"/>
  <add key="EmailEnableSSL" value="true"/>
</appSettings>
```

**Email Service Class:** [Services/EmailService.cs](Services/EmailService.cs)

**Free SMTP Providers:**
| Provider | Host | Port | Free Limit |
|---|---|---|---|
| Gmail | smtp.gmail.com | 587 | Unlimited (with app password) |
| Mailtrap | live.smtp.mailtrap.io | 587 | 500/month |
| SendGrid | smtp.sendgrid.net | 25, 587 | 100/day |
| AWS SES | email-smtp.region.amazonaws.com | 587 | 62,000/month (first year) |
| MailerSend | smtp.mailersend.net | 587 | Pay-as-you-go |

---

### **3. Azure OpenAI (Optional - AI Chatbot)**

**Service:** GPT-4o-mini for conversational AI

**Configuration in `.env`:**
```
AZURE_OPENAI_API_KEY=your-api-key
AZURE_OPENAI_ENDPOINT=https://your-resource.openai.azure.com/
AZURE_DEPLOYMENT_NAME=gpt-4o-mini
AZURE_OPENAI_API_VERSION=2024-12-01-preview
```

**Service Class:** [Services/AzureOpenAIService.cs](Services/AzureOpenAIService.cs)

**Env Config Class:** [Services/EnvConfig.cs](Services/EnvConfig.cs)

**Free Tier Options:**
- Azure OpenAI: Free $5 credit (first 30 days)
- OpenAI API: $5 free trial credits (expires after 3 months)
- Local LLM: Use Ollama (free, self-hosted) — modify `AzureOpenAIService.cs`

**Cost (Paid):**
- gpt-4o-mini: ~$0.00015 per 1K input tokens, $0.0006 per 1K output tokens

---

### **4. Database Repositories (Data Layer)**

All database calls go through repositories. No direct SQL in business logic.

| Repository | Purpose | File |
|---|---|---|
| `DatabaseManager` | Connection pool, auto-migrations, schema creation | [Data/DatabaseManager.cs](Data/DatabaseManager.cs) |
| `UserRepository` | Login, approvals, audit trail, broadcast | [Data/UserRepository.cs](Data/UserRepository.cs) |
| `InternRepository` | Candidate CRUD, email verification | [Data/InternRepository.cs](Data/InternRepository.cs) |
| `StaffRepository` | Manager CRUD, access levels | [Data/StaffRepository.cs](Data/StaffRepository.cs) |
| `DepartmentRepository` | Department CRUD | [Data/DepartmentRepository.cs](Data/DepartmentRepository.cs) |
| `ProjectRepository` | Project CRUD, approval, assignments | [Data/ProjectRepository.cs](Data/ProjectRepository.cs) |
| `ProjectTaskRepository` | Kanban task CRUD | [Data/ProjectTaskRepository.cs](Data/ProjectTaskRepository.cs) |
| `MessageRepository` | Direct messaging, conversations, threads, broadcasts | [Data/MessageRepository.cs](Data/MessageRepository.cs) |

---

## Data Flow Diagram

```
┌─────────────────────────────────────────────────────┐
│     User Interaction (Windows Forms UI)             │
│  LoginForm → MainDashboardForm → Various Dialogs   │
└──────────────────┬──────────────────────────────────┘
                   ↓
┌─────────────────────────────────────────────────────┐
│         Business Logic Services                     │
│  AuthService, AppSession, AzureOpenAIService       │
└──────────────────┬──────────────────────────────────┘
                   ↓
┌─────────────────────────────────────────────────────┐
│      Data Access Layer (Repositories)               │
│  UserRepository, InternRepository,                 │
│  StaffRepository, ProjectRepository, etc.          │
└──────────────────┬──────────────────────────────────┘
                   ↓
┌─────────────────────────────────────────────────────┐
│      PostgreSQL Database Connection                 │
│  Npgsql → DatabaseManager → Connection Pool        │
└──────────────────┬──────────────────────────────────┘
                   ↓
┌─────────────────────────────────────────────────────┐
│    PostgreSQL Server (localhost:5432 or Cloud)      │
│  InternDB database with 7 tables                   │
└─────────────────────────────────────────────────────┘
```

---

## How to Access the System

### **Step 1: Launch the Application**
Double-click `InternManagementSystem.exe` (from your Desktop shortcut or `bin\Debug\`)

### **Step 2: Login**

**Admin User (Default):**
- **Username:** `thabang`
- **Password:** `Connected@2025`

**Create New User:**
1. On login screen, click **"Register as Candidate"** or **"Create Manager Account"**
2. Fill in email and password
3. Verify email via OTP sent to your inbox
4. Wait for admin approval
5. Admin approves in **Approvals** tab
6. User can now login

### **Step 3: Navigate the Dashboard**

**Admin Access:**
- **Dashboard** — Key metrics, charts, meeting readiness, risk alerts
- **Candidates** — Register, approve, assign to projects
- **Managers** — Create accounts, assign access levels
- **Departments** — Create departments, assign supervisors, technology toolbox
- **Reports** — Project tracking, candidate performance, project approval
- **Messages** — Private direct messaging + broadcast messages
- **Approvals** — Registration approval queue
- **Audit Trail** — View all system activity with search and CSV export
- **AI Hub** — 6 AI use cases + live insights
- **DB Schema** — ER Diagram and Star Schema viewer

**Manager Access:**
- **Dashboard** — Performance overview
- **Candidates** — View and manage assigned interns
- **Managers** — View team members
- **Departments** — View departments and technology toolbox
- **Reports** — Project tracking and approval
- **Messages** — Private direct messaging
- **AI Hub** — AI demos and insights

**Candidate Access:**
- **Dashboard** — View system stats and activity (read-only)
- **Candidates** — View own profile only (read-only, no action buttons)
- **Managers** — View managers list (read-only, no action buttons)
- **Messages** — Send and receive private messages with managers/admins
- **My Projects** — Kanban board (Doing / Done task management)
- **AI Hub** — All 6 AI demos and live insights

---

## Database Tables

Automatically created on first run:

```sql
CREATE TABLE "user" (
  id SERIAL PRIMARY KEY,
  username VARCHAR(100) UNIQUE NOT NULL,
  email VARCHAR(150) UNIQUE NOT NULL,
  password_hash VARCHAR(512) NOT NULL,
  role VARCHAR(20) NOT NULL,  -- admin, manager, candidate
  is_approved BOOLEAN DEFAULT false,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  last_login TIMESTAMP
);

CREATE TABLE intern (
  id SERIAL PRIMARY KEY,
  user_id INT UNIQUE REFERENCES "user"(id) ON DELETE CASCADE,
  first_name VARCHAR(100),
  last_name VARCHAR(100),
  phone VARCHAR(20),
  department_id INT REFERENCES department(id),
  supervisor_id INT REFERENCES staff(id),
  start_date DATE,
  end_date DATE,
  status VARCHAR(50),  -- active, completed, on_leave
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE staff (
  id SERIAL PRIMARY KEY,
  user_id INT UNIQUE REFERENCES "user"(id) ON DELETE CASCADE,
  first_name VARCHAR(100),
  last_name VARCHAR(100),
  phone VARCHAR(20),
  department_id INT REFERENCES department(id),
  access_level VARCHAR(20),  -- ReadOnly, WriteModify, ReadExecute, FullControl
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE department (
  id SERIAL PRIMARY KEY,
  name VARCHAR(100) NOT NULL,
  description TEXT,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE project (
  id SERIAL PRIMARY KEY,
  name VARCHAR(200) NOT NULL,
  description TEXT,
  project_type VARCHAR(50),  -- Agile, Waterfall, Scrum
  start_date DATE,
  due_date DATE,
  priority BOOLEAN,  -- true = high priority
  progress INT DEFAULT 0,
  status VARCHAR(50),  -- Active, Completed, Cancelled
  approved_by_staff_id INT REFERENCES staff(id),
  approved_by_user_id INT REFERENCES "user"(id),
  approved_at TIMESTAMP,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE project_task (
  id SERIAL PRIMARY KEY,
  project_id INT REFERENCES project(id) ON DELETE CASCADE,
  intern_id INT REFERENCES intern(id) ON DELETE SET NULL,
  title VARCHAR(200),
  status VARCHAR(20),  -- Doing, Done
  flag_color VARCHAR(20),  -- Red, Yellow, Green
  due_date DATE,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE message (
  id SERIAL PRIMARY KEY,
  sender_user_id INT REFERENCES "user"(id) ON DELETE SET NULL,
  recipient_user_id INT REFERENCES "user"(id) ON DELETE SET NULL,
  subject VARCHAR(200),
  body TEXT,
  is_read BOOLEAN DEFAULT false,
  parent_id INT REFERENCES message(id),
  recipient_type VARCHAR(20),  -- '' = direct, 'Broadcast', 'Project'
  priority_level VARCHAR(20),
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

---

## Default Credentials

| Role | Username | Password |
|---|---|---|
| Admin | `thabang` | `Connected@2025` |

> Admin credentials are never shown on the login screen.

---

## Database Schemas

### ER Diagram (Relational)
Navigate to **DB Schema → ER Diagram** to view all tables and their FK relationships.

### Star Schema (OLAP / Data Warehouse)
Navigate to **DB Schema → Star Schema** to view the analytical model:

```
             dim_intern
                 │ 1:M
   dim_date ───► fact_projects ◄─── dim_department
                 │
           ┌─────┴──────┐
      dim_staff     dim_project_status
```

Fact table measures: `progress`, `task_count`, `tasks_completed`.

---

## Security Model

| Concern | Implementation |
|---|---|
| Password storage | PBKDF2 + SHA-512, 100k iterations, per-user salt |
| SQL injection | Parameterised queries throughout (Npgsql) |
| API key storage | `.env` file (excluded from git); never in source code |
| Role enforcement | Server-side (repository layer) + client-side (button visibility) |
| Access levels | ReadOnly / WriteModify / ReadExecute / FullControl per user |
| Candidate restrictions | All action buttons hidden; read-only view of Candidates and Managers panels |
| Approval workflow | Two-step: email OTP → admin approval before account activation |
| Private messaging | SQL filters ensure users only see their own conversations |

---

## Troubleshooting

| Issue | Resolution |
|---|---|
| Build fails — file locked | Close/kill `InternManagementSystem.exe`, then rebuild |
| PostgreSQL connection refused | Check `App.config` connection string; ensure PostgreSQL service is running |
| Azure OpenAI "not configured" | Verify `.env` exists in `bin\Debug\`; check API key and endpoint |
| Chatbot icon not showing | Ensure `FloatingChatbotForm.cs` is in the `.csproj` `<Compile>` list |
| Multiple chatbot icons | Fixed — singleton pattern ensures only one instance per app session |
| Newtonsoft.Json missing | Run `MSBuild /t:Restore` to fetch NuGet packages |
| AI Hub top cards cut off | Fixed — WinForms docking order corrected (Fill added before Top) |

---

## Roadmap

- [ ] ASP.NET Core Web API backend with SignalR for true real-time push notifications
- [ ] Azure Active Directory (Entra ID) SSO integration
- [ ] Power BI embedded analytics
- [ ] MAUI mobile companion app
- [ ] AI-generated weekly PDF performance reports
- [ ] Multilingual support (Zulu, Xhosa, Afrikaans, Sotho)

---

## Innovation Vision

> *"We hire top performers, innovate every day, and leverage the best of GenAI to transform how organisations discover, develop, and retain talent — from Polokwane to Cape Town, and beyond."*

The AI Innovation Hub in this system demonstrates how organisations can:
1. Use GenAI to eliminate hiring bias through skills-based matching
2. Keep teams current with daily AI briefs
3. Predict performance risks before they escalate
4. Market opportunities to the right candidates automatically
5. Scale talent programmes globally with AI-assisted reach

---

**Licence:** Internal use — Gijima ICT · &copy; 2026 Thabang Maleka. All rights reserved.
