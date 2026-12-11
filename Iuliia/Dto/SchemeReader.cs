using System;
using System.Linq;
using System.Text.Json;

namespace Iuliia.Dto
{
    internal static class SchemeReader
    {
        public static Scheme Read(byte[] file)
        {
            var dto = JsonSerializer.Deserialize<SchemeDto>(file);
            if (dto == null)
                throw new InvalidOperationException("Unable to deserialize a transliteration scheme.");

            return new Scheme(
                dto.Name,
                dto.Mapping.ToDictionary(pair => pair.Key[0], pair => pair.Value),
                dto.PreviousMapping,
                dto.NextMapping,
                dto.EndingMapping,
                dto.Samples.Select(s => new Sample(s[0], s[1])).ToArray());
        }
    }
}
