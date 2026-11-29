namespace TienKeyboardStudio3
{
    // =====================================================================
    // v3.18.7 — HINH THUC CONG TAC PillSwitch (logic thuan, khong phu
    // thuoc Avalonia de test duoc): Tien gui hai anh modal plugin
    // ("MOSS · Ignition") cho thay cong tac BAT va TAT nhin gan nhu
    // nhau — ban ve cu cua PillSwitch dung TAT = ranh DO tuoi + num
    // trang (do de doc nham la "dang hoat dong") va BAT = ranh trang
    // nhat nhuom hue theo o mau chu de + num den (nhat den muc nhu bi
    // vo hieu), lai khong co chu trang thai nao canh cong tac.
    // Hop dong hinh thuc moi, ap dung tai PillSwitch (Controls.cs) —
    // mot cho dung chung cho MOI cong tac trong app:
    //   TAT: ranh xam toi TRUNG TINH + num xam nhat o ben TRAI.
    //   BAT: ranh mau ACCENT cua app (gradient AccentA -> AccentB) +
    //        num TRANG o ben PHAI.
    // Hai trang thai khac nhau ca mau ranh, mau num lan vi tri num —
    // nhin xa cung phan biet duoc. Kem StateText de cac hang co nhan
    // tinh (vd nhan "Bat" trong modal plugin) noi trang thai that
    // bang chu ngay canh cong tac.
    // =====================================================================
    public static class ToggleVisuals
    {
        // Ranh khi TAT: xam toi trung tinh (cac kenh gan bang nhau,
        // do sang thap) — doc la "nghi" o moi chu de, khong dung mau
        // bao dong nhu do cu.
        public static readonly (byte R, byte G, byte B) OffTrack = (0x3D, 0x3D, 0x4A);
        // Num khi TAT: xam nhat mo — phan biet voi num trang tinh
        // khi BAT.
        public static readonly (byte R, byte G, byte B) OffKnob = (0xA9, 0xA9, 0xBB);
        // Num khi BAT: trang tinh.
        public static readonly (byte R, byte G, byte B) OnKnob = (0xFF, 0xFF, 0xFF);

        /// <summary>Chu trang thai dat canh cong tac: noi dung lay
        /// dung trang thai that (IsChecked) cua cong tac do.</summary>
        public static string StateText(bool on) => on ? "Đang bật" : "Đang tắt";

        /// <summary>X cua TAM num theo tien trinh truot pos 0..1:
        /// pos = 0 -> num o nua trai, pos = 1 -> num o nua phai.
        /// Khop cong thuc ve trong PillSwitch.Render (le trong 3.5px,
        /// num la hinh vuong canh height - 7).</summary>
        public static double KnobCenterX(double pos, double width, double height)
            => 3.5 + pos * (width - height) + (height - 7) / 2.0;

        /// <summary>Noi suy tung kenh giua hai mau theo pos 0..1
        /// (dung cho mau num trong luc truot).</summary>
        public static (byte R, byte G, byte B) Lerp(
            (byte R, byte G, byte B) a, (byte R, byte G, byte B) b, double pos)
        {
            byte Ch(byte x, byte y) => (byte)(x + (y - x) * pos);
            return (Ch(a.R, b.R), Ch(a.G, b.G), Ch(a.B, b.B));
        }
    }
}
