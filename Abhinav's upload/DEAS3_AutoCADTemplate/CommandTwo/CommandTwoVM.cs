using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Geometry;

namespace DEAS3_AutoCADTemplate.CommandTwo
{
    internal class CommandTwoVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        #region Set properties

        private double _fromX = 0;
        public double FromX
        {
            get
            {
                return _fromX;

            }
            set
            {
                _fromX = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FromX)));
            }
        }
        private double _fromY = 0;
        public double FromY
        {
            get
            {
                return _fromY;

            }
            set
            {
                _fromY = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FromY)));
            }
        }
        private double _fromZ = 0;
        public double FromZ
        {
            get
            {
                return _fromZ;

            }
            set
            {
                _fromZ = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FromZ)));
            }
        }


        private double _toX = 0;
        public double ToX
        {
            get
            {
                return _toX;

            }
            set
            {
                _toX = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToX)));
            }
        }
        private double _toY = 0;
        public double ToY
        {
            get
            {
                return _toY;

            }
            set
            {
                _toY = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToY)));
            }
        }
        private double _toZ = 0;
        public double ToZ
        {
            get
            {
                return _toZ;

            }
            set
            {
                _toZ = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToZ)));
            }
        }

        #endregion

        public ICommand OnDrawCommand { get; }

        public CommandTwoVM()
        {
            OnDrawCommand = new Common.RelayCommand(DrawCommand);
        }

        private void DrawCommand()
        {
            try
            {
                CreateLine(new double[] { FromX, FromY, FromZ }, new double[] { ToX, ToY, ToZ });
                MessageBox.Show($"Line created from point [{FromX + "," + FromY + "," + FromZ}] to point [{ToX + "," + ToY + "," + ToZ}]", "Success");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating line, exception message: {ex.Message}", "Error");
            }

        }

        private void CreateLine(double[] from, double[] to)
        {
            // Get the current document and database
            Document acDoc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database acCurDb = acDoc.Database;
            // Start a transaction

            using (acDoc.LockDocument())
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the Block table for read
                BlockTable acBlkTbl;
                acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId,
                                                OpenMode.ForRead) as BlockTable;

                // Open the Block table record Model space for write
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace],
                                                OpenMode.ForWrite) as BlockTableRecord;

                // Create a line that starts at 5,5 and ends at 12,3
                using (Line acLine = new Line(new Point3d(from[0], from[1], from[2]),
                                              new Point3d(to[0], to[1], to[2])))
                {

                    // Add the new object to the block table record and the transaction
                    acBlkTblRec.AppendEntity(acLine);
                    acTrans.AddNewlyCreatedDBObject(acLine, true);
                }

                // Save the new object to the database
                acTrans.Commit();
            }

            acDoc.Editor.Regen();
        }

    }
}
