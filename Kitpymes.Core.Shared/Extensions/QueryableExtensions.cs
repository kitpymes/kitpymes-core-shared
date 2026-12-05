// -----------------------------------------------------------------------
// <copyright file="QueryableExtensions.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Shared.Extensions;

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

/*
  Clase de extensión QueryableExtensions
  Contiene las extensiones de IQueryable
*/

/// <summary>
/// Clase de extensión <c>QueryableExtensions</c>.
/// Contiene las extensiones de IQueryable.
/// </summary>
/// <remarks>
/// <para>En esta clase se pueden agregar todas las extensiones para IQueryable.</para>
/// </remarks>
public static class QueryableExtensions
{
    private static readonly MethodInfo OrderByMethod = new Func<IQueryable<object>, Expression<Func<object, object>>, IOrderedQueryable<object>>(Queryable.OrderBy).Method.GetGenericMethodDefinition();

    private static readonly MethodInfo OrderByDescendingMethod = new Func<IQueryable<object>, Expression<Func<object, object>>, IOrderedQueryable<object>>(Queryable.OrderByDescending).Method.GetGenericMethodDefinition();

    /// <summary>
    /// Filtra una secuencia de valores basada en un predicado.
    /// </summary>
    /// <typeparam name="T">Tipo de la lista.</typeparam>
    /// <param name="queryable">Instancia IQueryable.</param>
    /// <param name="where">Predicado a evaluar.</param>
    /// <returns>La lista con el filtro.</returns>
    public static IQueryable<T> ToWhere<T>(this IQueryable<T> queryable, Expression<Func<T, bool>>? where)
        where T : class
    {
        if (!where.ToIsNullOrEmpty())
        {
            queryable = queryable.Where(where);
        }

        return queryable;
    }

    /// <summary>
    /// Filtra una secuencia de valores basada en un predicado.
    /// </summary>
    /// <typeparam name="T">Tipo de la lista.</typeparam>
    /// <param name="queryable">Instancia IQueryable.</param>
    /// <param name="condition">Si se cumple la condición se ejecuta la expresion.</param>
    /// <param name="where">Predicado a evaluar.</param>
    /// <returns>La lista con el filtro.</returns>
    public static IQueryable<T> ToWhereIf<T>(this IQueryable<T> queryable, Func<bool> condition, Expression<Func<T, bool>>? where)
        where T : class
    {
        if (condition())
        {
            queryable = queryable.ToWhere(where);
        }

        return queryable;
    }

    /// <summary>
    /// Paginado de una lista.
    /// </summary>
    /// <typeparam name="T">Tipo de la lista.</typeparam>
    /// <param name="queryable">Instancia IQueryable.</param>
    /// <param name="properties">Nombre de los campos por el que se requiere ordenar separados por (.) punto, ej, "age.lastname.firstname".</param>
    /// <param name="ascending">Orden de la lista ascendente o descendente.</param>
    /// <param name="index">Número de página, empezando en 1.</param>
    /// <param name="size">Cantidad de elementos por página.</param>
    /// <returns>La página pedida: como máximo <paramref name="size"/> elementos.</returns>
    /// <exception cref="Util.SharedException">Si <paramref name="index"/> o <paramref name="size"/> son menores que 1.</exception>
    public static IQueryable<T> ToPaged<T>(
        this IQueryable<T> queryable,
        string? properties = null,
        bool ascending = true,
        int index = 1,
        int size = 20)
    {
        // Sólo se comprueba null: preguntar si tiene elementos lanzaría una consulta extra contra la base de datos.
        if (queryable is null)
        {
            return queryable!;
        }

        index.ToThrowIfLess(1);
        size.ToThrowIfLess(1);

        if (!properties.ToIsNullOrEmpty())
        {
            queryable = queryable.ToOrder(properties, ascending);
        }

        // Skip y Take no modifican la consulta: devuelven una nueva, que hay que guardar.
        return queryable.Skip((index - 1) * size).Take(size);
    }

    private static IQueryable<T> ToOrder<T>(
        this IQueryable<T> queryable,
        string properties,
        bool ascending)
    {
        // Sólo se comprueba null: comprobar si tiene elementos lanzaría la consulta y fallaría con una lista vacía.
        queryable.ToThrowIfNullOrEmpty();
        properties.ToThrowIfNullOrEmpty();

        // Se ordena dentro de la consulta (Queryable.OrderBy con una expresión), no en memoria: con EF Core, ordenar
        // con AsEnumerable traía la tabla entera antes de paginar. Vale para cualquier tipo de propiedad.
        var parameter = Expression.Parameter(typeof(T));
        var body = properties.Split('.').Aggregate<string, Expression>(parameter, Expression.Property);
        var keySelector = Expression.Lambda(body, parameter);

        var orderBy = (ascending ? OrderByMethod : OrderByDescendingMethod).MakeGenericMethod(typeof(T), body.Type);

        return (IQueryable<T>)orderBy.Invoke(null, new object[] { queryable, keySelector })!;
    }
}
