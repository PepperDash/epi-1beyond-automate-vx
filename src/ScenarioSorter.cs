using PepperDash.Essentials.Plugins.ApiObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PepperDash.Essentials.Plugins
{
    /// <summary>
    /// How the scenario list is ordered when it is presented
    /// </summary>
    public enum ScenarioSortMode
    {
        /// <summary>Name, A to Z (numbers inside a name compare by value: "Scene 2" before "Scene 10")</summary>
        NameAscending,
        /// <summary>Name, Z to A</summary>
        NameDescending,
        /// <summary>Scenario id, lowest first</summary>
        IdAscending,
        /// <summary>Scenario id, highest first</summary>
        IdDescending
    }

    /// <summary>
    /// Orders scenarios for presentation only. It never changes an id or a name, and it returns a new list,
    /// so GoToScenario / ScenarioStatus keep working off the id the server supplied.
    /// </summary>
    public static class ScenarioSorter
    {
        public const ScenarioSortMode DefaultMode = ScenarioSortMode.NameAscending;

        /// <summary>
        /// Reads the config value leniently: "nameAsc", "a-z", "az", "asc" and so on. Null or empty gives the default;
        /// returns false (with the default) when the text is not recognised so the caller can warn.
        /// </summary>
        public static bool TryParseMode(string text, out ScenarioSortMode mode)
        {
            mode = DefaultMode;
            if (string.IsNullOrWhiteSpace(text)) return true;

            var key = new string(text.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
            switch (key)
            {
                case "az": case "asc": case "nameasc": case "nameascending": case "alphaasc": case "alphabetical":
                    mode = ScenarioSortMode.NameAscending; return true;
                case "za": case "desc": case "namedesc": case "namedescending": case "alphadesc":
                    mode = ScenarioSortMode.NameDescending; return true;
                case "id": case "idasc": case "idascending":
                    mode = ScenarioSortMode.IdAscending; return true;
                case "iddesc": case "iddescending":
                    mode = ScenarioSortMode.IdDescending; return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// A sorted copy. Ties (same name) fall back to the id so the order is stable between polls.
        /// </summary>
        public static List<NameWithIdInt> Sort(IEnumerable<NameWithIdInt> scenarios, ScenarioSortMode mode)
        {
            var list = (scenarios ?? Enumerable.Empty<NameWithIdInt>()).Where(s => s != null).ToList();

            switch (mode)
            {
                case ScenarioSortMode.NameDescending:
                    return list.OrderByDescending(s => s.Name ?? string.Empty, NaturalComparer.Instance).ThenBy(s => s.Id).ToList();
                case ScenarioSortMode.IdAscending:
                    return list.OrderBy(s => s.Id).ToList();
                case ScenarioSortMode.IdDescending:
                    return list.OrderByDescending(s => s.Id).ToList();
                default:
                    return list.OrderBy(s => s.Name ?? string.Empty, NaturalComparer.Instance).ThenBy(s => s.Id).ToList();
            }
        }

        /// <summary>
        /// Case-insensitive compare where runs of digits compare by numeric value.
        /// </summary>
        private sealed class NaturalComparer : IComparer<string>
        {
            public static readonly NaturalComparer Instance = new NaturalComparer();

            public int Compare(string x, string y)
            {
                int i = 0, j = 0;
                while (i < x.Length && j < y.Length)
                {
                    if (char.IsDigit(x[i]) && char.IsDigit(y[j]))
                    {
                        var a = DigitRun(x, ref i);
                        var b = DigitRun(y, ref j);
                        // Compare as numbers without parsing, so a long run cannot overflow
                        a = a.TrimStart('0');
                        b = b.TrimStart('0');
                        if (a.Length != b.Length) return a.Length < b.Length ? -1 : 1;
                        var c = string.CompareOrdinal(a, b);
                        if (c != 0) return c;
                    }
                    else
                    {
                        var c = char.ToUpperInvariant(x[i]).CompareTo(char.ToUpperInvariant(y[j]));
                        if (c != 0) return c;
                        i++;
                        j++;
                    }
                }

                return (x.Length - i).CompareTo(y.Length - j);
            }

            private static string DigitRun(string s, ref int index)
            {
                var sb = new StringBuilder();
                while (index < s.Length && char.IsDigit(s[index])) sb.Append(s[index++]);
                return sb.ToString();
            }
        }
    }
}
