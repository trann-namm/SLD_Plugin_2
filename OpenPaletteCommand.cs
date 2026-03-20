using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace SLD_Plugin_2
{
    [Transaction(TransactionMode.ReadOnly)]
    public class OpenPaletteCommand : IExternalCommand
    {
        private static SymbolPalette _palette;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            if (_palette == null || !_palette.IsLoaded)
            {
                _palette = new SymbolPalette(commandData.Application);
            }

            if (_palette.IsVisible)
                _palette.Hide();
            else
                _palette.Show();

            return Result.Succeeded;
        }
    }
}