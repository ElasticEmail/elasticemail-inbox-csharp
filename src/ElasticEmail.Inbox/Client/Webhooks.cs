// Verify Elastic Email Inbox webhook signatures (Standard Webhooks).
//
// Hand-written; not generated. Maintained in public-sdk-pipelines products/inbox/files/inbox-csharp/.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ElasticEmail.Inbox.Client
{
    /// <summary>
    /// Checks the <c>webhook-signature</c> header of an Inbox webhook request.
    /// </summary>
    public static class Webhooks
    {
        /// <summary>
        /// Requests signed longer ago (or further in the future) than this are rejected.
        /// </summary>
        public const int ToleranceSeconds = 300;

        /// <summary>
        /// True when the request was signed with <paramref name="secret"/> (<c>whsec_…</c>) less than 5 minutes ago.
        /// </summary>
        /// <param name="secret">The endpoint's signing secret, <c>whsec_</c> prefix included.</param>
        /// <param name="headers">The request headers, e.g. ASP.NET Core's <c>Request.Headers</c> or a
        /// <c>Dictionary&lt;string, string&gt;</c>. Names are matched case-insensitively.</param>
        /// <param name="rawBody">The body exactly as received.</param>
        /// <param name="now">The current time; leave it out to use the system clock.</param>
        public static bool Verify<TValue>(string secret, IEnumerable<KeyValuePair<string, TValue>> headers, byte[] rawBody,
            DateTimeOffset? now = null)
        {
            if (headers == null)
            {
                return false;
            }
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in headers)
            {
                if (header.Key != null)
                {
                    map[header.Key] = HeaderText(header.Value);
                }
            }
            string id, timestamp, signature;
            map.TryGetValue("webhook-id", out id);
            map.TryGetValue("webhook-timestamp", out timestamp);
            map.TryGetValue("webhook-signature", out signature);
            return Verify(secret, id, timestamp, signature, rawBody, now);
        }

        /// <summary>
        /// The same check for a <see cref="NameValueCollection"/>, e.g. <c>HttpListenerRequest.Headers</c>.
        /// </summary>
        public static bool Verify(string secret, NameValueCollection headers, byte[] rawBody, DateTimeOffset? now = null)
        {
            if (headers == null)
            {
                return false;
            }
            return Verify(secret, headers["webhook-id"], headers["webhook-timestamp"], headers["webhook-signature"],
                rawBody, now);
        }

        /// <summary>
        /// The same check with a UTF-8 string body. Prefer the <c>byte[]</c> overloads when you have the raw bytes.
        /// </summary>
        public static bool Verify<TValue>(string secret, IEnumerable<KeyValuePair<string, TValue>> headers, string rawBody,
            DateTimeOffset? now = null)
        {
            return Verify(secret, headers, Encoding.UTF8.GetBytes(rawBody ?? string.Empty), now);
        }

        /// <summary>
        /// The same check with the three header values passed one by one.
        /// </summary>
        public static bool Verify(string secret, string webhookId, string webhookTimestamp, string webhookSignature,
            byte[] rawBody, DateTimeOffset? now = null)
        {
            if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(webhookId) || string.IsNullOrEmpty(webhookSignature)
                || rawBody == null)
            {
                return false;
            }
            long sentAt;
            if (string.IsNullOrEmpty(webhookTimestamp) || !IsDigits(webhookTimestamp)
                || !long.TryParse(webhookTimestamp, NumberStyles.None, CultureInfo.InvariantCulture, out sentAt))
            {
                return false;
            }
            var current = (now ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds();
            if (Math.Abs(current - sentAt) > ToleranceSeconds)
            {
                return false;
            }

            byte[] key;
            try
            {
                key = Convert.FromBase64String(secret.StartsWith("whsec_", StringComparison.Ordinal)
                    ? secret.Substring("whsec_".Length)
                    : secret);
            }
            catch (FormatException)
            {
                return false;
            }

            var prefix = Encoding.UTF8.GetBytes(webhookId + "." + webhookTimestamp + ".");
            var signed = new byte[prefix.Length + rawBody.Length];
            Buffer.BlockCopy(prefix, 0, signed, 0, prefix.Length);
            Buffer.BlockCopy(rawBody, 0, signed, prefix.Length, rawBody.Length);

            byte[] digest;
            using (var hmac = new HMACSHA256(key))
            {
                digest = hmac.ComputeHash(signed);
            }
            var expected = Encoding.ASCII.GetBytes("v1," + Convert.ToBase64String(digest));

            var matched = false;
            foreach (var candidate in webhookSignature.Split(' '))
            {
                if (candidate.Length > 0 && FixedTimeEquals(Encoding.ASCII.GetBytes(candidate), expected))
                {
                    matched = true;
                }
            }
            return matched;
        }

        private static string HeaderText(object value)
        {
            if (value == null)
            {
                return null;
            }
            var text = value as string;
            if (text != null)
            {
                return text;
            }
            // StringValues (ASP.NET Core) and IEnumerable<string> (HttpClient headers): several header lines.
            var values = value as IEnumerable;
            if (values != null)
            {
                var parts = new List<string>();
                foreach (var item in values)
                {
                    if (item != null)
                    {
                        parts.Add(item.ToString());
                    }
                }
                return string.Join(" ", parts);
            }
            return value.ToString();
        }

        private static bool IsDigits(string value)
        {
            foreach (var c in value)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }
            var diff = 0;
            for (var i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
