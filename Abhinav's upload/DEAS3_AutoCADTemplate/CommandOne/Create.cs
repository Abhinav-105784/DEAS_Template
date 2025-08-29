using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;

namespace DEAS3_AutoCADTemplate.CommandOne
{
    internal class Create
    {
        public static void Create1(ObjectId layer,
           ObjectId alignmentStyle,
           ObjectId labelset,
           SelectionSet selectedLines,
           string alignmentName)
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;
            Editor editor = document.Editor;
            CivilDocument civilDoc = CivilApplication.ActiveDocument;

            int num = 1;

            try
            {
                using (Transaction tr = database.TransactionManager.StartTransaction())
                {
                    // Collect existing alignment names (case-insensitive)
                    HashSet<string> alignmentNames = new HashSet<string>();
                    foreach (ObjectId id in civilDoc.GetAlignmentIds())
                    {
                        Alignment existingName = tr.GetObject(id, OpenMode.ForRead) as Alignment;
                        alignmentNames.Add(existingName.Name.ToLower().Trim());
                    }

                    foreach (SelectedObject sobj in selectedLines)
                    {
                        if (sobj != null && sobj.ObjectId.ObjectClass.DxfName.Contains("POLYLINE"))
                        {
                            ObjectId siteId = ObjectId.Null;

                            PolylineOptions plOptions = new PolylineOptions()
                            {
                                AddCurvesBetweenTangents = false,
                                PlineId = sobj.ObjectId
                            };

                            // Ensure a unique alignment name
                            string uniqueName;
                            do
                            {
                                uniqueName = $"{alignmentName}-{num}";
                                num++;
                            } while (alignmentNames.Contains(uniqueName.ToLowerInvariant().Trim()));

                            // Add the new name to prevent reuse in the same transaction
                            alignmentNames.Add(uniqueName.ToLowerInvariant().Trim());

                            // Create the alignment
                            ObjectId alignmentId = Alignment.Create(
                                civilDoc,
                                plOptions,
                                uniqueName,
                                siteId,
                                layer,
                                alignmentStyle,
                                labelset
                            );
                        }
                    }

                    tr.Commit();
                }
            }
            catch (System.Exception ex)
            {
                editor.WriteMessage($"\nError occurred:\n{ex.Message}\n{ex.StackTrace}");
            }

        }
    }
}
