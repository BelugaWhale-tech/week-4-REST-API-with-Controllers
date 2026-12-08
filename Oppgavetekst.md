## Lag ditt eget REST API med Controllers ##
 

## Del 1 – Modell og prosjektstruktur 
Opprett en mappe: Model/.

Definer en datamodell (domeneobjekt) med meningsfulle felter/egenskaper (navn, id, status, tidspunkt, osv.).

Valgfritt: Planlegg hvordan data skal lagres. Start enkelt (in-memory), men tenk på en senere overgang til SQL (tabellnavn, kolonner, nøkler).

## Del 2 – Controller og endepunkter
Lag en Controller som eksponerer modellen deres:

GET-endepunkt
Henter data (én ressurs eller en liste). Tenk på filtrering, paginering og sortering – spesielt nyttig hvis antallet objekter kan bli stort.

POST-endepunkt
Oppretter en ny ressurs. Husk validering av input og tydelige feilmeldinger. Returner passende HTTP-status (f.eks. Created) og en nyttig respons (som peker til den nye ressursen).

Husk Asynkron kode kontra blokkerende kode:

Endepunkter bør være asynkrone og ikke blokkere.

I/O (fil/DB/nett-kall senere) skal ikke bruke synkrone kall i asynkrone metoder.

Tenk på Task-baserte metodesign, og hvordan asynkronitet forplanter seg oppover i kallstakken.

## Valgfritt – SQL-støtte (anbefalt for viderekomne)
Koble API-et til en SQL-database.

Velg et lett rammeverk for datatilgang (for eksempel ORM eller micro-ORM, annbefaler å bruke Entity Framework Core, da det er blitt bransjestandarden ).

Bruk asynkron datatilgang (ikke blokkerende databasekall).

Dokumentér kort i README hvordan man setter opp databasen (tilkoblingsstreng, migreringer, lokale kjøretrinn).

## Kvalitetskrav og anbefalinger
Asynkronitet først: Alle kall som kan gjøre I/O nå eller senere, bør designes asynkront.

HTTP-korrekthet: Bruk riktige statuskoder og tenk idempotens (GET er lesende, POST oppretter, osv.).

Feilhåndtering: Ha en enhetlig strategi for feil (for eksempel problem-detaljer/feilobjekt i respons).

Dokumentasjon: Kort README med beskrivelse av endepunkter, parametere og eksempel-requests (tekstlig).

Testing/Verifisering: Test endepunktene manuelt med Swagger, cURL eller Postman. Notér gjerne i README hvordan sensor kan teste fort.

(Valgfritt) Tjenestelag: Legg domenelogikk i et service-lag, slik at Controller forblir tynn. Dette gjør asynkron kjeding og senere SQL-støtte enklere.

(Valgfritt) Paging/Filtering: Hvis GET kan returnere mange elementer, støtt spørringsparametre for paginering og filtrering.

(Valgfritt) XUnit Test Prosjekt: Utvid testingen med et testprosjekt som kan kjøre tester mot apiet, og se om apiet oppfyller forventet oppførsel.