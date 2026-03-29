namespace UserManagementApi.Models;

public class ValidationHelper
{
    /// <summary>
    /// Validates if an email address is in proper format
    /// </summary>
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validates if a phone number contains only valid characters
    /// </summary>
    public static bool IsValidPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return true; // Phone number is optional

        // Allow digits, spaces, hyphens, parentheses, and plus sign
        return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^[0-9\s\-\(\)\+]*$");
    }

    /// <summary>
    /// Sanitizes user input by trimming whitespace
    /// </summary>
    public static string SanitizeInput(string? input)
    {
        return input?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Validates user input for required fields
    /// </summary>
    public static (bool isValid, string? errorMessage) ValidateUserInput(string? name, string? email, string? phoneNumber)
    {
        // Check for null/empty
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required and cannot be empty");

        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email is required and cannot be empty");

        // Check length constraints
        if (name.Length < 2 || name.Length > 100)
            return (false, "Name must be between 2 and 100 characters");

        if (email.Length > 256)
            return (false, "Email must not exceed 256 characters");

        // Validate email format
        if (!IsValidEmail(email))
            return (false, "Email format is invalid");

        // Validate phone number format if provided
        if (!string.IsNullOrWhiteSpace(phoneNumber) && !IsValidPhoneNumber(phoneNumber))
            return (false, "Phone number contains invalid characters");

        if (!string.IsNullOrWhiteSpace(phoneNumber) && phoneNumber.Length > 20)
            return (false, "Phone number must not exceed 20 characters");

        return (true, null);
    }
}
