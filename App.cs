using Autodesk.Revit.UI;

namespace SLD_Plugin_2
{
    public class App : IExternalApplication
    {
        private SymbolPalette _palette;

        public Result OnStartup(UIControlledApplication application)
        {
            // Đăng ký External Events
            var placeHandler = new PlaceSymbolHandler();
            PlaceSymbolHandler.Event = ExternalEvent.Create(placeHandler);

            var drawHandler = new DrawLineHandler();
            DrawLineHandler.Event = ExternalEvent.Create(drawHandler);

            var deleteHandler = new DeleteElementHandler();
            DeleteElementHandler.Event = ExternalEvent.Create(deleteHandler);

            // Tạo ribbon
            string tabName = "SLD Plugin";
            try { application.CreateRibbonTab(tabName); } catch { }

            RibbonPanel panel = application.CreateRibbonPanel(tabName, "Single Line Diagram 2");
            string dll = typeof(App).Assembly.Location;

            // Nút mở Palette
            var openPalette = new PushButtonData("OpenPalette", "Mở\nPalette", dll, "SLD_Plugin_2.OpenPaletteCommand");
            panel.AddItem(openPalette);

            // Nút tạo SLD tự động (giữ lại từ trước)
            var autoSLD = new PushButtonData("AutoSLD", "Auto\nSLD", dll, "SLD_Plugin_2.SLDCommand");
            panel.AddItem(autoSLD);

            // Lưu UIControlledApplication để tạo palette sau
            application.ViewActivated += (s, e) => { };

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            _palette?.Close();
            return Result.Succeeded;
        }
    }
}