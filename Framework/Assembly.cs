using System;

namespace CodeRedLauncher
{
    public static class Assembly
    {
        public enum BuildSources : byte
        {
            GitHub,
            Codeberg
        }

        private static readonly string m_title = "CodeRed Launcher";
        private static readonly string m_description = "Manages and injects the CodeRed module for Rocket League.";
        private static readonly string m_product = "CodeRedLauncher";
        private static readonly string m_copyright = "CodeRedModding 2026";
        private static readonly string m_version = "1.4.9";
        private static readonly string m_frameworkVersion = "10.0";
        private static readonly BuildSources m_buildSource = BuildSources.Codeberg;

        public static string GetTitle() { return m_title; }
        public static string GetDescription() { return m_description; }
        public static string GetProduct() { return m_product; }
        public static string GetCopyright() { return m_copyright; }
        public static string GetVersion() { return m_version; }
        public static string GetFrameworkVersion() { return m_frameworkVersion; }
        public static BuildSources GetBuildSource() { return m_buildSource; }
    }
}