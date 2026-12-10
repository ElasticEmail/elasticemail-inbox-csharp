# Security Policy

## Supported versions

Security fixes go into the latest release of [`ElasticEmail.Inbox`](https://www.nuget.org/packages/ElasticEmail.Inbox). Upgrade before reporting.

| Version | Supported |
| ------- | --------- |
| 1.x     | ✅        |

## Reporting a vulnerability

**Don't open a public issue for a vulnerability.** Report it privately:

- [GitHub private vulnerability reporting](https://github.com/ElasticEmail/elasticemail-inbox-csharp/security/advisories/new)
- or email **integrations@elasticemail.com** with the subject `Security: elasticemail-inbox-csharp`

Include what you found and its impact, how to reproduce it, and the affected versions. We'll acknowledge the report, keep you updated, and ask you to wait for the fix before disclosing.

## API keys and webhook secrets

If a key may have leaked (a commit, a log, a screenshot), delete it in [Settings → API keys](https://inbox.elasticemail.com/dashboard/settings/apikeys) and create a new one. A leaked webhook secret is replaced with `WebhooksApi.RotateWebhookSecret`. The old secret keeps working for 24 hours so you can deploy the new one.
