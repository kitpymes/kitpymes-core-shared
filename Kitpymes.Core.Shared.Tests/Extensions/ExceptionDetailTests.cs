using System;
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
    }
}
