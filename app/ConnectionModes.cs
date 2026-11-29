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
        /// Cac khoa trang chi co y nghia khi cam CAP (toan bo la
        /// GIF/TFT): trang GIF man TFT, Thu vien Online (GIF cho den
        /// phim + man TFT) va Widget TFT. Trang Per-key KHONG nam
        /// trong danh sach nay — den phim van chinh duoc khong day,
        /// cong stream GIF cua no da chan rieng tu v3.18.
        /// </summary>
        public static readonly string[] CableOnlyPages = { "gif", "online", "widget" };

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
