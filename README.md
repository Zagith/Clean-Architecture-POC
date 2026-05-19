# CQRS.MarketTelemetry

Un Proof of Concept per dimostrare il mio standard architetturale nello sviluppo di backend B2B. Questo progetto mostra come isolo la logica di dominio, evito l'accoppiamento tra i livelli e prevengo il debito tecnico in sistemi che ricevono e processano telemetria in modo asincrono.

## Obiettivo

L'API espone un endpoint webhook che riceve dati di mercato grezzi via HTTP (in produzione: un feed reale, TradingView, un altro servizio), valida il payload, calcola l'azione da intraprendere (Buy / Sell / Hold) in base a regole configurabili, persiste lo storico su PostgreSQL e notifica via Telegram in modo asincrono.

In questo PoC, il ruolo della sorgente esterna è svolto dal `CQRS.MarketTelemetry.Simulator`: un Worker Service separato che genera traffico sintetico verso l'API per dimostrare il flusso completo senza dipendere da dati di mercato reali. L'esterno è solo un sensore — il cervello decisionale è isolato nel dominio.

## Stack Tecnologico

| Componente | Tecnologia |
|---|---|
| Framework | .NET 10 |
| Database | PostgreSQL 16 via Entity Framework Core 9 |
| Architettura | Clean Architecture + Domain-Driven Design |
| Pattern | CQRS (MediatR 12), Options Pattern |
| Validazione | FluentValidation 11 integrato nella pipeline MediatR |
| Logging | Serilog 9 (structured logging, console sink) |
| Infrastruttura | Docker & Docker Compose (Dockerfile multi-stage, multi-target) |
| Documentazione API | Swagger UI / Swashbuckle (solo in Development) |

## Struttura del Progetto

```
src/
├── CQRS.MarketTelemetry.Domain/          # Entità, enum, interfacce — zero dipendenze esterne
├── CQRS.MarketTelemetry.Application/     # Command, Handler, Validator, Options di business
├── CQRS.MarketTelemetry.Infrastructure/  # EF Core, Postgres, Telegram, Repository
├── CQRS.MarketTelemetry.Api/             # Controller, Middleware, Program.cs
└── CQRS.MarketTelemetry.Simulator/       # Worker Service che genera traffico sintetico
scripts/
└── setup_postgres.ps1                    # Script di primo avvio
certs/                                    # Certificati TLS per HTTPS (non versionati)
```

## Setup (Zero Config)

Odio i progetti che richiedono mezza giornata di configurazione. Questo PoC è completamente dockerizzato.

**Prerequisiti:** Docker Desktop installato e in esecuzione.

### 1. Primo avvio

```powershell
.\scripts\setup_postgres.ps1
```

Lo script:
- Crea `.env` a partire da `.env.template` se non esiste
- Crea la cartella `./certs` per i certificati HTTPS
- Si ferma e ti chiede di compilare `.env` prima di continuare

### 2. Configura `.env`

Apri `.env` e compila almeno i valori obbligatori:

```env
TELEGRAM_BOT_TOKEN=il_tuo_token    # Obbligatorio
TELEGRAM_CHAT_ID=il_tuo_chat_id    # Obbligatorio
POSTGRES_PASSWORD=cambia_questa    # Raccomandato
```

Le altre variabili hanno valori di default funzionanti e possono essere lasciate invariate per un test locale.

### 3. Avvia il database

```powershell
.\scripts\setup_postgres.ps1
```

### 4. Avvia tutti i servizi

```bash
docker compose up -d
```

L'API applicherà automaticamente le migrazioni EF Core a Postgres all'avvio.

## Variabili d'Ambiente

### Ambiente e Protocollo

| Variabile | Default | Descrizione |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` | `Development` abilita Swagger UI e log verbosi |
| `CERT_PATH` | _(vuoto)_ | Percorso del certificato `.pfx` nel container (`/https/...`) |
| `CERT_PASSWORD` | _(vuoto)_ | Password del certificato; se vuoto, HTTPS non viene attivato |

### Database

| Variabile | Default | Descrizione |
|---|---|---|
| `POSTGRES_USER` | `mt_user` | Utente Postgres |
| `POSTGRES_PASSWORD` | `mt_secret_password` | Password Postgres |
| `POSTGRES_DB` | `market_telemetry` | Nome del database |

### Telegram

| Variabile | Descrizione |
|---|---|
| `TELEGRAM_BOT_TOKEN` | Token del bot (da [@BotFather](https://t.me/BotFather)) |
| `TELEGRAM_CHAT_ID` | ID della chat dove arrivano le notifiche |

### Regole di Trading

| Variabile | Default | Descrizione |
|---|---|---|
| `RSI_BUY_THRESHOLD` | `30` | RSI ≤ soglia → segnale `Buy` |
| `RSI_SELL_THRESHOLD` | `70` | RSI ≥ soglia → segnale `Sell` |

### Simulator

| Variabile | Default | Descrizione |
|---|---|---|
| `ENABLE_SIMULATOR` | `false` | `true` avvia il traffico sintetico |
| `API_BASE_URL` | `http://localhost:8080` | URL base dell'API raggiungibile dal container |
| `SIMULATOR_INTERVAL_SECONDS` | `10` | Secondi tra un payload e il successivo |
| `SIMULATOR_ASSETS` | `BTCUSDT,ETHUSDT,SOLUSDT` | Asset da simulare (separati da virgola) |

## HTTPS (Opzionale)

Per abilitare HTTPS genera un certificato di sviluppo:

```powershell
dotnet dev-certs https -ep .\certs\aspnetapp.pfx -p TuaPassword --trust
```

Poi aggiorna `.env`:

```env
CERT_PATH=/https/aspnetapp.pfx
CERT_PASSWORD=TuaPassword
API_BASE_URL=https://api:8443
```

Il container espone sia la porta `8080` (HTTP) che la `8443` (HTTPS). Se `CERT_PASSWORD` è vuoto, l'endpoint HTTPS viene semplicemente ignorato da Kestrel senza causare errori.

## Swagger UI

Swagger è abilitato **esclusivamente in Development**. Per accedervi:

1. Imposta `ASPNETCORE_ENVIRONMENT=Development` nel `.env`
2. Avvia i container
3. Apri [http://localhost:8080/swagger](http://localhost:8080/swagger)

Quando si avvia da Visual Studio, il browser si apre automaticamente su Swagger.

## Testare il Sistema

### Con il Simulator (automatico)

Imposta nel `.env`:

```env
ENABLE_SIMULATOR=true
```

Poi riavvia:

```bash
docker compose up -d
```

Il Simulator aspetta che l'API sia healthy, poi inizia a inviare payload ogni `SIMULATOR_INTERVAL_SECONDS` secondi. Gli asset e l'intervallo sono configurabili senza ricompilare nulla.

### Log in tempo reale

```bash
# Log API (richieste + azione calcolata)
docker logs -f market_telemetry_api

# Log Simulator (payload inviati + risposta HTTP)
docker logs -f market_telemetry_simulator
```

Output atteso:

```
[16:10:01 INF] SimulatorWorker - [BTCUSDT] Price=68204.30 RSI=24.3 → 202
[16:10:11 INF] SimulatorWorker - [ETHUSDT] Price=3412.80 RSI=71.5 → 202
```

### Manualmente via curl

```bash
curl -X POST http://localhost:8080/api/webhooks/telemetry \
  -H "Content-Type: application/json" \
  -d '{
    "assetSymbol": "BTCUSDT",
    "price": 67450.50,
    "rsiValue": 28.5
  }'
```

**Risposta attesa:** `202 Accepted`. Con RSI `28.5` (sotto la soglia di `30`) il dominio calcola `Buy` e invia la notifica Telegram.

Un payload non valido (es. RSI fuori range `0–100`) restituisce `422 Unprocessable Entity` con body RFC 7807.

### Disabilitare il Simulator

```env
ENABLE_SIMULATOR=false
```

Il container si avvia ma il worker si ferma subito loggando `Simulator disabled`. Nessun traffico generato.

## Scelte Architetturali

**Dominio isolato.** `CQRS.MarketTelemetry.Domain` non ha dipendenze NuGet esterne. Le regole di mercato (soglie RSI) sono calcolate dall'entità `MarketSnapshot` — il caller fornisce solo i parametri di configurazione, non la decisione.

**Validazione a monte.** Le richieste non valide vengono bloccate da `ValidationBehaviour` nella pipeline MediatR prima di raggiungere gli Handler. Meno `if` nei controller, più stabilità.

**Infrastructure come dettaglio.** Telegram e PostgreSQL sono relegati all'Infrastructure layer. Sostituire il provider DB o il canale di notifica non tocca il dominio né l'application layer.

**Nessun valore hardcodato.** Tutto passa da `IOptions<T>` e viene alimentato da variabili d'ambiente. Le configurazioni sono rigidamente separate tra `appsettings.Development.json` per il locale e `.env` per il deploy containerizzato.

**Simulator opzionale.** Il `SimulatorWorker` è un progetto separato con un kill switch (`SimulatorSettings.Enabled`). Non dipende dal codice applicativo — conosce solo il contratto HTTP dell'endpoint. In produzione basta `ENABLE_SIMULATOR=false`.

**Dockerfile multi-stage, multi-target.** Un solo `Dockerfile` produce due immagini distinte. Docker Compose seleziona il target corretto per ciascun servizio. Zero duplicazione della logica di build.

**Swagger solo in Development.** La documentazione API è esposta esclusivamente quando `ASPNETCORE_ENVIRONMENT=Development`, controllato dalla stessa variabile che governa l'intero ambiente.

## Contatti

Questo repository è una vetrina delle mie competenze architetturali. Per collaborazioni B2B, fractional development o per discutere di architettura backend:

* **LinkedIn:** [Mattia Grimaldi](https://www.linkedin.com/in/mattia-grimaldi-11b948255/)
* **Sito web:** [mattiagrimaldi.com](https://www.mattiagrimaldi.com)
* **Email:** [hello@mattiagrimaldi.com](mailto:hello@mattiagrimaldi.com)