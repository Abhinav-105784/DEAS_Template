using Autodesk.AutoCAD.Runtime;
using System;
using System.Windows.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Application;

namespace DEAS3_AutoCADTemplate.CommandTwo
{

    //All the tools must implement the ICommand interface
    public class CommandTwo : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }


        //This method is call when the button in the ribbon is pressed
        public void Execute(object parameter)
        {
            RunCommand();
        }

        //Having the main logic on a different method rather than inside Execute allows to call the method
        //using the command line. Any method called using the command line must return void and have no parameters
        //The CommandMethod attribute allows to defined the name the users must type to trigger the command
        //The CommandMethod attribute is not mandatory, only add it if you want the users to invoked the
        //code using the command line
        //IMPORTANT: Commands invoked using the command line will not be included in the DEAS Metrics,
        //DEAS only tracks commands triggered using the ribbon
        [CommandMethod("DeasCommandTwo")]
        public void RunCommand()
        {
            CommandTwoWindow window = new CommandTwoWindow();
            Application.ShowModelessWindow(window);
        }

    }
}
