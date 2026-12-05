using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kitpymes.Core.Shared.Extensions;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// Comparaciones de VerifyExtensions en el borde (5 contra 4, 5 y 6) para cada tipo que admiten, rangos, nulos y
    /// colecciones vacías, y que cada ToThrowIf lanza justo cuando su ToIs dice que sí.
    /// </summary>
    [TestClass]
    public class VerifyComparisonTests
    {
        private const long Limite = 5;

        public enum Nivel
        {
            Cero = 0,
            Cuatro = 4,
            Cinco = 5,
            Seis = 6,
        }

        // Por tipo: un valor por debajo del límite, el límite y uno por encima.
        public static IEnumerable<object[]> Tipos =>
        [
            ["enum", Nivel.Cuatro, Nivel.Cinco, Nivel.Seis],
            ["string", "aaaa", "aaaaa", "aaaaaa"],
            ["sbyte", (sbyte)4, (sbyte)5, (sbyte)6],
            ["short", (short)4, (short)5, (short)6],
            ["int", 4, 5, 6],
            ["long", 4L, 5L, 6L],
            ["byte", (byte)4, (byte)5, (byte)6],
            ["ushort", (ushort)4, (ushort)5, (ushort)6],
            ["uint", 4U, 5U, 6U],
            ["ulong", 4UL, 5UL, 6UL],
            ["char", (char)4, (char)5, (char)6],
            ["float", 4.9f, 5f, 5.1f],
            ["double", 4.9d, 5d, 5.1d],
            ["decimal", 4.9m, 5m, 5.1m],
            ["array", new int[4], new int[5], new int[6]],
            ["collection", new List<int>(new int[4]), new List<int>(new int[5]), new List<int>(new int[6])],
            ["enumerable", Iterar(4), Iterar(5), Iterar(6)],
        ];

        [TestMethod]
        [DynamicData(nameof(Tipos))]
        public void Greater_EnElBorde(string tipo, object debajo, object igual, object encima)
        {
            Assert.IsFalse(debajo.ToIsGreater(Limite), tipo);
            Assert.IsFalse(igual.ToIsGreater(Limite), tipo);
            Assert.IsTrue(encima.ToIsGreater(Limite), tipo);

            Assert.IsFalse(debajo.ToIsGreaterOrEqual(Limite), tipo);
            Assert.IsTrue(igual.ToIsGreaterOrEqual(Limite), tipo);
            Assert.IsTrue(encima.ToIsGreaterOrEqual(Limite), tipo);
        }

        [TestMethod]
        [DynamicData(nameof(Tipos))]
        public void Less_EnElBorde(string tipo, object debajo, object igual, object encima)
        {
            Assert.IsTrue(debajo.ToIsLess(Limite), tipo);
            Assert.IsFalse(igual.ToIsLess(Limite), tipo);
            Assert.IsFalse(encima.ToIsLess(Limite), tipo);

            Assert.IsTrue(debajo.ToIsLessOrEqual(Limite), tipo);
            Assert.IsTrue(igual.ToIsLessOrEqual(Limite), tipo);
            Assert.IsFalse(encima.ToIsLessOrEqual(Limite), tipo);
        }

        [TestMethod]
        [DynamicData(nameof(Tipos))]
        public void Rangos_EnElBorde(string tipo, object debajo, object igual, object encima)
        {
            // Rango (4, 6) para enteros; con decimales, los bordes son 4 y 6 igual.
            Assert.IsTrue(igual.ToIsInsideRange(Limite - 1, Limite + 1), tipo);
            Assert.IsFalse(igual.ToIsInsideRange(Limite, Limite + 1), tipo);
            Assert.IsFalse(igual.ToIsInsideRange(Limite - 1, Limite), tipo);
            Assert.IsTrue(igual.ToIsInsideOrEqualRange(Limite, Limite), tipo);
            Assert.IsFalse(encima.ToIsInsideOrEqualRange(Limite - 1, Limite), tipo);
            Assert.IsFalse(debajo.ToIsInsideOrEqualRange(Limite, Limite + 1), tipo);

            Assert.IsTrue(encima.ToIsOutRange(Limite - 1, Limite), tipo);
            Assert.IsTrue(debajo.ToIsOutRange(Limite, Limite + 1), tipo);
            Assert.IsFalse(igual.ToIsOutRange(Limite, Limite), tipo);
            Assert.IsTrue(igual.ToIsOutOrEqualRange(Limite, Limite + 1), tipo);
            Assert.IsTrue(igual.ToIsOutOrEqualRange(Limite - 1, Limite), tipo);
            Assert.IsFalse(igual.ToIsOutOrEqualRange(Limite - 1, Limite + 1), tipo);
        }

        [TestMethod]
        [DynamicData(nameof(Tipos))]
        public void ToThrowIf_LanzaCuandoElToIsDiceQueSi(string tipo, object debajo, object igual, object encima)
        {
            Assert.AreSame(igual, igual.ToThrowIfGreater(Limite), tipo);
            Assert.ThrowsExactly<SharedException>(() => encima.ToThrowIfGreater(Limite), tipo);
            Assert.AreSame(debajo, debajo.ToThrowIfGreaterOrEqual(Limite), tipo);
            Assert.ThrowsExactly<SharedException>(() => igual.ToThrowIfGreaterOrEqual(Limite), tipo);

            Assert.AreSame(igual, igual.ToThrowIfLess(Limite), tipo);
            Assert.ThrowsExactly<SharedException>(() => debajo.ToThrowIfLess(Limite), tipo);
            Assert.AreSame(encima, encima.ToThrowIfLessOrEqual(Limite), tipo);
            Assert.ThrowsExactly<SharedException>(() => igual.ToThrowIfLessOrEqual(Limite), tipo);

            Assert.ThrowsExactly<SharedException>(() => igual.ToThrowIfInsideRange(Limite - 1, Limite + 1), tipo);
            Assert.AreSame(encima, encima.ToThrowIfInsideRange(Limite - 1, Limite), tipo);
            Assert.ThrowsExactly<SharedException>(() => igual.ToThrowIfInsideOrEqualRange(Limite, Limite), tipo);
            Assert.AreSame(encima, encima.ToThrowIfInsideOrEqualRange(Limite - 1, Limite), tipo);
            Assert.ThrowsExactly<SharedException>(() => encima.ToThrowIfOutRange(Limite - 1, Limite), tipo);
            Assert.AreSame(igual, igual.ToThrowIfOutRange(Limite - 1, Limite + 1), tipo);
            Assert.ThrowsExactly<SharedException>(() => igual.ToThrowIfOutOrEqualRange(Limite, Limite + 1), tipo);
            Assert.AreSame(igual, igual.ToThrowIfOutOrEqualRange(Limite - 1, Limite + 1), tipo);
        }

        [TestMethod]
        public void ToThrowIf_MensajeConElNombreDelArgumento()
        {
            var cantidad = 9;

            var mayor = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfGreater(Limite));
            var menor = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfLess(10));
            var mayorIgual = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfGreaterOrEqual(9));
            var menorIgual = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfLessOrEqual(9));
            var dentro = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfInsideRange(8, 10));
            var dentroIgual = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfInsideOrEqualRange(9, 10));
            var fuera = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfOutRange(1, 2));
            var fueraIgual = Assert.ThrowsExactly<SharedException>(() => cantidad.ToThrowIfOutOrEqualRange(9, 10));

            Assert.AreEqual(Messages.Greater(Limite, nameof(cantidad)), mayor.Message);
            Assert.AreEqual(Messages.Less(10, nameof(cantidad)), menor.Message);
            Assert.AreEqual(Messages.GreaterOrEqual(9, nameof(cantidad)), mayorIgual.Message);
            Assert.AreEqual(Messages.LessOrEqual(9, nameof(cantidad)), menorIgual.Message);
            Assert.AreEqual(Messages.InsideRange(8, 10, nameof(cantidad)), dentro.Message);
            Assert.AreEqual(Messages.InsideOrEqualRange(9, 10, nameof(cantidad)), dentroIgual.Message);
            Assert.AreEqual(Messages.OutRange(1, 2, nameof(cantidad)), fuera.Message);
            Assert.AreEqual(Messages.OutOrEqualRange(9, 10, nameof(cantidad)), fueraIgual.Message);
        }

        [TestMethod]
        public void TipoNoAdmitido_NuncaCumple()
        {
            var fecha = DateTime.UtcNow;

            Assert.IsFalse(fecha.ToIsGreater(0));
            Assert.IsFalse(fecha.ToIsGreaterOrEqual(0));
            Assert.IsFalse(fecha.ToIsLess(long.MaxValue));
            Assert.IsFalse(fecha.ToIsLessOrEqual(long.MaxValue));
        }

        [TestMethod]
        public void Comparaciones_ConNulo_Lanzan()
        {
            object? nulo = null;

            Assert.ThrowsExactly<SharedException>(() => nulo.ToIsGreater(0));
            Assert.ThrowsExactly<SharedException>(() => nulo.ToIsGreaterOrEqual(0));
            Assert.ThrowsExactly<SharedException>(() => nulo.ToIsLess(0));
            Assert.ThrowsExactly<SharedException>(() => nulo.ToIsLessOrEqual(0));
        }

        [TestMethod]
        public void NullOrEmpty()
        {
            Assert.IsTrue(((object?)null).ToIsNullOrEmpty());
            Assert.IsTrue(" ".ToIsNullOrEmpty());
            Assert.IsTrue(Guid.Empty.ToIsNullOrEmpty());
            Assert.IsFalse(Guid.NewGuid().ToIsNullOrEmpty());
            Assert.IsFalse("x".ToIsNullOrEmpty());
            Assert.IsFalse(0.ToIsNullOrEmpty());

            string? nombre = " ";
            var exception = Assert.ThrowsExactly<SharedException>(() => nombre.ToThrowIfNullOrEmpty());
            Assert.AreEqual(Messages.NullOrEmpty(nameof(nombre)), exception.Message);
            Assert.AreEqual("propio", Assert.ThrowsExactly<SharedException>(() => nombre.ToThrowIfNullOrEmpty(message: "propio")).Message);
            Assert.AreEqual("x", "x".ToThrowIfNullOrEmpty());
        }

        [TestMethod]
        public void NullOrEmptyCollection()
        {
            Assert.IsTrue(((IEnumerable?)null).ToIsNullOrEmptyCollection());
            Assert.IsTrue(" ".ToIsNullOrEmptyCollection());
            Assert.IsFalse("x".ToIsNullOrEmptyCollection());
            Assert.IsTrue(new List<int>().ToIsNullOrEmptyCollection());
            Assert.IsFalse(new List<int> { 1 }.ToIsNullOrEmptyCollection());
            Assert.IsTrue(Iterar(0).ToIsNullOrEmptyCollection());
            Assert.IsFalse(Iterar(1).ToIsNullOrEmptyCollection());

            var vacia = new Contada(0);
            var llena = new Contada(2);
            Assert.IsTrue(vacia.ToIsNullOrEmptyCollection());
            Assert.IsFalse(llena.ToIsNullOrEmptyCollection());
            Assert.AreEqual(1, vacia.Liberados, "No libera el enumerador.");
            Assert.AreEqual(1, llena.Liberados, "No libera el enumerador.");
            Assert.AreEqual(1, llena.Leidos, "Lee más de un elemento para saber si está vacía.");

            IEnumerable<int>? lista = new List<int>();
            var exception = Assert.ThrowsExactly<SharedException>(() => lista.ToThrowIfNullOrEmptyCollection());
            Assert.AreEqual(Messages.NullOrAny(nameof(lista)), exception.Message);
            var buena = new List<int> { 1 };
            Assert.AreSame(buena, buena.ToThrowIfNullOrEmptyCollection());
        }

        [TestMethod]
        public void Equal_Y_NotEqual()
        {
            var uno = 1;
            var otro = 2;

            Assert.IsTrue(uno.ToIsEqual(1));
            Assert.IsFalse(uno.ToIsEqual(otro));
            Assert.IsTrue(uno.ToIsNotEqual(otro));
            Assert.IsFalse(uno.ToIsNotEqual(1));

            Assert.AreEqual(Messages.Equal(nameof(uno), "1"), Assert.ThrowsExactly<SharedException>(() => uno.ToThrowIfEqual(1)).Message);
            Assert.AreEqual(uno, uno.ToThrowIfEqual(otro));
            Assert.AreEqual(Messages.NotEqual(nameof(uno), nameof(otro)), Assert.ThrowsExactly<SharedException>(() => uno.ToThrowIfNotEqual(otro)).Message);
            Assert.AreEqual(uno, uno.ToThrowIfNotEqual(1));
        }

        [TestMethod]
        public void Texto()
        {
            Assert.IsTrue("abc".ToIsContainsUniqueChars());
            Assert.IsFalse("abca".ToIsContainsUniqueChars());
            Assert.IsFalse(((string?)null).ToIsContainsUniqueChars());
            Assert.IsTrue(string.Empty.ToIsContainsUniqueChars());
            Assert.IsTrue("a1".ToIsContainsDigit());
            Assert.IsFalse("ab".ToIsContainsDigit());
            Assert.IsFalse(((string?)null).ToIsContainsDigit());
            Assert.IsTrue("a!".ToIsContainsEspecialChars());
            Assert.IsFalse("a1".ToIsContainsEspecialChars());
            Assert.IsFalse(((string?)null).ToIsContainsEspecialChars());
            Assert.IsTrue("Ab".ToIsLowercase());
            Assert.IsFalse("AB".ToIsLowercase());
            Assert.IsFalse(((string?)null).ToIsLowercase());
            Assert.IsTrue("aB".ToIsUppercase());
            Assert.IsFalse("ab".ToIsUppercase());
            Assert.IsFalse(((string?)null).ToIsUppercase());
            Assert.IsTrue("a.txt".ToIsFileExtension());
            Assert.IsFalse("a".ToIsFileExtension());
            Assert.IsFalse(((string?)null).ToIsRegexMatch(".*"));
            Assert.IsFalse(" ".ToIsRegexMatch(".*"));
            Assert.IsTrue("a".ToIsRegexMatch("^a$"));

            foreach (var lanza in new Action[]
            {
                () => "abca".ToThrowIfNotContainsUniqueChars(),
                () => "ab".ToThrowIfNotContainsDigit(),
                () => "a1".ToThrowIfNotContainsEspecialChars(),
                () => "AB".ToThrowIfNotLowercase(),
                () => "ab".ToThrowIfNotUppercase(),
                () => "a".ToThrowIfNotFileExtension(),
                () => "b".ToThrowIfRegexNotMatch("^a$"),
                () => "1".ToThrowIfNotName(),
                () => "no-es-correo".ToThrowIfNotEmail(),
                () => "con espacio".ToThrowIfNotSubdomain(),
            })
            {
                Assert.ThrowsExactly<SharedException>(lanza);
            }

            Assert.AreEqual("abc", "abc".ToThrowIfNotContainsUniqueChars());
            Assert.AreEqual("a1", "a1".ToThrowIfNotContainsDigit());
            Assert.AreEqual("a!", "a!".ToThrowIfNotContainsEspecialChars());
            Assert.AreEqual("Ab", "Ab".ToThrowIfNotLowercase());
            Assert.AreEqual("aB", "aB".ToThrowIfNotUppercase());
            Assert.AreEqual("a.txt", "a.txt".ToThrowIfNotFileExtension());
            Assert.AreEqual("a", "a".ToThrowIfRegexNotMatch("^a$"));
            Assert.AreEqual("ana@kitpymes.com", "ana@kitpymes.com".ToThrowIfNotEmail());
            Assert.AreEqual("demo", "demo".ToThrowIfNotSubdomain());
        }

        [TestMethod]
        public void FicherosYDirectorios()
        {
            var directorio = Path.GetTempPath();
            var fichero = Path.GetTempFileName();

            try
            {
                Assert.IsTrue(directorio.ToIsDirectory());
                Assert.IsFalse(fichero.ToIsDirectory());
                Assert.IsTrue(fichero.ToIsFile());
                Assert.IsFalse(directorio.ToIsFile());
                Assert.AreEqual(directorio, directorio.ToThrowIfDirectoryNotExists());
                Assert.AreEqual(fichero, fichero.ToThrowIfFileNotExists());
                Assert.ThrowsExactly<SharedException>(() => fichero.ToThrowIfDirectoryNotExists());
                Assert.ThrowsExactly<SharedException>(() => directorio.ToThrowIfFileNotExists());
                Assert.AreEqual("propio", Assert.ThrowsExactly<SharedException>(() => directorio.ToThrowIfFileNotExists(message: "propio")).Message);
            }
            finally
            {
                File.Delete(fichero);
            }
        }

        private static IEnumerable Iterar(int cuantos)
        {
            for (var i = 0; i < cuantos; i++)
            {
                yield return i;
            }
        }

        // Colección que no es ICollection y cuenta lo que lee y si se libera su enumerador.
        private sealed class Contada(int cuantos) : IEnumerable
        {
            public int Leidos { get; private set; }

            public int Liberados { get; private set; }

            public IEnumerator GetEnumerator() => new Enumerador(this, cuantos);

            private sealed class Enumerador(Contada padre, int cuantos) : IEnumerator, IDisposable
            {
                private int posicion = -1;

                public object Current => posicion;

                public bool MoveNext()
                {
                    if (posicion + 1 >= cuantos)
                    {
                        return false;
                    }

                    posicion++;
                    padre.Leidos++;
                    return true;
                }

                public void Reset() => posicion = -1;

                public void Dispose() => padre.Liberados++;
            }
        }
    }
}
