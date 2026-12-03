namespace CB_Skool.Services;

/// <summary>Where to put a pin for a city the member typed. Unknown cities still show in the list, just not on the map.</summary>
public static class EgyptCities
{
    private static readonly (string[] Names, double Lat, double Lng)[] Cities =
    [
        (["cairo", "القاهرة", "القاهره"], 30.0444, 31.2357),
        (["giza", "الجيزة", "الجيزه"], 30.0131, 31.2089),
        (["alexandria", "الإسكندرية", "الاسكندرية", "اسكندرية"], 31.2001, 29.9187),
        (["qalyubia", "القليوبية", "القليوبيه", "banha", "بنها", "shubra el kheima", "شبرا الخيمة", "شبرا الخيمه"], 30.1286, 31.2422),
        (["6th of october", "6 october", "السادس من أكتوبر", "6 أكتوبر", "٦ أكتوبر", "اكتوبر"], 29.9285, 30.9188),
        (["new cairo", "القاهرة الجديدة", "التجمع", "التجمع الخامس"], 30.0074, 31.4913),
        (["nasr city", "مدينة نصر"], 30.0561, 31.3301),
        (["maadi", "المعادي"], 29.9602, 31.2569),
        (["helwan", "حلوان"], 29.8414, 31.3008),
        (["port said", "بورسعيد"], 31.2653, 32.3019),
        (["suez", "السويس"], 29.9668, 32.5498),
        (["ismailia", "الإسماعيلية", "الاسماعيلية"], 30.5965, 32.2715),
        (["damietta", "دمياط"], 31.4165, 31.8133),
        (["dakahlia", "الدقهلية", "الدقهليه", "mansoura", "المنصورة", "المنصوره"], 31.0409, 31.3785),
        (["sharqia", "الشرقية", "الشرقيه", "zagazig", "الزقازيق"], 30.5877, 31.502),
        (["gharbia", "الغربية", "الغربيه", "tanta", "طنطا"], 30.7865, 31.0004),
        (["kafr el sheikh", "كفر الشيخ"], 31.1107, 30.9388),
        (["monufia", "المنوفية", "المنوفيه", "shebin el kom", "شبين الكوم"], 30.5972, 30.9876),
        (["beheira", "البحيرة", "البحيره", "damanhour", "دمنهور"], 31.0341, 30.4682),
        (["fayoum", "الفيوم"], 29.3084, 30.8428),
        (["beni suef", "بني سويف"], 29.0661, 31.0994),
        (["minya", "المنيا"], 28.1099, 30.7503),
        (["asyut", "assiut", "أسيوط", "اسيوط"], 27.1809, 31.1837),
        (["sohag", "سوهاج"], 26.5569, 31.6948),
        (["qena", "قنا"], 26.1551, 32.716),
        (["luxor", "الأقصر", "الاقصر"], 25.6872, 32.6396),
        (["aswan", "أسوان", "اسوان"], 24.0889, 32.8998),
        (["red sea", "البحر الأحمر", "hurghada", "الغردقة", "الغردقه"], 27.2579, 33.8116),
        (["south sinai", "جنوب سيناء", "sharm el sheikh", "شرم الشيخ"], 27.9158, 34.33),
        (["north sinai", "شمال سيناء", "arish", "العريش"], 31.1316, 33.7984),
        (["matrouh", "matruh", "مطروح", "marsa matrouh", "مرسى مطروح"], 31.3543, 27.2373),
        (["new valley", "الوادي الجديد", "kharga", "الخارجة"], 25.4519, 30.5464)
    ];

    public static (double Lat, double Lng)? Find(string? city)
    {
        if (string.IsNullOrWhiteSpace(city)) return null;
        var key = city.Trim().ToLowerInvariant();
        foreach (var (names, lat, lng) in Cities)
            if (names.Any(n => key == n || key.Contains(n))) return (lat, lng);
        return null;
    }
}
