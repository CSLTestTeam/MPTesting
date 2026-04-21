namespace PlaywrightTests.Helpers;

public static class ValidationMessageHelpers
{
    public static string getExpectedRequiredText(string field)
    {
        return $"The {field} field is";
    }
    public static string getExpectedRequiredIfAnyText(string field)
    {
        return $"The {field} field is";
    }
    public static string getExpectedRangeText(string field, int minLength, int maxLength)
    {
        return $"The {field} field must";
    }
    public static string getExpectedInvalidText(string field)
    {
        return $"The {field} field must";
    }
}