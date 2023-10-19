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
        private readonly Action execute;

        private readonly bool canExecute;

        public event EventHandler CanExecuteChanged;

        public RelayCommand(Action execute)
        {
            if(execute == null)
            {
                throw new ArgumentNullException();
            }

            this.execute = execute;
        }

        public RelayCommand(Action execute, bool canExecute)
        {
            if (execute == null)
            {
                throw new ArgumentNullException();
            }

            this.execute = execute;
            this.canExecute = canExecute;
        }

        public void NotifyCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
        //public bool CanExecute(TParam parameter)
        public bool CanExecute(object parameter)
        {
            if (isTParam(parameter))
            {
                return this.canExecute;
            }
            throw new ArgumentNullException();
        }

        //public void Execute(TParam parameter)
        public void Execute(object parameter)
        {
            if (isTParam(parameter))
            {
                this.execute();
            }
            throw new ArgumentNullException();
        }

        private bool isTParam(object parameter)
        {
            if (parameter is TParam && parameter != null)
            {
                return true;
            }
            return false;
        }
        //public void Refresh()
        //{
        //    this.
        //}
    }
}
