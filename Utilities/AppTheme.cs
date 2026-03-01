using System.Drawing;

namespace InternManagementSystem.Utilities
{
    /// <summary>
    /// Central design-token repository. All forms and controls pull colours,
    /// fonts and sizes from here to guarantee visual consistency.
    /// </summary>
    public static class AppTheme
    {
        // ── Palette ─────────────────────────────────────────────────────────
        public static readonly Color SidebarBg      = Color.FromArgb(15,  23, 42);   // #0F172A
        public static readonly Color SidebarHover   = Color.FromArgb(30,  41, 59);   // #1E293B
        public static readonly Color SidebarActive  = Color.FromArgb(37,  99, 235);  // #2563EB
        public static readonly Color HeaderBg        = Color.White;
        public static readonly Color ContentBg       = Color.FromArgb(241, 245, 249);// #F1F5F9
        public static readonly Color CardBg          = Color.White;

        public static readonly Color Primary         = Color.FromArgb(37,  99, 235);  // #2563EB
        public static readonly Color PrimaryHover    = Color.FromArgb(29,  78, 216);  // #1D4ED8
        public static readonly Color PrimaryLight    = Color.FromArgb(219, 234, 254); // #DBEAFE

        public static readonly Color Success         = Color.FromArgb(22, 163,  74);  // #16A34A
        public static readonly Color SuccessLight    = Color.FromArgb(220, 252, 231); // #DCFCE7
        public static readonly Color Warning         = Color.FromArgb(217, 119,   6);  // #D97706
        public static readonly Color WarningLight    = Color.FromArgb(254, 243, 199); // #FEF3C7
        public static readonly Color Danger          = Color.FromArgb(220,  38,  38);  // #DC2626
        public static readonly Color DangerLight     = Color.FromArgb(254, 226, 226); // #FEE2E2
        public static readonly Color Info            = Color.FromArgb(8,   145, 178); // #0891B2
        public static readonly Color InfoLight       = Color.FromArgb(207, 250, 254); // #CFFAFE

        public static readonly Color TextPrimary     = Color.FromArgb(15,  23, 42);   // #0F172A
        public static readonly Color TextSecondary   = Color.FromArgb(100, 116, 139); // #64748B
        public static readonly Color TextMuted       = Color.FromArgb(148, 163, 184); // #94A3B8
        public static readonly Color TextLight       = Color.FromArgb(241, 245, 249); // #F1F5F9
        public static readonly Color TextSidebar     = Color.FromArgb(148, 163, 184); // #94A3B8
        public static readonly Color TextSidebarActive = Color.White;

        public static readonly Color BorderColor     = Color.FromArgb(226, 232, 240); // #E2E8F0
        public static readonly Color BorderFocus     = Color.FromArgb(37,  99, 235);  // #2563EB

        // ── Fonts ────────────────────────────────────────────────────────────
        public static readonly Font FontH1           = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font FontH2           = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font FontH3           = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font FontBody         = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontBodySmall    = new Font("Segoe UI",  8.5f, FontStyle.Regular);
        public static readonly Font FontBold         = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FontSemiBold     = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FontCaption      = new Font("Segoe UI",  8f, FontStyle.Regular);
        public static readonly Font FontSidebar      = new Font("Segoe UI",  9.5f, FontStyle.Regular);
        public static readonly Font FontSidebarBold  = new Font("Segoe UI",  9.5f, FontStyle.Bold);
        public static readonly Font FontButton       = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontMono         = new Font("Consolas",  9.5f, FontStyle.Regular);

        // ── Sizes ────────────────────────────────────────────────────────────
        public const int SidebarWidth  = 230;
        public const int HeaderHeight  = 65;
        public const int CornerRadius  = 10;
        public const int CardPadding   = 20;

        // ── Status colours ───────────────────────────────────────────────────
        public static Color StatusColor(string status) => status?.ToLower() switch
        {
            "active"     => Success,
            "completed"  => Primary,
            "terminated" => Danger,
            "inactive"   => TextMuted,
            _            => TextSecondary
        };

        public static Color StatusBg(string status) => status?.ToLower() switch
        {
            "active"     => SuccessLight,
            "completed"  => PrimaryLight,
            "terminated" => DangerLight,
            "inactive"   => Color.FromArgb(241, 245, 249),
            _            => Color.FromArgb(241, 245, 249)
        };
    }
}
