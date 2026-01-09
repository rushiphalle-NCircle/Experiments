using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Experiments.Experiment2.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class MyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            var doors = new FilteredElementCollector(doc)
                        .OfCategory(BuiltInCategory.OST_Doors)
                        .WhereElementIsNotElementType()
                        .Select(e => { var categoy = e.Category?.Name; var className = e.GetType().Name; var typeName = doc.GetElement(e.GetTypeId()).Name; return $"1) {typeName} 2) {className} 3) {categoy}"; });

     


            TaskDialog.Show("DoorList", string.Join("\n", doors));

            var floorExp = new FilteredElementCollector(doc)
                           .OfCategory(BuiltInCategory.OST_Views)
                           .OfClass(typeof(ViewPlan))
                           .Cast<ViewPlan>()
                           .Select(vp => doc.GetElement(vp.GetTypeId())?.ToString());

            TaskDialog.Show("FloorList", string.Join("\n", floorExp));
            return Result.Succeeded;
        }
    }
}
