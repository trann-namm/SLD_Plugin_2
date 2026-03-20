using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using SLD_Plugin_2;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SLD_Plugin_2
{
    [Transaction(TransactionMode.Manual)]
    public class SLDCommand : IExternalCommand
    {
        // Khoảng cách giữa các thiết bị (đơn vị: feet, 1 foot ≈ 304.8mm)
        private const double SPACING = 0.5; // ~150mm
        private const double SYMBOL_SIZE = 0.3;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;

            try
            {
                using (Transaction tx = new Transaction(doc, "Create Single Line Diagram"))
                {
                    tx.Start();

                    // 1. Tạo Drafting View
                    ViewDrafting draftingView = CreateDraftingView(doc);

                    // 2. Xây dựng connectivity model
                    ConnectivityModel model = BuildConnectivityModel();

                    // 3. Tính toán vị trí các node
                    Dictionary<string, XYZ> positions = CalculatePositions();

                    // 4. Vẽ symbols (dùng Detail Lines vì không cần load family)
                    DrawSymbols(doc, draftingView, positions);

                    // 5. Vẽ đường kết nối
                    DrawConnections(doc, draftingView, positions, model.Connections);

                    // 6. Thêm text label
                    AddLabels(doc, draftingView, positions);

                    tx.Commit();

                    // Mở Drafting View
                    uiDoc.ActiveView = draftingView;

                    TaskDialog.Show("Thành công",
                        "Single Line Diagram đã được tạo thành công!\n" +
                        "View: Single Line Diagram Demo");
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show("Lỗi", ex.Message + "\n" + ex.StackTrace);
                return Result.Failed;
            }
        }

        private ViewDrafting CreateDraftingView(Document doc)
        {
            // Tìm ViewFamilyType cho Drafting View
            ViewFamilyType vft = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .FirstOrDefault(v => v.ViewFamily == ViewFamily.Drafting);

            if (vft == null)
                throw new Exception("Không tìm thấy Drafting View type!");

            // Kiểm tra nếu đã có view trùng tên thì xóa
            ViewDrafting existing = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewDrafting))
                .Cast<ViewDrafting>()
                .FirstOrDefault(v => v.Name == "Single Line Diagram Demo");

            if (existing != null)
                doc.Delete(existing.Id);

            ViewDrafting draftingView = ViewDrafting.Create(doc, vft.Id);
            draftingView.Name = "Single Line Diagram Demo";

            return draftingView;
        }

        private ConnectivityModel BuildConnectivityModel()
        {
            ConnectivityModel model = new ConnectivityModel();

            // Nodes
            model.Nodes.Add(new Node { Id = "GRID", Type = "Grid" });
            model.Nodes.Add(new Node { Id = "CB", Type = "CircuitBreaker" });
            model.Nodes.Add(new Node { Id = "TR", Type = "Transformer" });
            model.Nodes.Add(new Node { Id = "BUS", Type = "Busbar" });
            model.Nodes.Add(new Node { Id = "F1", Type = "Feeder" });
            model.Nodes.Add(new Node { Id = "F2", Type = "Feeder" });

            // Connections
            model.Connections.Add(new Connection { From = "GRID", To = "CB" });
            model.Connections.Add(new Connection { From = "CB", To = "TR" });
            model.Connections.Add(new Connection { From = "TR", To = "BUS" });
            model.Connections.Add(new Connection { From = "BUS", To = "F1" });
            model.Connections.Add(new Connection { From = "BUS", To = "F2" });

            return model;
        }

        private Dictionary<string, XYZ> CalculatePositions()
        {
            // Layout dọc từ trên xuống, BUS ở giữa, F1/F2 sang 2 bên
            double x0 = 0;
            double y0 = 0;

            return new Dictionary<string, XYZ>
            {
                { "GRID", new XYZ(x0,        y0,              0) },
                { "CB",   new XYZ(x0,        y0 - SPACING,    0) },
                { "TR",   new XYZ(x0,        y0 - SPACING*2,  0) },
                { "BUS",  new XYZ(x0,        y0 - SPACING*3,  0) },
                { "F1",   new XYZ(x0 - SPACING, y0 - SPACING*4, 0) },
                { "F2",   new XYZ(x0 + SPACING, y0 - SPACING*4, 0) },
            };
        }

        private void DrawSymbols(Document doc, ViewDrafting view, Dictionary<string, XYZ> positions)
        {
            GraphicsStyle lineStyle = GetSolidLineStyle(doc);

            foreach (var kvp in positions)
            {
                string id = kvp.Key;
                XYZ center = kvp.Value;
                double s = SYMBOL_SIZE / 2;

                switch (id)
                {
                    case "GRID":
                        // Vẽ biểu tượng lưới điện: 3 đường ngang như sóng AC
                        DrawLine(doc, view, new XYZ(center.X - s, center.Y + s * 0.3, 0),
                                            new XYZ(center.X + s, center.Y + s * 0.3, 0), lineStyle);
                        DrawLine(doc, view, new XYZ(center.X - s * 0.7, center.Y, 0),
                                            new XYZ(center.X + s * 0.7, center.Y, 0), lineStyle);
                        DrawLine(doc, view, new XYZ(center.X - s * 0.4, center.Y - s * 0.3, 0),
                                            new XYZ(center.X + s * 0.4, center.Y - s * 0.3, 0), lineStyle);
                        break;

                    case "CB":
                        // Circuit Breaker: hình vuông với đường chéo
                        DrawRect(doc, view, center, s * 0.8, s * 0.8, lineStyle);
                        DrawLine(doc, view, new XYZ(center.X - s * 0.6, center.Y - s * 0.6, 0),
                                            new XYZ(center.X + s * 0.6, center.Y + s * 0.6, 0), lineStyle);
                        break;

                    case "TR":
                        // Transformer: 2 vòng tròn (dùng polygon xấp xỉ)
                        DrawCircleApprox(doc, view, new XYZ(center.X, center.Y + s * 0.4, 0), s * 0.5, lineStyle);
                        DrawCircleApprox(doc, view, new XYZ(center.X, center.Y - s * 0.4, 0), s * 0.5, lineStyle);
                        break;

                    case "BUS":
                        // Busbar: đường ngang dày (2 đường song song)
                        DrawLine(doc, view, new XYZ(center.X - s * 1.5, center.Y + s * 0.1, 0),
                                            new XYZ(center.X + s * 1.5, center.Y + s * 0.1, 0), lineStyle);
                        DrawLine(doc, view, new XYZ(center.X - s * 1.5, center.Y - s * 0.1, 0),
                                            new XYZ(center.X + s * 1.5, center.Y - s * 0.1, 0), lineStyle);
                        break;

                    case "F1":
                    case "F2":
                        // Feeder: hình tam giác hướng xuống
                        DrawLine(doc, view, new XYZ(center.X - s, center.Y + s * 0.5, 0),
                                            new XYZ(center.X + s, center.Y + s * 0.5, 0), lineStyle);
                        DrawLine(doc, view, new XYZ(center.X - s, center.Y + s * 0.5, 0),
                                            new XYZ(center.X, center.Y - s * 0.5, 0), lineStyle);
                        DrawLine(doc, view, new XYZ(center.X + s, center.Y + s * 0.5, 0),
                                            new XYZ(center.X, center.Y - s * 0.5, 0), lineStyle);
                        break;
                }
            }
        }

        private void DrawConnections(Document doc, ViewDrafting view,
            Dictionary<string, XYZ> positions, List<Connection> connections)
        {
            GraphicsStyle lineStyle = GetSolidLineStyle(doc);
            double s = SYMBOL_SIZE / 2;

            foreach (var conn in connections)
            {
                XYZ from = positions[conn.From];
                XYZ to = positions[conn.To];

                // Điều chỉnh điểm kết nối vào mép symbol
                XYZ startPt, endPt;

                if (conn.From == "BUS")
                {
                    // Từ BUS xuống F1/F2: bắt đầu từ mép dưới BUS
                    startPt = new XYZ(to.X, from.Y - s * 0.15, 0); // thẳng đứng từ vị trí X của Feeder
                    endPt = new XYZ(to.X, to.Y + s * 0.5, 0);

                    // Vẽ đường ngang từ giữa BUS sang vị trí Feeder
                    DrawLine(doc, view, new XYZ(from.X, from.Y - s * 0.15, 0), startPt, lineStyle);
                }
                else
                {
                    startPt = new XYZ(from.X, from.Y - s * 0.8, 0);
                    endPt = new XYZ(to.X, to.Y + s * 0.8, 0);
                    if (conn.To == "BUS") endPt = new XYZ(to.X, to.Y + s * 0.15, 0);
                }

                DrawLine(doc, view, startPt, endPt, lineStyle);
            }
        }

        private void AddLabels(Document doc, ViewDrafting view, Dictionary<string, XYZ> positions)
        {
            // Tìm TextNoteType mặc định
            TextNoteType tnt = new FilteredElementCollector(doc)
                .OfClass(typeof(TextNoteType))
                .Cast<TextNoteType>()
                .FirstOrDefault();

            if (tnt == null) return;

            double offset = SYMBOL_SIZE * 0.7;

            foreach (var kvp in positions)
            {
                XYZ labelPos = new XYZ(kvp.Value.X + offset, kvp.Value.Y, 0);

                TextNote.Create(doc, view.Id, labelPos, kvp.Key, tnt.Id);
            }
        }

        // ===== Helper Methods =====

        private void DrawLine(Document doc, ViewDrafting view, XYZ start, XYZ end, GraphicsStyle style)
        {
            Line line = Line.CreateBound(start, end);
            DetailLine dl = doc.Create.NewDetailCurve(view, line) as DetailLine;
            if (style != null && dl != null)
                dl.LineStyle = style;
        }

        private void DrawRect(Document doc, ViewDrafting view, XYZ center, double w, double h, GraphicsStyle style)
        {
            double x = center.X, y = center.Y;
            DrawLine(doc, view, new XYZ(x - w, y - h, 0), new XYZ(x + w, y - h, 0), style);
            DrawLine(doc, view, new XYZ(x + w, y - h, 0), new XYZ(x + w, y + h, 0), style);
            DrawLine(doc, view, new XYZ(x + w, y + h, 0), new XYZ(x - w, y + h, 0), style);
            DrawLine(doc, view, new XYZ(x - w, y + h, 0), new XYZ(x - w, y - h, 0), style);
        }

        private void DrawCircleApprox(Document doc, ViewDrafting view, XYZ center, double radius, GraphicsStyle style)
        {
            int segments = 12;
            double angleStep = 2 * Math.PI / segments;
            for (int i = 0; i < segments; i++)
            {
                double a1 = i * angleStep;
                double a2 = (i + 1) * angleStep;
                XYZ p1 = new XYZ(center.X + radius * Math.Cos(a1), center.Y + radius * Math.Sin(a1), 0);
                XYZ p2 = new XYZ(center.X + radius * Math.Cos(a2), center.Y + radius * Math.Sin(a2), 0);
                DrawLine(doc, view, p1, p2, style);
            }
        }

        private GraphicsStyle GetSolidLineStyle(Document doc)
        {
            return new FilteredElementCollector(doc)
                .OfClass(typeof(GraphicsStyle))
                .Cast<GraphicsStyle>()
                .FirstOrDefault(gs => gs.Name == "Thin Lines");
        }
    }
}