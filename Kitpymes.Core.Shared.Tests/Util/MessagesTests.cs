using System;
using System.Linq;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Util
{
    /// <summary>
    /// Cada mensaje cambia según traiga campo, valor o los dos, y lleva lo que recibe.
    /// </summary>
    [TestClass]
    public class MessagesTests
    {
        private const string Campo = "campo-de-prueba";
        private const string Otro = "otro-campo";
        private const string Valor = "valor-de-prueba";

        public static System.Collections.Generic.IEnumerable<object[]> ConValorYCampo =>
        [
            ["Directory", (Func<string?, string?, string>)Messages.Directory],
            ["Email", (Func<string?, string?, string>)Messages.Email],
            ["FileExtension", (Func<string?, string?, string>)Messages.FileExtension],
            ["File", (Func<string?, string?, string>)Messages.File],
            ["Name", (Func<string?, string?, string>)Messages.Name],
            ["Subdomain", (Func<string?, string?, string>)Messages.Subdomain],
        ];

        public static System.Collections.Generic.IEnumerable<object[]> ConCampo =>
        [
            ["InvalidFormat", (Func<string?, string>)Messages.InvalidFormat],
            ["Required", (Func<string?, string>)Messages.Required],
            ["Regex", (Func<string?, string>)Messages.Regex],
            ["NullOrAny", (Func<string?, string>)Messages.NullOrAny],
            ["NullOrEmpty", (Func<string?, string>)Messages.NullOrEmpty],
            ["NotFound", (Func<string?, string>)Messages.NotFound],
            ["Greater", (Func<string?, string>)(c => Messages.Greater(7, c))],
            ["GreaterOrEqual", (Func<string?, string>)(c => Messages.GreaterOrEqual(7, c))],
            ["Less", (Func<string?, string>)(c => Messages.Less(7, c))],
            ["LessOrEqual", (Func<string?, string>)(c => Messages.LessOrEqual(7, c))],
            ["Password", (Func<string?, string>)(c => Messages.Password(7, c))],
            ["InsideRange", (Func<string?, string>)(c => Messages.InsideRange(3, 9, c))],
            ["InsideOrEqualRange", (Func<string?, string>)(c => Messages.InsideOrEqualRange(3, 9, c))],
            ["OutRange", (Func<string?, string>)(c => Messages.OutRange(3, 9, c))],
            ["OutOrEqualRange", (Func<string?, string>)(c => Messages.OutOrEqualRange(3, 9, c))],
        ];

        [TestMethod]
        [DynamicData(nameof(ConValorYCampo))]
        public void ConValorYCampo_CuatroMensajesDistintos(string nombre, Func<string?, string?, string> mensaje)
        {
            var nada = mensaje(null, null);
            var campo = mensaje(null, Campo);
            var valor = mensaje(Valor, null);
            var ambos = mensaje(Valor, Campo);

            Assert.AreEqual(4, new[] { nada, campo, valor, ambos }.Distinct().Count(), nombre);
            Assert.IsFalse(nada.Contains(Campo) || nada.Contains(Valor), nombre);
            StringAssert.Contains(campo, Campo, nombre);
            Assert.IsFalse(campo.Contains(Valor), nombre);
            StringAssert.Contains(valor, Valor, nombre);
            Assert.IsFalse(valor.Contains(Campo), nombre);
            StringAssert.Contains(ambos, Campo, nombre);
            StringAssert.Contains(ambos, Valor, nombre);
            Assert.AreEqual(nada, mensaje(" ", " "), $"{nombre}: un blanco cuenta como vacío.");
        }

        [TestMethod]
        [DynamicData(nameof(ConCampo))]
        public void ConCampo_LlevaElCampoSiLoTiene(string nombre, Func<string?, string> mensaje)
        {
            var sin = mensaje(null);
            var con = mensaje(Campo);

            Assert.AreNotEqual(sin, con, nombre);
            Assert.IsFalse(sin.Contains(Campo), nombre);
            StringAssert.Contains(con, Campo, nombre);
            Assert.AreEqual(sin, mensaje(" "), $"{nombre}: un blanco cuenta como vacío.");
            Assert.IsFalse(con.Contains("{0}") || con.Contains("{1}") || sin.Contains("{0}"), $"{nombre}: queda un hueco sin rellenar.");
        }

        [TestMethod]
        public void Numeros_VanEnElMensaje()
        {
            foreach (var mensaje in new[] { Messages.Greater(7), Messages.GreaterOrEqual(7), Messages.Less(7), Messages.LessOrEqual(7), Messages.Password(7), Messages.Greater(7, Campo), Messages.Less(7, Campo), Messages.Password(7, Campo) })
            {
                StringAssert.Contains(mensaje, "7");
            }

            foreach (var mensaje in new[] { Messages.InsideRange(3, 9), Messages.InsideOrEqualRange(3, 9), Messages.OutRange(3, 9), Messages.OutOrEqualRange(3, 9), Messages.InsideRange(3, 9, Campo), Messages.OutOrEqualRange(3, 9, Campo) })
            {
                StringAssert.Contains(mensaje, "3");
                StringAssert.Contains(mensaje, "9");
            }
        }

        [TestMethod]
        public void Equal_Y_NotEqual_SegunLosCampos()
        {
            foreach (var mensaje in new Func<string?, string?, string>[] { Messages.Equal, Messages.NotEqual })
            {
                var nada = mensaje(null, null);
                var uno = mensaje(Campo, null);
                var dos = mensaje(Campo, Otro);

                Assert.AreEqual(3, new[] { nada, uno, dos }.Distinct().Count());
                Assert.AreEqual(nada, mensaje(null, Otro), "Sin el primer campo, el segundo no cuenta.");
                StringAssert.Contains(uno, Campo);
                StringAssert.Contains(dos, Campo);
                StringAssert.Contains(dos, Otro);
            }

            Assert.AreNotEqual(Messages.Equal(Campo, Otro), Messages.NotEqual(Campo, Otro));
        }
    }
}
