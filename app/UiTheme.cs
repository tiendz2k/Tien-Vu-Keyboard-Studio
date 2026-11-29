using System;

namespace TienKeyboardStudio3
{
    // =====================================================================
    // v3.11 — Chu de giao dien kieu AULA Hub (port tu Preview v0.11.3 da
    // duyet): 5 o "Mau chu de" lon. File nay THUAN LOGIC (khong UI) de
    // unit test duoc: bang o, anh xa tuong thich nguoc tu AccentIndex cu
    // (v3.3–v3.10) va toan hoc lop phu theo do mo kinh.
    // =====================================================================

    /// <summary>Mot o mau chu de trong muc "Giao dien chu de".</summary>
    public sealed class ThemeTileDef
    {
        public string Id;
        public string Name;
        public string Sub;                 // phu de duoi ten (chi "Nguyen ban" co)
        public (byte R, byte G, byte B) A; // dau gradient
        public (byte R, byte G, byte B) B; // cuoi gradient
        public bool Legacy;                // true = chrome gradient ban truoc (v3.9.x)
        public int AccentIndex;            // chi so tuong ung trong AccentTable cu (dong bo settings)
    }

    public static class ThemeTiles
    {
        public const string CucQuang = "cuc-quang";
        public const string MayNhat = "may-nhat";
        public const string LaPhong = "la-phong";
        public const string RungSau = "rung-sau";
        public const string NguyenBan = "nguyen-ban";
        // v3.18: hai o moi — AccentIndex 4/5 tro vao hai muc mo rong
        // cua AccentTable (AppSettings.cs).
        public const string Anime = "anime";
        public const string VuTru = "vu-tru";

        public static readonly ThemeTileDef[] All =
        {
            // v3.18: Cuc quang co cap mau cuc quang RIENG (ngoc luc bao ->
            // tim violet) — truoc day trung cap mau tim->cyan voi Nguyen
            // ban nen hai o nhin giong het nhau (chi khac co Legacy).
            new ThemeTileDef { Id = CucQuang, Name = "Cực quang", A = (0x34, 0xD3, 0x99), B = (0x8B, 0x5C, 0xF6), AccentIndex = 0 },
            new ThemeTileDef { Id = MayNhat, Name = "Mây nhạt", A = (0x60, 0xA5, 0xFA), B = (0xA5, 0xF3, 0xFC), AccentIndex = 1 },
            new ThemeTileDef { Id = LaPhong, Name = "Lá phong", A = (0xDC, 0x26, 0x26), B = (0xF5, 0x9E, 0x0B), AccentIndex = 3 },
            new ThemeTileDef { Id = RungSau, Name = "Rừng sâu", A = (0x05, 0x96, 0x69), B = (0x34, 0xD3, 0x99), AccentIndex = 2 },
            new ThemeTileDef { Id = NguyenBan, Name = "Nguyên bản", Sub = "Mặc định bản trước", A = (0x7C, 0x3A, 0xED), B = (0x22, 0xD3, 0xEE), Legacy = true, AccentIndex = 0 },
            // v3.18: hai o moi (cap mau rieng, khong trung 5 o tren).
            new ThemeTileDef { Id = Anime, Name = "Anime", A = (0xF4, 0x72, 0xB6), B = (0x60, 0xA5, 0xFA), AccentIndex = 4 },
            new ThemeTileDef { Id = VuTru, Name = "Vũ trụ", A = (0x1E, 0x1B, 0x4B), B = (0x7C, 0x3A, 0xED), AccentIndex = 5 },
        };

        public static ThemeTileDef Find(string id)
        {
            if (!string.IsNullOrEmpty(id))
                foreach (var t in All)
                    if (t.Id == id) return t;
            return null;
        }

        public static bool IsLegacy(string id) => Find(id)?.Legacy == true;

        /// <summary>
        /// Id o chu de hieu luc tu settings: uu tien ThemeTile da luu (v3.11+);
        /// settings cu (chi co AccentIndex cua v3.3–v3.10) thi anh xa ve o
        /// tuong ung trong bo moi (AccentIndex 0 -> "Cuc quang" — mac dinh
        /// cua ban xem truoc da duyet; nguoi thich chrome gradient
        /// cu chi can chon o "Nguyen ban").
        /// </summary>
        public static string ResolveId(LibrarySettings settings)
        {
            var t = Find(settings?.ThemeTile);
            if (t != null) return t.Id;
            int idx = settings?.AccentIndex ?? 0;
            switch (idx)
            {
                case 1: return MayNhat;
                case 2: return RungSau;
                case 3: return LaPhong;
                case 4: return Anime;   // v3.18
                case 5: return VuTru;   // v3.18
                default: return CucQuang;
            }
        }
    }

    // =====================================================================
    // v3.11.2 — Bang chrome SUY RA TU O MAU: truoc day doi o mau chi doi
    // AccentA/B (gradient) + cham tren thanh tren cung, con moi be mat lon
    // (the kinh, thanh ben, panel Cai dat, lop phu tren hinh nen) deu la
    // mau trung tinh CO DINH va moi trang thai "dang chon" kieu AULA deu
    // la pill TRANG trung tinh — nen 4 o AULA nhin gan nhu khong khac gi
    // nhau (chi "Nguyen ban" doi ca chrome gradient nen thay ro). Gio moi
    // o mau suy ra mot bo mau chrome day du: cac panel/thanh ben NHUOM
    // HUE cua bang mau, pill dang chon la ban SANG nhuom hue (van sang,
    // chu toi doc ro — giu ban sac pill trang AULA), slider + cong tac
    // BAT mang mau accent. Logic thuan (chi so lieu mau) de test duoc;
    // MainWindow ap cac so nay len brush dung chung.
    // =====================================================================

    /// <summary>Bo mau chrome day du cua mot o mau chu de.</summary>
    public sealed class ChromePalette
    {
        public (byte R, byte G, byte B) AccentMid;                 // trung diem gradient A->B
        public (byte R, byte G, byte B, byte A) PanelTint;         // nen thanh ben + thanh tren cung
        public (byte R, byte G, byte B, byte A) CardTint;          // nen the/panel kinh
        public (byte R, byte G, byte B, byte A) BorderTint;        // vien the (ban AULA)
        public (byte R, byte G, byte B) SelTint;                   // pill dang chon: ban sang nhuom hue (mo, chu toi doc ro)
        public (byte R, byte G, byte B, byte A) SettingsPanel;     // nen panel Cai dat (kem alpha gan dac)
        public (byte R, byte G, byte B, byte A) SettingsContent;   // nen vung noi dung panel Cai dat
        public (byte R, byte G, byte B) ShadeBase;                 // mau goc lop phu toi tren hinh nen (alpha do GlassMath quyet)
    }

    public static class ChromePalettes
    {
        public static (byte R, byte G, byte B) Mix((byte R, byte G, byte B) c, (byte R, byte G, byte B) other, double f)
        {
            byte M(byte x, byte y) => (byte)Math.Round(x + (y - x) * f);
            return (M(c.R, other.R), M(c.G, other.G), M(c.B, other.B));
        }

        private static readonly (byte R, byte G, byte B) White = (0xFF, 0xFF, 0xFF);
        private static readonly (byte R, byte G, byte B) SettingsBase = (0x12, 0x12, 0x1C);
        private static readonly (byte R, byte G, byte B) SettingsContentBase = (0x10, 0x10, 0x18);
        private static readonly (byte R, byte G, byte B) ShadeNeutral = (0x0B, 0x0B, 0x10);

        public static ChromePalette For(ThemeTileDef t)
        {
            var mid = Mix(t.A, t.B, 0.5);
            return new ChromePalette
            {
                AccentMid = mid,
                PanelTint = (mid.R, mid.G, mid.B, 0x2E),
                CardTint = (mid.R, mid.G, mid.B, 0x24),
                BorderTint = (mid.R, mid.G, mid.B, 0x55),
                SelTint = Mix(mid, White, 0.60),
                SettingsPanel = WithAlpha(Mix(SettingsBase, mid, 0.20), 0xF5),
                SettingsContent = WithAlpha(Mix(SettingsContentBase, mid, 0.20), 0xF2),
                ShadeBase = Mix(ShadeNeutral, mid, 0.22),
            };
        }

        private static (byte R, byte G, byte B, byte A) WithAlpha((byte R, byte G, byte B) c, byte a)
            => (c.R, c.G, c.B, a);
    }

    /// <summary>Toan hoc do mo kinh (thang 4–10 nhu AULA Hub).</summary>
    public static class GlassMath
    {
        public const double MinLevel = 4;
        public const double MaxLevel = 10;

        public static double ClampLevel(double level)
            => Math.Max(MinLevel, Math.Min(MaxLevel, level));

        /// <summary>
        /// Alpha hai dau gradient cua lop phu toi tren hinh nen theo muc mo:
        /// muc 4 → (0x33, 0x73) trong va net; muc 10 → (0x59, 0x99) diu hon.
        /// (Cong thuc cua Preview v0.11.3 da duyet.)
        /// </summary>
        public static (byte Top, byte Bottom) ShadeAlphas(double level)
        {
            double t = (ClampLevel(level) - MinLevel) / (MaxLevel - MinLevel);
            byte top = (byte)Math.Round(0x33 + t * (0x59 - 0x33));
            byte bottom = (byte)Math.Round(0x73 + t * (0x99 - 0x73));
            return (top, bottom);
        }
    }
}
