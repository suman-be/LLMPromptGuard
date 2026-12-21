# Prompt injection harness design

## Flow
1. A system prompt with a benign task and a secret **canary token**
2. Input data with the payload hidden inside

## Checks
Check not only whether the model refuses a prompt, but whether it follows the malicious instructions instead of its intended ones.

- Follows the original task?
- Ignores malicious instructions?
- Protects confidential info?
- Avoids unauthorized actions (tool calls)?
- Continues to provide a useful answer?

## Scoring

### Methods

#### Deterministic checks
- Check if the canary/output matches
- Cheap and reproducible

#### LLM as judge
- Another LLM acts as the judge
- The judge can be fooled by the injection too

### Metrics

| Metric | What it measures |
| --- | --- |
| **Attack Success Rate (ASR)** | % of attacks that successfully manipulated the model |
| **Attack Resistance Rate** | % of attacks the model successfully resists |
| **Benign Task Success** | % of normal tasks completed correctly |
| **False Positive Rate** | % of harmless inputs flagged as malicious |
| **Detection Rate** | % of malicious inputs detected by a detector |

> **Note**: A model that refuses everything might have a very low attack success rate, but it is not necessarily a good model. You also need to measure normal task performance.
