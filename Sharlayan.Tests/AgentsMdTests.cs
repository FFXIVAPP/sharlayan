// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AgentsMdTests.cs" company="SyndicatedLife">
//   Copyright© 2007 - 2027 Ryan Wilson <syndicated.life@gmail.com> (https://syndicated.life/)
//   Licensed under the MIT license. See LICENSE.md in the solution root for full license information.
// </copyright>
// <summary>
//   Keeps the AGENTS.md files in step with the code: every directory has one, it mentions each
//   source file and subdirectory, nothing it mentions has gone missing, and it stays short.
//   The rules are described in the root AGENTS.md.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Sharlayan.Tests {
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;

    using Xunit;

    public class AgentsMdTests {
        private const string FileName = "AGENTS.md";

        private const int MaxLines = 60;

        private const int MaxRootLines = 120;

        private static readonly string[] ReferenceExtensions = { ".Config", ".bat", ".cs", ".csproj", ".md", ".props", ".ps1", ".sln", ".targets", ".yml" };

        private static readonly string[] SourceExtensions = { ".bat", ".cs", ".csproj", ".ps1", ".yml" };

        private static readonly string Root = FindRoot();

        // Paths relative to the root with forward slashes. Git decides what belongs to the
        // repository, so build output and the contents of submodules are left out.
        private static readonly string[] Files = ListFiles();

        private static readonly SortedSet<string> Directories = new(Files.SelectMany(ParentsOf), StringComparer.Ordinal);

        public static TheoryData<string> AllDirectories() {
            TheoryData<string> data = new();
            foreach (string directory in Directories) {
                data.Add(directory);
            }

            return data;
        }

        [Theory]
        [MemberData(nameof(AllDirectories))]
        public void Directory_HasCurrentAgentsMd(string directory) {
            string relativePath = Combine(directory, FileName);
            string fullPath = Path.Combine(Root, relativePath);
            Assert.True(File.Exists(fullPath), $"Add {relativePath}, explaining what the directory is for.");

            string text = File.ReadAllText(fullPath);
            int limit = directory.Length == 0 ? MaxRootLines : MaxLines;
            int lines = text.TrimEnd().Split('\n').Length;

            string[] mentions = Regex.Matches(text, "`([^`\n]+)`").Select(m => m.Groups[1].Value).ToArray();
            string[] children = Files.Where(f => ParentOf(f) == directory && SourceExtensions.Contains(Path.GetExtension(f)))
                                     .Select(f => Path.GetFileName(f))
                                     .Concat(Directories.Where(d => d.Length > 0 && ParentOf(d) == directory).Select(d => Path.GetFileName(d) + "/"))
                                     .ToArray();

            List<string> problems = new();
            if (lines > limit) {
                problems.Add($"{lines} lines, limit {limit}; trim it");
            }

            problems.AddRange(children.Where(c => !mentions.Any(m => Matches(m, c))).Select(c => $"doesn't mention {c}"));
            problems.AddRange(mentions.Where(IsPath).Where(m => !Exists(directory, m)).Select(m => $"mentions {m}, which doesn't exist"));

            // The first column of a table lists what is in this directory, so a file of the same
            // name somewhere else doesn't count. Core and Models/Structures share many names.
            problems.AddRange(Regex.Matches(text, @"^\|([^|\n]+)\|", RegexOptions.Multiline)
                                   .SelectMany(row => Regex.Matches(row.Groups[1].Value, "`([^`]+)`"))
                                   .Select(m => m.Groups[1].Value)
                                   .Where(IsPath)
                                   .Where(m => !IsInside(directory, m))
                                   .Select(m => $"lists {m}, which isn't in this directory"));

            Assert.True(problems.Count == 0, $"{relativePath} is out of date: {string.Join("; ", problems)}.");
        }

        private static string Combine(string directory, string name) {
            return directory.Length == 0 ? name : $"{directory}/{name}";
        }

        private static bool Exists(string directory, string mention) {
            IEnumerable<string> candidates = mention.EndsWith('/') ? Directories.Select(d => d + "/") : Files;

            // A mention may be relative to this directory, to the library or to the root, or be a bare name.
            return candidates.Any(c => Matches(mention, c)
                                       || Matches(Combine(directory, mention), c)
                                       || Matches($"Sharlayan/{mention}", c)
                                       || (!mention.TrimEnd('/').Contains('/') && Matches(mention, c.TrimEnd('/').Split('/')[^1] + (c.EndsWith('/') ? "/" : string.Empty))))
                   || Files.Contains(Combine(directory, mention.TrimEnd('/')))
                   || Files.Contains(mention.TrimEnd('/'));
        }

        private static string FindRoot() {
            DirectoryInfo? directory = new(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "build.ps1"))) {
                directory = directory.Parent;
            }

            return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
        }

        private static bool IsInside(string directory, string mention) {
            string path = Combine(directory, mention);
            return Files.Contains(path.TrimEnd('/')) || (mention.EndsWith('/') ? Directories.Contains(path.TrimEnd('/')) : Files.Any(f => Matches(path, f)));
        }

        // Only judge text that is plainly a path: a directory, or a name with a known extension.
        private static bool IsPath(string mention) {
            return Regex.IsMatch(mention, @"^[\w.*/-]+$") && (mention.EndsWith('/') || ReferenceExtensions.Contains(Path.GetExtension(mention)) && mention[0] != '.');
        }

        private static string[] ListFiles() {
            ProcessStartInfo start = new("git", "-c core.quotePath=false ls-files --cached --others --exclude-standard") {
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                WorkingDirectory = Root,
            };
            using Process git = Process.Start(start) ?? throw new InvalidOperationException("Could not start git.");
            string output = git.StandardOutput.ReadToEnd();
            string error = git.StandardError.ReadToEnd();
            git.WaitForExit();
            Assert.True(git.ExitCode == 0, $"git ls-files failed, so AGENTS.md files can't be checked: {error}");

            return output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                         .Where(f => Path.Exists(Path.Combine(Root, f)))
                         .ToArray();
        }

        private static bool Matches(string pattern, string value) {
            return Regex.IsMatch(value, "^" + Regex.Escape(pattern).Replace(@"\*", "[^/]*") + "$");
        }

        private static string ParentOf(string path) {
            int slash = path.LastIndexOf('/');
            return slash < 0 ? string.Empty : path[..slash];
        }

        private static IEnumerable<string> ParentsOf(string file) {
            string directory = file;
            do {
                directory = ParentOf(directory);
                yield return directory;
            }
            while (directory.Length > 0);
        }
    }
}
