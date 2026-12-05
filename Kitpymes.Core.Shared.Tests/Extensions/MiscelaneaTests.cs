using System;
using System.Globalization;
using System.Linq;
using Kitpymes.Core.Shared.Extensions;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// Formato de duraciones, constantes de un tipo, enteros a enumerados, JSON, entornos, Verify y texto.
    /// </summary>
    [TestClass]
    public class MiscelaneaTests
    {
        public enum Color
        {
            Rojo = 1,
            Verde = 2,
        }

        [TestMethod]
        public void TimeSpan_ToFormat_SoloLasPartesQueHay()
        {
            Assert.AreEqual("1d - 2h:3m:4s", new TimeSpan(1, 2, 3, 4).ToFormat());
            Assert.AreEqual("- 2h::4s", new TimeSpan(0, 2, 0, 4).ToFormat());
            Assert.AreEqual("3d - :5m:", new TimeSpan(3, 0, 5, 0).ToFormat());
            Assert.AreEqual("- ::", TimeSpan.Zero.ToFormat());
        }

        [TestMethod]
        public void Type_ToDictionary()
        {
            Assert.IsNull(((Type)null!).ToDictionary());
            Assert.IsNotNull(typeof(Constantes).ToDictionary());
        }

        [TestMethod]
        public void Type_ToDefaultValue()
        {
            Assert.IsNull(((Type)null!).ToDefaultValue());
            Assert.AreEqual(0, typeof(int).ToDefaultValue());
            Assert.IsNull(typeof(string).ToDefaultValue());
        }

        [TestMethod]
        public void Type_ToAllPublicConstantValues_SoloConstantesDelTipo()
        {
            CollectionAssert.AreEquivalent(new[] { "uno", "dos", "base" }, typeof(Constantes).ToAllPublicConstantValues<string>().ToArray());
            CollectionAssert.AreEquivalent(new[] { "uno", "base" }, typeof(Constantes).ToAllPublicConstantValues("dos").ToArray());
            CollectionAssert.AreEquivalent(new[] { 7 }, typeof(Constantes).ToAllPublicConstantValues<int>().ToArray());
        }

        [TestMethod]
        public void Integer_ToStringFormat_UsaElProveedor()
        {
            var formato = new NumberFormatInfo { NegativeSign = "~" };

            Assert.AreEqual("~5", (-5).ToStringFormat(formato));
            Assert.AreEqual((-5).ToString(CultureInfo.CurrentCulture), (-5).ToStringFormat());
        }

        [TestMethod]
        public void Integer_ToEnum()
        {
            Assert.AreEqual(Color.Verde, ((int?)2).ToEnum<Color>());
            Assert.AreEqual(Color.Rojo, ((int?)9).ToEnum(Color.Rojo), "Un valor que no existe da el de por defecto.");
            Assert.AreEqual(Color.Verde, ((int?)null).ToEnum(Color.Verde), "Null da el de por defecto.");
        }

        [TestMethod]
        public void Json_IdaYVuelta_SinEscaparYConSangria()
        {
            var json = new Dato { Nombre = "Ñandú" }.ToSerialize();

            StringAssert.Contains(json, "Ñandú", "Escapa los caracteres no ASCII.");
            StringAssert.Contains(json, "\n", "No sangra.");
            Assert.AreEqual("Ñandú", json.ToDeserialize<Dato>()!.Nombre);
            Assert.ThrowsExactly<SharedException>(() => ((Dato)null!).ToSerialize());
            Assert.ThrowsExactly<SharedException>(() => " ".ToDeserialize<Dato>());
        }

        [TestMethod]
        public void AppEnvironment_NombresCortos()
        {
            CollectionAssert.AreEqual(new[] { "DEV", "TEST", "STAG", "PROD" }, AppEnvironment.All.Select(x => x.ShortName).ToArray());
#pragma warning disable KPY0002 // Se prueba el obsoleto mientras exista.
            CollectionAssert.AreEqual(
                new[] { "DEV", "TEST", "STAG", "PROD" },
                new[] { Kitpymes.Core.Shared.Util.Environment.Development, Kitpymes.Core.Shared.Util.Environment.Testing, Kitpymes.Core.Shared.Util.Environment.Staging, Kitpymes.Core.Shared.Util.Environment.Production }.Select(x => x.ShortName).ToArray());
#pragma warning restore KPY0002
        }

        [TestMethod]
        public void Verify_ToThrowIf()
        {
            Assert.AreEqual("motivo", Assert.ThrowsExactly<SharedException>(() => Verify.ToThrowIf("motivo", () => true)).Message);
            Action noLanza = () => Verify.ToThrowIf("motivo", () => false);
            noLanza();
            Assert.AreEqual("motivo", Assert.ThrowsExactly<InvalidOperationException>(() => Verify.ToThrowIf<InvalidOperationException>("motivo", () => true)).Message);
            Action noLanzaTipo = () => Verify.ToThrowIf<InvalidOperationException>("motivo", () => false);
            noLanzaTipo();
        }

        [TestMethod]
        public void String_ToGuid()
        {
            var guid = Guid.NewGuid();

            Assert.AreEqual(guid, guid.ToString().ToGuid());
            Assert.IsNull(Guid.Empty.ToString().ToGuid());
            Assert.IsNull(" ".ToGuid());
            Assert.IsNull("no-es-guid".ToGuid());

            Assert.IsTrue(guid.ToString().ToTryParseGuid(out var leido));
            Assert.AreEqual(guid, leido);
            Assert.IsFalse(Guid.Empty.ToString().ToTryParseGuid(out leido));
            Assert.IsNull(leido);
            Assert.IsFalse(((string?)null).ToTryParseGuid(out leido));
            Assert.IsFalse("x".ToTryParseGuid(out _));
        }

        [TestMethod]
        public void String_ToDefaultIfNullOrEmpty()
        {
            Assert.AreEqual("valor", "valor".ToDefaultIfNullOrEmpty("defecto"));
            Assert.AreEqual("defecto", " ".ToDefaultIfNullOrEmpty("defecto"));
            Assert.ThrowsExactly<SharedException>(() => ((string?)null).ToDefaultIfNullOrEmpty(" "));
        }

        [TestMethod]
        public void String_ToRemoveYToReplace()
        {
            Assert.AreEqual("ac", "abcb".ToRemove("b"));
            Assert.AreEqual("abc", "abc".ToRemove());
            Assert.AreEqual(" ", " ".ToRemove(" "), "Un texto vacío no se toca.");
            Assert.IsNull(((string?)null).ToReplace("*", 0, 1));
            Assert.AreEqual("abc", "abc".ToReplace(" ", 0, 1), "Sin sustituto no cambia.");
            Assert.AreEqual("a*c", "abc".ToReplace("*", 1, 1));
            Assert.AreEqual("ab*", "abc".ToReplace("*", 2, 1), "Hasta el final justo no es pasarse.");
            Assert.AreEqual("***", "abc".ToReplace("*", 2, 2), "Pasarse del final sustituye todo.");
        }

        [TestMethod]
        public void String_ToReplaceSpecialChars()
        {
            Assert.AreEqual("Nandu", "Ñandú".ToReplaceSpecialChars());
            Assert.AreEqual("anaejemplo.com", "ana@ejemplo.com".ToReplaceSpecialChars("."));
            Assert.AreEqual("ana@ejemplo.com", "ana@ejemplo.com".ToReplaceSpecialChars("@", "."));
            Assert.AreEqual("anaejemplocom", "ana@ejemplo.com".ToReplaceSpecialChars([]));
        }

        [TestMethod]
        public void String_ToEmailMask()
        {
            Assert.AreEqual("a*a@kitpymes.com", "ana@kitpymes.com".ToEmailMaskUserName());
            Assert.AreEqual("a#a@kitpymes.com", "ana@kitpymes.com".ToEmailMaskUserName('#'));
            Assert.AreEqual("ana@kitpymes.com", "ana@kitpymes.com".ToEmailMask(" ", '*'), "Sin patrón no enmascara.");
            Assert.AreEqual("ana@kitpymes.com", "ana@kitpymes.com".ToEmailMask("n", default), "Sin carácter no enmascara.");
            Assert.AreEqual(" ", " ".ToEmailMask("n", '*'));
        }

        [TestMethod]
        public void String_ToFirstLetter()
        {
            Assert.AreEqual("Ana", "ana".ToFirstLetterUpper());
            Assert.AreEqual("aNA", "ANA".ToFirstLetterLower());
            Assert.ThrowsExactly<SharedException>(() => ((string?)null).ToFirstLetterUpper());
            Assert.ThrowsExactly<SharedException>(() => " ".ToFirstLetterLower());
            Assert.ThrowsExactly<SharedException>(() => ((string?)null).ToContentType());
        }

        public class ConstantesBase
        {
            public const string Base = "base";
        }

        public class Constantes : ConstantesBase
        {
            public const string Uno = "uno";
            public const string Dos = "dos";
            public const int Siete = 7;
            public static readonly string NoEsConstante = "estática";

            public string Propiedad { get; set; } = "p";
        }

        public class Dato
        {
            public string? Nombre { get; set; }
        }
    }
}
