using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;


namespace ClassLibrary1


{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> selectedIds = uiDoc.Selection.GetElementIds();
            TaskDialog.Show("Revit", "So luong doi tuong duoc chon: " + selectedIds.Count.ToString());
            ICollection<ElementId> selectedWallIds = new List<ElementId>();
            foreach (ElementId id in selectedIds)
            {
                Element elements1 = uiDoc.Document.GetElement(id);
                if (elements1 is Wall)
                {
                    selectedWallIds.Add(id);

                }
            }
            uiDoc.Selection.SetElementIds(selectedWallIds);
            if (0 != selectedWallIds.Count)
            {
                TaskDialog.Show("Revit", "So luong doi tuong Wall duoc chon: " + selectedWallIds.Count.ToString());
            }
            else
            {
                TaskDialog.Show("Revit", "Khong co doi tuong Wall nao duoc chon");
            }

            return Result.Succeeded;
        }
    }
}
