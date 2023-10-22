using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ToolKitMVVM_PocketBook
{
    public class AsyncRelayCommand<TParam> : ICommand
    {
        private readonly Func<TParam, Task> executeAsync;
        private readonly Func<TParam, bool> canExecute;

        public event EventHandler CanExecuteChanged;

        public AsyncRelayCommand(Func<TParam, Task> executeAsync, Func<TParam, bool> canExecute = null)
        {
            if (executeAsync == null)
            {
                throw new ArgumentNullException();
            }

            this.executeAsync = executeAsync;
            this.canExecute = canExecute ?? (_ => true);
        }

        public void RefreshCommand()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool CanExecute(object parameter)
        {
            return this.canExecute == null || this.canExecute((TParam)parameter);
        }

        public async void Execute(object parameter)
        {
            await ExecuteAsync((TParam)parameter);
        }

        public async Task ExecuteAsync(TParam parameter)
        {
            await executeAsync(parameter);
        }
    }

    public class AsyncRelayCommand : AsyncRelayCommand<object>
    {
        public AsyncRelayCommand(Func<Task> executeAsync, Func<bool> canExecute = null) :
            base(new Func<object, Task>(async obj => await executeAsync()),
            canExecute != null ? new Func<object, bool>(obj => canExecute()) : null)
        { }
    }
}
