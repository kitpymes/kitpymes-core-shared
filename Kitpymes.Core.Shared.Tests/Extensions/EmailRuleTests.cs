using Kitpymes.Core.Shared.Util;
using Kitpymes.Core.Shared.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    // Regla de formato del correo, la misma en Shared, Validations y Entities (Validations y Entities la copian y la
    // comparan con esta en sus tests). Regla simple: una @, parte local y dominio hechos de trozos no vacíos separados
    // por un punto, el dominio con al menos un punto, sin espacios, caracteres de control ni los especiales de
    // RFC 5322, parte local de 64 como mucho y total de 254. Que el correo exista lo comprueba la activación.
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
        [DataRow(".ana@empresa.com")]
        [DataRow("ana..@empresa.com")]
        [DataRow("an..a@empresa.com")]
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

            for (var i = 0; i < emails.Length; i++)
            {
                Assert.IsFalse(emails[i].ToIsEmail(), "Caso número " + i);
            }
        }

        [TestMethod]
        public void Rejects_Local_Part_Of_65()
        {
            Assert.IsFalse((new string('a', 65) + "@empresa.es").ToIsEmail());
        }

        [TestMethod]
        public void Rejects_Total_Of_255()
        {
            var email = new string('a', 64) + "@" + new string('b', 187) + ".co";

            Assert.AreEqual(255, email.Length);
            Assert.IsFalse(email.ToIsEmail());
        }    }
}
