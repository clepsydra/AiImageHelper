using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace AiImageHelper.Config
{
    public class ConfigViewModel : ViewModelBase
    {
        public ConfigViewModel(Action<bool> close)
        {
            OkCommand = new RelayCommand(OnOk);
            CancelCommand = new RelayCommand(() => this.close?.Invoke(false));
            this.close = close;
            this.ApiKey = ConfigProvider.ApiKey;
        }

        private string apiKey = string.Empty;

        private readonly Action<bool> close;

        public string ApiKey
        {
            get => this.apiKey;
            set
            {
                this.apiKey = value;
                OnPropertyChanged();
            }
        }

        public ICommand OkCommand { get; }

        public ICommand CancelCommand { get; }

        private void OnOk()
        {
            ConfigProvider.SetApiKey(this.ApiKey);
            this.close(true);
        }
    }
}
