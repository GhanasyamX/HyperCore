using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SHS.HyperCore.Monetization.IAP
{
    /// <summary>
    /// Utility responsible for converting a CSV mapping file into an in-memory dictionary of IAP identifiers.
    /// Expected format is a two column CSV where the first column is the module's local IAP id
    /// and the second column is the store specific product id.
    /// The first non-empty line is treated as a header and skipped.
    /// </summary>
    public class IAPProductCatalogParser
    {
        private const char DefaultSeparator = ',';

        public Dictionary<string, string> Parse(string csvContents)
        {
            if (string.IsNullOrWhiteSpace(csvContents))
            {
                return new Dictionary<string, string>();
            }

            var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = new StringReader(csvContents))
            {
                string line;
                var headerProcessed = false;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    if (!headerProcessed)
                    {
                        headerProcessed = true;
                        if (LooksLikeHeader(line))
                        {
                            continue;
                        }
                    }

                    var columns = line.Split(DefaultSeparator);
                    if (columns.Length < 2)
                    {
                        Debug.LogWarning($"[IAP] Invalid CSV entry '{line}'. Expected at least two columns.");
                        continue;
                    }

                    var iapId = columns[0].Trim();
                    var productId = columns[1].Trim();

                    if (string.IsNullOrEmpty(iapId) || string.IsNullOrEmpty(productId))
                    {
                        Debug.LogWarning($"[IAP] Missing IAP or product id in line '{line}'.");
                        continue;
                    }

                    mapping[iapId] = productId;
                }
            }

            return mapping;
        }

        private static bool LooksLikeHeader(string line)
        {
            var header = line.ToLowerInvariant();
            return header.Contains("iap") && header.Contains("product");
        }
    }
}
