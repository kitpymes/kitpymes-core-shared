using System;
using System.Text.RegularExpressions;
using Kitpymes.Core.Shared.Util;
using Kitpymes.Core.Shared.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    // Regla de formato del correo, la misma en Shared, Validations y Entities (las dos la copian y la comparan con
    // esta en sus tests): una @, parte local y dominio hechos de trozos no vacíos separados por un punto, el dominio con
    // al menos un punto, sin espacios, caracteres de control o invisibles de formato ni los especiales de RFC 5322; como
    // mucho 64 caracteres antes de la @ y 254 en total, y sin salto de línea al final (comprobado fuera de la expresión).
    // Que el correo exista lo comprueba la activación.
    [TestClass]
    public class EmailRuleTests
    {
        [TestMethod]
        [DataRow("ana+facturas@gmail.com")]
        [DataRow("ana@dominio.info")]
        [DataRow("ana@estudio.travel")]
        [DataRow("ana@tienda.online")]
        [DataRow("ana@empresa.com.ar")]
        [DataRow("ana@ayto.gob.es")]
        [DataRow("ana@uni.ac.uk")]
        [DataRow("ana@mail.empresa.com")]
        [DataRow("ana@a.b.c.empresa.es")]
        [DataRow("o'neil@empresa.ie")]
        [DataRow("ana_lopez-g@empresa.es")]
        [DataRow("ANA@EMPRESA.ES")]
        [DataRow("ana@xn--and-6ma2c.com")]
        [DataRow("1234@empresa.es")]
        [DataRow("a@b.co")]
        [DataRow("ana.lopez@empresa.es")]
        [DataRow("josé@empresa.es")]
        [DataRow("ana@ñandú.es")]
        [DataRow("a@b.c")]
        [DataRow("taro.@docomo.ne.jp")]
        [DataRow("a%b/c?d!e#f$g&h*i=j^k{l}m|n~o`p@empresa.es")]
        [DataRow("ana@emp%resa.com")]

        // Estos dos no existen: no se rechazan por formato, los para la activación.
        [DataRow("ana@-empresa.com")]
        [DataRow("ana@empresa-.com")]
        public void Accepts(string email)
        {
            Assert.IsTrue(email.ToIsEmail(), email);
            Assert.AreEqual(email, email.ToThrowIfNotEmail());
        }

        [TestMethod]
        public void Accepts_The_Longest()
        {
            var email = new string('a', 64) + "@" + new string('b', 186) + ".co";

            Assert.AreEqual(254, email.Length);
            Assert.IsTrue(email.ToIsEmail());
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("ana")]
        [DataRow("a@b@c.com")]
        [DataRow("ana@empresa")]
        [DataRow("ana@.com")]
        [DataRow("ana@empresa.")]
        [DataRow("ana@empresa..com")]
        [DataRow("@empresa.com")]
        [DataRow("ana lopez@empresa.com")]
        [DataRow(" ana@empresa.com")]
        [DataRow("ana@empresa.com ")]
        [DataRow("<ana@empresa.com>")]
        [DataRow("Ana <ana@empresa.com>")]
        [DataRow("a,b@empresa.com")]
        [DataRow("\"ana\"@empresa.com")]
        [DataRow("ana@[1.2.3.4]")]
        [DataRow("ana;b@empresa.com")]
        public void Rejects(string? email)
        {
            Assert.IsFalse(email.ToIsEmail(), email);
            Assert.ThrowsExactly<SharedException>(() => email.ToThrowIfNotEmail());
        }

        // Saltos de línea, caracteres de control, invisibles o sueltos: en el código y no en DataRow, porque el nombre
        // del caso los llevaría al informe de pruebas.
        [TestMethod]
        public void Rejects_Control_And_Invisible_Characters()
        {
            var emails = new[]
            {
                "ana@empresa.com\r\nBcc: otro@empresa.com",
                "ana\t@empresa.com",
                "ana\u0000@empresa.com",
                "ana@empresa.com\u00A0",
                "ana@empresa.com\u2028",
                "ana\u200B@empresa.com",
                "ana@\u202Emoc.asrepme",
                "\uFEFFana@empresa.com",
                "ana\u00AD@empresa.com",
                "ana\uD800@empresa.com",
            };

            for (var i = 0; i < emails.Length; i++)
            {
                Assert.IsFalse(emails[i].ToIsEmail(), "Caso número " + i);
            }
        }

        // Desde la 3.0.0 se rechazan: los aceptaba la regla anterior, pero no se pueden enviar o pasan de los límites de
        // RFC 5321 (64 en la parte local, 254 en total). Los límites se comprueban fuera de la expresión.
        [TestMethod]
        public void Rejects_What_Only_The_Previous_Rule_Accepted()
        {
            var emails = new[]
            {
                ".ana@empresa.com",
                "ana..@empresa.com",
                "an..a@empresa.com",
                "ana@empresa.com\n",
                new string('a', 65) + "@empresa.es",
                new string('a', 64) + "@" + new string('b', 187) + ".co",
            };

            for (var i = 0; i < emails.Length; i++)
            {
                Assert.IsFalse(emails[i].ToIsEmail(), "Caso número " + i);
                Assert.ThrowsExactly<SharedException>(() => emails[i].ToThrowIfNotEmail(), "Caso número " + i);
            }
        }

        // La expresión pública ya no lleva la regla anterior: lo que sólo aceptaba aquélla no casa.
        [TestMethod]
        public void Public_Expression_Has_Not_The_Previous_Rule()
        {
            var regex = new Regex(Regexp.ForEmail, RegexOptions.CultureInvariant);

            Assert.IsFalse(regex.IsMatch(".ana@empresa.com"));
            Assert.IsFalse(regex.IsMatch("an..a@empresa.com"));
            Assert.IsTrue(regex.IsMatch("ana@empresa.com"));
        }

        // La 3.0.0 sólo estrecha: todo lo que acepta lo aceptaba la 2.1.2 (su expresión, copiada aquí tal cual). Con la lista
        // de casos del pedido y un lote de direcciones generadas.
        private const string Rule212 = @"(?:^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$)|(?:^[^\s\x85\uFEFF\x00-\x1F\x7F-\x9F\u00AD\u0600-\u0605\u061C\u06DD\u070F\u0890\u0891\u08E2\u180E\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u206F\uFFF9-\uFFFB\uD800-\uDFFF\uE000-\uF8FF@""\(\),:;<>\[\]\\.]+(?:\.[^\s\x85\uFEFF\x00-\x1F\x7F-\x9F\u00AD\u0600-\u0605\u061C\u06DD\u070F\u0890\u0891\u08E2\u180E\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u206F\uFFF9-\uFFFB\uD800-\uDFFF\uE000-\uF8FF@""\(\),:;<>\[\]\\.]+)*\.?@[^\s\x85\uFEFF\x00-\x1F\x7F-\x9F\u00AD\u0600-\u0605\u061C\u06DD\u070F\u0890\u0891\u08E2\u180E\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u206F\uFFF9-\uFFFB\uD800-\uDFFF\uE000-\uF8FF@""\(\),:;<>\[\]\\.]+(?:\.[^\s\x85\uFEFF\x00-\x1F\x7F-\x9F\u00AD\u0600-\u0605\u061C\u06DD\u070F\u0890\u0891\u08E2\u180E\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u206F\uFFF9-\uFFFB\uD800-\uDFFF\uE000-\uF8FF@""\(\),:;<>\[\]\\.]+)+$)";

        private static readonly string[] RequestCases =
        {
            "ana+facturas@gmail.com",
            "ana@dominio.info",
            "ana@estudio.travel",
            "ana@tienda.online",
            "ana@empresa.com.ar",
            "ana@ayto.gob.es",
            "ana@uni.ac.uk",
            "ana@mail.empresa.com",
            "ana@a.b.c.empresa.es",
            "o'neil@empresa.ie",
            "ana_lopez-g@empresa.es",
            "ANA@EMPRESA.ES",
            "ana@xn--and-6ma2c.com",
            "1234@empresa.es",
            "a@b.co",
            "ana.lopez@empresa.es",
            "josé@empresa.es",
            "ana@ñandú.es",
            "a@b.c",
            "taro.@docomo.ne.jp",
            "ana@-empresa.com",
            "ana@empresa-.com",
            "ana",
            "a@b@c.com",
            "ana@empresa",
            "ana@.com",
            "ana@empresa.",
            "ana@empresa..com",
            ".ana@empresa.com",
            "ana..@empresa.com",
            "an..a@empresa.com",
            "@empresa.com",
            "ana lopez@empresa.com",
            " ana@empresa.com",
            "ana@empresa.com ",
            "<ana@empresa.com>",
            "Ana <ana@empresa.com>",
            "a,b@empresa.com",
            "\"ana\"@empresa.com",
            "ana@[1.2.3.4]",
            "ana;b@empresa.com",
            "ana@empresa.com\n",
            "ana@empresa.com\r\nBcc: otro@empresa.com",
            "ana\t@empresa.com",
            "ana\u0000@empresa.com",
            "ana@empresa.com\u00A0",
            "ana@empresa.com\u2028",
            "ana\u200B@empresa.com",
            "ana@\u202Emoc.asrepme",
            "\uFEFFana@empresa.com",
            "ana\u00AD@empresa.com",
            "ana\uD800@empresa.com",
        };

        [TestMethod]
        public void Only_Narrows_The_2_1_2_Rule()
        {
            var previous = new Regex(Rule212, RegexOptions.CultureInvariant);
            var random = new Random(20261210);
            var alphabet = "abcxyz0189_.-ñéü\u0301\u00AA\u2160\u203F\u0663日@+'%".ToCharArray();
            var accepted = 0;

            string Part(int max)
            {
                var chars = new char[random.Next(1, max)];

                for (var k = 0; k < chars.Length; k++)
                {
                    chars[k] = alphabet[random.Next(alphabet.Length)];
                }

                return new string(chars);
            }

            void Check(string email)
            {
                if (email.ToIsEmail())
                {
                    accepted++;
                    Assert.IsTrue(previous.IsMatch(email), "La 2.1.2 no lo aceptaba: " + email);
                }
            }

            foreach (var email in RequestCases)
            {
                Check(email);
            }

            for (var i = 0; i < 100000; i++)
            {
                Check(Part(9) + "@" + Part(6) + "." + Part(4) + (random.Next(3) == 0 ? "." + Part(4) : string.Empty) + (random.Next(40) == 0 ? "\n" : string.Empty));
            }

            // Sin direcciones aceptadas, el test no mediría nada.
            Assert.IsTrue(accepted > 2000, "Aceptadas: " + accepted);
        }

        // Sin comprobaciones hacia delante, la expresión vale también con NonBacktracking (como la anterior).
        [TestMethod]
        public void Works_With_NonBacktracking()
        {
            var regex = new Regex(Regexp.ForEmail, RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

            Assert.IsTrue(regex.IsMatch("ana+facturas@gmail.com"));
            Assert.IsTrue(regex.IsMatch("ana@kitpymes.com"));
            Assert.IsFalse(regex.IsMatch("ana lopez@empresa.com"));
        }
    }
}
