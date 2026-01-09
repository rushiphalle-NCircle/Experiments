using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Experiments.Experiment1.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class MyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            var Walls = new FilteredElementCollector(doc)
                        .OfClass(typeof(Wall))
                        .Cast<Wall>()
                        .Select(w => generateString(w))
                        .ToList();
            string infoString = getStringInfo(Walls);
            TaskDialog.Show("Filter By Class", infoString);

            Walls = new FilteredElementCollector(doc)
                        .OfCategory(BuiltInCategory.OST_Walls)
                        .OfClass(typeof(Wall))
                        .Cast<Wall>()
                        .Select(w => generateString(w))
                        .ToList();
            infoString = getStringInfo(Walls);
            TaskDialog.Show("Filter By Class and Category", infoString);
            return Result.Succeeded;

            //var elementTyeps = new FilteredElementCollector(doc)
            //                    .OfCategory(BuiltInCategory.OST_Walls)
            //                    .Select(e => { var typeid = e.GetTypeId(); var name = doc.GetElement(typeid).Name; return name });
        }

        private string generateString(Wall w) {
            w = w as Wall;
            var type = w != null ? w.WallType.Name : null;
            
            return $"Wall Id: {w.Id} \tWall Name: {w.Name} \tWall Type: {type} \tWall Category: {w.Category?.Name}";
        }

        private string getStringInfo(List<string> walls)
        {
            string myString = "";
            foreach(string wall in walls)
            {
                myString += wall + "\n";
            }
            return myString;
        }
    }
}
