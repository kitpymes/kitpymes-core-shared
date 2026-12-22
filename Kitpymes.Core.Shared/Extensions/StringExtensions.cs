// -----------------------------------------------------------------------
// <copyright file="StringExtensions.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Shared.Extensions;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Mime;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.StaticFiles;

/*
  Clase de extensión StringExtensions
  Contiene las extensiones de las cadenas string
*/

/// <summary>
/// Clase de extensión <c>StringExtensions</c>.
/// Contiene las extensiones de las cadenas string.
/// </summary>
/// <remarks>
/// <para>En esta clase se pueden agregar todas las extensiones para las cadenas string.</para>
/// </remarks>
public static class StringExtensions
{
    #region ToGuid

    /// <summary>
    /// Parsea un valor de tipo string a un valor de tipo Guid valido.
    /// </summary>
    /// <param name="input">Valor string de tipo Guid.</param>
    /// <returns>Guid | null.</returns>
    public static Guid? ToGuid(this string? input)
    {
        var isValid = !string.IsNullOrWhiteSpace(input)
            && Guid.TryParse(input, out var guid) && guid != Guid.Empty;

        return isValid ? Guid.Parse(input!) : null;
    }

    /// <summary>
    /// Parsea un string de tipo Guid valido a un tipo Guid.
    /// </summary>
    /// <param name="input">Valor string de tipo Guid.</param>
    /// <param name="returnValue">Guid: cuando input es un Guid valido | null: cuando input es nulo o vacio o no es un Guid valido o es un Guid.Empty.</param>
    /// <returns>true | false.</returns>
    public static bool ToTryParseGuid(this string? input, out Guid? returnValue)
    {
        var isValid = !string.IsNullOrWhiteSpace(input)
            && Guid.TryParse(input, out var guid) && guid != Guid.Empty;

        returnValue = isValid ? Guid.Parse(input!) : null;

        return isValid;
    }

    #endregion ToGuid

    #region ToDefaultIfNullOrEmpty

    /// <summary>
    /// Si el valor es nulo toma el valor por defecto.
    /// </summary>
    /// <typeparam name="T">Tipo de valor.</typeparam>
    /// <param name="input">Valor pasado por parametro.</param>
    /// <param name="defaultValue">Valor por defecto si el valor input es nulo o vacio.</param>
    /// <returns>input: cuando input no es nulo ni vacio. | defaultValue: cuando input es nulo o vacio. | SharedException: cuando input es nulo o vacio y defaultValue tambien es nulo o vacio.</returns>
    public static T ToDefaultIfNullOrEmpty<T>(this T? input, T defaultValue)
        => input.ToIsNullOrEmpty() ? defaultValue.ToThrowIfNullOrEmpty() : input;

    #endregion

    #region ToRemove

    /// <summary>
    /// Caracteres que se requieren remover.
    /// </summary>
    /// <param name="input">Cadena a remplazar.</param>
    /// <param name="removes">Caracteres que se quieren remover.</param>
    /// <returns>La cadena con los caracteres removidos.</returns>
    public static string? ToRemove(this string? input, params string[] removes)
    {
        if (!input.ToIsNullOrEmpty() && removes?.ToIsNullOrEmptyCollection() == false)
        {
            foreach (var remove in removes)
            {
                input = input?.Replace(remove, string.Empty, StringComparison.CurrentCulture);
            }
        }

        return input;
    }

    #endregion ToRemove

    #region ToReplace

    /// <summary>
    /// Reemplaza el valor de una cadena por otro.
    /// </summary>
    /// <param name="input">Cadena que contiene el valor a reemplazar.</param>
    /// <param name="replace">Valor con que se quieren reemplazar.</param>
    /// <param name="start">Posición inicial de donde se encuentra el valor a ser reemplazado.</param>
    /// <param name="count">Cantidad de caracteres a ser reemplazado.</param>
    /// <returns>La cadena con el valor reemplazado.</returns>
    public static string? ToReplace(this string? input, string replace, int start, int count)
    {
        if (input.ToIsNullOrEmpty() || replace.ToIsNullOrEmpty() || count <= 0)
        {
            return input;
        }

        if (start + count > input?.Length)
        {
            start = 0;
            count = input.Length;
        }

        return string.Concat(
            input.AsSpan(0, start),
            string.Concat(Enumerable.Repeat(replace, count)),
            input.AsSpan(start + count));
    }

    /// <summary>
    /// Reemplaza caracteres especiales o los reemplaza por un espacio vacio.
    /// </summary>
    /// <param name="input">El valor a reemplazar.</param>
    /// <param name="ignoreSpecialChars">Los caracteres que no queremos reemplazar.</param>
    /// <returns>La cadena sin caracteres especiales.</returns>
    public static string? ToReplaceSpecialChars(this string? input, params string[] ignoreSpecialChars)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return input;
        }

#pragma warning disable CA1861 // Evitar matrices constantes como argumentos
        var dictionary = new Dictionary<char, char[]>
        {
            { 'a', new[] { 'à', 'á', 'ä', 'â', 'ã' } },
            { 'A', new[] { 'À', 'Á', 'Ä', 'Â', 'Ã', 'Å' } },
            { 'c', new[] { 'ç' } },
            { 'C', new[] { 'Ç' } },
            { 'e', new[] { 'è', 'é', 'ë', 'ê' } },
            { 'E', new[] { 'È', 'É', 'Ë', 'Ê' } },
            { 'i', new[] { 'ì', 'í', 'ï', 'î' } },
            { 'I', new[] { 'Ì', 'Í', 'Ï', 'Î' } },
            { 'o', new[] { 'ò', 'ó', 'ö', 'ô', 'õ', 'ø' } },
            { 'O', new[] { 'Ò', 'Ó', 'Ö', 'Ô', 'Õ' } },
            { 'u', new[] { 'ù', 'ú', 'ü', 'û' } },
            { 'U', new[] { 'Ù', 'Ú', 'Ü', 'Û' } },
            { 'h', new[] { 'ħ' } },
            { 'n', new[] { 'ñ' } },
            { 'N', new[] { 'Ñ' } },
        };
#pragma warning restore CA1861 // Evitar matrices constantes como argumentos

        var pattern = "[^0-9a-zA-Z ";

        if (ignoreSpecialChars?.Length > 0)
        {
            // Los caracteres a ignorar van dentro de una clase [...]: hay que escapar los que ahí tienen significado.
            // Sin escapar, "@", "-", "." se leía como un rango de "@" a "." y lanzaba una excepción.
            foreach (string c in ignoreSpecialChars)
            {
                foreach (char ch in c)
                {
                    if (ch is '\\' or ']' or '[' or '^' or '-')
                    {
                        pattern += '\\';
                    }

                    pattern += ch;
                }
            }
        }

        pattern += "]+?";

        input = dictionary.Keys.Aggregate(input, (x, y) => dictionary[y].Aggregate(x, (z, c) => z.Replace(c, y)));

        return new Regex(pattern, RegexOptions.None, Util.RegexSettings.Timeout).Replace(input, string.Empty);
    }

    #endregion ToReplace

    #region ToNormalize

    /// <summary>
    /// Normaliza una cadena removiendo los caracteres especiales y reemplanzando los caracteres con acento.
    /// </summary>
    /// <param name="input">Cadena a normalizar.</param>
    /// <returns>Cadena normalizada.</returns>
    public static string? ToNormalize(this string? input)
    => input.ToReplaceSpecialChars()?.Trim();

    #endregion ToReplaceOrRemoveOrNormalize

    #region ToEnum

    /// <summary>
    /// Convierte una cadena de tipo {TEnum} en un enum.
    /// </summary>
    /// <typeparam name="TEnum">Tipo de enum.</typeparam>
    /// <param name="input">Cadena del enum.</param>
    /// <param name="defaultValue">Valor por defecto que se le asigna si el valor no pertenece al tipo {TEnum}.</param>
    /// <returns>Enum de tipo {TEnum}.</returns>
    public static TEnum ToEnum<TEnum>(this string? input, TEnum defaultValue = default)
        where TEnum : struct, Enum
        => input.ToIsNullOrEmpty() || !Enum.TryParse(input, false, out TEnum result) ? defaultValue : result;

    /// <summary>
    /// Convierte un entero de tipo {TEnum} en un enum.
    /// </summary>
    /// <typeparam name="TEnum">Tipo de enum.</typeparam>
    /// <param name="input">Valor del enum.</param>
    /// <param name="defaultValue">Valor por defecto que se le asigna si el valor no pertenece al tipo {TEnum}.</param>
    /// <returns>Enum de tipo {TEnum}.</returns>
    public static TEnum ToEnum<TEnum>(this int input, TEnum defaultValue = default)
        where TEnum : struct, Enum
      => Enum.GetName(typeof(TEnum), input).ToEnum(defaultValue);

    #endregion ToEnum

    #region ToFirstLetter

    /// <summary>
    /// Convierte la primer letra de una cadena en mayúscula.
    /// </summary>
    /// <param name="input">Cadena a convertir.</param>
    /// <returns>Cadena convertida.</returns>
    [return: NotNull]
    public static string ToFirstLetterUpper(this string? input)
    {
        input.ToThrowIfNullOrEmpty();

        return char.ToUpperInvariant(input[0]) + input[1..];
    }

    /// <summary>
    /// Convierte la primer letra de una cadena en minúscula.
    /// </summary>
    /// <param name="input">Cadena a convertir.</param>
    /// <returns>Cadena convertida.</returns>
    [return: NotNull]
    public static string ToFirstLetterLower(this string input)
    {
        input.ToThrowIfNullOrEmpty();

        return char.ToLowerInvariant(input[0]) + input[1..];
    }

    #endregion ToFirstLetter

    #region ToEmailMask

    /// <summary>
    /// Crea una máscara en un email.
    /// </summary>
    /// <param name="input">Email a crear máscara.</param>
    /// <param name="replace">Caracter con que queremos crear la máscara.</param>
    /// <returns>miemail@gmail.com => m*****l@gmail.com. De un nombre de dos letras se ve la primera; de uno de una, ninguna.</returns>
    public static string? ToEmailMaskUserName(this string? input, char replace = '*')
        => Util.EmailMask.Apply(input, replace, maskDomain: false, maskExtension: false);

    /// <summary>
    /// Crea una máscara en un email.
    /// </summary>
    /// <param name="input">Email a crear máscara.</param>
    /// <param name="replace">Caracter con que queremos crear la máscara.</param>
    /// <returns>miemail@gmail.com => m*****l@g***l.com. Del dominio sólo queda a la vista su último trozo.</returns>
    public static string? ToEmailMaskUserNameAndDomain(this string? input, char replace = '*')
        => Util.EmailMask.Apply(input, replace, maskDomain: true, maskExtension: false);

    /// <summary>
    /// Crea una máscara en un email.
    /// </summary>
    /// <param name="input">Email a crear máscara.</param>
    /// <param name="replace">Caracter con que queremos crear la máscara.</param>
    /// <returns>// miemail@gmail.com => m*****l@g***l.c*m.</returns>
    public static string? ToEmailMaskUserNameAndDomainAndExtension(this string? input, char replace = '*')
        => Util.EmailMask.Apply(input, replace, maskDomain: true, maskExtension: true);

    /// <summary>
    /// Crea una máscara en un email con una expresión propia. Lo que la expresión no encuentre queda a la vista: para
    /// registros, usar una de las otras tres.
    /// </summary>
    /// <param name="input">Email a crear máscara.</param>
    /// <param name="pattern">Expresión regular.</param>
    /// <param name="replace">Caracter con que queremos crear la máscara.</param>
    /// <returns>El email con las máscara aplicada.</returns>
    public static string? ToEmailMask(this string? input, string pattern, char replace)
        => string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(pattern) || replace == default ? input
        : Regex.Replace(input, pattern, m => new string(replace, m.Length), RegexOptions.None, Util.RegexSettings.Timeout);

    #endregion ToEmailMask

    #region ToUri

    /// <summary>
    /// Convierte una cadena en una Uri.
    /// </summary>
    /// <param name="input">Cadena a convertir.</param>
    /// <param name="defaultValue">Valor por defecto.</param>
    /// <returns>Uri | null | defaultValue.</returns>
    public static Uri? ToUri(this string? input, Uri? defaultValue = null)
    => !string.IsNullOrWhiteSpace(input)
            && Uri.TryCreate(input, UriKind.RelativeOrAbsolute, out var result) ? result : defaultValue;

    #endregion ToUri

    #region ToHashAlgorithmName

    /// <summary>
    /// Obtiene el nombre del algoritmo.
    /// </summary>
    /// <param name="input">Cadena a evaluar.</param>
    /// <param name="defaultValue">Valor por defecto.</param>
    /// <returns>HashAlgorithmName 1 null.</returns>
    public static HashAlgorithmName? ToHashAlgorithmName(this string? input, HashAlgorithmName? defaultValue = null)
    {
        return input switch
        {
            string _ when HashAlgorithmName.MD5.ToString() == input => HashAlgorithmName.MD5,
            string _ when HashAlgorithmName.SHA1.ToString() == input => HashAlgorithmName.SHA1,
            string _ when HashAlgorithmName.SHA256.ToString() == input => HashAlgorithmName.SHA256,
            string _ when HashAlgorithmName.SHA384.ToString() == input => HashAlgorithmName.SHA384,
            string _ when HashAlgorithmName.SHA512.ToString() == input => HashAlgorithmName.SHA512,

            _ => defaultValue,
        };
    }

    #endregion ToHashAlgorithmName

    #region ToInt

    /// <summary>
    /// Convierte una cadena en número entero.
    /// </summary>
    /// <param name="input">Valor a convertir.</param>
    /// <param name="defaultValue">Valor por defecto.</param>
    /// <returns>int | null | defaultValue.</returns>
    public static int? ToInt(this string? input, int? defaultValue = null)
    {
        if (int.TryParse(input, out var i))
        {
            return i;
        }

        return defaultValue;
    }

    #endregion ToInt

    #region ToZip

    /// <summary>
    /// Comprime el contenido de una carpeta.
    /// </summary>
    /// <param name="sourceDirectoryPath">Path del directorio que queremos comprimir.</param>
    /// <param name="destinationDirectoryPath">Path del directorio donde queremos guardar el archivo comprimido.</param>
    /// <param name="customZipName">Nombre del archivo ZIP opcional.</param>
    /// <param name="compressionLevel">Tipo de compresión.</param>
    /// <param name="removeSourceDirectoryPath">Si queremos remover el directorio.</param>
    public static void ToZipCreate(
        this string? sourceDirectoryPath,
        string? destinationDirectoryPath,
        string? customZipName = null,
        CompressionLevel compressionLevel = CompressionLevel.Optimal,
        bool removeSourceDirectoryPath = false)
    {
        sourceDirectoryPath.ToThrowIfNullOrEmpty();

        // El nombre por defecto es el de la carpeta de origen. Path.GetFileName entiende el separador de cada sistema
        // operativo; partir la ruta por "\\" sólo funcionaba en Windows.
        customZipName = customZipName.ToIsNullOrEmpty()
            ? Path.GetFileName(sourceDirectoryPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            : customZipName;

        ZipFile.CreateFromDirectory(sourceDirectoryPath, Path.Combine(destinationDirectoryPath ?? string.Empty, $"{customZipName}.zip"), compressionLevel, false);

        if (removeSourceDirectoryPath)
        {
            Directory.Delete(sourceDirectoryPath, true);
        }
    }

    /// <summary>
    /// Comprime el contenido de una carpeta.
    /// </summary>
    /// <param name="sourceFilePath">Path del archivo ZIP que queremos extraer.</param>
    /// <param name="destinationDirectoryPath">Path del directorio donde queremos guardar los archivos.</param>
    /// <param name="overwriteFiles">Sobreescribir los archivos.</param>
    public static void ToZipExtract(
        this string? sourceFilePath,
        string? destinationDirectoryPath,
        bool overwriteFiles = false)
    => ZipFile.ExtractToDirectory(
        sourceFilePath.ToThrowIfNullOrEmpty(),
        destinationDirectoryPath.ToThrowIfNullOrEmpty(),
        overwriteFiles);

    #endregion ToZip

    #region ToContentType

    /// <summary>
    /// Obtiene el tipo del contenido de un archivo.
    /// </summary>
    /// <param name="fileName">Archivo.</param>
    /// <param name="defaultValue">Valor por defecto.</param>
    /// <returns>El tipo de contenido.</returns>
    public static string ToContentType([NotNull] this string? fileName, string defaultValue = MediaTypeNames.Application.Octet)
    {
        fileName.ToThrowIfNullOrEmpty();

        var provider = new FileExtensionContentTypeProvider();

        if (!provider.TryGetContentType(fileName, out var contentType))
        {
            contentType = defaultValue;
        }

        return contentType;
    }

    #endregion ToContentType

    #region ToDirectory

    /// <summary>
    /// Obtiene el path de un archivo.
    /// </summary>
    /// <param name="directoryPath">Directorio donde se buscara el archivo.</param>
    /// <param name="fileName">Nombre del archivo a buscar.</param>
    /// <param name="ignoreCase">Si se ignora el camel case.</param>
    /// <returns>El path del archivo | null.</returns>
    public static string? ToDirectoryFindFilePath(this string? directoryPath, string fileName, bool ignoreCase = true)
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        foreach (var fullFile in Directory.GetFiles(directoryPath))
        {
            var file = Path.GetFileName(fullFile).Split(".")[0];

            if (ignoreCase)
            {
                file = file.ToLower(CultureInfo.CurrentCulture);
                fileName = fileName.ToLower(CultureInfo.CurrentCulture);
            }

            if (file == fileName)
            {
                return fullFile;
            }
        }

        foreach (var path in Directory.GetDirectories(directoryPath))
        {
            var file = path.ToDirectoryFindFilePath(fileName);

            if (!file.ToIsNullOrEmpty())
            {
                return file;
            }
        }

        return null;
    }

    /// <summary>
    /// Obtiene la información de un archivo.
    /// </summary>
    /// <param name="directoryPath">Ruta del directorio donde se buscara el archivo.</param>
    /// <param name="fileName">Nombre del archivo.</param>
    /// <returns>FileInfo | null.</returns>
    public static FileInfo? ToDirectoryFileInfo(this string? directoryPath, string fileName)
    {
        var directory = new DirectoryInfo(directoryPath.ToThrowIfNullOrEmpty());

        // "informe.*" encuentra informe, informe.txt e informe.final.txt.
        var files = directory.GetFiles(string.Concat(fileName.ToThrowIfNullOrEmpty(), ".", "*"));

        if (files.Length < 2)
        {
            return files.FirstOrDefault();
        }

        var name = Path.GetFileName(fileName);

        if (name.Contains('*', StringComparison.Ordinal) || name.Contains('?', StringComparison.Ordinal))
        {
            return files.Single();
        }

        // Con varios, el que se llama exactamente así y, si no, el que sólo le añade la extensión.
        return files.FirstOrDefault(file => string.Equals(file.Name, name, StringComparison.OrdinalIgnoreCase))
            ?? files.Single(file => Path.GetFileNameWithoutExtension(file.Name).Length == name.Length);
    }

    /// <summary>
    /// Elimina todas las filas de un directorio, y opcionalmente puede eliminar los subdirectorios y el directorio raiz.
    /// </summary>
    /// <param name="directoryPath">Ruta del directorio.</param>
    /// <param name="recursive">Si se quiere eliminar todos los subdirectorios.</param>
    /// <param name="directoryDelete">Si se quiere eliminar el directorio raiz.</param>
    public static void ToDirectoryDeleteFiles(this string directoryPath, bool recursive = false, bool directoryDelete = false)
    {
        directoryPath.ToThrowIfNullOrEmpty();

        foreach (var file in Directory.GetFiles(directoryPath))
        {
            var attr = File.GetAttributes(file);

            if ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            {
                File.SetAttributes(file, attr ^ FileAttributes.ReadOnly);
            }

            File.Delete(file);
        }

        if (directoryDelete)
        {
            Directory.Delete(directoryPath, recursive);
        }
    }

    /// <summary>
    /// Guarda un archivo en un directorio, si el directorio no existe lo crea.
    /// </summary>
    /// <param name="directoryPath">Ruta del directorio.</param>
    /// <param name="fileName">Nombre del archivo.</param>
    /// <param name="bytes">Bytes del archivo.</param>
    /// <param name="ifNoExistDirectoryCreate">Si no existe el directorio lo crea.</param>
    /// <returns>Task.</returns>
    public static async Task ToDirectorySaveFileAsync(this string directoryPath, string fileName, byte[] bytes, bool ifNoExistDirectoryCreate = true)
    {
        directoryPath.ToThrowIfNullOrEmpty();
        fileName.ToThrowIfNullOrEmpty();
        bytes.ToThrowIfNullOrEmptyCollection();

        if (ifNoExistDirectoryCreate && !directoryPath.ToIsDirectory())
        {
            Directory.CreateDirectory(directoryPath);
        }

        var path = Path.Combine(directoryPath, fileName);

        await File.WriteAllBytesAsync(path, bytes).ConfigureAwait(false);
    }

    /// <summary>
    /// Obtiene los datos de un archivo.
    /// </summary>
    /// <param name="directoryPath">Directorio donde se encuentra el archivo.</param>
    /// <param name="fileName">Nombre del archivo.</param>
    /// <returns>La información del archivo.</returns>
    public static async Task<(string fileName, string filePath, string fileConvert, byte[] fileBytes, long fileLength, string fileContentType)?> ToDirectoryReadFileAsync(
        this string directoryPath,
        string fileName)
    {
        directoryPath.ToThrowIfNullOrEmpty();
        fileName.ToThrowIfNullOrEmpty();

        var fileInfo = directoryPath.ToDirectoryFileInfo(fileName);

        if (fileInfo is null)
        {
            return null;
        }

        return await ReadFileAsync(fileInfo).ConfigureAwait(false);
    }

    /// <summary>
    /// Obtiene los datos de los archivos que se encuentran el directorio.
    /// </summary>
    /// <param name="directoryPath">Directorio donde se encuentran los archivos.</param>
    /// <param name="searchOption">Opciones de búsqueda.</param>
    /// <param name="includeExtensions">Extensiones ("txt", ".txt") o patrones ("*.txt", "informe.*"); sin ninguno, todos los ficheros. Un nombre completo sin comodín se toma como extensión.</param>
    /// <returns>La lista con los datos de los archivos.</returns>
    public static async Task<List<(string fileName, string filePath, string fileConvert, byte[] fileBytes, long fileLength, string fileContentType)?>?> ToDirectoryReadFilesAsync(
        this string directoryPath,
        SearchOption searchOption = SearchOption.AllDirectories,
        params string[] includeExtensions)
    {
        directoryPath.ToThrowIfNullOrEmpty();

#pragma warning disable SA1010 // Opening square brackets should be spaced correctly
        List<(string fileName, string filePath, string fileConvert, byte[] fileBytes, long fileLength, string fileContentType)?> filesReading = [];
#pragma warning restore SA1010 // Opening square brackets should be spaced correctly

        // Sin extensiones, todos los ficheros (params nunca llega null: sin argumentos es una lista vacía).
        if (includeExtensions is null || includeExtensions.Length == 0)
        {
            includeExtensions = new[] { "*.*" };
        }

        // "txt" y ".txt" valen como "*.txt"; un fichero que encajan dos patrones se lee una vez.
        var paths = includeExtensions
            .Select(x => x.Contains('*', StringComparison.Ordinal) || x.Contains('?', StringComparison.Ordinal) ? x : $"*.{x.TrimStart('.')}")
            .SelectMany(x => Directory.GetFiles(directoryPath, x, searchOption))
            .Distinct(StringComparer.Ordinal);

        foreach (var path in paths)
        {
            // GetFiles devuelve la ruta completa, también de las subcarpetas: se lee ese fichero, no se busca su
            // nombre en la carpeta de arriba.
            filesReading.Add(await ReadFileAsync(new FileInfo(path)).ConfigureAwait(false));
        }

        return filesReading;
    }

    /// <summary>
    /// Crea una carpeta en el directorio de archivos temporales.
    /// </summary>
    /// <param name="folderName">Nombre de la carpeta.</param>
    /// <returns>La ruta comleta de la carpeta creada.</returns>
    public static string ToDirectoryTemporary(this string folderName)
    {
        var path = Path.Combine(Path.GetTempPath(), folderName);

        return Directory.CreateDirectory(path).FullName;
    }

    #endregion ToDirectory

    #region ToFormat

    /// <summary>
    /// Formatea un valor.
    /// </summary>
    /// <param name="value">El valor que se le quiere dar formato.</param>
    /// <param name="args">Los argumentos para el formato.</param>
    /// <returns>El valor formateado.</returns>
    public static string ToFormat(this string value, params object[] args)
    => value.ToFormat(CultureInfo.CurrentCulture, args);

    /// <summary>
    /// Formatea un valor.
    /// </summary>
    /// <param name="value">El valor que se le quiere dar formato.</param>
    /// <param name="formatProvider">El proveedor para dar formato.</param>
    /// <param name="args">Los argumentos para el formato.</param>
    /// <returns>El valor formateado.</returns>
    public static string ToFormat(this string value, IFormatProvider formatProvider, params object[] args)
    => string.Format(formatProvider, value, args);

    #endregion ToFormat

    #region ToAssembly

    /// <summary>
    /// Carga los assemblies por el nombre.
    /// </summary>
    /// <param name="assembly">Nombre del assembly a cargar.</param>
    /// <returns>Assembly.</returns>
    public static Assembly ToAssembly(this string assembly)
    => Assembly.Load(assembly);

    #endregion ToAssembly

    #region ToRandom

    /// <summary>
    /// Caracteres que se requieren remover.
    /// </summary>
    /// <param name="input">Cadena a remplazar.</param>
    /// <param name="length">Cantidad de caracteres que se quieren obtener.</param>
    /// <returns>string | null: si input es nulo o vacio.</returns>
    public static string? ToRandom(this string input, int length)
     => string.IsNullOrWhiteSpace(input) ? null : new string(Enumerable.Repeat(input, length)
          .Select(s => s[RandomNumberGenerator.GetInt32(toExclusive: s.Length)]).ToArray());

    #endregion ToRandom

    private static async Task<(string fileName, string filePath, string fileConvert, byte[] fileBytes, long fileLength, string fileContentType)?> ReadFileAsync(FileInfo fileInfo)
    {
        var fileBytes = await File.ReadAllBytesAsync(fileInfo.FullName).ConfigureAwait(false);

        return (fileInfo.Name, fileInfo.FullName, Convert.ToBase64String(fileBytes), fileBytes, fileInfo.Length, fileInfo.Extension);
    }
}
