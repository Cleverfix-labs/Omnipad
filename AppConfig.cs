using System;

namespace Omnipad
{
    public static class AppConfig
    {
        // Change these values whenever you need to update your branding
        public const string InitiativeName = "Cleverfix labs";
        public const string DeveloperName = "Vishal Kanani";

        // This combines them for easy use
        public static string FullCredit => $"{InitiativeName}{Environment.NewLine}Developed by {DeveloperName}";
    }
}