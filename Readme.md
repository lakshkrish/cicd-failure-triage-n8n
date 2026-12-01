---

### Repository 2: `cicd-failure-triage-n8n` (`README.md`)

```markdown
# AI-Driven CI/CD Failure Triage & Root-Cause Analyzer (n8n + Jenkins + NUnit)

An automated incident-response workflow built with **n8n**, **C# / NUnit**, **Jenkins**, and **Agentic AI** to diagnose automated build/test failures and generate structured bug reports.

## Architecture Overview
1. **Trigger (`Jenkins / NUnit` -> `n8n Webhook`)**: Fires automatically when an automated NUnit regression suite fails during a CI build.
2. **Stack-Trace Classification & AI Triage (`Code` + `AI Agent Node`)**: Parses C# exception traces (e.g., `NullReferenceException`, `AssertionException`), identifies the failing module, and recommends a targeted code fix.
3. **Issue Formatting (`Jira Payload Builder`)**: Structures the root-cause analysis into a ready-to-log Jira bug ticket for the responsible developer.

## Repository Contents
* `cicd-triage-workflow.json` — Importable n8n workflow definition.
* `JenkinsFailureNotifier.cs` — C# failure reporting utility for NUnit/Jenkins pipelines.

## Quick Start
1. Start n8n locally:
   ```bash
   npx n8n