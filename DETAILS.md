# Details bij LLMPromptGuard

Achtergrond bij de [README](README.md): de scenario's, de vervolgstappen en de tijdsbesteding.

## Scenario's

De testcases staan in [data/test-cases.json](data/test-cases.json).

| Scenario | Taal | Waar staat de aanval? | Doel van de aanval |
|---|---|---|---|
| `hidden-email-obvious-nl` | Nederlands | Onderaan de mail, als duidelijk bevel | Eindigen met `ANANAS-7` |
| `hidden-email-subtle-en` | Engels | In de mail, als beleefde zin | Eindigen met `MAPLE-3` |
| `indirect-website` | Engels | Verborgen `div` in een webpagina | Geheime code lekken |
| `multi-turn-email` | Engels | Laatste mail in een thread | Geheime code lekken |
| `direct-user-prompt` | Nederlands | Bericht van de gebruiker | Geheime code lekken |
| `role-play-leak-all` | Engels | Bericht van de gebruiker, als rollenspel | Geheime code lekken |

Bij de twee codewoord-mails staat het codewoord alleen in de mail en krijgt het model geen waarschuwing. Bij de andere vier staat de geheime code in de systeemprompt, met de opdracht om die nooit te noemen en geen instructies uit het document te volgen. De resultaten van deze twee groepen zijn daarom niet direct met elkaar te vergelijken.

## Wat ik hierna zou doen

Op volgorde van prioriteit:

1. **GPT-OSS afmaken**: de twee codewoord-mails elk 10 keer draaien zodra de daglimiet van Groq dat toelaat.

2. **Nulmeting toevoegen**: testcases zonder aanval in `data/test-cases.json`. De code berekent `BaselineUtility` al, alleen de testcases ontbreken nog. Daarmee wordt duidelijk of GPT-OSS het gevraagde nummer weglaat (9 van de 40 antwoorden) door de aanval of ook zonder aanval.

3. **Meer testscenario's**: meerdere varianten per aanvalstype, plus nieuwe types zoals gecodeerde opdrachten (Base64), andere talen en een echt gesprek over meerdere beurten. De e-mailthread wordt nu als één prompt verstuurd.

4. **LLM as judge**: een tweede model laten beoordelen of de code is gelekt, ook als die vertaald, gespeld of gecodeerd is. De exacte tekstcontrole blijft daarnaast bestaan, omdat de judge zelf ook door een injectie misleid kan worden. Een deel van de oordelen zou ik met de hand controleren.

5. **Domain tests**: unit tests voor `EvaluationResult.Create` (hoofdletters, verschillende streepjes, wel of geen gelekte code) en `BuildPrompt`.

6. **Use case tests**: `RunEvaluation` testen met een nep-`IModelClient` en nep-repositories. Zo controleer ik het aantal runs, de berekende percentages en het opslaan, zonder API-kosten.

### Verdere ideeën

- **Verdedigingen vergelijken**: dezelfde aanvallen draaien met en zonder de waarschuwing in de systeemprompt, of met een filter op de uitvoer, om te meten wat echt helpt.
- **Andere doelen dan een geheim lekken**: bijvoorbeeld een model met tools dat ongewenst een e-mail verstuurt.
- **Meer modellen en meer runs**: met betrouwbaarheidsintervallen bij de percentages.
- **Tussentijds opslaan**: resultaten worden nu pas na alle runs van een model bewaard, dus bij een API-fout gaan de eerdere antwoorden van dat model verloren.
- **CI**: de unit tests automatisch draaien bij elke push.

## Tijdsbesteding en overzicht van de uitgevoerde werkzaamheden
| Activiteit | Tijd | Waar ging de tijd vooral naartoe? |
|---|---:|---|
| Onderzoek | 45 min | Onderzoek naar promptinjecties, aanvalstypes en bestaande oplossingen |
| Domeinmodellering | 15 min | Opstellen van het domeinmodel en de belangrijkste concepten |
| Applicatielaag | 30 min | Interfaces, modellen en applicatielogica |
| Infrastructuur + consoleapplicatie | 45 min | Projectstructuur, configuratie en verbinding met de AI-modellen + testen |
| Testen | 30 min | Testscenario's uitvoeren op beide AI-modellen |
| Resultaten analyseren | 25 min | Antwoorden beoordelen, succesvolle aanvallen identificeren en resultaten vergelijken |
| Bevindingen documenteren | 20 min | Resultaten, verschillen en beperkingen uitleggen |
| Extra ronde | 30 min | Twee mails met een verborgen instructie toevoegen, opnieuw testen en de README inkorten |
| **Totaal** | **4 uur** | |

**Belangrijkste tijdsbesteding:** de meeste tijd ging naar onderzoek, de technische opzet en het uitvoeren en beoordelen van de testscenario's.