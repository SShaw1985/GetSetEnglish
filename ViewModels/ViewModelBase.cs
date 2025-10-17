using System.ComponentModel;

namespace AllSet
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        
        // Fody will automatically implement RaisePropertyChanged for all properties
        // No need for manual property change notifications!
    }
}



