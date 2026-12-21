// -----------------------------------------------------------------------
// <copyright file="EmailMask.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Shared.Util;

using System;
using System.Linq;
using System.Text;

/// <summary>
/// Máscara de correos para registros. Recorre el texto una vez, sin expresiones regulares: lo que tapa no depende de qué
/// caracteres lleve el nombre.
/// </summary>
internal static class EmailMask
{
    /// <summary>
    /// Tapa los correos de un texto.
    /// </summary>
    /// <param name="input">Un correo, o un texto con correos.</param>
    /// <param name="replace">Carácter de la máscara.</param>
    /// <param name="maskDomain">Si se tapa el dominio, menos su último trozo.</param>
    /// <param name="maskExtension">Si se tapa también el último trozo del dominio; el nombre se tapa trozo a trozo.</param>
    /// <returns>El texto con los correos tapados.</returns>
    internal static string? Apply(string? input, char replace, bool maskDomain, bool maskExtension)
    {
        if (string.IsNullOrWhiteSpace(input) || replace == default)
        {
            return input;
        }

        // Un texto sin ninguna @ es un nombre de usuario: se tapa. Con el dominio, se tapa también lo que acompaña al correo.
        var maskText = maskDomain || !input.Contains('@', StringComparison.Ordinal);
        var result = new StringBuilder(input.Length);
        var position = 0;

        while (position < input.Length)
        {
            var quoted = input[position] == '"' ? QuotedUserName(input, position) : null;

            if (quoted is not null)
            {
                result.Append('"').Append(maskExtension ? Segments(quoted, replace, true) : Segment(quoted, replace)).Append('"');
                position += quoted.Length + 2;

                continue;
            }

            if (IsSeparator(input[position]))
            {
                result.Append(input[position]);
                position++;

                continue;
            }

            var end = position;

            while (end < input.Length && !IsSeparator(input[end]))
            {
                end++;
            }

            AppendToken(result, input[position..end], replace, maskDomain, maskExtension, maskText);
            position = end;
        }

        return result.ToString();
    }

    // Lo que no cabe en un correo sin comillas: separa los correos de un texto, de un JSON o de una lista.
    private static bool IsSeparator(char value) => char.IsWhiteSpace(value) || "\",;:<>()[]{}".Contains(value, StringComparison.Ordinal);

    // El nombre de un correo puede ir entre comillas y llevar dentro espacios y separadores: "ana maria"@empresa.com.
    // Busca sólo hasta la comilla siguiente: con más, un texto con muchas comillas se recorrería una vez por cada una.
    private static string? QuotedUserName(string input, int start)
    {
        var close = input.IndexOf('"', start + 1);

        return close > 0 && close + 1 < input.Length && input[close + 1] == '@' ? input.Substring(start + 1, close - start - 1) : null;
    }

    private static void AppendToken(StringBuilder result, string token, char replace, bool maskDomain, bool maskExtension, bool maskText)
    {
        var at = token.LastIndexOf('@');

        if (at < 0)
        {
            result.Append(maskText ? Segment(token, replace) : token);

            return;
        }

        var userName = token[..at];
        var domain = token.Substring(at + 1);

        result.Append(maskExtension ? Segments(userName, replace, true) : Segment(userName, replace));
        result.Append('@');
        result.Append(maskDomain ? Segments(domain, replace, maskExtension) : domain);
    }

    private static string Segments(string value, char replace, bool includeLast)
    {
        var parts = value.Split('.');
        var last = includeLast || parts.Length == 1 ? parts.Length : parts.Length - 1;

        return string.Join('.', parts.Select((part, index) => index < last ? Segment(part, replace) : part));
    }

    // Deja ver la primera y la última letra a partir de tres; con dos, la primera; con una, ninguna.
    private static string Segment(string value, char replace)
    {
        if (value.Length == 0)
        {
            return value;
        }

        var result = new string(replace, value.Length).ToCharArray();

        if (value.Length > 1 && !char.IsSurrogate(value[0]))
        {
            result[0] = value[0];
        }

        if (value.Length > 2 && !char.IsSurrogate(value[^1]))
        {
            result[^1] = value[^1];
        }

        return new string(result);
    }
}
