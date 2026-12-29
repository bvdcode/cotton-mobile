// SPDX-License-Identifier: MIT
// Copyright (c) 2025–2026 Vadim Belov <https://belov.us>

namespace Cotton.Mobile.Services
{
    public static class CottonFileKindClassifier
    {
        private static readonly HashSet<string> TextFileExtensions =
        [
            with(StringComparer.OrdinalIgnoreCase),
            ".bash",
            ".c",
            ".cc",
            ".conf",
            ".cpp",
            ".cs",
            ".csproj",
            ".css",
            ".csv",
            ".env",
            ".go",
            ".gradle",
            ".h",
            ".hpp",
            ".htm",
            ".html",
            ".ini",
            ".java",
            ".js",
            ".json",
            ".kt",
            ".kts",
            ".log",
            ".m",
            ".markdown",
            ".md",
            ".mm",
            ".php",
            ".props",
            ".py",
            ".rb",
            ".rs",
            ".sh",
            ".sln",
            ".swift",
            ".targets",
            ".text",
            ".toml",
            ".ts",
            ".txt",
            ".xml",
            ".yaml",
            ".yml",
            ".zsh",
        ];

        private static readonly HashSet<string> TextFileNames =
        [
            with(StringComparer.OrdinalIgnoreCase),
            ".editorconfig",
            ".gitattributes",
            ".gitignore",
            "Dockerfile",
            "LICENSE",
            "Makefile",
            "README",
        ];

        private static readonly HashSet<string> TextContentTypes =
        [
            with(StringComparer.OrdinalIgnoreCase),
            "application/javascript",
            "application/json",
            "application/markdown",
            "application/typescript",
            "application/xml",
            "application/x-csharp",
            "application/x-python",
            "application/x-sh",
            "application/x-shellscript",
            "application/x-typescript",
            "application/x-yaml",
            "application/yaml",
            "text/x-c",
            "text/x-csharp",
            "text/x-java-source",
            "text/x-python",
            "text/x-shellscript",
        ];

        private static readonly HashSet<string> DocumentFileExtensions =
        [
            with(StringComparer.OrdinalIgnoreCase),
            ".doc",
            ".docx",
            ".odp",
            ".ods",
            ".odt",
            ".ppt",
            ".pptx",
            ".rtf",
            ".xls",
            ".xlsx",
        ];

        private static readonly HashSet<string> DocumentContentTypes =
        [
            with(StringComparer.OrdinalIgnoreCase),
            "application/msword",
            "application/rtf",
            "application/vnd.ms-excel",
            "application/vnd.ms-powerpoint",
            "application/vnd.oasis.opendocument.presentation",
            "application/vnd.oasis.opendocument.spreadsheet",
            "application/vnd.oasis.opendocument.text",
            "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ];

        public static CottonFileKind ResolveKind(string? name, string? contentType)
        {
            string normalizedName = string.IsNullOrWhiteSpace(name) ? string.Empty : name.Trim();
            string mediaType = CreateContentTypeMediaType(contentType);
            if (IsSvgFile(normalizedName, mediaType))
            {
                return CottonFileKind.Svg;
            }

            if (IsTextFile(normalizedName, mediaType))
            {
                return CottonFileKind.Text;
            }

            if (mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return CottonFileKind.Image;
            }

            if (mediaType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
                || Path.GetExtension(normalizedName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return CottonFileKind.Pdf;
            }

            if (DocumentContentTypes.Contains(mediaType)
                || DocumentFileExtensions.Contains(Path.GetExtension(normalizedName)))
            {
                return CottonFileKind.Document;
            }

            if (mediaType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
            {
                return CottonFileKind.Video;
            }

            if (mediaType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase))
            {
                return CottonFileKind.Audio;
            }

            return CottonFileKind.File;
        }

        public static string CreateContentTypeMediaType(string? contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType))
            {
                return string.Empty;
            }

            string trimmed = contentType.Trim();
            int parameterIndex = trimmed.IndexOf(';', StringComparison.Ordinal);
            string mediaType = parameterIndex < 0
                ? trimmed
                : trimmed[..parameterIndex];
            return mediaType.Trim();
        }

        private static bool IsTextFile(string name, string contentType)
        {
            return contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase)
                || TextContentTypes.Contains(contentType)
                || TextFileExtensions.Contains(Path.GetExtension(name))
                || TextFileNames.Contains(name);
        }

        private static bool IsSvgFile(string name, string contentType)
        {
            return contentType.Equals("image/svg+xml", StringComparison.OrdinalIgnoreCase)
                || Path.GetExtension(name).Equals(".svg", StringComparison.OrdinalIgnoreCase);
        }
    }
}
