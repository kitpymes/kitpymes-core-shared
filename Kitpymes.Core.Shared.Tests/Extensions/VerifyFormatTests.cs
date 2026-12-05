using Kitpymes.Core.Shared.Extensions;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// Cada ToThrowIfNot de formato lanza exactamente cuando su ToIs dice que no: el de dominio comprueba un dominio y
    /// el de nombre de máquina, un nombre de máquina.
    /// </summary>
    [TestClass]
    public class VerifyFormatTests
    {
        [TestMethod]
        [DataRow("123")]
        [DataRow("sin-dominio-de-primer-nivel.1")]
        public void ToThrowIfNotDomain_ConUnSubdominioQueNoEsDominio_Lanza(string value)
        {
            Assert.IsFalse(value.ToIsDomain());

            Assert.ThrowsExactly<SharedException>(() => value.ToThrowIfNotDomain(), "ToThrowIfNotDomain comprueba un subdominio, no un dominio.");
        }

        [TestMethod]
        [DataRow("con_guion_bajo")]
        [DataRow("acaba-en-guion-")]
        public void ToThrowIfNotHostname_ConUnSubdominioQueNoEsNombreDeMaquina_Lanza(string value)
        {
            Assert.IsFalse(value.ToIsHostname());

            Assert.ThrowsExactly<SharedException>(() => value.ToThrowIfNotHostname(), "ToThrowIfNotHostname comprueba un subdominio, no un nombre de máquina.");
        }

        [TestMethod]
        [DataRow("kitpymes.com")]
        [DataRow("app.kitpymes.com")]
        public void ToThrowIfNotDomain_ConUnDominio_NoLanza(string value)
        {
            Assert.AreEqual(value, value.ToThrowIfNotDomain());
        }

        [TestMethod]
        [DataRow("servidor")]
        [DataRow("servidor-1.local")]
        public void ToThrowIfNotHostname_ConUnNombreDeMaquina_NoLanza(string value)
        {
            Assert.AreEqual(value, value.ToThrowIfNotHostname());
        }

        // Cambio de la 2.1.1: ToThrowIfNot ya hace lo mismo que ToIs, también donde la expresión regular es estricta.
        [TestMethod]
        [DataRow("1.example.com")]
        [DataRow("192.168.1.1")]
        [DataRow("server1")]
        public void ToThrowIfNotDomain_RechazaLoQueRechazaToIsDomain(string value)
        {
            Assert.IsFalse(value.ToIsDomain());
            Assert.ThrowsExactly<SharedException>(() => value.ToThrowIfNotDomain());
        }
    }
}
