# September 2026 log review

Reviewed all 97,990 lines of `log-202609.txt`. Counts below refer to log entries, not unique users. Exception middleware logs some failures more than once.

| Issue | Evidence | Resolution |
| --- | --- | --- |
| Buy page receives a missing or invalid product | 83 failures at `/Home/Buy/index.html`, 7 at `/Home/Buy`, 6 at `/Home/Buy/`; null reference in the Buy view | Validate model binding and positive IDs before querying. Return 404 for a missing product before rendering. |
| Shared layout assumes cart and product exist | Null references in `_Layout` and 24 logged `ArgumentNullException` traces from `Count`; 12 failed ContactUs POST requests | Default missing cart data to an empty list; link to Store when no featured product exists. Populate product/cart data on ContactUs and checkout validation responses. |
| Checkout assumes session details exist | 11 GET and 17 POST checkout failures; GET stack points to dereferencing session order details | Reject unsupported detail types and redirect missing/expired sessions to Store. Check deserialized details before use. Checkout POST failures also include layout and SMTP failures. |
| Error handler itself returned 404 | 9 exception-handler configuration exceptions | Existing uncommitted changes already provide `HomeController.Error` and a standalone error view. Preserved and verified direct GET/POST rendering. The 127 logged `/Home/Error` 500 responses are error-handler responses, not proof of 127 separate error-page bugs. |
| Encryption keys disappear on restart | 219 ephemeral-key warnings, 219 in-memory repository warnings, 219 missing-encryptor warnings, 31 session decryption warnings, 6 antiforgery token failures | Persist keys outside wwwroot; encrypt at rest with Windows machine DPAPI; set a stable application name. Ignore generated keys in Git. |
| Decimal columns lack explicit mapping | 14 properties each produce 196 warnings (2,744 entries) | Explicitly map Product, ProductSize, AdditionalProduct prices and Cart monetary fields to `decimal(18,2)`, matching the existing migration snapshot. No schema change or migration is needed for that existing schema. |
| Invoice email times out | One SMTP failure logged twice; inner socket error 10060 connecting to port 8889 | Catch SMTP transport failures after the invoice is saved, log invoice ID and recipient category for manual resend, and attempt customer/admin delivery independently. Actual SMTP connectivity still needs repair on the hosting server. |
| Broken template links | Three cart links use relative `index.html`, producing paths such as `/Home/Buy/index.html` | Point them to `#offcanvasCart`. |
| Unhandled 404 responses | 18,702 404 responses across 3,235 paths. Most are automated probes for WordPress, `.env`, `.git`, PHP, and credential files; `/robots.txt` alone accounts for 517. | Add a standalone bilingual branded 404 page for all unmatched routes and explicit `NotFound` results. Add a public `robots.txt`. Continue returning 404 for probe paths. |
| Validation and scanner traffic | 10 ContactUs validation warnings; numerous requests for `.env`, PHP and credential files return 404 | Validation rejection and missing-file responses are expected. Do not create routes or expose files to eliminate these 404s. The log alone does not show a successful compromise. |

The screenshot supplied after this review shows the generic error page inside Instagram's browser. The request ID shown in that screenshot does not occur in `log-202609.txt`, and this log format contains neither `Referer` nor `User-Agent`, so it cannot prove which external page launched that request. The repeated server-side sequence does establish the application failure: `/Home/Buy/index.html` was treated as a Buy request, `index.html` did not identify a product, and the Buy view dereferenced missing data. The fixed Buy action now returns 404 before rendering, and the new status-code middleware renders the branded page while retaining HTTP status 404.

## Verification

- `dotnet build OceanaAura.sln --no-restore -p:BaseOutputPath=bin/LogReviewVerified/ --verbosity quiet`: passed, 0 errors, 493 warnings across the solution. The ordinary output folder had access-denied errors copying existing DLL/PDB files, so verification used a separate folder.
- Ran `dotnet format whitespace` on modified C# files. No project formatting script or Prettier installation was found; C# and Razor are not supported by standard Prettier.
- Ran the app locally in Production mode with its application database connection overridden to an unused local port, avoiding the production database.
- GET `/Home/Buy/index.html`, `/Home/Buy`, `/Home/Buy/0`, `/Home/Buy/-1`: all 404.
- Verified `/Home/Buy/index.html`, `/Home/Buy`, `/404`, and an arbitrary missing path return the branded HTML with status 404; `/robots.txt` returns 200 as `text/plain`.
- Visually inspected the 404 page in a browser at the failing `/Home/Buy/index.html` URL.
- GET checkout with missing details or either supported details type but no session: all 302 redirects to Store.
- POST checkout with either supported details type but no session, or an invalid details type: all 302 redirects.
- Direct GET and POST `/Home/Error`: 200, standalone view renders. Exception middleware retains a 500 status when re-executing a failed request; direct rendering checks do not exercise that re-execution path.
- Creating a session succeeded and produced a persisted XML key containing an encrypted secret.
- Database-backed successful purchases, ContactUs validation rendering, SMTP delivery/failure simulation, and browser interaction with the cart were not exercised. Razor compilation passed.

## Deployment follow-up

1. Deploy the reviewed changes. Existing uncommitted work was preserved; no deployment was performed.
2. Configure `DataProtection__KeyPath` to a durable directory outside the deployment folder and grant the IIS application-pool identity read/write access. The fallback is `App_Data/DataProtectionKeys` under the application directory. Preserve the keys across deployments. DPAPI protection here is Windows-machine-specific; a multi-server deployment needs a shared key store and an encryption certificate available to every server. Non-Windows hosting needs an explicit at-rest encryption configuration.
3. Old cookies/tokens encrypted with lost ephemeral keys cannot be recovered. Users may need to sign in again and reload forms once. Persisted keys do not persist the application's in-memory session contents; checkout guards handle missing sessions.
4. From the hosting server, verify the configured SMTP hostname and port with the mail provider, then test outbound TCP connectivity to that endpoint. The log shows a connection timeout on port 8889, not an authentication rejection. Do not guess a replacement port or credentials. After repair, resend affected invoice emails using the logged invoice IDs. The code logs failures but does not provide automatic retry; synchronous SMTP can still delay checkout until it times out.
5. Smoke-test a valid purchase, an expired checkout, an invalid ContactUs submission, and the cart overlay after deployment. Confirm the decimal/key warnings disappear in a fresh log and test key reuse after an application-pool recycle.
