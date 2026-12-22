using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Kitpymes.Core.Shared.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// Entradas corrientes que daban un resultado equivocado o una excepción que no venía a cuento.
    /// </summary>
    [TestClass]
    public class EntradasCorrientesTests
    {
        private enum Pequeno : byte
        {
            Seis = 6,
        }

        private enum Enorme : ulong
        {
            Maximo = ulong.MaxValue,
        }

        [TestMethod]
        public void Comparar_EnumQueNoEsInt()
        {
            Assert.IsTrue(Pequeno.Seis.ToIsGreater(5));
            Assert.IsTrue(Pequeno.Seis.ToIsGreaterOrEqual(6));
            Assert.IsTrue(Pequeno.Seis.ToIsLess(7));
            Assert.IsTrue(Pequeno.Seis.ToIsLessOrEqual(6));
            Assert.IsFalse(Pequeno.Seis.ToIsGreater(6));
            Assert.IsFalse(Pequeno.Seis.ToIsLess(6));
        }

        [TestMethod]
        public void Comparar_UlongMayorQueLong()
        {
            foreach (object maximo in new object[] { ulong.MaxValue, Enorme.Maximo })
            {
                Assert.IsTrue(maximo.ToIsGreater(long.MaxValue), maximo.GetType().Name);
                Assert.IsTrue(maximo.ToIsGreaterOrEqual(long.MaxValue), maximo.GetType().Name);
                Assert.IsFalse(maximo.ToIsLess(long.MaxValue), maximo.GetType().Name);
                Assert.IsFalse(maximo.ToIsLessOrEqual(long.MaxValue), maximo.GetType().Name);
            }
        }

        [TestMethod]
        public void ToReplace_SustitutoDeVariosCaracteres_CambiaSoloLosPedidos()
        {
            Assert.AreEqual("a[x][x]d", "abcd".ToReplace("[x]", 1, 2));
            Assert.AreEqual("[x][x][x]", "abc".ToReplace("[x]", 2, 5), "Pasarse del final sustituye todo.");
            Assert.AreEqual("abc", "abc".ToReplace("[x]", 1, 0));
            Assert.AreEqual("abc", "abc".ToReplace("[x]", 1, -1));
        }

        [TestMethod]
        public void ToSecuencial_VariosHilosALaVez_NoRepiteElContador()
        {
            const int Hilos = 8;
            const int PorHilo = 50000;
            var contadores = new ulong[Hilos * PorHilo];
            using var salida = new Barrier(Hilos);

            var hilos = Enumerable.Range(0, Hilos)
                .Select(hilo => new Thread(() =>
                {
                    salida.SignalAndWait();

                    for (var i = 0; i < PorHilo; i++)
                    {
                        // Los ocho bytes del contador, en el orden en que los compara SQL Server.
                        var x = Guid.Empty.ToSecuencial().ToByteArray();
                        contadores[(hilo * PorHilo) + i] = BitConverter.ToUInt64(new[] { x[9], x[8], x[15], x[14], x[13], x[12], x[11], x[10] });
                    }
                }))
                .ToList();

            hilos.ForEach(x => x.Start());
            hilos.ForEach(x => x.Join());

            Assert.AreEqual(contadores.Length, contadores.Distinct().Count(), "Hay contadores repetidos.");
        }

        [TestMethod]
        [DataRow("informe", "informe.txt", "informe.txt", "informe.final.txt")]
        [DataRow("informe.txt", "informe.txt", "informe.txt", "informe.txt.bak")]
        [DataRow("informe", "informe", "informe", "informe.txt")]
        [DataRow("no-existe", null, "informe.txt")]
        [DataRow("backup", "backup.tar.gz", "backup.tar.gz")]
        [DataRow("informe", "informe.final.txt", "informe.final.txt")]
        [DataRow("informe.txt", "informe.txt", "informe.txt")]
        [DataRow("sub/informe", "sub/informe.txt", "sub/informe.txt", "sub/informe.final.txt")]
        public async Task ToDirectoryReadFileAsync_LeeElPedido(string pedido, string? esperado, params string[] ficheros)
        {
            var directory = Path.Combine(Path.GetTempPath(), "kpy-shared-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(directory, "sub"));

            try
            {
                foreach (var fichero in ficheros)
                {
                    await File.WriteAllTextAsync(Path.Combine(directory, fichero), fichero).ConfigureAwait(false);
                }

                var actual = await directory.ToDirectoryReadFileAsync(pedido).ConfigureAwait(false);

                Assert.AreEqual(esperado, actual is null ? null : Path.GetRelativePath(directory, actual.Value.filePath).Replace('\\', '/'));
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        [TestMethod]
        [DataRow("informe", "informe.txt", "informe.pdf")]
        [DataRow("inf*", "info.txt", "informe.txt")]
        public void ToDirectoryFileInfo_NoSePuedeSaberCual_SigueLanzando(string pedido, params string[] ficheros)
        {
            var directory = Path.Combine(Path.GetTempPath(), "kpy-shared-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);

            try
            {
                foreach (var fichero in ficheros)
                {
                    File.WriteAllText(Path.Combine(directory, fichero), fichero);
                }

                Assert.ThrowsExactly<InvalidOperationException>(() => directory.ToDirectoryFileInfo(pedido));
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        [TestMethod]
        public void ToGetAll_ClaimsEnTexto()
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("rol", "admin"), new Claim("rol", "\"ventas\"") }, "Test"));

            CollectionAssert.AreEqual(new[] { "admin", "ventas" }, user.ToGetAll<string>("rol")!.ToArray());
        }

        [TestMethod]
        [DataRow("ana", "ana")]
        [DataRow("123", "123")]
        [DataRow("\"ana\"", "ana")]
        public void ToUserName_ClaimEnTextoOEnJson(string claim, string expected)
        {
            // La claim del nombre que pone cualquier proveedor de identidad va en texto, no en JSON.
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, claim) }, "Test"));

            Assert.AreEqual(expected, user.ToUserName());
            Assert.AreEqual(expected, user.ToGet<string>(ClaimTypes.Name));
        }

        [TestMethod]
        public void ToGet_ClaimQueNoEsElTipoPedido_SigueLanzando()
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("datos", "ana") }, "Test"));

            Assert.ThrowsExactly<System.Text.Json.JsonException>(() => user.ToGet<List<string>>("datos"));
        }

        [TestMethod]
        public void ToDetails_SinUsuario_NoDiceElDelServidor()
        {
            var details = (IDictionary<string, object?>)new DefaultHttpContext().ToDetails();

            Assert.AreEqual("Anonymous", details["User"]);
        }
    }
}
