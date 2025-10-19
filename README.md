# GoRest RestSharp API Test Framework 🧪

A .NET 8 API testing framework for GoRest public APIs using **RestSharp**, **NUnit**, and **Allure reporting**.  
Supports JSON schema validation, positive/negative tests, and automated test reporting.

---

## ⚙️ Features

- API requests via **RestSharp** (async GET/POST)
- **NUnit 4** test framework with `[TestFixture]` structure
- JSON schema validation using **NJsonSchema**
- Automatic **Allure reporting** for test results
- Centralized base class for setup and auth token management
- Supports positive and negative API test cases
- Environment-agnostic configuration via `appsettings.json`

---

## 🏗️ Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET 8 |
| Testing | NUnit 4 |
| HTTP Client | RestSharp 112.x |
| JSON Schema Validation | NJsonSchema |
| Reporting | Allure NUnit |

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/gorest-restsharp-framework.git
cd gorest-restsharp-framework
