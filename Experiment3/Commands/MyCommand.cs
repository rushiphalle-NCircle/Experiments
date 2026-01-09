using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Experiments.Experiment3.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class MyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            var total_walls = new FilteredElementCollector(doc)
                               .OfClass(typeof(Wall))
                               .Count();

            var total_wallstypes = new FilteredElementCollector(doc)
                              .OfClass(typeof(WallType))
                              .Count();

            var total_doors = new FilteredElementCollector(doc)
                              .OfCategory(BuiltInCategory.OST_Doors)
                              .WhereElementIsNotElementType()
                              .Count();


            TaskDialog.Show("Element Counter", $"Walls: {total_walls}\nWallTypes: {total_wallstypes}\nDoors: {total_doors}");
            return Result.Succeeded;
        }
    }
}
