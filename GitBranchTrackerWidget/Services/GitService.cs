using System;
using System.IO;
using System.Linq;
using LibGit2Sharp;
using GitBranchTrackerWidget.Models;

namespace GitBranchTrackerWidget.Services
{
    public class GitService : IDisposable
    {
        private Repository? _repository;
        private string? _repositoryPath;

        public GitStatus GetStatus(string repositoryPath, string targetBranchName = "main")
        {
            try
            {
                // If repository path changed or not loaded, load it
                if (_repository == null || _repositoryPath != repositoryPath)
                {
                    _repository?.Dispose();
                    _repository = LoadRepository(repositoryPath);
                    _repositoryPath = repositoryPath;
                }

                if (_repository == null)
                {
                    return new GitStatus
                    {
                        RepositoryPath = repositoryPath,
                        RepositoryName = "Invalid Repository",
                        CurrentBranch = "N/A",
                        TargetBranch = targetBranchName,
                        LastUpdated = DateTime.Now
                    };
                }

                // Get current branch
                var currentBranch = _repository.Head;
                if (currentBranch == null || !currentBranch.IsTracking)
                {
                    return new GitStatus
                    {
                        RepositoryPath = repositoryPath,
                        RepositoryName = Path.GetFileName(repositoryPath),
                        CurrentBranch = "No active branch",
                        TargetBranch = targetBranchName,
                        LastUpdated = DateTime.Now
                    };
                }

                // Get target branch (try local first, then remote)
                var targetBranch = _repository.Branches.FirstOrDefault(b =>
                    b.FriendlyName == targetBranchName ||
                    b.FriendlyName == $"origin/{targetBranchName}");

                if (targetBranch == null)
                {
                    return new GitStatus
                    {
                        RepositoryPath = repositoryPath,
                        RepositoryName = Path.GetFileName(repositoryPath),
                        CurrentBranch = currentBranch.FriendlyName,
                        TargetBranch = targetBranchName,
                        LastUpdated = DateTime.Now
                    };
                }

                // Calculate divergence
                var divergence = _repository.ObjectDatabase.CalculateHistoryDivergence(
                    currentBranch.Tip,
                    targetBranch.Tip
                );

                // Check for uncommitted changes
                var status = _repository.RetrieveStatus(new StatusOptions());
                bool hasUncommittedChanges = status.Any();

                return new GitStatus
                {
                    RepositoryPath = repositoryPath,
                    RepositoryName = Path.GetFileName(repositoryPath),
                    CurrentBranch = currentBranch.FriendlyName,
                    TargetBranch = targetBranch.FriendlyName,
                    AheadBy = divergence.AheadBy ?? 0,
                    BehindBy = divergence.BehindBy ?? 0,
                    HasUncommittedChanges = hasUncommittedChanges,
                    LastUpdated = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting Git status: {ex.Message}");
                return new GitStatus
                {
                    RepositoryPath = repositoryPath,
                    RepositoryName = "Error",
                    CurrentBranch = $"Error: {ex.Message}",
                    TargetBranch = targetBranchName,
                    LastUpdated = DateTime.Now
                };
            }
        }

        private Repository? LoadRepository(string path)
        {
            try
            {
                // Try to find .git directory
                var gitPath = Repository.Discover(path);
                if (!string.IsNullOrEmpty(gitPath))
                {
                    return new Repository(gitPath);
                }

                // Check if the path itself is a repository
                if (Repository.IsValid(path))
                {
                    return new Repository(path);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading repository: {ex.Message}");
                return null;
            }
        }

        public void Dispose()
        {
            _repository?.Dispose();
        }
    }
}