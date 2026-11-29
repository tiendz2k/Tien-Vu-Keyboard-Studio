using System;

namespace TienKeyboardStudio3
{
    // =====================================================================
    // v3.18 — Tach che do ket noi (quy tac cua Tien): F75 Max / nen
    // SONiX cam CAP thi day du tinh nang; ket noi KHONG DAY (Bluetooth
    // / dau thu 2.4G) thi CHI chinh duoc den phim — stream GIF len den
    // va moi lan day man TFT (GIF, widget) deu khong kha dung.
    //
    // Co so phan loai (khop nghien cuu giao thuc + code hien tai):
    // chi bo giao dien USB co day moi lo du bo kenh vendor cua phim —
    // kenh lenh 0xFF13 (feature report >= 64) VA kenh man hinh 0xFF68
    // (output report >= 4096). Dau thu 2.4G / Bluetooth trinh dien
    // phim bang dinh danh khac va khong mang duoc luu luong stream /
    // TFT (ung dung tham chieu cung nen tang cung khong ho tro 2.4G).
    // File nay THUAN LOGIC de unit test duoc; phan quet HID that nam
    // o MainWindow (ScanDevicesAsync) va F75Device.Enumerate.
    //
    // v3.18.2 — Mo rong quy tac cua Tien: ket noi KHONG DAY thi khong
    // can HIEN cac muc GIF/TFT tren thanh ben nua (Man hinh GIF, Thu
    // vien Online, Widget TFT) — an han khoi nav, cam cap lai tu
    // hien. Logic an/hien nam o day (HiddenPages / IsPageHidden);
    // MainWindow.RefreshNavVisibility ap dung len tung nut nav va
    // tu dua ve Tong quan neu trang dang mo vua bi an.
    //
    // v3.18.4 — Tong quat hoa quy tac cua Tien ("tinh nang nao can
    // cam cap USB thi an di khi khong day, cam cap thi hien tro
    // lai"): MOi be mat chi chay duoc nho kenh stream/man hinh cua
    // cap deu an o che do Khong day. Trang Theo nhac vao chung tap
    // trang an (ca hai che do gui chinh cua no la stream 0x20 va
    // feed pho 0x78). Them tap MUC (section) chi-can-cap cho cac the
    // nam tren trang hon hop van dung duoc khong day: 4 the stream
    // 0x20 o trang Per-key (GIF->LED, thoi gian thuc, go phan ung,
    // Ambilight — the ve mau 0x23 giu nguyen) va dong cong tac phan
    // ung den cua GameSense (trang do hon hop: dich vu GSI + hanh
    // dong tren PC van chay khong can phim). Logic thuan:
    // HiddenSections / IsSectionHidden; MainWindow dang ky tung the
    // qua RegConnSection va RefreshNavVisibility ap dung cung duong
    // lam moi voi thanh ben.
    //
    // v3.18.5 — Sap xep lai giao dien theo duyet cua Tien: bon the
    // stream 0x20 o trang Per-key (GIF->LED, thoi gian thuc, go phan
    // ung, Ambilight) chuyen sang TRANG rieng "Hieu ung truc tiep"
    // (khoa "live") — ca trang chi-can-cap nen vao CableOnlyPages,
    // tap muc chi con dong phan ung den cua GameSense. Hai trang
    // "Man hinh GIF" (gif) va "Widget TFT" (widget) gop thanh mot
    // trang "Man hinh TFT" (khoa "tft") — cung mot man hinh, cung
    // dieu kien an (khong man hinh / khong day) nhu hai trang cu.
    // =====================================================================

    /// <summary>Che do ket noi cua phien F75 Max dang song.</summary>
    public enum ConnectionMode
    {
        /// <summary>Chua co bang chung phien (chua quet / khong thay
        /// phim) — khong chan gi, de cac duong loi san co xu ly.</summary>
        Unknown,
        /// <summary>Cap: du bo kenh vendor (lenh + man hinh).</summary>
        Cable,
        /// <summary>Khong day: thay phim nhung thieu bo kenh vendor
        /// day du — chi chinh den.</summary>
        Wireless,
    }

    /// <summary>Nang luc theo che do ket noi.</summary>
    public sealed class ConnectionCapabilities
    {
        public bool CanLighting;
        public bool CanStreamGif;
        public bool CanPushTft;
    }

    public static class ConnectionModes
    {
        /// <summary>Thong bao chan o che do khong day (dung chung moi
        /// diem chan — mot cau duy nhat de nhat quan).</summary>
        public const string WirelessBlockToast =
            "Chế độ không dây chỉ chỉnh được đèn phím — cắm cáp để đẩy GIF và màn TFT.";

        /// <summary>
        /// Phan loai phien F75 Max tu ket qua quet:
        /// du ca hai kenh vendor (lenh 0xFF13 + man hinh 0xFF68) ->
        /// Cable; thay phim (bat ky dinh danh nao: dau thu 2.4G /
        /// Bluetooth / thieu kenh) nhung khong du bo kenh -> Wireless;
        /// khong thay phim -> Unknown.
        /// </summary>
        public static ConnectionMode Classify(bool maxDetected, bool hasCommandChannel, bool hasDisplayChannel)
        {
            if (hasCommandChannel && hasDisplayChannel) return ConnectionMode.Cable;
            if (maxDetected) return ConnectionMode.Wireless;
            return ConnectionMode.Unknown;
        }

        /// <summary>
        /// Anh xa che do -> nang luc. Unknown = chua ro phien nen
        /// KHONG chan (tranh chan nham phan cung chua biet — cac thao
        /// tac tu bao loi kenh nhu cu neu that su khong co phim).
        /// </summary>
        public static ConnectionCapabilities For(ConnectionMode mode)
        {
            switch (mode)
            {
                case ConnectionMode.Cable:
                    return new ConnectionCapabilities { CanLighting = true, CanStreamGif = true, CanPushTft = true };
                case ConnectionMode.Wireless:
                    return new ConnectionCapabilities { CanLighting = true, CanStreamGif = false, CanPushTft = false };
                default:
                    return new ConnectionCapabilities { CanLighting = true, CanStreamGif = true, CanPushTft = true };
            }
        }

        /// <summary>
        /// Cac khoa trang chi co y nghia khi cam CAP: trang Man hinh
        /// TFT (v3.18.5: gop "Man hinh GIF" + "Widget TFT" — cung mot
        /// man hinh 128x128, cung kenh day 0xFF68), Thu vien Online
        /// (GIF cho den phim + man TFT), Theo nhac (v3.18.4: ca hai
        /// che do gui chinh cua trang nhac la stream 0x20 va feed pho
        /// 0x78 — phat nhac la chiem kenh stream) va Hieu ung truc
        /// tiep (v3.18.5: bon the stream 0x20 truoc o trang Per-key —
        /// GIF->LED, thoi gian thuc, go phan ung, Ambilight — nay la
        /// ca mot trang). Trang Per-key KHONG nam trong danh sach
        /// nay — den phim van chinh duoc khong day (ve mau 0x23 +
        /// scheme). Trang GameSense cung KHONG an ca trang: dich vu
        /// GSI va hanh dong tren PC chay khong can phim — chi an dong
        /// phan ung den (muc gslighting).
        /// </summary>
        public static readonly string[] CableOnlyPages = { "tft", "online", "music", "live" };

        /// <summary>
        /// Tap khoa trang bi an khoi thanh ben theo che do ket noi:
        /// Khong day an dung CableOnlyPages; Cap va Unknown khong an
        /// gi (Unknown = chua ro phien / khong phai F75 Max — khong
        /// an nham nhu nguyen tac khong chan cua For).
        /// </summary>
        public static string[] HiddenPages(ConnectionMode mode)
            => mode == ConnectionMode.Wireless ? CableOnlyPages : Array.Empty<string>();

        /// <summary>Trang nay co bi an boi che do ket noi khong.</summary>
        public static bool IsPageHidden(ConnectionMode mode, string pageKey)
            => pageKey != null && Array.IndexOf(HiddenPages(mode), pageKey) >= 0;

        // ---- v3.18.4: tap MUC (the/khoi trong trang) chi-can-cap ----
        // v3.18.5: bon the stream o Per-key da thanh trang "Hieu ung
        // truc tiep" (an theo TRANG) — tap muc chi con dong phan ung
        // den cua GameSense, trang hon hop duy nhat con lai.

        /// <summary>Dong cong tac "Phan ung bang den phim" (trang
        /// GameSense) — phan ung den gui qua stream 0x20; phan con lai
        /// cua trang (GSI + hanh dong PC) khong can phim.</summary>
        public const string SectionGsLighting = "gslighting";

        /// <summary>
        /// Cac khoa muc chi chay duoc khi cam cap, nam tren trang hon
        /// hop van hien o che do khong day (chi con GameSense).
        /// </summary>
        public static readonly string[] CableOnlySections =
            { SectionGsLighting };

        /// <summary>
        /// Tap khoa muc bi an theo che do ket noi — cung quy tac voi
        /// HiddenPages: Khong day an dung CableOnlySections; Cap va
        /// Unknown khong an gi.
        /// </summary>
        public static string[] HiddenSections(ConnectionMode mode)
            => mode == ConnectionMode.Wireless ? CableOnlySections : Array.Empty<string>();

        /// <summary>Muc nay co bi an boi che do ket noi khong.</summary>
        public static bool IsSectionHidden(ConnectionMode mode, string sectionKey)
            => sectionKey != null && Array.IndexOf(HiddenSections(mode), sectionKey) >= 0;

        /// <summary>Dong trang thai ngan tren the thiet bi o Tong quan;
        /// null khi Unknown (the giu dong mac dinh cua DeviceCardLine).</summary>
        public static string CardLine(ConnectionMode mode)
        {
            switch (mode)
            {
                case ConnectionMode.Cable: return "Cáp — đầy đủ tính năng";
                case ConnectionMode.Wireless: return "Không dây — chỉ chỉnh đèn phím";
                default: return null;
            }
        }
    }
}
