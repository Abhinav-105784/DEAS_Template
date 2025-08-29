using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Windows;
using System;
using System.Windows;
using System.Windows.Input;
using Application = Autodesk.AutoCAD.ApplicationServices.Application;

namespace DEAS3_AutoCADTemplate.CommandOne
{
    //All the tools must implement the ICommand interface
    public class CreateAlignments : ICommand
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
        [CommandMethod("DeasCreateAlignmentsFromPolylines")]
        public void RunCommand()
        {

            //Basic example of conditional compiling
            //Use to to support different versions of the Autocad API if they have breaking changes

#if A2021 || A2022 || A2023
            //This code will be executed for Autocad 2021,2022 and 2023 versions
            MessageBox.Show("This is a simple example of how to show a dialog using in the DEAS Civil template. 2021-2022-2023", "Template Command One");
#else
            //This code will be executed for any other version
           // MessageBox.Show("This is a simple example of how to show a dialog using in the DEAS Civil template. 2024 and higher", "Template Command One");
            AlignmentProperties alignment = new AlignmentProperties();
            ListingDropdowns.LayerList1(alignment.Layer);
            ListingDropdowns.LabelSetId1(alignment.LabelSetStyle);
            ListingDropdowns.AlignmentStyleId(alignment.AlignmentStyle);

            System.Windows.Window window = new System.Windows.Window
            {
                Title = "Create Alignment",
                Content = alignment,
                Width = 600,
                Height = 450,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            Application.ShowModalWindow(window);
#endif
        }


    }

}
