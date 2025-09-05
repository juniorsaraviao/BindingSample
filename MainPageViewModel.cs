using CommunityToolkit.Mvvm.ComponentModel;

namespace BindingSample
{
    public partial class Data : ObservableObject
    {
        public int DataNum { get; set; }
        public bool HasDataNum => DataNum > 0;

        [ObservableProperty]
        public bool hasData;

        [ObservableProperty]
        public string stringValue;
    }

    public class MainPageViewModel : BaseViewModel
    {
        Data data = new Data();

        public Data Data
        {
            get => data;
            set
            {
                data = value;
                OnPropertyChanged();
            }
        }

        bool isVisible = false;

        public bool IsVisible
        {
            get => isVisible;
            set
            {
                isVisible = value;
                OnPropertyChanged();
            }
        }

        public Command UpdateCommand { get; }

        public MainPageViewModel()
        {
            UpdateCommand = new Command(Update);
        }

        void Update()
        {
            IsVisible = !IsVisible;
            if (Data == null)
            {
                Data = new Data { DataNum = 1, HasData = true, StringValue = "Title" };
            }
            else
            {
                Data.HasData = false;
            }
        }
    }
}
