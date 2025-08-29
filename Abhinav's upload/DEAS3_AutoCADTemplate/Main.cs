using Autodesk.AutoCAD.Runtime;
using Autodesk.Windows;
using DEAS3_AutoCADTemplate.CommandOne;
using System.Windows;
using System.IO;
using System;
using System.Drawing;
using System.Windows.Media.Imaging;

namespace DEAS3_AutoCADTemplate
{
    public class Main : IExtensionApplication
    {
        //This method will be run during the loading of the worskpace
        //Add any initialization logic here
        public void Initialize()
        {


            //The ribbon elements are only create for the debug configuration
            //This allow the developer to test and debug their tool outside of DEAS before pushing changes
            //DEAS will create the UI itself once the toolkit is loaded so it is important that the release versions
            //of the toolkit don't create UI
#if StandAlone
            CreateUI();
#endif
        }
        //This method will be run during close down of AutoCAD
        //Add any termination logic here
        public void Terminate()
        {

        }

        private void CreateUI()
        {
            //Create tab
            RibbonTab ribbonTab = new RibbonTab
            {
                Title = "DEAS 3 - $safeprojectname$",
                Id = "DEAS 3 - $safeprojectname$"
            };
            ComponentManager.Ribbon.Tabs.Add(ribbonTab);

            //Create panel
            RibbonPanelSource panelSource = new RibbonPanelSource
            {
                Title = "Sample tools"
            };
            RibbonPanel panel = new RibbonPanel
            {
                Source = panelSource
            };
            ribbonTab.Panels.Add(panel);

            //Create first button

            //Any icon defined here is only for the local build,
            //the icons used by DEAS must be define in the DEAS website
            BitmapImage buttonIcon = new BitmapImage();
            buttonIcon.BeginInit();
            buttonIcon.UriSource = new Uri($"pack://application:,,,/DEAS3_AutoCADTemplate;component/Resources/deasIcon32.png");
            buttonIcon.DecodePixelWidth = 32;
            buttonIcon.DecodePixelHeight = 32;
            buttonIcon.EndInit();

            RibbonButton buttonOne = new RibbonButton
            {
                Text = "Create Alignments",
                ShowText = true,
                Image = buttonIcon,
                LargeImage = buttonIcon,
                Orientation = System.Windows.Controls.Orientation.Vertical,
                Size = RibbonItemSize.Large,
                CommandHandler = new CommandOne.CreateAlignments()
            };

            panel.Source.Items.Add(buttonOne);

            //Create second button
            RibbonButton buttonTwo = new RibbonButton
            {
                Text = "Command Two",
                ShowText = true,
                Image = buttonIcon,
                LargeImage = buttonIcon,
                Orientation = System.Windows.Controls.Orientation.Vertical,
                Size = RibbonItemSize.Large,
                CommandHandler = new CommandTwo.CommandTwo()
            };

            panel.Source.Items.Add(buttonTwo);

        }
    }
}
