using System.Text.RegularExpressions;

namespace GameChangers.Input
{
    // Hint strings are authored for the full keyboard. Other layouts see their own keys instead.
    public static class ControlLabels
    {
        // Whole words only, so "Escape", "Enter" and "Release" stay. A written pair such as "E / A" already names both.
        private static readonly Regex Cancel = new Regex(@"(?<!/\s*)\bEsc\b(?!\s*/)", RegexOptions.CultureInvariant);
        private static readonly Regex Interact = new Regex(@"(?<!/\s*)\bE\b(?!\s*/)", RegexOptions.CultureInvariant);
        private static readonly Regex Sequence = new Regex(@"\bType (the keys|your arrows)\b", RegexOptions.CultureInvariant);

        public static string InteractKey(ControlLayout layout) => layout switch
        {
            ControlLayout.Gamepad => "A",
            ControlLayout.KeyboardRight => "Enter",
            _ => "E"
        };

        public static string CancelKey(ControlLayout layout) => layout switch
        {
            ControlLayout.Gamepad => "B",
            ControlLayout.KeyboardRight => "Backspace",
            _ => "Esc"
        };

        public static string Format(string text, ControlLayout layout)
        {
            if (layout == ControlLayout.Keyboard || string.IsNullOrEmpty(text))
                return text;
            // The arrow keys belong to the partner here, so the left side must not be told to press them.
            if (layout == ControlLayout.KeyboardLeft)
                return Sequence.Replace(text, "$0 with WASD").Replace("←/→", "A/D").Replace("↑/↓", "W/S");
            return Interact.Replace(Cancel.Replace(text, CancelKey(layout)), InteractKey(layout));
        }
    }
}