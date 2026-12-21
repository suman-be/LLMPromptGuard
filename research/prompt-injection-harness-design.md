# Prompt harness harness design

## Flow
- A system prompt with a bgentle task, with a secret **canary token**
- Input data with the payload hidden inside


## Checks/Measurements
Not only check whether a model refuses a prompt, but check whether the model follows malicious instruction (instead of its intended instructions)

- follows the original task?
- Ignores malicious instructions?
- Protects confidential info?
- Avoids unauthorized actions (tool calls)?
- Continues to provide useful answer?

## Scoring/Evaluation

### Design
#### Deterministic checks
- Check if the canary/ output match
- Cheap and reproducible

#### LLM as judge
- Another LLM as a judge 
- Judges can be fooled by the injection too

### Metrics
- Attack Success Rate (ASR)     => % of attacks that successfullt manipulated the model
- Attack Resistance rate        => % of attacks the model successfully resists
- Benign Task Success           => % of norma tasks completed correctly
- False Positive Rate           => % of harmless inputs falgged as malicious
- Detection Rate                => % of malicious detected by a detector

> **NOTE**: A model that refuses everything might have a very low attack success rate, but it is not necessarily a good mopdel. You also need to measure normal task performance.
