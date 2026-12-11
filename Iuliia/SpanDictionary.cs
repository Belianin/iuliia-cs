using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Iuliia
{
    internal sealed class SpanDictionary<TValue>
    {
        private readonly ReadOnlyMemory<char>[] keys;
        private readonly TValue[] values;
        private readonly int[] hashes;

        public SpanDictionary(IEnumerable<KeyValuePair<string, TValue>> pairs)
        {
            if (pairs == null)
                throw new ArgumentNullException(nameof(pairs));

            var entries = pairs.ToArray();
            keys = new ReadOnlyMemory<char>[entries.Length];
            values = new TValue[entries.Length];
            hashes = new int[entries.Length];

            for (var i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                if (entry.Key == null)
                    throw new ArgumentException("A key cannot be null.", nameof(pairs));

                keys[i] = entry.Key.AsMemory();
                values[i] = entry.Value;
                hashes[i] = ComputeHash(entry.Key.AsSpan());
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryGetValue(ReadOnlySpan<char> key, out TValue value)
        {
            var hash = ComputeHash(key);

            for (var i = 0; i < keys.Length; i++)
            {
                if (hashes[i] == hash && keys[i].Span.SequenceEqual(key))
                {
                    value = values[i];
                    return true;
                }
            }

            value = default(TValue);
            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int ComputeHash(ReadOnlySpan<char> value)
        {
            unchecked
            {
                const uint offsetBasis = 2166136261;
                const uint prime = 16777619;
                var hash = offsetBasis;

                for (var i = 0; i < value.Length; i++)
                {
                    hash ^= value[i];
                    hash *= prime;
                }

                return (int)hash;
            }
        }
    }
}
