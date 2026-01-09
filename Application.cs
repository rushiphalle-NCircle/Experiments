using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Experiments.Application
{
    public class Application : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            application.CreateRibbonTab("Experiments");
            var Experiment1Panel = application.CreateRibbonPanel("Experiments", "Experiment 1");


            var button1 = new PushButtonData("Experiment 1", "Experiment 1", Assembly.GetExecutingAssembly().Location, "Experiments.Experiment1.Commands.MyCommand");
            Experiment1Panel.AddItem(button1);

            var button2 = new PushButtonData("Experiment 2", "Experiment 2", Assembly.GetExecutingAssembly().Location, "Experiments.Experiment2.Commands.MyCommand");
            Experiment1Panel.AddItem(button2);

            var button3 = new PushButtonData("Experiment 3", "Experiment 3", Assembly.GetExecutingAssembly().Location, "Experiments.Experiment3.Commands.MyCommand");
            Experiment1Panel.AddItem(button3);

            var button4 = new PushButtonData("Experiment 4", "Experiment 4", Assembly.GetExecutingAssembly().Location, "Experiments.Experiment4.Commands.MyCommand");
            Experiment1Panel.AddItem(button4);
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
