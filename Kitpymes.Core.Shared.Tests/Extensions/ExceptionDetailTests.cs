using System;
using System.Linq;
using Kitpymes.Core.Shared.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// ToFullMessageDetail no cambia las opciones por defecto, que son de todo el proceso.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class ExceptionDetailTests
    {
        [TestMethod]
        public void ToFullMessageDetail_NoCambiaLasOpcionesPorDefecto()
        {
            var excepcion = new InvalidOperationException("fuera", new ArgumentException("dentro"));
            var nivel = ExceptionOptions.Default.IndentLevel;
            var omitir = ExceptionOptions.Default.OmitNullValues;

            var primera = excepcion.ToFullMessageDetail();
            excepcion.ToFullMessageDetail(o => o.OmitNullValues = !omitir);
            var segunda = excepcion.ToFullMessageDetail();

            Assert.AreEqual(nivel, ExceptionOptions.Default.IndentLevel, "La excepción interna sube la sangría de las opciones por defecto.");
            Assert.AreEqual(omitir, ExceptionOptions.Default.OmitNullValues, "Unas opciones propias cambian las de por defecto.");
            Assert.AreEqual(primera, segunda, "La misma excepción sale distinta la segunda vez.");
        }

        [TestMethod]
        public void ToFullMessage_ConInterna()
        {
            Assert.AreEqual("fuera\r\nInnerException: dentro", new InvalidOperationException("fuera", new ArgumentException("dentro")).ToFullMessage());
            Assert.AreEqual("sola", new InvalidOperationException("sola").ToFullMessage());
            Assert.ThrowsExactly<Kitpymes.Core.Shared.Util.SharedException>(() => ((Exception)null!).ToFullMessage());
            Assert.ThrowsExactly<Kitpymes.Core.Shared.Util.SharedException>(() => ((Exception)null!).ToFullMessageDetail());
        }

        [TestMethod]
        public void ToFullMessageDetail_OrdenSangriaYColecciones()
        {
            var interna = new ArgumentException("dentro");
            var excepcion = Lanzada(new InvalidOperationException("fuera", interna));
            excepcion.Data["clave"] = "valor";

            var lineas = excepcion.ToFullMessageDetail().Split(Environment.NewLine);

            Assert.AreEqual(" Type: System.InvalidOperationException", lineas[0]);
            Assert.AreEqual(" Message: fuera", lineas[1], "El mensaje va el primero.");
            StringAssert.StartsWith(lineas[2], " Source: ", "El origen va el segundo.");
            var interior = Array.IndexOf(lineas, " InnerException =>");
            Assert.IsTrue(interior > 2, "Falta la excepción interna.");
            Assert.IsTrue(lineas.Skip(interior + 1).All(x => x.StartsWith("   ", StringComparison.Ordinal)), "La excepción interna va al final y con más sangría.");
            CollectionAssert.Contains(lineas, "   Type: System.ArgumentException");
            CollectionAssert.Contains(lineas, " Data:");
            CollectionAssert.Contains(lineas, " [0] = clave : valor");
            Assert.IsFalse(lineas.Any(x => x.StartsWith(" HelpLink", StringComparison.Ordinal)), "Pone los valores nulos.");
        }

        [TestMethod]
        public void ToFullMessageDetail_SinOmitirNulos_YSinColeccionesVacias()
        {
            var lineas = new InvalidOperationException("fuera").ToFullMessageDetail(o => o.OmitNullValues = false).Split(Environment.NewLine);

            CollectionAssert.Contains(lineas, " HelpLink: ");
            Assert.IsFalse(lineas.Contains(" Data:"), "Pone una colección vacía.");
        }

        [TestMethod]
        public void ToFullMessageDetail_AgregadaEnumeraLasInternas()
        {
            var excepcion = new AggregateException("varias", new ArgumentException("a"), new FormatException("b"));

            var lineas = excepcion.ToFullMessageDetail().Split(Environment.NewLine);

            var internas = Array.IndexOf(lineas, " InnerExceptions:");
            Assert.IsTrue(internas > 0);
            Assert.AreEqual(" [0] =>", lineas.Skip(internas + 1).First(x => x.StartsWith(" [", StringComparison.Ordinal)));
            CollectionAssert.Contains(lineas, " [1] =>");
            CollectionAssert.Contains(lineas, "   Type: System.FormatException");
        }

        [TestMethod]
        public void ToFullMessageDetail_LasOpcionesLleganALaInterna()
        {
            var excepcion = new InvalidOperationException("fuera", new ArgumentException("dentro"));

            var lineas = excepcion.ToFullMessageDetail(o => o.OmitNullValues = false).Split(Environment.NewLine);

            CollectionAssert.Contains(lineas, " HelpLink: ");
            CollectionAssert.Contains(lineas, "   HelpLink: ", "La excepción interna no recibe las opciones de quien llama.");
        }

        private static Exception Lanzada(Exception excepcion)
        {
            try
            {
                throw excepcion;
            }
            catch (Exception e)
            {
                return e;
            }
        }
    }
}
