using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Iuliia
{
    public class Scheme
    {
        internal readonly Dictionary<char, string> LetterMapping;
        internal readonly SpanDictionary<string> PreviousMapping;
        internal readonly SpanDictionary<string> NextMapping;
        internal readonly SpanDictionary<string> EndingMapping;

        public IReadOnlyCollection<Sample> Samples { get; }
        public string Name { get; }

        public Scheme(
            string name,
            IDictionary<char, string> letterMapping,
            IDictionary<string, string> previousMapping,
            IDictionary<string, string> nextMapping,
            IDictionary<string, string> endingMapping,
            IEnumerable<Sample> samples)
        {
            Name = name;
            Samples = samples?.ToArray() ?? Array.Empty<Sample>();

            LetterMapping = ExpandLetterMapping(letterMapping);
            PreviousMapping = new SpanDictionary<string>(ExpandPreviousMapping(previousMapping));
            NextMapping = new SpanDictionary<string>(ExpandNextMapping(nextMapping));
            EndingMapping = new SpanDictionary<string>(ExpandEndingMapping(endingMapping));
        }

        private static Dictionary<char, string> ExpandLetterMapping(IDictionary<char, string> mapping)
        {
            var result = mapping == null
                ? new Dictionary<char, string>()
                : new Dictionary<char, string>(mapping);

            if (mapping == null)
                return result;

            foreach (var pair in mapping)
                result[char.ToUpper(pair.Key)] = Capitalize(pair.Value);

            return result;
        }

        private static Dictionary<string, string> ExpandPreviousMapping(IDictionary<string, string> mapping)
        {
            var result = Copy(mapping);
            if (mapping == null)
                return result;

            foreach (var pair in mapping)
            {
                result[Capitalize(pair.Key)] = pair.Value;
                result[pair.Key.ToUpper()] = Capitalize(pair.Value);
            }

            return result;
        }

        private static Dictionary<string, string> ExpandNextMapping(IDictionary<string, string> mapping)
        {
            var result = Copy(mapping);
            if (mapping == null)
                return result;

            foreach (var pair in mapping)
            {
                result[Capitalize(pair.Key)] = Capitalize(pair.Value);
                result[pair.Key.ToUpper()] = Capitalize(pair.Value);
            }

            return result;
        }

        private static Dictionary<string, string> ExpandEndingMapping(IDictionary<string, string> mapping)
        {
            var result = Copy(mapping);
            if (mapping == null)
                return result;

            foreach (var pair in mapping)
                result[pair.Key.ToUpper()] = pair.Value.ToUpper();

            return result;
        }

        private static Dictionary<string, string> Copy(IDictionary<string, string> mapping)
        {
            return mapping == null
                ? new Dictionary<string, string>()
                : new Dictionary<string, string>(mapping);
        }

        private static string Capitalize(string value)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value);
        }
    }
}
