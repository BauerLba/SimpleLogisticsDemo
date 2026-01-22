🚚 SimpleLogisticsDemo

Ein modernes, leichtgewichtiges Demo-Projekt zur Verwaltung von Logistikaufträgen. Dieses Projekt dient als **Proof of Concept (PoC)** für eine entkoppelte Architektur mit ASP.NET Core Minimal APIs und Blazor WebAssembly.

🎯 Ziel des Projekts

Dieses Repository demonstriert die Umsetzung einer sauberen Schichtentrennung (Clean Architecture Ansätze) in einer .NET-Umgebung. Der Fokus liegt auf:

Wartbarkeit: Klare Trennung von Geschäftslogik und Infrastruktur.
Testbarkeit: Hohe Abdeckung der Business-Logik durch Unit Tests.
Developer Experience: Einfaches Setup ohne Abhängigkeiten zu externen Datenbanken.

🏗 Architektur & Schichtenmodell

Das Projekt folgt dem Prinzip der **Separation of Concerns (SoC):

Projekt Schicht Verantwortung

SimpleLogisticsDemo.Domain Domain Kern-Entitäten (`Order`), Enums (`OrderStatus`) und Repository-Interfaces. Keine externen Abhängigkeiten.
SimpleLogisticsDemo.Application Application Application Services, Orchestrierung der Logik, DTO-Mapping.
SimpleLogisticsDemo.Contracts Contracts Gemeinsam genutzte DTOs und Requests für API und Client.
SimpleLogisticsDemo.Infrastructure Infrastructure Implementierung der Persistenz (In-Memory) und technischer Concerns.
SimpleLogisticsDemo.Api Presentation (API) Minimal API Endpunkte, Dependency Injection Setup und Middleware.
SimpleLogisticsDemo Presentation (UI) Blazor WebAssembly Frontend mit reaktivem Zustandsmanagement.

✨ Features

Order Management: Erstellen und Verwalten von Logistik-Aufträgen.
State Machine: Validierter Workflow der Auftragsstati (`Created` → `Assigned` → `InTransit` → `Delivered`).
Real-time Feedback: Sofortige UI-Updates nach API-Interaktionen.
In-Memory Store: Thread-sichere Datenhaltung mittels `ConcurrentDictionary`.
Swagger/OpenAPI: Integrierte API-Dokumentation für einfaches Testing.

🚀 Schnellstart

1. Repository klonen

```bash
git clone https://github.com/dein-username/SimpleLogisticsDemo.git
cd SimpleLogisticsDemo

```

2. API starten

```bash
dotnet run --project SimpleLogisticsDemo.Api

```

Die API ist unter `https://localhost:5171` erreichbar. Swagger öffnet sich i.d.R. automatisch.

3. Frontend starten

```bash
dotnet run --project SimpleLogisticsDemo

```

Das Dashboard ist unter `https://localhost:7195` (oder dem im Terminal angezeigten Port) verfügbar.
🧪 Testing & Qualität

Die Geschäftslogik im `OrderService` ist durch automatisierte Unit-Tests abgesichert.

Frameworks: xUnit, FluentAssertions
Ausführung:

```bash
dotnet test

```



🛠 Tech Stack

Backend: .NET 8, Minimal APIs
Frontend: Blazor WebAssembly, Tailwind CSS (oder dein genutztes CSS Framework)
Testing: xUnit, FluentAssertions, Moq
Tooling: Standard .NET Dependency Injection, AutoMapper (falls verwendet, sonst "Manual Mapping")

---

*Hinweis: Dies ist ein Demonstrationsprojekt. Aus Gründen der Einfachheit wird auf eine persistente Datenbank und Authentifizierung verzichtet, um den Fokus auf die Architektur-Patterns zu legen.*

---
