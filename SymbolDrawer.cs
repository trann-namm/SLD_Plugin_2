using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SLD_Plugin_2
{
    public static class SymbolDrawer
    {
        private const double S = 0.15; // bán kính symbol (feet)

        public static void DrawSymbol(Document doc, ViewDrafting view, string type, XYZ center)
        {
            var style = GetLineStyle(doc);

            switch (type.ToUpper())
            {
                case "GRID":
                    // 3 đường ngang dài dần (ký hiệu nguồn điện)
                    DrawLine(doc, view, new XYZ(center.X - S, center.Y + S * 0.4, 0),
                                        new XYZ(center.X + S, center.Y + S * 0.4, 0), style);
                    DrawLine(doc, view, new XYZ(center.X - S * 0.7, center.Y, 0),
                                        new XYZ(center.X + S * 0.7, center.Y, 0), style);
                    DrawLine(doc, view, new XYZ(center.X - S * 0.4, center.Y - S * 0.4, 0),
                                        new XYZ(center.X + S * 0.4, center.Y - S * 0.4, 0), style);
                    break;

                case "CB":
                    // Hình vuông + đường chéo
                    DrawRect(doc, view, center, S, S, style);
                    DrawLine(doc, view, new XYZ(center.X - S, center.Y - S, 0),
                                        new XYZ(center.X + S, center.Y + S, 0), style);
                    break;

                case "TR":
                    // 2 vòng tròn chồng lên nhau
                    DrawCircle(doc, view, new XYZ(center.X, center.Y + S * 0.5, 0), S * 0.6, style);
                    DrawCircle(doc, view, new XYZ(center.X, center.Y - S * 0.5, 0), S * 0.6, style);
                    break;

                case "BUS":
                    // 2 đường ngang song song (thanh cái)
                    DrawLine(doc, view, new XYZ(center.X - S * 2, center.Y + S * 0.15, 0),
                                        new XYZ(center.X + S * 2, center.Y + S * 0.15, 0), style);
                    DrawLine(doc, view, new XYZ(center.X - S * 2, center.Y - S * 0.15, 0),
                                        new XYZ(center.X + S * 2, center.Y - S * 0.15, 0), style);
                    break;

                case "FEEDER":
                    // Tam giác hướng xuống
                    DrawLine(doc, view, new XYZ(center.X - S, center.Y + S * 0.5, 0),
                                        new XYZ(center.X + S, center.Y + S * 0.5, 0), style);
                    DrawLine(doc, view, new XYZ(center.X - S, center.Y + S * 0.5, 0),
                                        new XYZ(center.X, center.Y - S * 0.5, 0), style);
                    DrawLine(doc, view, new XYZ(center.X + S, center.Y + S * 0.5, 0),
                                        new XYZ(center.X, center.Y - S * 0.5, 0), style);
                    break;
            }
        }

        private static void DrawLine(Document doc, ViewDrafting view, XYZ a, XYZ b, GraphicsStyle style)
        {
            if (a.DistanceTo(b) < 0.001) return;
            var dl = doc.Create.NewDetailCurve(view, Line.CreateBound(a, b)) as DetailLine;
            if (style != null && dl != null) dl.LineStyle = style;
        }

        private static void DrawRect(Document doc, ViewDrafting view, XYZ c, double w, double h, GraphicsStyle style)
        {
            DrawLine(doc, view, new XYZ(c.X - w, c.Y - h, 0), new XYZ(c.X + w, c.Y - h, 0), style);
            DrawLine(doc, view, new XYZ(c.X + w, c.Y - h, 0), new XYZ(c.X + w, c.Y + h, 0), style);
            DrawLine(doc, view, new XYZ(c.X + w, c.Y + h, 0), new XYZ(c.X - w, c.Y + h, 0), style);
            DrawLine(doc, view, new XYZ(c.X - w, c.Y + h, 0), new XYZ(c.X - w, c.Y - h, 0), style);
        }

        private static void DrawCircle(Document doc, ViewDrafting view, XYZ center, double r, GraphicsStyle style)
        {
            int seg = 16;
            for (int i = 0; i < seg; i++)
            {
                double a1 = 2 * Math.PI * i / seg;
                double a2 = 2 * Math.PI * (i + 1) / seg;
                DrawLine(doc, view,
                    new XYZ(center.X + r * Math.Cos(a1), center.Y + r * Math.Sin(a1), 0),
                    new XYZ(center.X + r * Math.Cos(a2), center.Y + r * Math.Sin(a2), 0), style);
            }
        }

        private static GraphicsStyle GetLineStyle(Document doc)
        {
            return new FilteredElementCollector(doc)
                .OfClass(typeof(GraphicsStyle))
                .Cast<GraphicsStyle>()
                .FirstOrDefault(gs => gs.Name == "Thin Lines");
        }
    }
}