using System;
using System.Linq;
using System.Linq.Expressions;
using Kitpymes.Core.Shared.Extensions;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Kitpymes.Core.Shared.Tests.Extensions
{
    /// <summary>
    /// ToPaged ordena dentro de la consulta (no carga todo en memoria) y por cualquier tipo de propiedad.
    /// </summary>
    [TestClass]
    public class QueryableOrderTests
    {
        private static readonly Fila[] Filas =
        [
            new() { Nombre = "b", Fecha = new DateTime(2026, 1, 2), Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Numero = 2, Hijo = new() { Nombre = "y" } },
            new() { Nombre = "c", Fecha = new DateTime(2026, 1, 1), Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Numero = 3, Hijo = new() { Nombre = "x" } },
            new() { Nombre = "a", Fecha = new DateTime(2026, 1, 3), Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Numero = 1, Hijo = new() { Nombre = "z" } },
        ];

        [TestMethod]
        public void ToPaged_OrdenaDentroDeLaConsulta()
        {
            var origen = Filas.AsQueryable();

            var pagina = origen.ToPaged(nameof(Fila.Nombre));

            // Debajo de Take y Skip tiene que estar Queryable.OrderBy sobre la consulta de origen, no una lista ya
            // ordenada en memoria.
            var expresion = pagina.Expression;
            var ordenaEnLaConsulta = false;
            while (expresion is MethodCallExpression llamada)
            {
                ordenaEnLaConsulta |= llamada.Method.DeclaringType == typeof(Queryable) && llamada.Method.Name == nameof(Queryable.OrderBy);
                expresion = llamada.Arguments[0];
            }

            Assert.IsTrue(ordenaEnLaConsulta, "Ordena en memoria: AsEnumerable carga la tabla entera antes de paginar.");
            Assert.AreSame(origen.Expression, expresion, "No parte de la consulta de origen.");
        }

        [TestMethod]
        public void ToPaged_Descendente_TambienEnLaConsulta()
        {
            var expresion = Filas.AsQueryable().ToPaged(nameof(Fila.Nombre), ascending: false).Expression;
            var descendente = false;
            while (expresion is MethodCallExpression llamada)
            {
                descendente |= llamada.Method.DeclaringType == typeof(Queryable) && llamada.Method.Name == nameof(Queryable.OrderByDescending);
                expresion = llamada.Arguments[0];
            }

            Assert.IsTrue(descendente);
        }

        [TestMethod]
        public void ToPaged_PropiedadQueNoExiste_Lanza()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Filas.AsQueryable().ToPaged("NoExiste"));
        }

        [TestMethod]
        public void ToPaged_PorFecha_YPorGuid()
        {
            try
            {
                CollectionAssert.AreEqual(new[] { "c", "b", "a" }, Filas.AsQueryable().ToPaged(nameof(Fila.Fecha)).Select(x => x.Nombre).ToArray());
                CollectionAssert.AreEqual(new[] { "c", "b", "a" }, Filas.AsQueryable().ToPaged(nameof(Fila.Id), ascending: false).Select(x => x.Nombre).ToArray());
            }
            catch (ArgumentException e)
            {
                Assert.Fail($"No ordena por una propiedad DateTime o Guid: lanza {e.GetType().Name}.");
            }
        }

        [TestMethod]
        public void ToPaged_OrdenYPagina()
        {
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, Filas.AsQueryable().ToPaged(nameof(Fila.Nombre)).Select(x => x.Nombre).ToArray());
            CollectionAssert.AreEqual(new[] { "c", "b", "a" }, Filas.AsQueryable().ToPaged(nameof(Fila.Numero), ascending: false).Select(x => x.Nombre).ToArray());
            CollectionAssert.AreEqual(new[] { "c", "b", "a" }, Filas.AsQueryable().ToPaged("Hijo.Nombre").Select(x => x.Nombre).ToArray());
            CollectionAssert.AreEqual(new[] { "b" }, Filas.AsQueryable().ToPaged(nameof(Fila.Nombre), index: 2, size: 1).Select(x => x.Nombre).ToArray());
            CollectionAssert.AreEqual(new[] { "b", "c", "a" }, Filas.AsQueryable().ToPaged().Select(x => x.Nombre).ToArray(), "Sin propiedad no ordena.");
            Assert.IsNull(((IQueryable<Fila>)null!).ToPaged());
            Assert.ThrowsExactly<SharedException>(() => Filas.AsQueryable().ToPaged(index: 0));
            Assert.ThrowsExactly<SharedException>(() => Filas.AsQueryable().ToPaged(size: 0));
        }

        [TestMethod]
        public void ToWhereIf()
        {
            Expression<Func<Fila, bool>> soloA = x => x.Nombre == "a";

            Assert.AreEqual(1, Filas.AsQueryable().ToWhereIf(() => true, soloA).Count());
            Assert.AreEqual(3, Filas.AsQueryable().ToWhereIf(() => false, soloA).Count());
        }

        public class Fila
        {
            public string Nombre { get; set; } = string.Empty;

            public DateTime Fecha { get; set; }

            public Guid Id { get; set; }

            public int Numero { get; set; }

            public Hijo Hijo { get; set; } = new();
        }

        public class Hijo
        {
            public string Nombre { get; set; } = string.Empty;
        }
    }
}
