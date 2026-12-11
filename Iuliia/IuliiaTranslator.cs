using System;

namespace Iuliia
{
    public static class IuliiaTranslator
    {
        private const int EndingLength = 2;

        /// <summary>
        /// Транслитерирует кириллическую строку в латиницу.
        /// </summary>
        /// <param name="source">Строка для транслитерации.</param>
        /// <param name="scheme">Схема транслитерации.</param>
        /// <returns>Транслитерированная строка.</returns>
        public static string Translate(string source, Scheme scheme)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            if (scheme == null)
                throw new ArgumentNullException(nameof(scheme));
            if (source.Length == 0)
                return string.Empty;

            var sourceSpan = source.AsSpan();
            var result = new ValueStringBuilder(source.Length);

            try
            {
                var wordStart = 0;
                for (var i = 0; i < sourceSpan.Length; i++)
                {
                    var current = sourceSpan[i];
                    if (char.IsLetter(current))
                        continue;

                    if (wordStart < i)
                        TranslateWord(sourceSpan, wordStart, i - 1, scheme, ref result);

                    result.Append(current);
                    wordStart = i + 1;
                }

                if (wordStart < sourceSpan.Length)
                    TranslateWord(sourceSpan, wordStart, sourceSpan.Length - 1, scheme, ref result);

                return result.ToString();
            }
            finally
            {
                result.Dispose();
            }
        }

        private static void TranslateWord(
            ReadOnlySpan<char> source,
            int start,
            int end,
            Scheme scheme,
            ref ValueStringBuilder result)
        {
            var length = end - start + 1;
            if (length > EndingLength &&
                scheme.EndingMapping.TryGetValue(source.Slice(end - EndingLength + 1, EndingLength), out var ending))
            {
                TranslateLetters(source, start, end - EndingLength, scheme, ref result);
                result.Append(ending);
                return;
            }

            TranslateLetters(source, start, end, scheme, ref result);
        }

        private static void TranslateLetters(
            ReadOnlySpan<char> source,
            int start,
            int end,
            Scheme scheme,
            ref ValueStringBuilder result)
        {
            if (start == end)
            {
                TranslateLetter(source.Slice(start, 1), source[start], source.Slice(start, 1), scheme, ref result);
                return;
            }

            TranslateLetter(source.Slice(start, 1), source[start], source.Slice(start, 2), scheme, ref result);

            for (var i = start + 1; i < end; i++)
                TranslateLetter(source.Slice(i - 1, 2), source[i], source.Slice(i, 2), scheme, ref result);

            TranslateLetter(source.Slice(end - 1, 2), source[end], source.Slice(end, 1), scheme, ref result);
        }

        private static void TranslateLetter(
            ReadOnlySpan<char> previous,
            char current,
            ReadOnlySpan<char> next,
            Scheme scheme,
            ref ValueStringBuilder result)
        {
            if (scheme.PreviousMapping.TryGetValue(previous, out var translated) ||
                scheme.NextMapping.TryGetValue(next, out translated) ||
                scheme.LetterMapping.TryGetValue(current, out translated))
            {
                result.Append(translated);
                return;
            }

            result.Append(current);
        }
    }
}
