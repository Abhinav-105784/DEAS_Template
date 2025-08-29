using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices.Styles;

namespace DEAS3_AutoCADTemplate.CommandOne
{
    internal class ListingDropdowns
    {
        public ListingDropdowns() 
        {

        }

        public static void LayerList1(ComboBox layer)
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            Autodesk.AutoCAD.EditorInput.Editor editor = document.Editor;

            using (Transaction tr = database.TransactionManager.StartTransaction())
            {

                LayerTable layerTable = tr.GetObject(database.LayerTableId, OpenMode.ForRead) as LayerTable;
                layer.Items.Clear();

                foreach (ObjectId layerId in layerTable)
                {
                    LayerTableRecord ltr = tr.GetObject(layerId, OpenMode.ForRead) as LayerTableRecord;
                    layer.Items.Add(ltr.Name);
                }
            }
        }

        public static ObjectId LayerList2(string layer1)
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            Autodesk.AutoCAD.EditorInput.Editor editor = document.Editor;

            ObjectId layerId = ObjectId.Null;
            using (Transaction tr = database.TransactionManager.StartTransaction())
            {

                LayerTable layerTable = tr.GetObject(database.LayerTableId, OpenMode.ForRead) as LayerTable;

                foreach (ObjectId layer in layerTable)
                {
                    LayerTableRecord ltr = tr.GetObject(layer, OpenMode.ForRead) as LayerTableRecord;
                    if (ltr.Name == layer1)
                    {
                        layerId = ltr.Id;
                    }
                }
            }
            return layerId;
        }

        public static void AlignmentStyleId(ComboBox alignmentStyle)
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            Autodesk.AutoCAD.EditorInput.Editor editor = document.Editor;
            CivilDocument cDoc = CivilApplication.ActiveDocument;
            alignmentStyle.Items.Clear();

            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                AlignmentStyleCollection ats = cDoc.Styles.AlignmentStyles;

                foreach (ObjectId obj in ats)
                {
                    AlignmentStyle alignmentStyleId = tr.GetObject(obj, OpenMode.ForRead) as AlignmentStyle;
                    alignmentStyle.Items.Add(alignmentStyleId.Name);
                }

                tr.Commit();
            }
        }

        public static ObjectId AlignmentStyleId2(string alignmentStyleName)
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            CivilDocument cDoc = CivilApplication.ActiveDocument;
            ObjectId styleId = ObjectId.Null;

            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                AlignmentStyleCollection ats = cDoc.Styles.AlignmentStyles;

                foreach (ObjectId obj in ats)
                {
                    AlignmentStyle alignmentStyle = tr.GetObject(obj, OpenMode.ForRead) as AlignmentStyle;
                    if (alignmentStyle.Name == alignmentStyleName)
                    {
                        styleId = alignmentStyle.Id;
                    }
                }

                tr.Commit();
            }
            return styleId;
        }

        public static void LabelSetId1(ComboBox labelStyleId)
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            CivilDocument cDoc = CivilApplication.ActiveDocument;
            labelStyleId.Items.Clear();

            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                AlignmentLabelSetStyleCollection ats = cDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles;

                foreach (ObjectId obj in ats)
                {
                    AlignmentLabelSetStyle alignmentLabelsetStyle = tr.GetObject(obj, OpenMode.ForRead) as AlignmentLabelSetStyle;
                    labelStyleId.Items.Add(alignmentLabelsetStyle.Name);
                }

                tr.Commit();
            }

        }

        public static ObjectId LabelSetId2(string alignmentLabelSetStyleName)
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            CivilDocument cDoc = CivilApplication.ActiveDocument;

            ObjectId labelset = ObjectId.Null;

            using (Transaction tr = database.TransactionManager.StartTransaction())
            {
                AlignmentLabelSetStyleCollection ats = cDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles;

                foreach (ObjectId obj in ats)
                {
                    AlignmentLabelSetStyle alignmentLabelsetStyle = tr.GetObject(obj, OpenMode.ForRead) as AlignmentLabelSetStyle;
                    if (alignmentLabelsetStyle.Name == alignmentLabelSetStyleName)
                    {
                        labelset = alignmentLabelsetStyle.ObjectId;
                    }
                }

                tr.Commit();
            }
            return labelset;
        }

        public static SelectionSet SelectLines()
        {
            Document document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            Editor editor = document.Editor;
            SelectionSet selectionSet = null;

            editor.WriteMessage("\nSelect Polylines");
            PromptSelectionResult selectedPolylines = editor.GetSelection();
            if (selectedPolylines.Status != PromptStatus.OK)
            {
                editor.WriteMessage("\nNo selection was made");
                return selectionSet;
            }
            return selectionSet = selectedPolylines.Value;

        }

    }
}
