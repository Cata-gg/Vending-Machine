using System.Collections.Generic;
using VendingMachine.Business.Interfaces;
namespace VendingMachine.Presentation.PresentationLayer
{
    public class MainView : DisplayBase
    {
        public void DisplayApplicationHeader()
        {
            ApplicationHeaderControl applicationHeaderControl = new ApplicationHeaderControl();
            applicationHeaderControl.Display();
        }
        public int ChooseStartOption()
        {
            StartMenuControl startMenuControl = new StartMenuControl();
            return startMenuControl.Display();
        }
        public IUseCase ChooseCommand(IEnumerable<IUseCase> useCases)
        {
            CommandSelectorControl commandSelectorControl = new CommandSelectorControl
            {
                UseCases = useCases
            };
            return commandSelectorControl.Display();
        }
    }
}