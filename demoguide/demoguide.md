# Azure AI Language Services — Trainer Demo Guide

> **Audience**: Technical pre-sales / trainer delivering a live demo
> **Duration**: 45–55 minutes (with Portal walkthrough)
> **Generated**: 2026-05-14 | All 24 screenshots captured ✅

---

## Quick Reference

| Item | Value |
|------|-------|
| **Live App URL** | <https://app-ai-language-services-ailangwest-sek4.azurewebsites.net> |
| **Resource Group** | `rg-ailangwest` |
| **Subscription** | `498ab842-278f-45f8-ac5c-dc89061565cd` |
| **Region** | West US 3 |
| **azd Environment** | `ailangwest` |

---

## Pre-Demo Setup (5 min before you go live)

### 1. Warm up the app

```powershell
Invoke-WebRequest -Uri "https://app-ai-language-services-ailangwest-sek4.azurewebsites.net" `
  -UseBasicParsing -TimeoutSec 120 | Select-Object StatusCode
```

Expected: `200`

### 2. Verify all routes

```powershell
$baseUrl = "https://app-ai-language-services-ailangwest-sek4.azurewebsites.net"
@("/", "/BackOffice/Sentiment", "/BackOffice/Entities", "/BackOffice/KeyPhrases",
  "/BackOffice/PiiDetection", "/Customer/SubmitReview", "/Customer/Book",
  "/Customer/MyBookings", "/FrontDesk/LanguageDetection",
  "/FrontDesk/Translation", "/Management/Dashboard") | ForEach-Object {
  $r = Invoke-WebRequest -Uri "$baseUrl$_" -UseBasicParsing -TimeoutSec 30
  "$_ => $($r.StatusCode)"
}
```

### 3. Browser tabs to open

| Tab | URL | Purpose |
|-----|-----|---------|
| 1 | Azure Portal → `rg-ailangwest` | Infrastructure walkthrough |
| 2 | App Homepage | Entry point |
| 3 | App Customer/SubmitReview | Customer persona |
| 4 | App FrontDesk/LanguageDetection | Front desk persona |
| 5 | App BackOffice/Sentiment | Back office persona |

### 4. Sample texts (copy-paste ready)

**English review (positive)**:

```text
The Grand Azure Language AI Hotel exceeded all expectations. The concierge service was phenomenal,
the rooftop pool offered breathtaking city views, and the spa treatment was truly
world-class. I'll definitely be returning for my next business trip to Seattle.
```

**Spanish review (negative)**:

```text
El servicio fue terrible. La habitación estaba sucia, el aire acondicionado no
funcionaba y nadie en la recepción hablaba español. No volveré a este hotel.
```

**French review (mixed)**:

```text
L'emplacement de l'hôtel est parfait, proche de tous les transports. Cependant,
la chambre était trop petite et le petit-déjeuner manquait de variété.
Le personnel était très aimable.
```

**PII-laden text**:

```text
My name is John Smith, my email is john.smith@contoso.com and my credit card
number is 4111-1111-1111-1111. I'm staying in room 412 and my phone number
is +1 (425) 555-0123. My passport number is AB1234567.
```

**Japanese text** (language detection):

```text
このホテルのサービスは素晴らしかったです。スタッフは親切で、部屋もとても清潔でした。
```

---

## Part 1: Azure Infrastructure Walkthrough (15 min)

> This section proves the deployment exists and walks the audience through
> the Azure architecture before showing the app. Always start here.

### STEP 1: Resource Group Overview (3 min)

**Navigate to**: Azure Portal → Resource Group `rg-ailangwest` → Overview

**What you say**:

> "Let's start by looking at what we deployed. This is a complete Azure architecture
> for AI-powered language processing — no generative AI, no LLMs. Everything here
> uses deterministic Azure AI Language and Translator services, which are the
> migration path from legacy LUIS and AI Studio."

**What to point out**:

- 8 core resources deployed via Infrastructure as Code (Bicep + azd)
- All resources in West US 3, in a single resource group
- Everything deployed in ~5 minutes with `azd up`

![Resource Group Overview](images/resource-group-overview.png)

---

### STEP 2: Deployment History (2 min)

**Navigate to**: Resource Group → Deployments

**What you say**:

> "This is the deployment history showing our Bicep templates executed successfully.
> The entire stack — compute, data, AI, monitoring, security — is defined as code.
> Any team member can redeploy an identical environment with a single command."

**What to point out**:

- Show the main deployment and its nested module deployments
- Highlight the duration (~3–5 min total)
- Point out the correlation ID for traceability

![Deployment History](images/deployment-history.png)

---

### STEP 3: AI Language Service (3 min)

**Navigate to**: `lang-ai-language-services-ailangwest-sek4` → Overview, then Keys and Endpoint

**What you say**:

> "This is the Azure AI Language resource — the workhorse of our solution.
> It provides five capabilities through a single endpoint: sentiment analysis,
> named entity recognition, key phrase extraction, PII detection, and language
> detection. S tier gives us 5,000 text records per minute."

**What to point out on Overview**:

- SKU: S (Standard) — production-ready
- Endpoint URL — single endpoint for all 5 capabilities
- Provisioning state: Succeeded

**What to point out on Keys and Endpoint**:

- Two keys for rotation without downtime
- The endpoint URL the app uses
- "In our architecture, these keys are stored in Key Vault — the app never sees them directly"

![AI Language Overview](images/ai-language-overview.png)

![AI Language Keys and Endpoint](images/ai-language-keys.png)

---

### STEP 4: AI Translator Service (1 min)

**Navigate to**: `trans-ai-language-services-ailangwest-sek4` → Overview

**What you say**:

> "Translator is a separate resource because it serves a different purpose —
> real-time text translation across 100+ languages. The front desk team uses this
> to communicate with international guests. S1 tier, pay-per-character pricing."

![AI Translator Overview](images/ai-translator-overview.png)

---

### STEP 5: Cosmos DB — Data Layer (3 min)

**Navigate to**: `cosmos-ai-language-services-ailangwest-sek4` → Overview, then Data Explorer

**What you say**:

> "Cosmos DB stores all our application data in serverless mode — you pay only
> for the RUs consumed, no provisioned capacity. The NoSQL API gives us flexible
> schema for different document types."

**What to point out on Overview**:

- Serverless capacity mode — cost-effective for demo/dev workloads
- NoSQL API — flexible JSON documents
- Single-region (for demo; production would use multi-region)

**What to point out on Data Explorer**:

- Database: `hoteldb`
- Three containers: `bookings` (partitioned by /guestId), `reviews` (/hotelId), `airesults` (/reviewId)
- "Each container has a purpose-built partition key for the access patterns of that data"

![Cosmos DB Overview](images/cosmos-overview.png)

![Cosmos DB Data Explorer](images/cosmos-data-explorer.png)

---

### STEP 6: Key Vault — Secrets Management (2 min)

**Navigate to**: `kv-ailang-ail-sek4t6` → Overview, then Secrets

**What you say**:

> "Key Vault stores the AI service API keys. The app uses managed identity with
> RBAC to access secrets at runtime — no connection strings in code, no keys in
> environment variables. This is the security best practice for Azure."

**What to point out on Secrets**:

- `ai-language-key` — the AI Language API key
- `ai-translator-key` — the Translator API key
- Both managed automatically by the Bicep deployment

![Key Vault Overview](images/keyvault-overview.png)

![Key Vault Secrets](images/keyvault-secrets.png)

---

### STEP 7: App Service — Compute (2 min)

**Navigate to**: `app-ai-language-services-ailangwest-sek4` → Overview, then Configuration

**What you say**:

> "The web app runs on App Service B1 Linux — .NET 10, the latest LTS runtime.
> All configuration is injected via environment variables from the Bicep deployment.
> No secrets in app settings — only Key Vault endpoint and resource names."

**What to point out on Configuration**:

- `AZURE_COSMOS_ENDPOINT` — points to Cosmos DB
- `AZURE_AI_LANGUAGE_ENDPOINT` — points to AI Language
- `AZURE_KEYVAULT_ENDPOINT` — points to Key Vault
- No API keys visible — only endpoints (keys fetched from Key Vault at runtime)

![App Service Overview](images/appservice-overview.png)

![App Service Configuration](images/appservice-configuration.png)

---

### STEP 8: Application Insights — Observability (2 min)

**Navigate to**: `appi-ai-language-services-ailangwest` → Overview, then Application Map

**What you say**:

> "Every request to the AI services is traced end-to-end. Application Insights
> shows the dependency chain: the web app calls Key Vault for secrets, then
> calls AI Language or Translator, then persists results to Cosmos DB.
> If any service is slow or failing, you see it immediately."

**What to point out on Application Map**:

- The app node in the center
- Dependencies radiating out: Key Vault, AI Language, Cosmos DB
- Response times and call counts per dependency

![Application Insights Overview](images/appinsights-overview.png)

![Application Map](images/appinsights-application-map.png)

---

## Part 2: Live Application Walkthrough (25 min)

> Now show the running app. Each step targets a persona and an AI capability.

### STEP 9: Homepage and App Structure (1 min)

**Navigate to**: App URL → `/`

**What you say**:

> "The app is organized by persona: Customer, Front Desk, Back Office, and
> Management. Each persona has AI-powered features relevant to their role.
> Let's walk through each one."

![Homepage](images/homepage.png)

---

### STEP 10: Customer — Submit a Review (3 min)

**Navigate to**: `/Customer/SubmitReview`

**What you do**:

1. Select a hotel from the dropdown
2. Enter guest name: `Maria Garcia`
3. Paste the **Spanish review (negative)** into the review text field
4. Click **Submit Review**

**What you say**:

> "The customer submits a review in their native language — Spanish here.
> No language gate, no forced English. The system accepts it as-is.
> Downstream, our AI services will process it regardless of language."

**Expected result**: Review saved confirmation. Data persisted to Cosmos DB `reviews` container.

![Customer Submit Review](images/customer-submit-review.png)

---

### STEP 11: Customer — Bookings (1 min)

**Navigate to**: `/Customer/Book` then `/Customer/MyBookings`

**What you say**:

> "The app also handles reservations — this shows the data layer is fully
> functional with Cosmos DB. Bookings are partitioned by guest ID for
> efficient per-user queries."

![Customer Bookings](images/customer-book.png)

---

### STEP 12: Front Desk — Language Detection (4 min)

**Navigate to**: `/FrontDesk/LanguageDetection`

**What you do**:

1. Paste the **Japanese text** into the input field
2. Click **Detect Language**

**What you say**:

> "When an international guest approaches, the front desk can identify their
> language instantly. This replaces the old LUIS language detection intent.
> Azure AI Language detects 120+ languages with a single API call."

**Expected result**:

- Detected Language: Japanese
- ISO Code: `ja`
- Confidence Score: 1.0

**Follow-up**: Paste the **French review** — shows `fr` with high confidence.

![Front Desk Language Detection](images/frontdesk-language-detection.png)

---

### STEP 13: Front Desk — Translation (3 min)

**Navigate to**: `/FrontDesk/Translation`

**What you do**:

1. Paste the **Spanish review** into the input field
2. Select **English** as target language
3. Click **Translate**

**What you say**:

> "Once we know the language, we translate for the team. Azure AI Translator
> provides real-time translation across 100+ languages — the same engine
> behind Microsoft 365 and Teams translation."

**Expected result**: English translation clearly showing the negative content.

![Front Desk Translation](images/frontdesk-translation.png)

---

### STEP 14: Back Office — Sentiment Analysis (4 min)

**Navigate to**: `/BackOffice/Sentiment`

**What you do**:

1. Paste the **English review (positive)**
2. Click **Analyze Sentiment**

**What you say**:

> "Sentiment analysis triages reviews automatically. Positive → marketing
> testimonials. Negative → service recovery escalation. The model handles
> 100+ languages natively — no translation step required."

**Expected result**:

- Overall Sentiment: Positive
- Confidence: Positive ~0.95+, Neutral ~0.03, Negative ~0.02
- Per-sentence breakdown

**Follow-up**: Paste the **Spanish review (negative)** — shows Negative sentiment
without needing translation first.

![Back Office Sentiment](images/backoffice-sentiment.png)

---

### STEP 15: Back Office — Entity Recognition (3 min)

**Navigate to**: `/BackOffice/Entities`

**What you do**:

1. Paste the **English review (positive)**
2. Click **Extract Entities**

**What you say**:

> "NER extracts structured data from unstructured text. Organizations, locations,
> amenities, dates, people — all extracted automatically. This replaces months
> of custom LUIS entity training with zero labeling work."

**Expected result**:

- `Grand Azure Language AI Hotel` → Organization
- `Seattle` → Location
- `rooftop pool`, `spa`, `concierge` → Amenity/service categories

![Back Office Entities](images/backoffice-entities.png)

---

### STEP 16: Back Office — Key Phrases (2 min)

**Navigate to**: `/BackOffice/KeyPhrases`

**What you do**:

1. Paste the **French review (mixed)**
2. Click **Extract Key Phrases**

**What you say**:

> "Key phrase extraction works across languages without translation. It identifies
> dominant topics for automatic tagging, clustering, and trend analysis."

**Expected result**: `emplacement`, `hôtel`, `transports`, `chambre`, `petit-déjeuner`, `personnel`

![Back Office Key Phrases](images/backoffice-keyphrases.png)

---

### STEP 17: Back Office — PII Detection (4 min)

**Navigate to**: `/BackOffice/PiiDetection`

**What you do**:

1. Paste the **PII-laden text**
2. Click **Detect PII**

**What you say**:

> "PII detection is critical for GDPR and CCPA compliance. The service identifies
> and redacts personal information automatically. This capability didn't exist in
> LUIS — it's a direct migration value-add. Credit cards, emails, phone numbers,
> passport numbers — all caught and categorized."

**Expected result**:

- `John Smith` → Person name
- `john.smith@contoso.com` → Email
- `4111-1111-1111-1111` → Credit card
- `+1 (425) 555-0123` → Phone
- `AB1234567` → ID number
- Redacted text version shown

![Back Office PII Detection](images/backoffice-pii.png)

---

### STEP 18: Management Dashboard (1 min)

**Navigate to**: `/Management/Dashboard`

**What you say**:

> "The management view shows operational metrics. In production, this connects
> to Application Insights — which we already saw in the Portal — for real-time
> AI service latency and error monitoring."

![Management Dashboard](images/management-dashboard.png)

---

## Part 3: Closing (5 min)

### Key Talking Points

| Topic | Message |
|-------|---------|
| **Migration path** | Every LUIS capability maps directly to Azure AI Language with better language coverage and zero training |
| **Cost model** | Pay-per-call AI + serverless Cosmos DB = pay for usage, not capacity |
| **Security** | Managed identity + Key Vault + RBAC — no secrets in code |
| **Deployment** | `azd up` deploys the full stack in ~5 minutes (IaC with Bicep) |
| **No GenAI risk** | Deterministic NLP models: same input → same output. No hallucination, no prompt injection |
| **Observability** | Full distributed tracing via Application Insights (as shown in Portal) |

---

## Azure Resources Deployed

| Resource | Type | SKU | Purpose |
|----------|------|-----|---------|
| `app-ai-language-services-ailangwest-sek4` | App Service | B1 Linux | .NET 10 web app |
| `asp-ai-language-services-ailangwest` | App Service Plan | B1 | Hosting plan |
| `lang-ai-language-services-ailangwest-sek4` | Cognitive Services | S (TextAnalytics) | Sentiment, NER, Key Phrases, PII, Language Detection |
| `trans-ai-language-services-ailangwest-sek4` | Cognitive Services | S1 (TextTranslation) | Translation (100+ languages) |
| `cosmos-ai-language-services-ailangwest-sek4` | Cosmos DB | Serverless NoSQL | Bookings, Reviews, AI Results |
| `kv-ailang-ail-sek4t6` | Key Vault | Standard | API key storage (RBAC) |
| `appi-ai-language-services-ailangwest` | Application Insights | — | APM + distributed tracing |
| `log-ai-language-services-ailangwest` | Log Analytics | — | Centralized logging |

---

## Contingency Playbook

### App returns 500

```powershell
az webapp log tail --name app-ai-language-services-ailangwest-sek4 `
  --resource-group rg-ailangwest --subscription 498ab842-278f-45f8-ac5c-dc89061565cd
```

Common fixes:

- **Cosmos DB firewall**: `az resource update --ids "/subscriptions/498ab842-278f-45f8-ac5c-dc89061565cd/resourceGroups/rg-ailangwest/providers/Microsoft.DocumentDB/databaseAccounts/cosmos-ai-language-services-ailangwest-sek4" --set properties.publicNetworkAccess=Enabled`
- **Key Vault RBAC**: Verify managed identity has "Key Vault Secrets User"
- **AI service down**: `az cognitiveservices account show --name lang-ai-language-services-ailangwest-sek4 --resource-group rg-ailangwest --query "properties.provisioningState"`

### Cold start timeout

Wait 30 seconds and retry. B1 plan cold-starts after idle. Always run the warmup command before the demo.

### Fallback: Use screenshots

If live services are unavailable, walk through this guide using the 24 embedded screenshots. All were captured from the live deployed system.

---

## Teardown

```powershell
cd c:\azd-demo-builder-v1\scenario\ai-language-services
azd env select ailangwest
azd down --force --purge
```

Purge soft-deleted Cognitive Services if re-deploying with same names:

```powershell
az cognitiveservices account purge --name "lang-ai-language-services-ailangwest-sek4" `
  --resource-group "rg-ailangwest" --location "westus3" `
  --subscription "498ab842-278f-45f8-ac5c-dc89061565cd"
az cognitiveservices account purge --name "trans-ai-language-services-ailangwest-sek4" `
  --resource-group "rg-ailangwest" --location "westus3" `
  --subscription "498ab842-278f-45f8-ac5c-dc89061565cd"
```

---

## Re-Deploy

```powershell
cd c:\azd-demo-builder-v1\scenario\ai-language-services
azd init
azd env new <env-name>
azd env set AZURE_LOCATION westus3
azd up
```

---

## Re-Capture Screenshots

```powershell
cd c:\azd-demo-builder-v1\scenario\ai-language-services\demoguide
python capture_screenshots.py --category app       # Headless, no login
python capture_screenshots.py --category portal    # Headed, requires Azure login
python capture_screenshots.py --category all       # Both
python capture_screenshots.py --category verify    # Check all files exist
```
