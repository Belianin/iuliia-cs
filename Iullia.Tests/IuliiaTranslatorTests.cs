using System.Collections.Generic;
using Iuliia;
using NUnit.Framework;

namespace Iullia.Tests
{
    [TestFixture]
    public class IuliiaTranslatorTests
    {
        [Test]
        public void Translate_PreservesSeparators()
        {
            var scheme = CreateScheme(
                new Dictionary<char, string> { ['а'] = "a" });

            var result = IuliiaTranslator.Translate("а,\tа  а", scheme);

            Assert.That(result, Is.EqualTo("a,\ta  a"));
        }

        [Test]
        public void Translate_UsesEndingInThreeLetterWord()
        {
            var scheme = CreateScheme(
                new Dictionary<char, string>
                {
                    ['к'] = "k",
                    ['и'] = "i",
                    ['й'] = "j"
                },
                new Dictionary<string, string> { ["ий"] = "y" });

            var result = IuliiaTranslator.Translate("кий", scheme);

            Assert.That(result, Is.EqualTo("ky"));
        }

        [Test]
        public void Scheme_PreservesCaseExpansionForPublicConstructor()
        {
            var scheme = CreateScheme(
                new Dictionary<char, string> { ['а'] = "a" });

            var result = IuliiaTranslator.Translate("аА", scheme);

            Assert.That(result, Is.EqualTo("aA"));
        }

        [Test]
        public void Scheme_AllowsNullOptionalMappings()
        {
            var scheme = new Scheme("empty", null, null, null, null, null);

            var result = IuliiaTranslator.Translate("тест", scheme);

            Assert.That(result, Is.EqualTo("тест"));
            Assert.That(scheme.Samples, Is.Empty);
        }

        private static Scheme CreateScheme(
            IDictionary<char, string> letters,
            IDictionary<string, string> endings = null)
        {
            return new Scheme(
                "test",
                letters,
                new Dictionary<string, string>(),
                new Dictionary<string, string>(),
                endings ?? new Dictionary<string, string>(),
                null);
        }
    }
}
