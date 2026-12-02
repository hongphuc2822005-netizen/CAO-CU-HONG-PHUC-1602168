using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;


namespace ClassLibrary1


{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> selectedIds = uiDoc.Selection.GetElementIds();


            int totalCount = selectedIds.Count;
            MessageBox.Show("BAN DA CHON " + totalCount.ToString() + " elements");
            string IdList = "danh sach id cua doi tuong:/n";
            foreach (ElementId id in selectedIds)
            {
                IdList += id.ToString() + "/n";
            }
            MessageBox.Show(IdList);

            return Result.Succeeded;
        }
    }
}
