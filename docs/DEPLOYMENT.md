# Deploying Dino Cars to Azure

The site runs on **Azure App Service (Linux)** with an **Azure SQL Database**, both in the
**Belgium Central** region. GitHub Actions builds every pull request and deploys `master`.

Expected cost: about **€17 a month** (App Service B1 Linux ≈ €12, SQL Database Basic ≈ €4.50),
plus a domain name (about €5–10 a year).

Work through the sections in order the first time. Afterwards, deploying is just merging to `master`.

---

## 1. Before going live (content)

- [ ] `DinoCars.Web/Helpers/GarageInfo.cs`: check name, phone, e-mail and address
      (company number `BE 1007.395.775` is filled in).
- [ ] `DinoCars.Web/appsettings.json` → `Workshop:OpeningHours`: check the opening hours.
- [ ] Let Dino (or his accountant) read the privacy statement at `/privacy`.

## 2. ImageSharp licence (free)

The photo processing library, ImageSharp 4, refuses **Release** builds without a Six Labors licence.
Debug builds only show a warning, so you won't notice it in Visual Studio, but the pipeline and
*Publish* use Release.

Dino Cars has a free **Community** licence (sole proprietorship, under USD 1 million revenue),
valid until **19 March 2028**. Six Labors e-mailed it as a file, `sixlabors.lic`.

- **Your computer:** put `sixlabors.lic` in the `DinoCars.Infrastructure` folder. It's in `.gitignore`,
  so it can't be committed.
- **GitHub:** *Settings → Secrets and variables → Actions → Secrets* → `SIXLABORS_LICENSE_KEY` =
  the **complete contents** of `sixlabors.lic` (open it in Notepad, copy everything). Not just the ID
  from the e-mail.
- **Renewal:** in the last 90 days before it expires (from about 19 December 2027), submit the form at
  [licensing.sixlabors.com](https://licensing.sixlabors.com/) again **with the same e-mail address**,
  then replace the file and the secret.

## 3. Create the Azure resources

Create everything in **Dino's** Azure subscription (his business pays and owns it). Give your own
account the *Contributor* role on the resource group.

1. **Resource group**: `rg-dinocars`, region **Belgium Central**.
2. **Azure SQL**: create a *SQL database* `dinocars` with a new server (`sql-dinocars`, Belgium Central).
   - Authentication: *SQL authentication*. Use a long, generated admin password and store it in a
     password manager.
   - Compute + storage: *Basic* (5 DTU, 2 GB). Backup storage: locally redundant.
   - Networking: *Public endpoint*, and **Allow Azure services and resources to access this server: Yes**.
     Don't add your home IP unless you need to connect from your laptop; remove it again afterwards.
3. **Web App**: name e.g. `dinocars` (gives `dinocars.azurewebsites.net`).
   - Publish: *Code*. Runtime stack: **.NET 10**. Operating system: **Linux**. Region: **Belgium Central**.
   - Pricing plan: new Linux plan, **Basic B1**.
   - Deployment: leave GitHub Actions off here (section 5 does it).

## 4. Configure the Web App

**Settings → Configuration → General settings**

| Setting | Value | Why |
|---|---|---|
| Web sockets | **On** | Blazor's interactive pages use a WebSocket |
| Always on | **On** | No slow "cold start" for the first visitor |
| HTTPS only | **On** | |
| Minimum TLS version | 1.2 | |
| SCM / FTP basic auth publishing | **Off** | Deployment uses OIDC, no passwords |
| Session affinity (ARR) | On | Keeps a visitor's Blazor connection on one instance |

**Monitoring → Health check**: path `/health`.

**Settings → Environment variables → Connection strings**

| Name | Type | Value |
|---|---|---|
| `DefaultConnection` | SQLAzure | `Server=tcp:sql-dinocars.database.windows.net,1433;Database=dinocars;User ID=<admin>;Password=<password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;` |

**Settings → Environment variables → App settings** (a double underscore `__` means a nested setting)

| Name | Value |
|---|---|
| `StaffAccount__Email` | Dino's login e-mail |
| `StaffAccount__Password` | A long password (12+ characters). Dino can change it later under Account. |
| `Notifications__StaffEmail` | Where Dino wants the "new booking / quote" e-mails. Also the Reply-To of the e-mails to customers, so their replies reach Dino |
| `Notifications__SiteUrl` | `https://www.dinocars.be` (or the azurewebsites.net address until the domain works) |
| `Email__BrevoApiKey` | From section 7 |
| `Email__SenderEmail` | A sender verified in Brevo, e.g. `website@dinocars.be` |
| `GooglePlaces__ApiKey` | From section 8 (optional) |
| `AllowedHosts` | `www.dinocars.be;dinocars.be;dinocars.azurewebsites.net` |

Secrets live only here (they are encrypted at rest), never in the repository.

`appsettings.Production.json` already sets the rest: migrations run automatically on start-up, and
uploaded photos are stored in `/home/data/media`. That folder survives deployments and is included in
App Service's hourly automatic backups.

## 5. Let GitHub deploy (OIDC, no stored passwords)

1. **Managed identity**: in the Azure portal create a *User assigned managed identity*
   `id-dinocars-github` in `rg-dinocars`.
2. **Permission**: on the Web App → *Access control (IAM)* → *Add role assignment* →
   **Website Contributor** → assign to `id-dinocars-github`. (Only this app, nothing else.)
3. **Trust GitHub**: on the identity → *Federated credentials* → *Add credential* → scenario
   *GitHub Actions deploying Azure resources*:
   - Organization: `yalcinalialper`, Repository: `DinoCars`
   - Entity: **Environment**, Environment name: **`production`**
4. **GitHub** → repository → *Settings*:
   - *Environments* → *New environment* `production`. Optional but recommended: *Required reviewers* =
     you, so every deployment waits for your click.
   - *Secrets and variables → Actions → Secrets*:
     `AZURE_CLIENT_ID` (the identity's *Client ID*), `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`.
     These are identifiers, not passwords; GitHub gets a short-lived token per run.
   - *Variables*: `AZURE_WEBAPP_NAME` = `dinocars`, `SITE_URL` = `https://www.dinocars.be`.
5. *Settings → Code security*: turn on **Dependabot alerts** and **security updates**.
   `.github/dependabot.yml` then opens weekly update pull requests.

## 6. First deployment

1. GitHub → *Actions* → **Build and deploy** → *Run workflow* (or merge something into `master`).
2. On start-up the app creates the database tables, the service types and the staff account.
   *Log stream* in the portal shows `Applying N database migration(s)`.
3. Open `https://dinocars.azurewebsites.net/beheer` and log in with the staff account.
4. Test a booking and a quote request; Dino should receive both e-mails, and "Reply" should go to the customer.
   Book with your own e-mail address: you should get the "received" e-mail, and a "confirmed" e-mail once
   Dino approves it in the back office (rejecting or cancelling sends an e-mail too; "afgerond" doesn't).

**Rolling back**: GitHub → *Actions* → open the last good run → *Re-run all jobs*. Database migrations
are not undone automatically, so only add migrations that keep working with the previous code.

## 7. E-mail via Brevo

1. Create a free account at brevo.com in Dino's name.
2. *Senders, domains & dedicated IPs* → *Domains* → add `dinocars.be` and add the DNS records it shows
   (DKIM and DMARC) at the domain registrar. Without them, notification e-mails may land in spam.
3. *SMTP & API* → *API keys* → create a key named `dinocars-website`. Put it in `Email__BrevoApiKey`.
   Shown only once; never commit it.

Without a key the app still works: it only logs that an e-mail would have been sent.

## 8. Google reviews (optional)

**Asking for reviews** needs only the place ID (already set). "Afgerond" in the back office sends the customer a
thank-you e-mail with a link to `/review`, which forwards to Google's review window. Each customer is asked once.
*Beheer → Reviewkaart* prints an A5 card with the same link as a QR code. Google's rules: ask every customer, not
only the happy ones, and never offer a discount or gift for a review.

**Showing reviews:** the home page has a "Wat onze klanten zeggen" section. Without a key it shows only the buttons
*Schrijf een review* and *Alle reviews op Google*. With a key it also shows the rating and up to five
reviews, fetched live from Google's Places API.

1. The place ID in `appsettings.json` (`GooglePlaces:PlaceId`) was checked on 22 Dec 2026. If it ever changes, look it up with Google's
   [Place ID Finder](https://developers.google.com/maps/documentation/javascript/examples/places-placeid-finder)
   (search "Dino Cars Alken"). A place ID is public, not a secret.
2. In Dino's name: [Google Cloud console](https://console.cloud.google.com) → new project
   `dinocars-website` → link a billing account (Google requires one, even for free usage).
3. *APIs & Services* → *Library* → enable **Places API (New)**.
4. *APIs & Services* → *Credentials* → *Create credentials* → *API key*. Edit the key:
   *API restrictions* → *Restrict key* → only **Places API (New)**.
5. *Billing* → *Budgets & alerts* → a budget of €1 with an e-mail alert, so any cost is noticed at once.
6. Put the key in `GooglePlaces__ApiKey`. Locally:
   `dotnet user-secrets set "GooglePlaces:ApiKey" "<key>" --project DinoCars.Web`. Never commit it.

**Cost.** Google's terms don't allow caching reviews, so every home page view costs one request.
Google gives 1,000 free requests a month for this; `GooglePlaces__MaxRequestsPerDay` (default 30)
keeps the site under that. Once the day's budget is used, the section shows only the buttons until
midnight (UTC). A higher limit costs about $25 per 1,000 extra requests.

**Privacy.** The server fetches the reviews and the reviewers' photos and serves them itself
(`/reviews/avatar`), so visitors' browsers never connect to Google and the CSP stays `img-src 'self'`.

## 9. Domain name and HTTPS

1. Find out whether Dino already owns `dinocars.be` (registered via Versio since April 2024).
   Otherwise register another name at any .be registrar.
2. Web App → *Custom domains* → *Add custom domain* → `www.dinocars.be`. Add the two records Azure
   shows at the registrar: a `CNAME` (`www` → `dinocars.azurewebsites.net`) and a `TXT` (`asuid.www`).
3. Repeat for `dinocars.be` (an `A` record plus `TXT` `asuid`).
4. Add an **App Service Managed Certificate** (free) for both names and bind it (SNI SSL).
5. Update `Notifications__SiteUrl`, `AllowedHosts` and the GitHub variable `SITE_URL` if they changed.

**Passkeys belong to a domain.** Let Dino set up Face ID / fingerprint (Account → Face ID /
vingerafdruk) only once `www.dinocars.be` works; passkeys made on the azurewebsites.net address
won't work on the real domain. Then add `https://www.dinocars.be/beheer` to his phone's home screen.

## 10. After launch

- **Backups**: Azure SQL keeps 7 days of point-in-time restore; App Service backs up `/home`
  (code and photos) hourly, kept for 30 days.
- **Monitoring**: *Log stream* for live logs; consider adding Application Insights later.
- **Google**: add the site to Google Search Console and submit `https://www.dinocars.be/sitemap.xml`.
- **Security checks**: [securityheaders.com](https://securityheaders.com) and
  [SSL Labs](https://www.ssllabs.com/ssltest/) should give an A for the live domain.

### Languages

The site also runs in English (`/en`), French (`/fr`), Turkish (`/tr`) and Arabic (`/ar`); see `docs/TRANSLATIONS.md`.
After a deployment, open `/en/`, `/fr/`, `/tr/` and `/ar/` once, and in Google Search Console submit `sitemap.xml` again so
Google picks up the new language pages.
