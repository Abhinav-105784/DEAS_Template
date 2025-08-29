using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Windows.Data;

namespace DEAS3_AutoCADTemplate.CommandOne
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class AlignmentProperties : UserControl
    {
        public AlignmentProperties()
        {
            InitializeComponent();
            AlignmentName.Text = "Alignment-Created";
        }
        string layerName = "";
        string styleName = "";
        string labelSet = "";
        string alignmentName = "";
        ObjectId layerId = ObjectId.Null;
        ObjectId styleId = ObjectId.Null;
        ObjectId labelSetId = ObjectId.Null;
       
        
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close(); 
        }
        
        SelectionSet selectedLines = ListingDropdowns.SelectLines();
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                layerName = Layer.SelectedItem as string;
                styleName = AlignmentStyle.SelectedItem as string;
                labelSet = LabelSetStyle.SelectedItem as string;
                alignmentName = AlignmentName.Text;

                if (string.IsNullOrEmpty(layerName) ||
                        string.IsNullOrEmpty(styleName) ||
                        string.IsNullOrEmpty(labelSet) ||
                        string.IsNullOrEmpty(alignmentName))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }
                layerId = ListingDropdowns.LayerList2(layerName);
                styleId = ListingDropdowns.AlignmentStyleId2(styleName);
                labelSetId = ListingDropdowns.LabelSetId2(labelSet);

                Create.Create1(layerId, styleId, labelSetId, selectedLines, alignmentName);
                Window.GetWindow(this).Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error occured" + ex.Message);
                return;
            }


        }

        private void AlignmentName_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Layer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void AlignmentStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void LabelSetStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
