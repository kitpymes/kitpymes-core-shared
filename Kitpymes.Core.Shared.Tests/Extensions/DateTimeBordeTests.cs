using System;
using Kitpymes.Core.Shared.Extensions;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// Edad el día antes, el mismo día y el día después del cumpleaños; inicio de semana; hora en el borde.
    /// </summary>
    [TestClass]
    public class DateTimeBordeTests
    {
        [TestMethod]
        public void ToAge_AlrededorDelCumpleanos()
        {
            var hoy = DateTime.Today;

            Assert.AreEqual(30, hoy.AddYears(-30).ToAge(), "El día del cumpleaños ya los ha cumplido.");
            Assert.AreEqual(29, hoy.AddYears(-30).AddDays(1).ToAge(), "El día antes aún no.");
            Assert.AreEqual(30, hoy.AddYears(-30).AddDays(-1).ToAge());
            Assert.AreEqual(29, hoy.AddYears(-30).AddMonths(1).ToAge(), "Un mes antes aún no.");
            Assert.AreEqual(30, hoy.AddYears(-30).AddMonths(-1).ToAge());
        }

        [TestMethod]
        public void ToStartOfWeek_EsLunes()
        {
            Assert.AreEqual(new DateTime(2026, 11, 30), new DateTime(2026, 12, 6).ToStartOfWeek(), "El domingo es el último día de la semana.");
            Assert.AreEqual(new DateTime(2026, 11, 30), new DateTime(2026, 12, 2).ToStartOfWeek());
            Assert.AreEqual(new DateTime(2026, 11, 30), new DateTime(2026, 11, 30).ToStartOfWeek());
        }

        [TestMethod]
        public void ToSetTime_Texto()
        {
            var dia = new DateTime(2026, 12, 5, 8, 0, 0);

            Assert.AreEqual(new DateTime(2026, 12, 5, 10, 20, 30), dia.ToSetTime("10:20:30"));
            Assert.AreEqual(dia, dia.ToSetTime("10:20"), "Con menos de tres partes no cambia.");
            Assert.AreEqual(dia, dia.ToSetTime("x:20:30"));
            Assert.AreEqual(dia, dia.ToSetTime("10:x:30"));
            Assert.AreEqual(dia, dia.ToSetTime("10:20:x"));
            Assert.ThrowsExactly<SharedException>(() => dia.ToSetTime(" "));
        }

        [TestMethod]
        [DataRow(0, 0, 0, true)]
        [DataRow(23, 59, 59, true)]
        [DataRow(-1, 0, 0, false)]
        [DataRow(24, 0, 0, false)]
        [DataRow(0, -1, 0, false)]
        [DataRow(0, 60, 0, false)]
        [DataRow(0, 0, -1, false)]
        [DataRow(0, 0, 60, false)]
        public void ToSetTime_Numeros_EnElBorde(int horas, int minutos, int segundos, bool cambia)
        {
            var dia = new DateTime(2026, 12, 5, 8, 7, 6);

            var resultado = dia.ToSetTime(horas, minutos, segundos);

            Assert.AreEqual(cambia ? new DateTime(2026, 12, 5, horas, minutos, segundos) : dia, resultado);
        }
    }
}
