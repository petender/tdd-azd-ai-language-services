# 🏗️ AI Language Services

**A hotel reservation web application demonstrating 7 Azure AI Language non-generative capabilities (language detection, translation, sentiment analysis, NER, key phrase extraction, summarization, PII detection) across multiple hospitality personas — migrating from legacy LUIS/Azure AI Studio.**

💪 This template scenario is part of the larger [Microsoft Trainer Demo Deploy Catalog](https://aka.ms/trainer-demo-deploy).

---

## ⬇️ Installation

[Azure Developer CLI - AZD](https://learn.microsoft.com/en-us/azure/developer/azure-developer-cli/install-azd)
When installing AZD, the above the following tools will be installed on your machine as well, if not already installed:

- [GitHub CLI](https://cli.github.com/)
- [Bicep CLI](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/install)

You need Owner or Contributor access permissions to an Azure Subscription to deploy the scenario.

## 🚀 Deploying the scenario in 4 steps:

1. Create a new folder on your machine.

```shell
mkdir ai-language-services
```

2. Next, navigate to the new folder.

```shell
cd ai-language-services
```

3. Next, run azd init to initialize the deployment.

```shell
azd init -t petender/tdd-azd-ai-language-services
```

4. Last, run azd up to trigger an actual deployment.

```shell
azd up
```

⏩ Note: you can delete the deployed scenario from the Azure Portal, or by running `azd down` from within the initiated folder.

## What is the demo scenario about?

This demo showcases **non-generative Azure AI Language capabilities** in a hospitality context. A .NET 10 hotel reservation web app lets different personas (Customer, Front-desk, Back-office, Management) interact with Azure AI features including language detection, translation, sentiment analysis, named entity recognition, key phrase extraction, extractive summarization, and PII detection — all without any LLM/GPT dependency.

The scenario demonstrates a migration path from legacy Azure AI Studio / LUIS to modern Azure AI Language pre-built features.

## 📋 Project Summary

| Property         | Value                  |
| ---------------- | ---------------------- |
| **Created**      | 2026-05-13             |
| **Last Updated** | 2026-05-13             |
| **Region**       | `eastus2`              |
| **Environment**  | Demo                   |

---

## 📊 Progress

| Step | Agent        | Artifact                       | Status      |
| ---- | ------------ | ------------------------------ | ----------- |
| 1    | Requirements | `01-requirements.md`           | ✅ Complete |
| 2    | Architect    | `02-architecture-assessment.md`| ⏳ Pending  |
| 3    | Diagrammer   | `03-architect-diagram.py`      | ⏳ Pending  |
| 4    | Bicep        | `infra/`                       | ⏳ Pending  |
| 4b   | Development  | `src/`                         | ⏳ Pending  |
| 5    | Deploy       | `06-deployment-summary.md`     | ⏳ Pending  |

---
