using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Experiments.Experiment4.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class MyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            var walls = new FilteredElementCollector(doc)
                        .OfClass(typeof(Wall))
                        .Cast<Wall>()
                        .Select(w => { var Id = w.Id; var height = w.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM).AsDouble(); var walltype = w.WallType.Name; var walltypen = w.WallType; var thick = walltypen.Width; return $"ID: {Id}   |    height: {height}    |     walltype: {walltype}     |   thickness : {thick}"; })
                        .ToList();

            TaskDialog.Show("Parameters", string.Join("\n", walls));
            return Result.Succeeded;
        }
    }
}
