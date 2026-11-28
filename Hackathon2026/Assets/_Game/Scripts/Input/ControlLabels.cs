using System.Text.RegularExpressions;

namespace GameChangers.Input
{
    // Hint strings are authored with keyboard names. A gamepad owner sees the matching buttons instead.
    public static class ControlLabels
    {
        // Whole words only, so "Escape", "Enter" and "Release" stay. A written pair such as "E / A" already names both.
        private static readonly Regex Cancel = new Regex(@"(?<!/\s*)\bEsc\b(?!\s*/)", RegexOptions.CultureInvariant);
        private static readonly Regex Interact = new Regex(@"(?<!/\s*)\bE\b(?!\s*/)", RegexOptions.CultureInvariant);

        public static string Format(string text, bool gamepad)
        {
            if (!gamepad || string.IsNullOrEmpty(text))
                return text;
            return Interact.Replace(Cancel.Replace(text, "B"), "A");
        }
    }
}
