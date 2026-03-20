using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace SLD_Plugin_2
{
    // ==================== PLACE SYMBOL ====================
    public class PlaceSymbolHandler : IExternalEventHandler
    {
        public static string SymbolType { get; set; }
        public static ExternalEvent Event { get; set; }

        public void Execute(UIApplication app)
        {
            UIDocument uiDoc = app.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // Kiểm tra đang ở Drafting View
            if (!(uiDoc.ActiveView is ViewDrafting))
            {
                TaskDialog.Show("Lưu ý", "Hãy mở Drafting View trước khi đặt symbol.");
                return;
            }

            try
            {
                // Cho người dùng click chọn điểm
                XYZ point = uiDoc.Selection.PickPoint("Chọn vị trí đặt " + SymbolType);

                using (Transaction tx = new Transaction(doc, "Place Symbol: " + SymbolType))
                {
                    tx.Start();
                    SymbolDrawer.DrawSymbol(doc, uiDoc.ActiveView as ViewDrafting, SymbolType, point);
                    tx.Commit();
                }
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                // Người dùng bấm Escape → bỏ qua
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Lỗi", ex.Message);
            }
        }

        public string GetName() => "PlaceSymbolHandler";
    }

    // ==================== DRAW LINE ====================
    public class DrawLineHandler : IExternalEventHandler
    {
        public static ExternalEvent Event { get; set; }

        public void Execute(UIApplication app)
        {
            UIDocument uiDoc = app.ActiveUIDocument;
            Document doc = uiDoc.Document;

            if (!(uiDoc.ActiveView is ViewDrafting))
            {
                TaskDialog.Show("Lưu ý", "Hãy mở Drafting View trước.");
                return;
            }

            try
            {
                // Pick 2 điểm để vẽ đường
                XYZ start = uiDoc.Selection.PickPoint("Chọn điểm BẮT ĐẦU đường nối");
                XYZ end = uiDoc.Selection.PickPoint("Chọn điểm KẾT THÚC đường nối");

                using (Transaction tx = new Transaction(doc, "Draw Connection Line"))
                {
                    tx.Start();

                    var lineStyle = GetLineStyle(doc);
                    Line line = Line.CreateBound(start, end);
                    var dl = doc.Create.NewDetailCurve(uiDoc.ActiveView, line) as DetailLine;
                    if (lineStyle != null && dl != null)
                        dl.LineStyle = lineStyle;

                    tx.Commit();
                }
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException) { }
            catch (Exception ex)
            {
                TaskDialog.Show("Lỗi", ex.Message);
            }
        }

        private GraphicsStyle GetLineStyle(Document doc)
        {
            return new FilteredElementCollector(doc)
                .OfClass(typeof(GraphicsStyle))
                .Cast<GraphicsStyle>()
                .FirstOrDefault(gs => gs.Name == "Thin Lines");
        }

        public string GetName() => "DrawLineHandler";
    }

    // ==================== DELETE ELEMENT ====================
    public class DeleteElementHandler : IExternalEventHandler
    {
        public static ExternalEvent Event { get; set; }

        public void Execute(UIApplication app)
        {
            UIDocument uiDoc = app.ActiveUIDocument;
            Document doc = uiDoc.Document;

            try
            {
                Reference r = uiDoc.Selection.PickObject(ObjectType.Element, "Chọn element cần xóa");

                using (Transaction tx = new Transaction(doc, "Delete Element"))
                {
                    tx.Start();
                    doc.Delete(r.ElementId);
                    tx.Commit();
                }
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException) { }
            catch (Exception ex)
            {
                TaskDialog.Show("Lỗi", ex.Message);
            }
        }

        public string GetName() => "DeleteElementHandler";
    }

    // ==================== STATIC HELPERS ====================
    public static class PlaceSymbolEvent
    {
        public static void Raise() => PlaceSymbolHandler.Event?.Raise();
    }
    public static class DrawLineEvent
    {
        public static void Raise() => DrawLineHandler.Event?.Raise();
    }
    public static class DeleteElementEvent
    {
        public static void Raise() => DeleteElementHandler.Event?.Raise();
    }
}