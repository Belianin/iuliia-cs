using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Iuliia
{
    internal ref struct ValueStringBuilder
    {
        private char[] buffer;
        private int length;

        public ValueStringBuilder(int initialCapacity)
        {
            buffer = ArrayPool<char>.Shared.Rent(Math.Max(initialCapacity, 1));
            length = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Append(char value)
        {
            if (length == buffer.Length)
                Grow(1);

            buffer[length++] = value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Append(string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            if (value.Length > buffer.Length - length)
                Grow(value.Length);

            value.AsSpan().CopyTo(buffer.AsSpan(length));
            length += value.Length;
        }

        public override string ToString()
        {
            return buffer.AsSpan(0, length).ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Grow(int additionalCapacity)
        {
            var requiredCapacity = checked(length + additionalCapacity);
            var newCapacity = Math.Max(requiredCapacity, checked(buffer.Length * 2));
            var newBuffer = ArrayPool<char>.Shared.Rent(newCapacity);
            buffer.AsSpan(0, length).CopyTo(newBuffer);
            ArrayPool<char>.Shared.Return(buffer);
            buffer = newBuffer;
        }

        public void Dispose()
        {
            var rentedBuffer = buffer;
            buffer = null;
            length = 0;

            if (rentedBuffer != null)
                ArrayPool<char>.Shared.Return(rentedBuffer);
        }
    }
}
