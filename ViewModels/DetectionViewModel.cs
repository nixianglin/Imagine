using System;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Imagine.ViewModels
{
    public class DetectionViewModel : ViewModelBase
    {
        private BitmapSource _rawImage;
        private BitmapSource _hazeRemovedImage;
        private BitmapSource _resultImage;

        public BitmapSource RawImage
        {
            get => _rawImage;
            set { _rawImage = value; OnPropertyChanged(); }
        }

        public BitmapSource HazeRemovedImage
        {
            get => _hazeRemovedImage;
            set { _hazeRemovedImage = value; OnPropertyChanged(); }
        }

        public BitmapSource ResultImage
        {
            get => _resultImage;
            set { _resultImage = value; OnPropertyChanged(); }
        }
        private bool _isSecondStage;
        public bool IsSecondStage
        {
            get => _isSecondStage;
            set { _isSecondStage = value; OnPropertyChanged(); }
        }
        // 定义静态资源路径
        private readonly string demoUri = "pack://application:,,,/Assets/1.png";
        private readonly string secondUri = "pack://application:,,,/Assets/2.png";
        private readonly string thereUri = "pack://application:,,,/Assets/3.png";

        // 命令
        public ICommand UploadCommand { get; }
        public ICommand DehazeCommand { get; }
        public ICommand ProcessCommand { get; }
        public ICommand ResetCommand { get; }

        public DetectionViewModel(MainViewModel mainVM)
        {
            UploadCommand = new RelayCommand(o => {
                var dialog = new Microsoft.Win32.OpenFileDialog();
                if (dialog.ShowDialog() == true)
                {
                    IsSecondStage = false; // 回到第一阶段
                    RawImage = new BitmapImage(new Uri(demoUri, UriKind.Absolute));
                    HazeRemovedImage = null;
                    ResultImage = null;
                }
            });

            DehazeCommand = new RelayCommand(o => {
                if (RawImage == null) return;
                HazeRemovedImage = new BitmapImage(new Uri(secondUri, UriKind.Absolute));
                IsSecondStage = false; // 依然留在第一阶段看对比
            });

            ProcessCommand = new RelayCommand(o => {
                if (HazeRemovedImage == null) return;
                ResultImage = new BitmapImage(new Uri(thereUri, UriKind.Absolute));
                IsSecondStage = true; // 切换到第二阶段，显示去雾图和检测图
            });

            ResetCommand = new RelayCommand(o => IsSecondStage = false);
        }
    }
}