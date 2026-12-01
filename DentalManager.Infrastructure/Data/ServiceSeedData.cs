using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Data;

public static class ServiceSeedData
{
    public static async Task SeedAsync(DentalContext ctx, CancellationToken ct = default)
    {
        if (await ctx.ServiceCategories.AnyAsync(ct)) return;

        // ═══════════════════════════════════════════
        // ۱. گروه‌های تعرفه
        // ═══════════════════════════════════════════
        var tariffGroups = new List<TariffGroup>
        {
            new() { Code = "normal", Name = "تعرفه عادی", IsDefault = true, IsActive = true, SortOrder = 1 },
            new() { Code = "sos",    Name = "کارمندان SOS", IsActive = true, SortOrder = 2 },
            new() { Code = "bank",   Name = "کارمندان بانک", IsActive = true, SortOrder = 3 },
            new() { Code = "vip",    Name = "تعرفه ویژه", IsActive = true, SortOrder = 4 },
        };
        ctx.TariffGroups.AddRange(tariffGroups);
        await ctx.SaveChangesAsync(ct);

        // ═══════════════════════════════════════════
        // ۲. گروه‌های خدمت (با Icon گروه)
        // ═══════════════════════════════════════════
        var categories = new List<ServiceCategory>
        {
            new() { Code = "exam",        Name = "معاینه و تشخیص", FaName = "معاینه و تشخیص", Icon = "fa-stethoscope",  Color = "#06b6d4", SortOrder = 1,  IsActive = true },
            new() { Code = "prevention",  Name = "پیشگیری",         FaName = "پیشگیری",         Icon = "fa-shield",       Color = "#22c55e", SortOrder = 2,  IsActive = true },
            new() { Code = "restorative", Name = "ترمیمی",          FaName = "ترمیمی",          Icon = "fa-tooth",        Color = "#3b82f6", SortOrder = 3,  IsActive = true },
            new() { Code = "endo",        Name = "عصب‌کشی",         FaName = "عصب‌کشی",         Icon = "fa-bolt",         Color = "#ef4444", SortOrder = 4,  IsActive = true },
            new() { Code = "surgery",     Name = "جراحی",           FaName = "جراحی",           Icon = "fa-scissors",     Color = "#f59e0b", SortOrder = 5,  IsActive = true },
            new() { Code = "prosthetic",  Name = "پروتز",           FaName = "پروتز",           Icon = "fa-crown",        Color = "#8b5cf6", SortOrder = 6,  IsActive = true },
            new() { Code = "ortho",       Name = "ارتودنسی",        FaName = "ارتودنسی",        Icon = "fa-teeth",        Color = "#ec4899", SortOrder = 7,  IsActive = true },
            new() { Code = "perio",       Name = "پریو (لثه)",      FaName = "پریو (لثه)",      Icon = "fa-heart-pulse",  Color = "#14b8a6", SortOrder = 8,  IsActive = true },
            new() { Code = "cosmetic",    Name = "زیبایی",          FaName = "زیبایی",          Icon = "fa-sparkles",     Color = "#a855f7", SortOrder = 9,  IsActive = true },
            new() { Code = "pedo",        Name = "کودکان",          FaName = "کودکان",          Icon = "fa-baby",         Color = "#f472b6", SortOrder = 10, IsActive = true },
            new() { Code = "tmj",         Name = "فک و مفصل",       FaName = "فک و مفصل",       Icon = "fa-bone",         Color = "#64748b", SortOrder = 11, IsActive = true },
            new() { Code = "auxiliary",   Name = "خدمات جانبی",     FaName = "خدمات جانبی",     Icon = "fa-syringe",      Color = "#78716c", SortOrder = 12, IsActive = true },
            new() { Code = "emergency",   Name = "اورژانس",         FaName = "اورژانس",         Icon = "fa-triangle-exclamation", Color = "#dc2626", SortOrder = 13, IsActive = true },
            new() { Code = "plan",        Name = "طرح درمان",       FaName = "طرح درمان",       Icon = "fa-clipboard-list", Color = "#0891b2", SortOrder = 14, IsActive = true },
        };
        ctx.ServiceCategories.AddRange(categories);
        await ctx.SaveChangesAsync(ct);

        var catMap = categories.ToDictionary(c => c.Code, c => c.Id);
        var tgMap = tariffGroups.ToDictionary(t => t.Code, t => t.Id);

        // ═══════════════════════════════════════════
        // ۳. خدمات + قیمت‌ها + Icon + NeedsSurface/NeedsMaterial
        // ═══════════════════════════════════════════
        // (Code, Name, Cat, Icon, NeedsSurface, NeedsMaterial, Normal, Sos, Bank, Vip, SortOrder)
        var services = new List<(string Code, string Name, string Cat, string Icon, bool NeedsSurface, bool NeedsMaterial, decimal Normal, decimal Sos, decimal Bank, decimal Vip, int SortOrder)>
        {
            // ═══ معاینه و تشخیص ═══
            ("exam-initial", "معاینه اولیه", "exam", "stethoscope", false, false, 200_000, 150_000, 180_000, 250_000, 1),
            ("exam-specialist", "معاینه تخصصی", "exam", "stethoscope", false, false, 400_000, 300_000, 350_000, 500_000, 2),
            ("consultation", "مشاوره", "exam", "message-circle", false, false, 150_000, 100_000, 130_000, 200_000, 3),
            ("xray-periapical", "رادیوگرافی پری‌اپیکال", "exam", "scan", false, false, 250_000, 200_000, 220_000, 300_000, 4),
            ("xray-panoramic", "رادیوگرافی پانورامیک", "exam", "scan", false, false, 600_000, 500_000, 550_000, 750_000, 5),
            ("xray-cephalometric", "رادیوگرافی سفالومتری", "exam", "scan", false, false, 700_000, 600_000, 650_000, 850_000, 6),
            ("cbct", "CBCT", "exam", "scan-face", false, false, 1_500_000, 1_200_000, 1_350_000, 1_800_000, 7),
            ("bitewing", "بایت‌وینگ", "exam", "scan", false, false, 300_000, 250_000, 280_000, 350_000, 8),
            ("pulp-test", "تست پالپ", "exam", "thermometer", false, false, 150_000, 120_000, 130_000, 180_000, 9),
            ("diagnostic-cast", "قالب‌گیری تشخیصی", "exam", "box", false, false, 400_000, 350_000, 380_000, 500_000, 10),

            // ═══ پیشگیری ═══
            ("scaling-polishing1", "جرم‌گیری و بروساژ", "prevention", "sparkles", false, false, 500_000, 400_000, 450_000, 600_000, 1),
            ("fluoride-therapy", "فلورایدتراپی", "prevention", "shield", false, false, 300_000, 250_000, 280_000, 350_000, 2),
            ("sealant-prevention", "فیشور سیلانت", "prevention", "shield-check", false, false, 250_000, 200_000, 220_000, 300_000, 3),
            ("oral-hygiene-education", "آموزش بهداشت دهان", "prevention", "book-open", false, false, 100_000, 80_000, 90_000, 120_000, 4),
            ("simple-brushing", "بروساژ ساده", "prevention", "brush", false, false, 200_000, 150_000, 180_000, 250_000, 5),

            // ═══ ترمیمی ═══
            ("filling-composite", "پرکردن کامپوزیت", "restorative", "composite-filling", true, false, 800_000, 650_000, 700_000, 1_000_000, 1),
            ("filling-amalgam", "پرکردن آمالگام", "restorative", "amalgam-filling", true, false, 600_000, 500_000, 550_000, 750_000, 2),
            ("filling-gic", "پرکردن گلاس آینومر", "restorative", "composite-filling", true, false, 500_000, 400_000, 450_000, 600_000, 3),
            ("filling-class-1to5", "ترمیم کلاس I-V", "restorative", "composite-filling", true, false, 900_000, 750_000, 800_000, 1_100_000, 4),
            ("inlay", "اینله", "restorative", "composite-inlay", false, true, 1_800_000, 1_500_000, 1_600_000, 2_200_000, 5),
            ("onlay", "آنله", "restorative", "composite-overlay", false, true, 2_000_000, 1_700_000, 1_800_000, 2_500_000, 6),
            ("overlay", "اورلی", "restorative", "composite-overlay", false, true, 2_200_000, 1_850_000, 2_000_000, 2_800_000, 7),
            ("broken-crown-reconstruction", "بازسازی دندان شکسته", "restorative", "large-composite-reconstruction", true, false, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 8),
            ("cervical-restoration", "ترمیم لبه‌ای", "restorative", "composite-filling", true, false, 700_000, 600_000, 650_000, 900_000, 9),
            ("post-core", "پست و کور", "restorative", "fiber-post", false, false, 1_500_000, 1_250_000, 1_350_000, 1_800_000, 10),

            // ═══ عصب‌کشی ═══
            ("endo-single-root", "درمان ریشه تک‌کاناله", "endo", "single-root-endodontics", false, false, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 1),
            ("endo-two-root", "درمان ریشه دوکاناله", "endo", "two-root-endodontics", false, false, 1_600_000, 1_350_000, 1_450_000, 2_000_000, 2),
            ("endo-three-root", "درمان ریشه سه‌کاناله", "endo", "molar-endodontics", false, false, 2_000_000, 1_700_000, 1_800_000, 2_500_000, 3),
            ("endo-four-root", "درمان ریشه چهارکاناله", "endo", "molar-endodontics", false, false, 2_400_000, 2_000_000, 2_200_000, 3_000_000, 4),
            ("endo-retreatment", "درمان ریشه مجدد", "endo", "endodontic-retreatment", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 5),
            ("pulpotomy", "پالپوتومی", "endo", "emergency-pulp-chamber-opening", false, false, 700_000, 600_000, 650_000, 900_000, 6),
            ("pulpectomy", "پالپکتومی", "endo", "single-root-endodontics", false, false, 1_000_000, 850_000, 900_000, 1_300_000, 7),
            ("endo-apexification", "اپکس‌فیکاسیون", "endo", "apexification", false, false, 1_800_000, 1_500_000, 1_600_000, 2_200_000, 8),
            ("apicoectomy", "اپیکوکتومی", "endo", "apicoectomy", false, false, 2_800_000, 2_400_000, 2_600_000, 3_500_000, 9),
            ("abscess-drainage-endo", "تخلیه آبسه", "endo", "pulpitis", false, false, 800_000, 700_000, 750_000, 1_000_000, 10),

            // ═══ جراحی ═══
            ("extraction-simple", "کشیدن دندان ساده", "surgery", "simple-extraction", false, false, 800_000, 700_000, 750_000, 1_000_000, 1),
            ("extraction-wisdom", "کشیدن دندان عقل نهفته", "surgery", "wisdom-tooth-extraction", false, false, 2_800_000, 2_400_000, 2_600_000, 3_500_000, 2),
            ("extraction-milk", "کشیدن دندان شیری", "surgery", "simple-extraction", false, false, 400_000, 350_000, 380_000, 500_000, 3),
            ("maxillofacial-surgery", "جراحی فک و صورت", "surgery", "scissors", false, false, 15_000_000, 12_500_000, 13_500_000, 18_000_000, 4),
            ("frenectomy-surgery", "فرنکتومی", "surgery", "scissors", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 5),
            ("biopsy", "بیوپسی", "surgery", "microscope", false, false, 2_000_000, 1_700_000, 1_800_000, 2_500_000, 6),
            ("abscess-drainage-surgery", "تخلیه آبسه جراحی", "surgery", "droplet", false, false, 1_000_000, 850_000, 900_000, 1_300_000, 7),
            ("sinus-lift", "سینوس لیفت", "surgery", "bone", false, false, 8_000_000, 6_800_000, 7_200_000, 10_000_000, 8),
            ("bone-graft", "پیوند استخوان", "surgery", "bone", false, false, 6_000_000, 5_000_000, 5_500_000, 7_500_000, 9),
            ("implant", "ایمپلنت دندانی", "surgery", "titanium-implant", false, false, 15_000_000, 12_500_000, 13_500_000, 18_000_000, 10),
            ("implant-sinus-drainage", "آبسه‌درناژ ایمپلنت", "surgery", "droplet", false, false, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 11),

            // ═══ پروتز ═══
            ("crown", "روکش", "prosthetic", "zirconia-crown", false, true, 3_500_000, 3_000_000, 3_200_000, 4_500_000, 1),
            ("bridge", "بریج", "prosthetic", "zirconia-bridge", false, true, 6_500_000, 5_500_000, 6_000_000, 8_000_000, 2),
            ("laminate-veneer", "لمینت", "prosthetic", "porcelain-veneer", false, true, 4_000_000, 3_400_000, 3_600_000, 5_000_000, 3),
            ("composite-veneer-prosthetic", "کامپوزیت ونیر", "prosthetic", "composite-veneer", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 4),
            ("temporary-crown", "روکش موقت", "prosthetic", "provisional-crown", false, false, 800_000, 700_000, 750_000, 1_000_000, 5),
            ("denture-full", "دنچر کامل", "prosthetic", "default", false, false, 12_000_000, 10_000_000, 11_000_000, 15_000_000, 6),
            ("denture-partial", "دنچر پارسیل", "prosthetic", "default", false, false, 8_000_000, 6_800_000, 7_200_000, 10_000_000, 7),
            ("denture-upper", "دنچر فک بالا", "prosthetic", "default", false, false, 6_000_000, 5_000_000, 5_500_000, 7_500_000, 8),
            ("denture-lower", "دنچر فک پایین", "prosthetic", "default", false, false, 6_000_000, 5_000_000, 5_500_000, 7_500_000, 9),
            ("denture-immediate", "پروتز فوری", "prosthetic", "default", false, false, 9_000_000, 7_600_000, 8_000_000, 11_000_000, 10),
            ("implant-supported-prosthesis", "پروتز ایمپلنت‌ساپورت", "prosthetic", "zirconia-crown-on-implant", false, true, 18_000_000, 15_000_000, 16_000_000, 22_000_000, 11),
            ("overdenture", "اور دنچر", "prosthetic", "default", false, false, 14_000_000, 12_000_000, 13_000_000, 17_000_000, 12),
            ("prosthesis-repair", "تعمیر پروتز", "prosthetic", "wrench", false, false, 800_000, 700_000, 750_000, 1_000_000, 13),
            ("rebase-reline", "ریبِیس و رِلاین", "prosthetic", "wrench", false, false, 1_500_000, 1_250_000, 1_350_000, 1_800_000, 14),

            // ═══ ارتودنسی ═══
            ("ortho-consultation", "مشاوره ارتودنسی", "ortho", "message-circle", false, false, 300_000, 250_000, 280_000, 350_000, 1),
            ("ortho-fixed-metal", "ارتودنسی ثابت فلزی", "ortho", "bracket-bonding", false, false, 40_000_000, 34_000_000, 36_000_000, 50_000_000, 2),
            ("ortho-fixed-ceramic", "ارتودنسی ثابت سرامیکی", "ortho", "bracket-bonding", false, false, 55_000_000, 47_000_000, 50_000_000, 65_000_000, 3),
            ("ortho-fixed-clear", "ارتودنسی ثابت شفاف", "ortho", "bracket-bonding", false, false, 65_000_000, 55_000_000, 60_000_000, 80_000_000, 4),
            ("ortho-lingual", "ارتودنسی لینگوال", "ortho", "bracket-bonding", false, false, 90_000_000, 76_000_000, 82_000_000, 110_000_000, 5),
            ("ortho-removable", "ارتودنسی متحرک", "ortho", "fixed-retainer", false, false, 15_000_000, 12_500_000, 13_500_000, 18_000_000, 6),
            ("invisalign", "اینویزیلاین", "ortho", "invisalign-attachments", false, false, 120_000_000, 100_000_000, 110_000_000, 150_000_000, 7),
            ("ortho-fixed-retainer", "ریتینر ثابت", "ortho", "fixed-retainer", false, false, 3_000_000, 2_500_000, 2_800_000, 3_500_000, 8),
            ("ortho-removable-retainer", "ریتینر متحرک", "ortho", "fixed-retainer", false, false, 4_000_000, 3_400_000, 3_600_000, 5_000_000, 9),
            ("ortho-interceptive", "ارتودنسی کودکان", "ortho", "bracket-bonding", false, false, 20_000_000, 17_000_000, 18_000_000, 25_000_000, 10),
            ("expander", "اکپندر", "ortho", "ortho-extrusion", false, false, 8_000_000, 6_800_000, 7_200_000, 10_000_000, 11),
            ("headgear", "هدگیر", "ortho", "ortho-extrusion", false, false, 6_000_000, 5_000_000, 5_500_000, 7_500_000, 12),
            ("facemask", "فیس‌ماسک", "ortho", "ortho-extrusion", false, false, 9_000_000, 7_600_000, 8_000_000, 11_000_000, 13),
            ("ortho-elastics", "الاستیک ارتودنسی", "ortho", "ortho-rotation", false, false, 500_000, 400_000, 450_000, 600_000, 14),
            ("ortho-bracket-bonding", "باندینگ براکت", "ortho", "bracket-bonding", false, false, 700_000, 600_000, 650_000, 900_000, 15),
            ("ortho-rebonding", "ریباند براکت", "ortho", "bracket-replacement", false, false, 500_000, 400_000, 450_000, 600_000, 16),

            // ═══ پریو ═══
            ("deep-scaling", "جرم‌گیری عمیق", "perio", "sparkles", false, false, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 1),
            ("curettage1", "کورتاژ لثه", "perio", "scissors", false, false, 1_500_000, 1_250_000, 1_350_000, 1_800_000, 2),
            ("root-planing", "Root Planing", "perio", "sparkles", false, false, 1_800_000, 1_500_000, 1_600_000, 2_200_000, 3),
            ("flap-surgery", "جراحی فلپ لثه", "perio", "scissors", false, false, 4_000_000, 3_400_000, 3_600_000, 5_000_000, 4),
            ("gingival-graft1", "پیوند لثه", "perio", "bone", false, false, 5_000_000, 4_200_000, 4_500_000, 6_000_000, 5),
            ("keratinized-gum-graft", "کراتین گام گرافت", "perio", "bone", false, false, 4_500_000, 3_800_000, 4_000_000, 5_500_000, 6),
            ("frenectomy-perio", "فرنکتومی پریو", "perio", "scissors", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 7),
            ("gingivectomy", "ژینجیوکتومی", "perio", "scissors", false, false, 3_000_000, 2_500_000, 2_800_000, 3_500_000, 8),
            ("periodontitis-treatment", "درمان پریودنتیت", "perio", "heart-pulse", false, false, 2_000_000, 1_700_000, 1_800_000, 2_500_000, 9),
            ("laser-gum-therapy", "لیزر درمانی لثه", "perio", "zap", false, false, 3_500_000, 3_000_000, 3_200_000, 4_500_000, 10),
            ("gum-contouring", "لثه‌برداری زیبایی", "perio", "sparkles", false, false, 4_000_000, 3_400_000, 3_600_000, 5_000_000, 11),

            // ═══ زیبایی ═══
            ("bleaching-office", "بلیچینگ مطب", "cosmetic", "sparkles", false, false, 4_000_000, 3_400_000, 3_600_000, 5_000_000, 1),
            ("bleaching-home", "بلیچینگ خانگی", "cosmetic", "sparkles", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 2),
            ("bleaching-internal", "بلیچینگ داخلی", "cosmetic", "sparkles", false, false, 3_000_000, 2_500_000, 2_800_000, 3_500_000, 3),
            ("ceramic-laminate", "لمینت سرامیکی", "cosmetic", "porcelain-veneer", false, true, 4_500_000, 3_800_000, 4_000_000, 5_500_000, 4),
            ("composite-veneer-cosmetic", "کامپوزیت ونیر زیبایی", "cosmetic", "composite-veneer", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 5),
            ("smile-design", "طراحی لبخند", "cosmetic", "smile", false, false, 5_000_000, 4_200_000, 4_500_000, 6_000_000, 6),
            ("dsd", "DSD", "cosmetic", "target", false, false, 6_000_000, 5_000_000, 5_500_000, 7_500_000, 7),
            ("cosmetic-bonding", "باندینگ زیبایی", "cosmetic", "composite-filling", true, false, 1_800_000, 1_500_000, 1_600_000, 2_200_000, 8),
            ("cosmetic-polishing", "پالیش زیبایی", "cosmetic", "sparkles", false, false, 800_000, 700_000, 750_000, 1_000_000, 9),
            ("microabrasion", "میکروابریژن", "cosmetic", "sparkles", false, false, 1_500_000, 1_250_000, 1_350_000, 1_800_000, 10),
            ("gum-aesthetics", "زیبایی لثه", "cosmetic", "heart", false, false, 3_500_000, 3_000_000, 3_200_000, 4_500_000, 11),

            // ═══ کودکان ═══
            ("pedo-exam", "معاینه کودک", "pedo", "baby", false, false, 200_000, 150_000, 180_000, 250_000, 1),
            ("pedo-fluoride", "فلورایدتراپی کودک", "pedo", "shield", false, false, 250_000, 200_000, 220_000, 300_000, 2),
            ("sealant-pedo", "فیشور سیلانت کودک", "pedo", "shield-check", false, false, 250_000, 200_000, 220_000, 300_000, 3),
            ("pedo-filling", "پرکردن دندان شیری", "pedo", "composite-filling", true, false, 500_000, 400_000, 450_000, 600_000, 4),
            ("pedo-pulpotomy", "پالپوتومی شیری", "pedo", "emergency-pulp-chamber-opening", false, false, 700_000, 600_000, 650_000, 900_000, 5),
            ("pedo-extraction", "کشیدن دندان شیری", "pedo", "simple-extraction", false, false, 400_000, 350_000, 380_000, 500_000, 6),
            ("pedo-ssc", "روکش استیل شیری", "pedo", "metal-crown", false, true, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 7),
            ("pedo-zirconia-crown", "روکش زیرکونیا شیری", "pedo", "zirconia-crown", false, true, 1_800_000, 1_500_000, 1_600_000, 2_200_000, 8),
            ("space-maintainer", "فضا نگهدار", "pedo", "ortho-extrusion", false, false, 2_000_000, 1_700_000, 1_800_000, 2_500_000, 9),
            ("pedo-sedation", "سدیشن کودکان", "pedo", "moon", false, false, 5_000_000, 4_200_000, 4_500_000, 6_000_000, 10),

            // ═══ فک و مفصل ═══
            ("tmj-treatment", "درمان TMJ", "tmj", "activity", false, false, 3_000_000, 2_500_000, 2_800_000, 3_500_000, 1),
            ("night-guard", "نایت‌گارد", "tmj", "moon", false, false, 2_500_000, 2_100_000, 2_300_000, 3_100_000, 2),
            ("jaw-splint", "اسپلینت فک", "tmj", "shield", false, false, 2_800_000, 2_400_000, 2_600_000, 3_500_000, 3),
            ("occlusion-correction", "اصلاح اکلوژن", "tmj", "target", false, false, 3_500_000, 3_000_000, 3_200_000, 4_500_000, 4),
            ("bite-plate", "بایت پلیت", "tmj", "layers", false, false, 2_200_000, 1_850_000, 2_000_000, 2_800_000, 5),
            ("jaw-physiotherapy", "فیزیوتراپی فک", "tmj", "activity", false, false, 1_500_000, 1_250_000, 1_350_000, 1_800_000, 6),

            // ═══ خدمات جانبی ═══
            ("local-anesthesia", "بی‌حسی موضعی", "auxiliary", "syringe", false, false, 200_000, 150_000, 180_000, 250_000, 1),
            ("general-anesthesia", "بی‌حسی عمومی", "auxiliary", "moon", false, false, 8_000_000, 6_800_000, 7_200_000, 10_000_000, 2),
            ("impression", "قالب‌گیری", "auxiliary", "box", false, false, 400_000, 350_000, 380_000, 500_000, 3),
            ("temporary-whitening", "سفیدکردن موقت", "auxiliary", "sparkles", false, false, 600_000, 500_000, 550_000, 750_000, 4),
            ("dental-nutrition-consult", "مشاوره تغذیه", "auxiliary", "apple", false, false, 300_000, 250_000, 280_000, 350_000, 5),
            ("intraoral-photo", "عکس‌برداری داخل دهانی", "auxiliary", "camera", false, false, 350_000, 300_000, 320_000, 450_000, 6),
            ("intraoral-scan", "اسکن دیجیتال", "auxiliary", "scan-face", false, false, 800_000, 700_000, 750_000, 1_000_000, 7),
            ("3d-printing", "چاپ سه‌بعدی", "auxiliary", "box", false, false, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 8),
            ("fluoride-varnish", "فلوراید وارنیش", "auxiliary", "shield", false, false, 250_000, 200_000, 220_000, 300_000, 9),
            ("plaque-control", "کنترل پلاک", "auxiliary", "brush", false, false, 300_000, 250_000, 280_000, 350_000, 10),

            // ═══ اورژانس ═══
            ("emergency-toothache", "درد دندان", "emergency", "alert-circle", false, false, 500_000, 400_000, 450_000, 600_000, 1),
            ("emergency-fracture", "شکستگی دندان", "emergency", "alert-triangle", false, false, 800_000, 700_000, 750_000, 1_000_000, 2),
            ("emergency-avulsion", "افتادن دندان", "emergency", "alert-triangle", false, false, 1_500_000, 1_250_000, 1_350_000, 1_800_000, 3),
            ("emergency-bleeding", "خونریزی لثه", "emergency", "droplet", false, false, 400_000, 350_000, 380_000, 500_000, 4),
            ("emergency-abscess", "آبسه اورژانسی", "emergency", "alert-circle", false, false, 900_000, 750_000, 800_000, 1_100_000, 5),
            ("emergency-trauma", "تروما", "emergency", "bandage", false, false, 1_200_000, 1_000_000, 1_100_000, 1_500_000, 6),

            // ═══ طرح درمان ═══
            ("crown-needed", "نیاز به روکش", "plan", "crown-needed", false, false, 0, 0, 0, 0, 1),
            ("crown-replace", "تعویض روکش", "plan", "crown-replace", false, false, 0, 0, 0, 0, 2),
            ("extraction-plan", "طرح کشیدن", "plan", "extraction-plan", false, false, 0, 0, 0, 0, 3),
            ("missing-closed", "بسته‌شدن فاصله", "plan", "missing-closed", false, false, 0, 0, 0, 0, 4),
        };

        // ═══ ساخت Serviceها ═══
        var serviceEntities = new List<Service>();
        foreach (var s in services)
        {
            serviceEntities.Add(new Service
            {
                Code = s.Code,
                Name = s.Name,
                CategoryId = catMap[s.Cat],
                Icon = s.Icon,
                NeedsSurface = s.NeedsSurface,
                NeedsMaterial = s.NeedsMaterial,
                IsActive = true,
                SortOrder = s.SortOrder,
                Description = null
            });
        }
        ctx.Services.AddRange(serviceEntities);
        await ctx.SaveChangesAsync(ct);

        // ═══ ساخت قیمت‌ها ═══
        var serviceTariffs = new List<ServiceTariff>();
        foreach (var s in services)
        {
            var service = serviceEntities.First(x => x.Code == s.Code);
            var effectiveFrom = DateTime.UtcNow;

            serviceTariffs.Add(new ServiceTariff { ServiceId = service.Id, TariffGroupId = tgMap["normal"], Price = s.Normal, EffectiveFrom = effectiveFrom, IsActive = true });
            serviceTariffs.Add(new ServiceTariff { ServiceId = service.Id, TariffGroupId = tgMap["sos"], Price = s.Sos, EffectiveFrom = effectiveFrom, IsActive = true });
            serviceTariffs.Add(new ServiceTariff { ServiceId = service.Id, TariffGroupId = tgMap["bank"], Price = s.Bank, EffectiveFrom = effectiveFrom, IsActive = true });
            serviceTariffs.Add(new ServiceTariff { ServiceId = service.Id, TariffGroupId = tgMap["vip"], Price = s.Vip, EffectiveFrom = effectiveFrom, IsActive = true });
        }
        ctx.ServiceTariffs.AddRange(serviceTariffs);
        await ctx.SaveChangesAsync(ct);

        // ═══════════════════════════════════════════
        // ۴. بیمه‌ها
        // ═══════════════════════════════════════════
        var insurances = new List<InsuranceContract>
        {
            new() { Code = "social_security", Name = "تامین اجتماعی", CoveragePercent = 70, FranchisePercent = 30, MaxCoveragePerService = null, MaxCoveragePerYear = null, IsActive = true, SortOrder = 1 },
            new() { Code = "health",          Name = "بیمه سلامت",    CoveragePercent = 65, FranchisePercent = 35, MaxCoveragePerService = null, MaxCoveragePerYear = null, IsActive = true, SortOrder = 2 },
            new() { Code = "armed_forces",    Name = "نیروهای مسلح",  CoveragePercent = 80, FranchisePercent = 20, MaxCoveragePerService = null, MaxCoveragePerYear = null, IsActive = true, SortOrder = 3 },
            new() { Code = "free",            Name = "آزاد",          CoveragePercent = 0,  FranchisePercent = 100, MaxCoveragePerService = null, MaxCoveragePerYear = null, IsActive = true, SortOrder = 4 },
        };
        ctx.InsuranceContracts.AddRange(insurances);
        await ctx.SaveChangesAsync(ct);

        var insMap = insurances.ToDictionary(i => i.Code, i => i.Id);

        // ═══════════════════════════════════════════
        // ۵. پوشش بیمه برای هر خدمت
        // ═══════════════════════════════════════════
        var socialSecurityCodes = new[]
        {
            "exam-initial", "exam-specialist", "consultation",
            "xray-periapical", "xray-panoramic",
            "scaling-polishing1", "fluoride-therapy",
            "filling-composite", "filling-amalgam", "filling-gic",
            "endo-single-root", "endo-two-root", "endo-three-root",
            "extraction-simple", "extraction-milk", "extraction-wisdom",
            "abscess-drainage-endo", "abscess-drainage-surgery",
            "emergency-toothache", "emergency-fracture", "emergency-abscess", "emergency-bleeding",
        };

        var healthCodes = new[]
        {
            "exam-initial", "exam-specialist", "consultation",
            "xray-periapical", "xray-panoramic",
            "scaling-polishing1", "fluoride-therapy", "sealant-prevention",
            "filling-composite", "filling-amalgam", "filling-gic",
            "endo-single-root", "endo-two-root", "endo-three-root", "endo-retreatment",
            "extraction-simple", "extraction-milk", "extraction-wisdom",
            "crown", "bridge", "denture-partial", "denture-full",
            "deep-scaling", "periodontitis-treatment",
            "emergency-toothache", "emergency-fracture", "emergency-avulsion",
            "emergency-bleeding", "emergency-abscess", "emergency-trauma",
        };

        var armedForcesCodes = services.Select(s => s.Code).ToArray();

        var coverages = new List<InsuranceServiceCoverage>();

        foreach (var sc in socialSecurityCodes)
        {
            var svc = serviceEntities.FirstOrDefault(s => s.Code == sc);
            if (svc != null)
                coverages.Add(new InsuranceServiceCoverage
                {
                    InsuranceContractId = insMap["social_security"],
                    ServiceId = svc.Id,
                    IsCovered = true,
                    CoveragePercentOverride = null,
                    MaxAmount = null,
                    Notes = null
                });
        }

        foreach (var hc in healthCodes)
        {
            var svc = serviceEntities.FirstOrDefault(s => s.Code == hc);
            if (svc != null)
                coverages.Add(new InsuranceServiceCoverage
                {
                    InsuranceContractId = insMap["health"],
                    ServiceId = svc.Id,
                    IsCovered = true,
                    CoveragePercentOverride = null,
                    MaxAmount = null,
                    Notes = null
                });
        }

        foreach (var ac in armedForcesCodes)
        {
            var svc = serviceEntities.FirstOrDefault(s => s.Code == ac);
            if (svc != null)
                coverages.Add(new InsuranceServiceCoverage
                {
                    InsuranceContractId = insMap["armed_forces"],
                    ServiceId = svc.Id,
                    IsCovered = true,
                    CoveragePercentOverride = null,
                    MaxAmount = null,
                    Notes = null
                });
        }

        ctx.InsuranceServiceCoverages.AddRange(coverages);
        await ctx.SaveChangesAsync(ct);
    }
}