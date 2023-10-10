namespace UsersService.Core.UnitTests.Common;

public static class WrongPasswords
{
    public const string Empty = "";

    public const string OnlyLowercase = "qwerty";

    public const string OnlyUppercase = "QWERTY";

    public const string OnlyDigits = "1232442";

    public const string OnlyLowercaseAndUppercase = "qwertyQWERTY";

    public const string OnlyLowercaseAndDigits = "qwerty123";

    public const string OnlyUppercaseAndDigits = "QWERTY123";

    public const string TooShort = "qQ44";

    public const string TooLong = "qqqqqqqqqqqqqqqqqqqqqqqqqqqqqqQQQQQQQQQQQQQQQQQQQQQQQQQQQQQQ55555";
}