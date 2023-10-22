using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ToolKitMVVM_PocketBook
{
    public class RelayCommand<TParam> : ICommand
    //public class RelayCommand : ICommand
    {
        //private TParam param;
        private readonly Action<TParam> execute;

        private readonly Func<TParam, bool> canExecute;

        public event EventHandler CanExecuteChanged;

        public RelayCommand(Action<TParam> execute, Func<TParam, bool> canExecute = null)
        {
            if (execute == null)
            {
                throw new ArgumentNullException();
            }

            this.execute = execute;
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

        public void Execute(object parameter)
        {
            this.execute((TParam)parameter);
        }

    }

    public class RelayCommand : RelayCommand<object>
    {
        public RelayCommand(Action execute, Func<bool> canExecute = null) :
            base(new Action<object>(obj => execute()),
            canExecute != null ? new Func<object, bool>(obj => canExecute()) : null) {}
    }
}
