using Microsoft.Win32;
using System;
using System.Windows.Media.Imaging;
using System.Windows.Input;

namespace Imagine.ViewModels
{
    public class DetectionViewModel : ViewModelBase
    {
        private BitmapSource _rawImage;
        private BitmapSource _resultImage;

        public BitmapSource RawImage
        {
            get => _rawImage;
            set { _rawImage = value; OnPropertyChanged(); }
        }

        public BitmapSource ResultImage
        {
            get => _resultImage;
            set { _resultImage = value; OnPropertyChanged(); }
        }

        public ICommand UploadCommand { get; }
        public ICommand CameraCommand { get; }
        public ICommand ProcessCommand { get; }

        public DetectionViewModel(MainViewModel mainVM)
        {
/*            var defaultUri = new Uri("/Assets/school_logo.png");
            RawImage = new BitmapImage(defaultUri);
            ResultImage = new BitmapImage(defaultUri);*/
            UploadCommand = new RelayCommand(o =>
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "图片文件 (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == true)
                {
                    RawImage = new BitmapImage(new Uri(openFileDialog.FileName));
                    ResultImage = null;
                }
            });

            CameraCommand = new RelayCommand(o =>
            {
                System.Windows.MessageBox.Show("正在初始化摄像头设备...", "提示");
            });

            ProcessCommand = new RelayCommand(o =>
            {
                if (RawImage == null)
                {
                    System.Windows.MessageBox.Show("请先上传图片！");
                    return;
                }
                ResultImage = RawImage;
                System.Windows.MessageBox.Show("检测完成！");
            });
        }
    }
}