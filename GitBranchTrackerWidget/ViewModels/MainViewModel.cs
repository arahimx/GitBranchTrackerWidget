using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using GitBranchTrackerWidget.Models;
using GitBranchTrackerWidget.Services;

namespace GitBranchTrackerWidget.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly GitService _gitService;
        private readonly DispatcherTimer _refreshTimer;
        private GitStatus _gitStatus;
        private string _repositoryPath;
        private string _targetBranch;
        private double _opacity;
        private bool _isAlwaysOnTop;

        public GitStatus GitStatus
        {
            get => _gitStatus;
            set
            {
                _gitStatus = value;
                OnPropertyChanged(nameof(GitStatus));
                OnPropertyChanged(nameof(StatusDisplay));
            }
        }

        public string RepositoryPath
        {
            get => _repositoryPath;
            set
            {
                if (_repositoryPath != value)
                {
                    _repositoryPath = value;
                    OnPropertyChanged(nameof(RepositoryPath));
                    RefreshStatus();
                }
            }
        }

        public string TargetBranch
        {
            get => _targetBranch;
            set
            {
                if (_targetBranch != value)
                {
                    _targetBranch = value;
                    OnPropertyChanged(nameof(TargetBranch));
                    RefreshStatus();
                }
            }
        }

        public double Opacity
        {
            get => _opacity;
            set
            {
                if (Math.Abs(_opacity - value) > 0.01)
                {
                    _opacity = value;
                    OnPropertyChanged(nameof(Opacity));
                }
            }
        }

        public bool IsAlwaysOnTop
        {
            get => _isAlwaysOnTop;
            set
            {
                if (_isAlwaysOnTop != value)
                {
                    _isAlwaysOnTop = value;
                    OnPropertyChanged(nameof(IsAlwaysOnTop));
                }
            }
        }

        public string StatusDisplay => GitStatus?.StatusSummary ?? "Loading...";

        public MainViewModel()
        {
            _gitService = new GitService();
            _refreshTimer = new DispatcherTimer();
            _repositoryPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            _targetBranch = "main";
            _opacity = 0.85;
            _isAlwaysOnTop = true;

            GitStatus = new GitStatus();

            SetupTimer();
        }

        private void SetupTimer()
        {
            _refreshTimer.Interval = TimeSpan.FromSeconds(2);
            _refreshTimer.Tick += (sender, args) => RefreshStatus();
            _refreshTimer.Start();
        }

        public void RefreshStatus()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                GitStatus = _gitService.GetStatus(RepositoryPath, TargetBranch);
            });
        }

        public void StartMonitoring()
        {
            _refreshTimer.Start();
        }

        public void StopMonitoring()
        {
            _refreshTimer.Stop();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}