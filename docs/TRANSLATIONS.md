# Languages and translations

The public website speaks **Dutch** (default), **English**, **French**, **Turkish** and **Arabic**. The back office is Dutch only.

| Language | Address              | Formatting (culture) |
|----------|----------------------|----------------------|
| Dutch    | `/afspraak`          | `nl-BE`              |
| English  | `/en/afspraak`       | `en-IE` (euro, "123,456 km") |
| French   | `/fr/afspraak`       | `fr-BE`              |
| Turkish  | `/tr/afspraak`       | `tr-BE` (euro)       |
| Arabic   | `/ar/afspraak`       | `ar-BE` (right-to-left, Gregorian calendar, euro) |

## How it works

- `Localization/SiteLanguageMiddleware.cs` turns `/en/afspraak` into page `/afspraak` with `PathBase` `/en`.
  The `<base href>` becomes `/en/`, so every relative link, form and the Blazor connection (`/en/_blazor`)
  stays in the visitor's language. `/en/beheer` and `/en/Account/...` redirect to the Dutch back office.
- Only the address decides the language (no cookie, no browser setting): Google indexes what visitors see.
  Every page lists its other language versions (`hreflang`), and `sitemap.xml` contains all of them.
- Customers' appointments and quote requests remember the language they used (`Language` column), so the
  e-mails about an appointment, also the ones Dino triggers later from the back office, are in their language.
  Dino sees the language on the back-office cards and in his notification e-mail.

## Where the texts are

The **keys are the Dutch texts themselves**. Dutch needs no translation file, and a text without a
translation is simply shown in Dutch.

| File | Contains |
|------|----------|
| `DinoCars.Web/Resources/SharedResource.{en,fr,tr,ar}.resx` | Everything on the website, form errors |
| `DinoCars.AppLogic/Localization/Resources/AppText.{en,fr,tr,ar}.resx` | Customer e-mails, service names, the WhatsApp/e-mail starters in the back office |

In Razor: `@T["Dutch text"]`, with placeholders `@T["Bedankt, {0}!", name]`.
In the application layer: `AppText.Get("Dutch text", culture)` / `AppText.Format(culture, "…{0}…", value)`.

Visual Studio's resource editor shows the four languages side by side (open the `.resx`, then *View in Resource Explorer*).

## Changing a text

1. Change the Dutch text in the `.razor` / `.cs` file.
2. Change the **key** (the `name`) of that text in the `.en`, `.fr`, `.tr` and `.ar` files to the new Dutch text, and update
   the translations. If you forget, the page still works but shows that text in Dutch.
3. Keep `{0}`, `{1}`… placeholders in every language.
4. Two keys can't differ only in upper/lower case (`.resx` treats them as the same).

New services that Dino adds in the database keep the name he typed in every language. To translate one, add its
exact name to the `AppText` files.

## Arabic (right-to-left)

- `<html dir="rtl">` flips the layout; the CSS uses logical properties (`margin-inline-start`, `inset-inline-end`,
  `text-align: start`) so it mirrors by itself. Use those instead of `left`/`right` in new CSS.
- Bootstrap's RTL build is loaded for Arabic.
- Phone numbers, licence plates, e-mail addresses and VINs are kept left-to-right (`dir="ltr"` / `<bdi>`).
- Arabic e-mails also get a right-to-left HTML version, so mail apps align them to the right.

## Language switcher

`Components/Shared/LanguageSwitcher.razor`: a dropdown with flags in the desktop header, flags with names in the phone
menu and footer. Flags are SVG (`Flag.razor`), because Windows shows flag emoji as letters. Arabic has a neutral ع badge
instead of one country's flag. To add a language: add it to `SiteLanguages`, add its flag, and add a `.xx.resx` file
next to the others.

The translations were written carefully, but have the Arabic, French and Turkish checked once by a native speaker.
