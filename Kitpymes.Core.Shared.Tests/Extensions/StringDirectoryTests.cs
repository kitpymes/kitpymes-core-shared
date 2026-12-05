using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Kitpymes.Core.Shared.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// Guardar y leer ficheros de una carpeta: se crea la carpeta que no existe y se leen todos los ficheros.
    /// </summary>
    [TestClass]
    public class StringDirectoryTests
    {
        private string carpeta = null!;

        [TestInitialize]
        public void Crear() => carpeta = Path.Combine(Path.GetTempPath(), $"kpy-shared-{Guid.NewGuid():N}");

        [TestCleanup]
        public void Borrar()
        {
            if (Directory.Exists(carpeta))
            {
                Directory.Delete(carpeta, true);
            }
        }

        [TestMethod]
        public async Task SaveFileAsync_CarpetaQueNoExiste_LaCrea()
        {
            try
            {
                await carpeta.ToDirectorySaveFileAsync("a.txt", [1, 2, 3]);
            }
            catch (DirectoryNotFoundException)
            {
                Assert.Fail("ToDirectorySaveFileAsync no crea la carpeta que no existe: sólo la \"crea\" si ya existe.");
            }

            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, File.ReadAllBytes(Path.Combine(carpeta, "a.txt")));
        }

        [TestMethod]
        public async Task SaveFileAsync_SinCrear_CarpetaQueNoExiste_Lanza()
        {
            await Assert.ThrowsExactlyAsync<DirectoryNotFoundException>(() => carpeta.ToDirectorySaveFileAsync("a.txt", [1], ifNoExistDirectoryCreate: false));
        }

        [TestMethod]
        public async Task ReadFilesAsync_SinExtensiones_LeeTodos()
        {
            Escribir("a.txt", "uno");
            Escribir(Path.Combine("sub", "b.json"), "dos");

            var ficheros = await carpeta.ToDirectoryReadFilesAsync();

            Assert.IsNotNull(ficheros);
            CollectionAssert.AreEquivalent(new[] { "a.txt", "b.json" }, ficheros.Select(x => x!.Value.fileName).ToArray(), "Sin extensiones no lee ninguno.");
        }

        [TestMethod]
        public async Task ReadFilesAsync_ConExtension_LeeLosDeEsaExtension()
        {
            Escribir("a.txt", "uno");
            Escribir("c.json", "tres");
            Escribir(Path.Combine("sub", "b.txt"), "dos");

            try
            {
                var ficheros = await carpeta.ToDirectoryReadFilesAsync(SearchOption.AllDirectories, "*.txt");

                Assert.IsNotNull(ficheros);
                CollectionAssert.AreEquivalent(new[] { "a.txt", "b.txt" }, ficheros.Select(x => x!.Value.fileName).ToArray());
                var b = ficheros.Single(x => x!.Value.fileName == "b.txt")!.Value;
                CollectionAssert.AreEqual("dos"u8.ToArray(), b.fileBytes);
                Assert.AreEqual(Convert.ToBase64String("dos"u8.ToArray()), b.fileConvert);
                Assert.AreEqual(3L, b.fileLength);
                Assert.AreEqual(Path.Combine(carpeta, "sub", "b.txt"), b.filePath);
            }
            catch (Exception e) when (e is not AssertFailedException)
            {
                Assert.Fail($"ToDirectoryReadFilesAsync no lee los ficheros que encuentra: lanza {e.GetType().Name}.");
            }
        }

        [TestMethod]
        public async Task ReadFilesAsync_ExtensionSinAsterisco_YPatronesQueSeSolapan()
        {
            Escribir("a.txt", "uno");
            Escribir("c.json", "tres");

            foreach (var extension in new[] { "txt", ".txt", "*.txt" })
            {
                var ficheros = await carpeta.ToDirectoryReadFilesAsync(SearchOption.AllDirectories, extension);
                CollectionAssert.AreEqual(new[] { "a.txt" }, ficheros!.Select(x => x!.Value.fileName).ToArray(), extension);
            }

            var todos = await carpeta.ToDirectoryReadFilesAsync(SearchOption.AllDirectories, "*.txt", "*.*");
            Assert.AreEqual(2, todos!.Count, "Lee dos veces el fichero que encajan dos patrones.");
        }

        private void Escribir(string ruta, string texto)
        {
            var completa = Path.Combine(carpeta, ruta);
            Directory.CreateDirectory(Path.GetDirectoryName(completa)!);
            File.WriteAllText(completa, texto);
        }
    }
}
