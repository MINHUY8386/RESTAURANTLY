using Microsoft.AspNetCore.Html;

namespace RestaurantlyMvc.Helpers
{
    // Small lucide-style inline SVG icon helper so Razor views don't need a JS icon library.
    // Usage in a .cshtml view: @Icon.Mail()
    public static class Icon
    {
        private static IHtmlContent Raw(string svgInner, string extraClass = "")
            => new HtmlString($"<svg viewBox=\"0 0 24 24\" class=\"icon {extraClass}\">{svgInner}</svg>");

        public static IHtmlContent Check(string c = "") => Raw("<polyline points=\"20 6 9 17 4 12\"/>", c);
        public static IHtmlContent Mail(string c = "") => Raw("<rect x=\"2\" y=\"4\" width=\"20\" height=\"16\" rx=\"2\"/><path d=\"m22 6-10 7L2 6\"/>", c);
        public static IHtmlContent Phone(string c = "") => Raw("<path d=\"M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72c.127.96.362 1.903.7 2.81a2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45c.907.338 1.85.573 2.81.7A2 2 0 0 1 22 16.92z\"/>", c);
        public static IHtmlContent MapPin(string c = "") => Raw("<path d=\"M20 10c0 6-8 12-8 12s-8-6-8-12a8 8 0 0 1 16 0Z\"/><circle cx=\"12\" cy=\"10\" r=\"3\"/>", c);
        public static IHtmlContent Clock(string c = "") => Raw("<circle cx=\"12\" cy=\"12\" r=\"10\"/><polyline points=\"12 6 12 12 16 14\"/>", c);
        public static IHtmlContent Play(string c = "") => Raw("<polygon points=\"6 3 20 12 6 21 6 3\"/>", c);
        public static IHtmlContent ChevronLeft(string c = "") => Raw("<polyline points=\"15 18 9 12 15 6\"/>", c);
        public static IHtmlContent ChevronRight(string c = "") => Raw("<polyline points=\"9 18 15 12 9 6\"/>", c);
        public static IHtmlContent Menu(string c = "") => Raw("<line x1=\"4\" y1=\"6\" x2=\"20\" y2=\"6\"/><line x1=\"4\" y1=\"12\" x2=\"20\" y2=\"12\"/><line x1=\"4\" y1=\"18\" x2=\"20\" y2=\"18\"/>", c);
        public static IHtmlContent X(string c = "") => Raw("<line x1=\"18\" y1=\"6\" x2=\"6\" y2=\"18\"/><line x1=\"6\" y1=\"6\" x2=\"18\" y2=\"18\"/>", c);
        public static IHtmlContent Plus(string c = "") => Raw("<line x1=\"12\" y1=\"5\" x2=\"12\" y2=\"19\"/><line x1=\"5\" y1=\"12\" x2=\"19\" y2=\"12\"/>", c);
        public static IHtmlContent Upload(string c = "") => Raw("<path d=\"M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4\"/><polyline points=\"17 8 12 3 7 8\"/><line x1=\"12\" y1=\"3\" x2=\"12\" y2=\"15\"/>", c);
        public static IHtmlContent Save(string c = "") => Raw("<path d=\"M19 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11l5 5v11a2 2 0 0 1-2 2Z\"/><polyline points=\"17 21 17 13 7 13 7 21\"/><polyline points=\"7 3 7 8 15 8\"/>", c);
        public static IHtmlContent Calendar(string c = "") => Raw("<rect x=\"3\" y=\"4\" width=\"18\" height=\"18\" rx=\"2\"/><line x1=\"16\" y1=\"2\" x2=\"16\" y2=\"6\"/><line x1=\"8\" y1=\"2\" x2=\"8\" y2=\"6\"/><line x1=\"3\" y1=\"10\" x2=\"21\" y2=\"10\"/>", c);
        public static IHtmlContent Utensils(string c = "") => Raw("<path d=\"M3 2v7c0 1.1.9 2 2 2h2a2 2 0 0 0 2-2V2\"/><path d=\"M7 2v20\"/><path d=\"M21 15V2a5 5 0 0 0-5 5v6c0 1.1.9 2 2 2h3Zm0 0v7\"/>", c);
        public static IHtmlContent Users(string c = "") => Raw("<path d=\"M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"/><circle cx=\"9\" cy=\"7\" r=\"4\"/><path d=\"M23 21v-2a4 4 0 0 0-3-3.87\"/><path d=\"M16 3.13a4 4 0 0 1 0 7.75\"/>", c);
        public static IHtmlContent Trash(string c = "") => Raw("<polyline points=\"3 6 5 6 21 6\"/><path d=\"M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6\"/><path d=\"M10 11v6\"/><path d=\"M14 11v6\"/><path d=\"M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2\"/>", c);
        public static IHtmlContent Reply(string c = "") => Raw("<polyline points=\"9 17 4 12 9 7\"/><path d=\"M20 18v-2a4 4 0 0 0-4-4H4\"/>", c);
        public static IHtmlContent Eye(string c = "") => Raw("<path d=\"M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8Z\"/><circle cx=\"12\" cy=\"12\" r=\"3\"/>", c);
        public static IHtmlContent Search(string c = "") => Raw("<circle cx=\"11\" cy=\"11\" r=\"8\"/><line x1=\"21\" y1=\"21\" x2=\"16.65\" y2=\"16.65\"/>", c);
        public static IHtmlContent UserPlus(string c = "") => Raw("<path d=\"M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"/><circle cx=\"8.5\" cy=\"7\" r=\"4\"/><line x1=\"20\" y1=\"8\" x2=\"20\" y2=\"14\"/><line x1=\"17\" y1=\"11\" x2=\"23\" y2=\"11\"/>", c);
        public static IHtmlContent Edit2(string c = "") => Raw("<path d=\"m17 3 4 4L7 21H3v-4Z\"/>", c);
        public static IHtmlContent Trash2(string c = "") => Raw("<polyline points=\"3 6 5 6 21 6\"/><path d=\"M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6\"/><path d=\"M10 11v6\"/><path d=\"M14 11v6\"/><path d=\"M9 6V4a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2\"/>", c);
        public static IHtmlContent Shield(string c = "") => Raw("<path d=\"M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10Z\"/>", c);
        public static IHtmlContent Ban(string c = "") => Raw("<circle cx=\"12\" cy=\"12\" r=\"10\"/><line x1=\"4.93\" y1=\"4.93\" x2=\"19.07\" y2=\"19.07\"/>", c);
        public static IHtmlContent CreditCard(string c = "") => Raw("<rect x=\"1\" y=\"4\" width=\"22\" height=\"16\" rx=\"2\"/><line x1=\"1\" y1=\"10\" x2=\"23\" y2=\"10\"/>", c);
        public static IHtmlContent QrCode(string c = "") => Raw("<rect x=\"3\" y=\"3\" width=\"7\" height=\"7\"/><rect x=\"14\" y=\"3\" width=\"7\" height=\"7\"/><rect x=\"3\" y=\"14\" width=\"7\" height=\"7\"/><line x1=\"14\" y1=\"14\" x2=\"14\" y2=\"21\"/><line x1=\"21\" y1=\"14\" x2=\"21\" y2=\"21\"/><line x1=\"17\" y1=\"14\" x2=\"17\" y2=\"17\"/><line x1=\"14\" y1=\"17\" x2=\"17\" y2=\"17\"/><line x1=\"17\" y1=\"21\" x2=\"21\" y2=\"21\"/>", c);
        public static IHtmlContent ArrowLeft(string c = "") => Raw("<line x1=\"19\" y1=\"12\" x2=\"5\" y2=\"12\"/><polyline points=\"12 19 5 12 12 5\"/>", c);
        public static IHtmlContent CheckCircle2(string c = "") => Raw("<circle cx=\"12\" cy=\"12\" r=\"10\"/><path d=\"m9 12 2 2 4-4\"/>", c);
        public static IHtmlContent LogOut(string c = "") => Raw("<path d=\"M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4\"/><polyline points=\"16 17 21 12 16 7\"/><line x1=\"21\" y1=\"12\" x2=\"9\" y2=\"12\"/>", c);
        public static IHtmlContent Settings(string c = "") => Raw("<circle cx=\"12\" cy=\"12\" r=\"3\"/><path d=\"M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-4 0v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1 0-4h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1Z\"/>", c);
        public static IHtmlContent User(string c = "") => Raw("<path d=\"M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2\"/><circle cx=\"12\" cy=\"7\" r=\"4\"/>", c);
        public static IHtmlContent Lock(string c = "") => Raw("<rect x=\"3\" y=\"11\" width=\"18\" height=\"11\" rx=\"2\"/><path d=\"M7 11V7a5 5 0 0 1 10 0v4\"/>", c);
        public static IHtmlContent LayoutDashboard(string c = "") => Raw("<rect x=\"3\" y=\"3\" width=\"7\" height=\"9\"/><rect x=\"14\" y=\"3\" width=\"7\" height=\"5\"/><rect x=\"14\" y=\"12\" width=\"7\" height=\"9\"/><rect x=\"3\" y=\"16\" width=\"7\" height=\"5\"/>", c);
        public static IHtmlContent Spinner(string c = "") => new HtmlString($"<svg viewBox=\"0 0 24 24\" class=\"icon {c}\" fill=\"none\"><circle style=\"opacity:.25\" cx=\"12\" cy=\"12\" r=\"10\" stroke=\"currentColor\" stroke-width=\"4\"/><path style=\"opacity:.75\" fill=\"currentColor\" d=\"M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z\"/></svg>");
        public static IHtmlContent MessageCircle(string c = "") => Raw("<path d=\"M21 11.5a8.38 8.38 0 0 1-.9 3.8 8.5 8.5 0 0 1-7.6 4.7 8.38 8.38 0 0 1-3.8-.9L3 21l1.9-5.7a8.38 8.38 0 0 1-.9-3.8 8.5 8.5 0 0 1 4.7-7.6 8.38 8.38 0 0 1 3.8-.9h.5a8.48 8.48 0 0 1 8 8v.5z\"/>", c);
        public static IHtmlContent Send(string c = "") => Raw("<line x1=\"22\" y1=\"2\" x2=\"11\" y2=\"13\"/><polygon points=\"22 2 15 22 11 13 2 9 22 2\"/>", c);

        public static string CategoryLabel(string category) => category switch
        {
            "starters" => "Khai vị",
            "salads" => "Salad",
            "specialty" => "Đặc sản",
            _ => category
        };
    }
}
