using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HMI_Wafer_Handling_System
{
    /// <summary>
    /// A command that relays its functionality to other objects by invoking delegates.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;           // Action to execute when the command is invoked
        private readonly Func<object, bool> _canExecute;    // Function to determine if the command can execute

        public event EventHandler CanExecuteChanged         // Event to signal when the ability to execute the command changes
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)   // Constructor
        {
            this._execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this._canExecute = canExecute;
        }

        public bool CanExecute(object parameter)    // Determines if the command can execute
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)       // Executes the command
        {
            _execute(parameter);
        }
    }
}
