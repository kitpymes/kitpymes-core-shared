// -----------------------------------------------------------------------
// <copyright file="EmailMaskTests.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Shared.Tests
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Kitpymes.Core.Shared.Extensions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Las máscaras de correo se usan para registros: ningún correo puede salir con su nombre a la vista.
    /// </summary>
    [TestClass]
    public class EmailMaskTests
    {
        [TestMethod]
        [DataRow("a!b#c$d@x.es", "a*****d@x.es")]
        [DataRow("nombre!apellido@empresa.com", "n*************o@empresa.com")]
        [DataRow("o'brien@x.co.uk", "o*****n@x.co.uk")]
        [DataRow("taro.@docomo.ne.jp", "t***.@docomo.ne.jp")]
        [DataRow("ab@x.es", "a*@x.es")]
        [DataRow("a@x.es", "*@x.es")]
        [DataRow("ana.maria.lopez@mail.empresa.com", "a*************z@mail.empresa.com")]
        [DataRow("a@b@c.com", "a*b@c.com")]
        [DataRow("\"ana maria\"@x.es", "\"a*******a\"@x.es")]
        [DataRow("ana", "a*a")]
        [DataRow("@x.es", "@x.es")]
        [DataRow("ana@", "a*a@")]
        public void ToEmailMaskUserName_HidesTheWholeUserName(string value, string expected)
            => Assert.AreEqual(expected, value.ToEmailMaskUserName());

        [TestMethod]
        [DataRow("ana.maria.lopez@empresa.com", "a*************z@e*****a.com")]
        [DataRow("ana-maria@mi-empresa.com", "a*******a@m********a.com")]
        [DataRow("x+y@empresa.com", "x*y@e*****a.com")]
        [DataRow("ana@mail.empresa.com", "a*a@m**l.e*****a.com")]
        [DataRow("ab@x.co.uk", "a*@*.c*.uk")]
        [DataRow("a!b#c$d@x.es", "a*****d@*.es")]
        [DataRow("ana@localhost", "a*a@l*******t")]
        [DataRow("ana", "a*a")]
        public void ToEmailMaskUserNameAndDomain_HidesUserNameAndEveryDomainLabelButTheLast(string value, string expected)
            => Assert.AreEqual(expected, value.ToEmailMaskUserNameAndDomain());

        [TestMethod]
        [DataRow("ana.maria@empresa.com", "a*a.m***a@e*****a.c*m")]
        [DataRow("ana.b.de@x.es", "a*a.*.d*@*.e*")]
        [DataRow("a!b#c$d@mi-empresa.museum", "a*****d@m********a.m****m")]
        [DataRow("ana", "a*a")]
        public void ToEmailMaskUserNameAndDomainAndExtension_HidesEverything(string value, string expected)
            => Assert.AreEqual(expected, value.ToEmailMaskUserNameAndDomainAndExtension());

        [TestMethod]
        [DataRow("ana@gmail.com, luis@gmail.com", "a*a@gmail.com, l**s@gmail.com")]
        [DataRow("Ana <ana@gmail.com>", "Ana <a*a@gmail.com>")]
        [DataRow("  ana@gmail.com\n", "  a*a@gmail.com\n")]
        [DataRow("ana@gmail.com;", "a*a@gmail.com;")]
        [DataRow("dice \"hola\" ana@gmail.com", "dice \"hola\" a*a@gmail.com")]
        [DataRow("to=\"ana maria\"@x.es", "to=\"a*******a\"@x.es")]
        [DataRow("mailto:ana@gmail.com", "mailto:a*a@gmail.com")]
        [DataRow("[ana@gmail.com]", "[a*a@gmail.com]")]
        [DataRow("{\"email\":\"ana@gmail.com\",\"n\":1}", "{\"email\":\"a*a@gmail.com\",\"n\":1}")]
        [DataRow("clave=ana@gmail.com", "c*******a@gmail.com")]
        public void ToEmailMask_WithSeveralEmailsOrText_MasksEachEmail(string value, string expected)
            => Assert.AreEqual(expected, value.ToEmailMaskUserName());

        [TestMethod]
        public void ToEmailMask_WithNameNextToTheEmail_HidesItExceptInUserName()
        {
            var value = "Ana Pérez <ana@gmail.com>";

            Assert.AreEqual("Ana Pérez <a*a@gmail.com>", value.ToEmailMaskUserName());
            Assert.AreEqual("A*a P***z <a*a@g***l.com>", value.ToEmailMaskUserNameAndDomain());
            Assert.AreEqual("A*a P***z <a*a@g***l.c*m>", value.ToEmailMaskUserNameAndDomainAndExtension());
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("  ")]
        public void ToEmailMask_WithoutText_ReturnsTheSame(string? value)
        {
            Assert.AreEqual(value, value.ToEmailMaskUserName());
            Assert.AreEqual(value, value.ToEmailMaskUserNameAndDomain());
            Assert.AreEqual(value, value.ToEmailMaskUserNameAndDomainAndExtension());
        }

        [TestMethod]
        public void ToEmailMask_WithReplace_UsesItInTheThree()
        {
            Assert.AreEqual("a#a@gmail.com", "ana@gmail.com".ToEmailMaskUserName('#'));
            Assert.AreEqual("a#a@g###l.com", "ana@gmail.com".ToEmailMaskUserNameAndDomain('#'));
            Assert.AreEqual("a#a@g###l.c#m", "ana@gmail.com".ToEmailMaskUserNameAndDomainAndExtension('#'));
            Assert.AreEqual("ana@gmail.com", "ana@gmail.com".ToEmailMaskUserName(default), "Sin carácter no enmascara.");
        }

        [TestMethod]
        [Timeout(10000)]
        [DataRow("\" ")]
        [DataRow("\"")]
        [DataRow("a@")]
        [DataRow("a.")]
        public void ToEmailMask_WithAHugeText_DoesNotRereadIt(string part)
        {
            // Con coste cuadrático, dos millones de caracteres tardarían minutos.
            var value = string.Concat(Enumerable.Repeat(part, 1_000_000));

            Assert.AreEqual(value.Length, value.ToEmailMaskUserName()!.Length);
            Assert.AreEqual(value.Length, value.ToEmailMaskUserNameAndDomainAndExtension()!.Length);
        }

        [TestMethod]
        public void ToEmailMask_WithSurrogatePair_DoesNotCutIt()
        {
            var value = "\U0001F600na\U0001F600@x.es";

            Assert.AreEqual("******@x.es", value.ToEmailMaskUserName());
        }

        /// <summary>
        /// Los correos que ya se tapaban bien (letras y dígitos, trozos de tres o más) salen idénticos a la 3.0.0.
        /// </summary>
        [TestMethod]
        public void ToEmailMask_WithEmailsThatAlreadyWorked_ReturnsTheSameAsBefore()
        {
            var random = new Random(20261221);
            string Word() => new(Enumerable.Range(0, random.Next(3, 12)).Select(_ => "abcdefghijklmnopqrstuvwxyz0123456789"[random.Next(36)]).ToArray());
            static string Before(string value, string pattern) => Regex.Replace(value, pattern, m => new string('*', m.Length));

            for (var i = 0; i < 2000; i++)
            {
                var value = $"{Word()}@{Word()}.com";

                Assert.AreEqual(Before(value, @"(?<=[\w]{1})[\w-\._\+%]*(?=[\w]{1}@)"), value.ToEmailMaskUserName());
                Assert.AreEqual(Before(value, @"(?<=(?:^|@)[^.]*)\B.\B"), value.ToEmailMaskUserNameAndDomain());
                Assert.AreEqual(Before(value, @"(?<=(?:^|@)[^.]*)\B.\B|(?<=[\w]{1})[\w-\+%]*(?=[\w]{1})"), value.ToEmailMaskUserNameAndDomainAndExtension());

                var dots = $"{Word()}.{Word()}@{Word()}.com";

                Assert.AreEqual(Before(dots, @"(?<=[\w]{1})[\w-\._\+%]*(?=[\w]{1}@)"), dots.ToEmailMaskUserName());
                Assert.AreEqual(Before(dots, @"(?<=(?:^|@)[^.]*)\B.\B|(?<=[\w]{1})[\w-\+%]*(?=[\w]{1})"), dots.ToEmailMaskUserNameAndDomainAndExtension());
            }
        }
    }
}
