using System;
using System.Collections.Generic;

namespace GitBranchTrackerWidget.Models
{
    public class GitStatus
    {
        public string RepositoryName { get; set; } = string.Empty;
        public string RepositoryPath { get; set; } = string.Empty;
        public string CurrentBranch { get; set; } = string.Empty;
        public string TargetBranch { get; set; } = string.Empty;
        public int AheadBy { get; set; }
        public int BehindBy { get; set; }
        public DateTime LastUpdated { get; set; }
        public bool HasUncommittedChanges { get; set; }

        // New properties
        public List<string> AvailableBranches { get; set; } = new List<string>();
        public List<string> AvailableRepositories { get; set; } = new List<string>();
        public string SelectedRepository { get; set; } = string.Empty;
        public string SelectedSourceBranch { get; set; } = string.Empty;
        public string SelectedTargetBranch { get; set; } = string.Empty;

        public string StatusColor
        {
            get
            {
                if (AheadBy == 0 && BehindBy == 0)
                    return "#4CAF50"; // Green - in sync
                else if (AheadBy > 0 && BehindBy == 0)
                    return "#FFC107"; // Yellow - ahead only
                else if (BehindBy > 0)
                    return "#F44336"; // Red - behind
                else
                    return "#2196F3"; // Blue - other
            }
        }

        public string StatusSummary
        {
            get
            {
                if (AheadBy == 0 && BehindBy == 0)
                    return "In sync";
                else if (AheadBy > 0 && BehindBy == 0)
                    return $"Ahead by {AheadBy} commit{(AheadBy > 1 ? "s" : "")}";
                else if (AheadBy == 0 && BehindBy > 0)
                    return $"Behind by {BehindBy} commit{(BehindBy > 1 ? "s" : "")}";
                else
                    return $"{AheadBy} ahead, {BehindBy} behind";
            }
        }
    }
}