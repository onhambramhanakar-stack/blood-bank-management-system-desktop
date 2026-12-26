using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BloodBankManagementSystem.Helpers
{
    /// <summary>
    /// Helper class for validating user inputs across the application
    /// </summary>
    public static class ValidationHelper
    {
        // Blood groups list (constant)
        public static readonly string[] BloodGroups = { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };

        // Genders list
        public static readonly string[] Genders = { "Male", "Female", "Other" };

        /// <summary>
        /// Validates if a string is not null or empty
        /// </summary>
        public static bool IsNotEmpty(string input, string fieldName, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = $"{fieldName} cannot be empty.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates donor name (letters and spaces only)
        /// </summary>
        public static bool IsValidName(string name, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Name cannot be empty.";
                return false;
            }

            // Allow letters, spaces, dots, and hyphens
            Regex nameRegex = new Regex(@"^[a-zA-Z\s\.\-]+$");
            if (!nameRegex.IsMatch(name))
            {
                errorMessage = "Name should contain only letters, spaces, dots, or hyphens.";
                return false;
            }

            if (name.Length < 2 || name.Length > 100)
            {
                errorMessage = "Name should be between 2 and 100 characters.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates age (must be between 18 and 65 for blood donation)
        /// </summary>
        public static bool IsValidAge(string ageText, out int age, out string errorMessage)
        {
            age = 0;

            if (!int.TryParse(ageText, out age))
            {
                errorMessage = "Age must be a valid number.";
                return false;
            }

            if (age < 18)
            {
                errorMessage = "Donor must be at least 18 years old to donate blood.";
                return false;
            }

            if (age > 65)
            {
                errorMessage = "Donor cannot be older than 65 years for blood donation.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates mobile number (10 digits, Indian format)
        /// </summary>
        public static bool IsValidMobileNumber(string mobile, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                errorMessage = "Mobile number cannot be empty.";
                return false;
            }

            // Remove any spaces or dashes
            mobile = mobile.Replace(" ", "").Replace("-", "");

            // Check if it's exactly 10 digits
            Regex mobileRegex = new Regex(@"^[6-9][0-9]{9}$");
            if (!mobileRegex.IsMatch(mobile))
            {
                errorMessage = "Please enter a valid 10-digit mobile number starting with 6,7,8, or 9.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates email address format
        /// </summary>
        public static bool IsValidEmail(string email, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = string.Empty; // Email is optional
                return true;
            }

            try
            {
                Regex emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!emailRegex.IsMatch(email))
                {
                    errorMessage = "Please enter a valid email address (e.g., name@example.com).";
                    return false;
                }

                errorMessage = string.Empty;
                return true;
            }
            catch
            {
                errorMessage = "Invalid email format.";
                return false;
            }
        }

        /// <summary>
        /// Validates blood group selection
        /// </summary>
        public static bool IsValidBloodGroup(string bloodGroup, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(bloodGroup))
            {
                errorMessage = "Please select a blood group.";
                return false;
            }

            if (Array.IndexOf(BloodGroups, bloodGroup) == -1)
            {
                errorMessage = "Invalid blood group selected.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates gender selection
        /// </summary>
        public static bool IsValidGender(string gender, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(gender))
            {
                errorMessage = "Please select gender.";
                return false;
            }

            if (Array.IndexOf(Genders, gender) == -1)
            {
                errorMessage = "Invalid gender selected.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates blood units (positive integer)
        /// </summary>
        public static bool IsValidUnits(string unitsText, out int units, out string errorMessage)
        {
            units = 0;

            if (string.IsNullOrWhiteSpace(unitsText))
            {
                errorMessage = "Please enter number of units.";
                return false;
            }

            if (!int.TryParse(unitsText, out units))
            {
                errorMessage = "Units must be a valid number.";
                return false;
            }

            if (units <= 0)
            {
                errorMessage = "Units must be greater than 0.";
                return false;
            }

            if (units > 50)
            {
                errorMessage = "Maximum 50 units can be requested at a time.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if date is not in future
        /// </summary>
        public static bool IsValidDate(DateTime date, out string errorMessage)
        {
            if (date > DateTime.Now)
            {
                errorMessage = "Date cannot be in the future.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates last donation date (cannot be in future and should be within last 6 months for eligibility)
        /// </summary>
        public static bool IsValidLastDonationDate(DateTime lastDonationDate, out string errorMessage, bool checkEligibility = false)
        {
            if (lastDonationDate > DateTime.Now)
            {
                errorMessage = "Last donation date cannot be in the future.";
                return false;
            }

            if (checkEligibility && lastDonationDate > DateTime.Now.AddMonths(-3))
            {
                errorMessage = "Donor must wait at least 3 months between donations.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates hospital name
        /// </summary>
        public static bool IsValidHospitalName(string name, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "Hospital name cannot be empty.";
                return false;
            }

            if (name.Length < 2 || name.Length > 150)
            {
                errorMessage = "Hospital name should be between 2 and 150 characters.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates address (basic validation)
        /// </summary>
        public static bool IsValidAddress(string address, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                errorMessage = "Address cannot be empty.";
                return false;
            }

            if (address.Length < 5 || address.Length > 255)
            {
                errorMessage = "Address should be between 5 and 255 characters.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates username for login
        /// </summary>
        public static bool IsValidUsername(string username, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                errorMessage = "Username cannot be empty.";
                return false;
            }

            if (username.Length < 3 || username.Length > 50)
            {
                errorMessage = "Username should be between 3 and 50 characters.";
                return false;
            }

            // Allow letters, numbers, and underscore only
            Regex usernameRegex = new Regex(@"^[a-zA-Z0-9_]+$");
            if (!usernameRegex.IsMatch(username))
            {
                errorMessage = "Username can only contain letters, numbers, and underscores.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates password strength
        /// </summary>
        public static bool IsValidPassword(string password, out string errorMessage, bool checkStrength = false)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Password cannot be empty.";
                return false;
            }

            if (password.Length < 4)
            {
                errorMessage = "Password must be at least 4 characters long.";
                return false;
            }

            if (checkStrength)
            {
                // Optional: Strong password validation for admin users
                bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;

                foreach (char c in password)
                {
                    if (char.IsUpper(c)) hasUpper = true;
                    else if (char.IsLower(c)) hasLower = true;
                    else if (char.IsDigit(c)) hasDigit = true;
                    else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                }

                if (!hasUpper)
                {
                    errorMessage = "Password must contain at least one uppercase letter.";
                    return false;
                }
                if (!hasLower)
                {
                    errorMessage = "Password must contain at least one lowercase letter.";
                    return false;
                }
                if (!hasDigit)
                {
                    errorMessage = "Password must contain at least one number.";
                    return false;
                }
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if passwords match
        /// </summary>
        public static bool DoPasswordsMatch(string password, string confirmPassword, out string errorMessage)
        {
            if (password != confirmPassword)
            {
                errorMessage = "Passwords do not match.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Shows a validation error message box
        /// </summary>
        public static void ShowValidationError(string errorMessage)
        {
            MessageBox.Show(errorMessage, "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Shows a success message box
        /// </summary>
        public static void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Shows a confirmation dialog and returns user choice
        /// </summary>
        public static DialogResult ShowConfirmation(string message, string title = "Confirm")
        {
            return MessageBox.Show(message, title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        /// <summary>
        /// Shows an error message box
        /// </summary>
        public static void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Checks if donor is eligible to donate (based on last donation date)
        /// </summary>
        public static bool IsDonorEligible(DateTime lastDonationDate, out string message)
        {
            DateTime nextEligibleDate = lastDonationDate.AddMonths(3);

            if (DateTime.Now < nextEligibleDate)
            {
                message = $"Donor can donate again on {nextEligibleDate:dd/MM/yyyy}. " +
                         $"Please wait {(nextEligibleDate - DateTime.Now).Days} more days.";
                return false;
            }

            message = "Donor is eligible to donate blood.";
            return true;
        }

        /// <summary>
        /// Calculates donor eligibility status with detailed information
        /// </summary>
        public static string GetDonorEligibilityStatus(DateTime lastDonationDate)
        {
            DateTime nextEligibleDate = lastDonationDate.AddMonths(3);

            if (DateTime.Now >= nextEligibleDate)
                return "Eligible";
            else
                return $"Eligible on {nextEligibleDate:dd/MM/yyyy}";
        }

        /// <summary>
        /// Validates if a ComboBox has a selected item
        /// </summary>
        public static bool IsComboBoxSelected(ComboBox comboBox, string fieldName, out string errorMessage)
        {
            if (comboBox.SelectedItem == null || comboBox.SelectedIndex == -1)
            {
                errorMessage = $"Please select {fieldName}.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if a DateTimePicker has a valid date
        /// </summary>
        public static bool IsValidDateTimePicker(DateTimePicker dtp, out string errorMessage, bool allowFuture = false)
        {
            if (!allowFuture && dtp.Value > DateTime.Now)
            {
                errorMessage = "Date cannot be in the future.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Sanitizes input to prevent SQL injection (basic)
        /// </summary>
        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove potentially dangerous characters
            string sanitized = input.Replace("'", "''");
            sanitized = sanitized.Replace("--", "");
            sanitized = sanitized.Replace(";", "");

            return sanitized.Trim();
        }

        /// <summary>
        /// Validates if text is within length limit
        /// </summary>
        public static bool IsWithinLength(string input, int maxLength, out string errorMessage, int minLength = 0)
        {
            if (input == null) input = string.Empty;

            if (input.Length < minLength)
            {
                errorMessage = $"Input must be at least {minLength} characters.";
                return false;
            }

            if (input.Length > maxLength)
            {
                errorMessage = $"Input cannot exceed {maxLength} characters.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if a numeric value is within range
        /// </summary>
        public static bool IsInRange(int value, int min, int max, out string errorMessage)
        {
            if (value < min || value > max)
            {
                errorMessage = $"Value must be between {min} and {max}.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}