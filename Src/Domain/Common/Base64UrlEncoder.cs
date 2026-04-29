namespace SqlTraining.Domain.Common;

/// <summary>
/// Обеспечивает кодирование и декодирование строк и массивов байт в формате Base64Url.
/// </summary>
public static class Base64UrlEncoder
{
    private const char Base64PadCharacter = '=';
    private const string DoubleBase64PadCharacter = "==";
    private const char Base64Character62 = '+';
    private const char Base64Character63 = '/';
    private const char Base64UrlCharacter62 = '-';
    private const char Base64UrlCharacter63 = '_';

    /// <summary>
    /// Выполняет кодирование в формат base64url, которое отличается от обычного base64 следующим образом:
    /// * Заполнение пропускается, поэтому символ '=' не нуждается в процентном кодировании.
    /// * 62-й и 63-й символы обычной кодировки base64 ('+' и '/') заменяются на ('-' и '_').
    /// Эти изменения делают алфавит кодировки безопасным для использования в именах файлов и URL.
    /// </summary>
    /// <param name="arg">Строка для кодирования.</param>
    /// <returns>Строка в кодировке Base64Url на основе байтов UTF8.</returns>
    public static string Encode(string arg) => Encode(global::System.Text.Encoding.UTF8.GetBytes(arg));

    /// <summary>
    /// Преобразует часть массива 8-битных беззнаковых целых чисел в эквивалентное строковое представление,
    /// закодированное цифрами base-64-url.
    /// </summary>
    /// <param name="inArray">Массив 8-битных беззнаковых целых чисел.</param>
    /// <param name="offset">Смещение в массиве <paramref name="inArray"/>.</param>
    /// <param name="length">Количество элементов массива <paramref name="inArray"/> для преобразования.</param>
    /// <returns>Строковое представление в кодировке base-64-url.</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="inArray"/> равен null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если смещение или длина отрицательны, ИЛИ их сумма превышает длину массива.</exception>
    public static string Encode(byte[] inArray, int offset, int length)
    {
        var s = Convert.ToBase64String(inArray, offset, length);
        s = s.Split(Base64PadCharacter)[0]; // Удаление любых завершающих символов заполнения
        s = s.Replace(Base64Character62, Base64UrlCharacter62);  // Замена 62-го символа
        s = s.Replace(Base64Character63, Base64UrlCharacter63);  // Замена 63-го символа
        return s;
    }

    /// <summary>
    /// Преобразует массив 8-битных беззнаковых целых чисел в эквивалентное строковое представление,
    /// закодированное цифрами base-64-url.
    /// </summary>
    /// <param name="inArray">Массив 8-битных беззнаковых целых чисел.</param>
    /// <returns>Строковое представление в кодировке base-64-url.</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="inArray"/> равен null.</exception>
    public static string Encode(byte[] inArray)
    {
        var s = Convert.ToBase64String(inArray, 0, inArray.Length);
        s = s.Split(Base64PadCharacter)[0]; // Удаление любых завершающих символов заполнения
        s = s.Replace(Base64Character62, Base64UrlCharacter62);  // Замена 62-го символа
        s = s.Replace(Base64Character63, Base64UrlCharacter63);  // Замена 63-го символа
        return s;
    }

    /// <summary>
    /// Преобразует указанную строку, кодирующую двоичные данные в формате base-64-url,
    /// в эквивалентный массив 8-битных беззнаковых целых чисел.
    /// </summary>
    /// <param name="str">Строка в кодировке base64Url.</param>
    /// <returns>Массив байтов UTF8.</returns>
    /// <exception cref="FormatException">Выбрасывается, если формат строки неверный.</exception>
    public static byte[] DecodeBytes(string str)
    {
        // Восстановление 62-го символа
        str = str.Replace(Base64UrlCharacter62, Base64Character62);

        // Восстановление 63-го символа
        str = str.Replace(Base64UrlCharacter63, Base64Character63);

        // Проверка и восстановление заполнения
        switch (str.Length % 4)
        {
            case 0:
                // Заполнение не требуется
                break;
            case 2:
                // Требуется два символа заполнения
                str += DoubleBase64PadCharacter;
                break;
            case 3:
                // Требуется один символ заполнения
                str += Base64PadCharacter;
                break;
            default:
                throw new FormatException("Неверная длина строки для кодировки Base64Url.");
        }

        return Convert.FromBase64String(str);
    }

    /// <summary>
    /// Декодирует строку из формата Base64Url в стандартную строку UTF8.
    /// </summary>
    /// <param name="arg">Строка для декодирования.</param>
    /// <returns>Раскодированная строка UTF8.</returns>
    public static string Decode(string arg) => global::System.Text.Encoding.UTF8.GetString(DecodeBytes(arg));
}
