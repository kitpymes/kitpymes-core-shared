// -----------------------------------------------------------------------
// <copyright file="Regexp.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Shared.Util;

/*
    Clase de expresiones regulares de Regexp
    Contiene las expresiones regulares mas utilizadas
*/

/// <summary>
/// Clase de expresiones regulares <c>Regexp</c>.
/// Contiene las expresiones regulares mas utilizadas.
/// </summary>
/// <remarks>
/// <para>En esta clase se pueden agregar todas las expresiones regulares necesarias.</para>
/// </remarks>
public static class Regexp
{
    /// <summary>
    /// Expresión regular de una fecha.
    /// </summary>
    public const string ForDate = @"^((((0?[1-9]|[12]\d|3[01])[\.\-\/](0?[13578]|1[02])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|[12]\d|30)[\.\-\/](0?[13456789]|1[012])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|1\d|2[0-8])[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|(29[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00)))|(((0[1-9]|[12]\d|3[01])(0[13578]|1[02])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|[12]\d|30)(0[13456789]|1[012])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|1\d|2[0-8])02((1[6-9]|[2-9]\d)?\d{2}))|(2902((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00)))) ?((20|21|22|23|[01]\d|\d)(([:.][0-5]\d){1,2}))?$";

    /// <summary>
    /// Expresión regular de un número decimal.
    /// </summary>
    public const string ForDecimal = @"^((-?[1-9]+)|[0-9]+)(\.?|\,?)([0-9]*)$";

    /// <summary>
    /// Expresión regular para el formato de un email (<see cref="EmailRule"/>). No comprueba las longitudes
    /// (<see cref="EmailLocalPartMaxLength"/> y <see cref="EmailMaxLength"/>) ni, en .NET, el salto de línea final que deja
    /// pasar <c>$</c>: <c>ToIsEmail</c> sí. En un <c>[RegularExpression]</c> el salto final no pasa (el atributo exige que case
    /// la cadena entera), pero las longitudes tampoco se comprueban. Que el correo exista lo comprueba la activación.
    /// Validations y Entities copian esta misma cadena.
    /// </summary>
    public const string ForEmail = EmailRule;

    /// <summary>
    /// Longitud máxima de un email (RFC 5321).
    /// </summary>
    public const int EmailMaxLength = 254;

    /// <summary>
    /// Longitud máxima de la parte local de un email, antes de la @ (RFC 5321).
    /// </summary>
    public const int EmailLocalPartMaxLength = 64;

    /// <summary>
    /// Expresión regular de un número hexadecimal.
    /// </summary>
    public const string ForHex = "^#?([a-f0-9]{6}|[a-f0-9]{3})$";

    /// <summary>
    /// Expresión regular de un número entero.
    /// </summary>
    public const string ForInteger = "^((-?[1-9]+)|[0-9]+)$";

    /// <summary>
    /// Expresión regular para un tag.
    /// </summary>
    public const string ForTag = @"^<([a-z1-6]+)([^<]+)*(?:>(.*)<\/\1>| *\/>)$";

    /// <summary>
    /// Expresión regular para la hora.
    /// </summary>
    public const string ForTime = @"^([01]?[0-9]|2[0-3]):[0-5][0-9]$";

    /// <summary>
    /// Expresión regular para una url.
    /// </summary>
    public const string ForUrl = @"^((https?|ftp|file):\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$";

    /// <summary>
    /// Expresión regular para un nombre.
    /// </summary>
    public const string ForName = @"^[a-zA-Z áàäâãÁÀÄÂÃÅéèëêÉÈËÊíìïîÍÌÏÎóòöôõøÓÒÖÔÕúùüûÚÙÜÛçÇħñÑ]*$";

    /// <summary>
    /// Expresión regular para un subdomain.
    /// </summary>
    public const string ForSubdomain = @"^[-._a-zA-Z0-9]*$";

    /// <summary>
    /// Expresión regular para un domain.
    /// </summary>
    public const string ForDomain = @"(?=^.{1,254}$)(^(?:(?!\d+\.|-)[a-zA-Z0-9_\-]{1,63}(?<!-)\.?)+(?:[a-zA-Z]{2,})$)";

    /// <summary>
    /// Expresión regular para un hostname.
    /// </summary>
    public const string ForHostname = @"^(([a-zA-Z0-9]|[a-zA-Z0-9][a-zA-Z0-9\-]*[a-zA-Z0-9])\.)*([A-Za-z0-9]|[A-Za-z0-9][A-Za-z0-9\-]*[A-Za-z0-9])$";

    /// <summary>
    /// Regla simple de formato de un email: una @; parte local y dominio hechos de trozos no vacíos separados por un
    /// punto (la parte local puede acabar en punto, el dominio tiene al menos dos trozos); sin espacios, caracteres de
    /// control o invisibles de formato, ni los especiales de RFC 5322 (<c>" ( ) , : ; &lt; &gt; [ ] \</c>). Sin límites de
    /// longitud ni comprobaciones hacia delante, para que valga con <c>RegexOptions.NonBacktracking</c>; los límites
    /// (64 y 254) se comprueban aparte. Sólo usa sintaxis que .NET y JavaScript leen igual (sin
    /// bandera, con la u y con la v; por eso los paréntesis de la clase van escapados), para que valga también en un
    /// <c>[RegularExpression]</c> que se valida en el navegador o en el atributo <c>pattern</c> de HTML. En .NET
    /// <c>$</c> deja pasar un salto de línea final (en JavaScript, no); <c>ToIsEmail</c> lo rechaza aparte.
    /// </summary>
    private const string EmailRule = "^" + EmailPart + @"(?:\." + EmailPart + @")*\.?@" + EmailPart + @"(?:\." + EmailPart + @")+$";

    /// <summary>
    /// Un trozo de un email: uno o más caracteres que no son espacio en blanco (también U+0085 y U+FEFF, para que los
    /// dos motores coincidan), control (U+0000-U+001F, U+007F-U+009F), invisibles de formato (U+00AD, U+0600-U+0605,
    /// U+061C, U+06DD, U+070F, U+0890-U+0891, U+08E2, U+180E, U+200B-U+200F, U+202A-U+202E, U+2060-U+2064,
    /// U+2066-U+206F, U+FFF9-U+FFFB), sustitutos (en .NET no pasa nada fuera del plano básico; JavaScript con la bandera u o v sí lo deja pasar), uso privado, @, punto
    /// ni especiales de RFC 5322.
    /// </summary>
    private const string EmailPart = @"[^\s\x85\uFEFF\x00-\x1F\x7F-\x9F\u00AD\u0600-\u0605\u061C\u06DD\u070F\u0890\u0891\u08E2\u180E\u200B-\u200F\u202A-\u202E\u2060-\u2064\u2066-\u206F\uFFF9-\uFFFB\uD800-\uDFFF\uE000-\uF8FF@""\(\),:;<>\[\]\\.]+";
}
