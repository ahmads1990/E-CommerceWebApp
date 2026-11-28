namespace E_CommerceWebApp.Services
{
    // Rows for the lookup tables, written by migrations (HasData). The app itself reads them from the database.
    public static class ReferenceDataSeed
    {
        // ids are the JIS prefecture codes
        public static readonly Prefecture[] Prefectures =
        {
            new() { PrefectureID = 1, Name = "Hokkaido", Kanji = "北海道", Region = "Hokkaido" },
            new() { PrefectureID = 2, Name = "Aomori", Kanji = "青森", Region = "Tohoku" },
            new() { PrefectureID = 3, Name = "Iwate", Kanji = "岩手", Region = "Tohoku" },
            new() { PrefectureID = 4, Name = "Miyagi", Kanji = "宮城", Region = "Tohoku" },
            new() { PrefectureID = 5, Name = "Akita", Kanji = "秋田", Region = "Tohoku" },
            new() { PrefectureID = 6, Name = "Yamagata", Kanji = "山形", Region = "Tohoku" },
            new() { PrefectureID = 7, Name = "Fukushima", Kanji = "福島", Region = "Tohoku" },
            new() { PrefectureID = 8, Name = "Ibaraki", Kanji = "茨城", Region = "Kanto" },
            new() { PrefectureID = 9, Name = "Tochigi", Kanji = "栃木", Region = "Kanto" },
            new() { PrefectureID = 10, Name = "Gunma", Kanji = "群馬", Region = "Kanto" },
            new() { PrefectureID = 11, Name = "Saitama", Kanji = "埼玉", Region = "Kanto" },
            new() { PrefectureID = 12, Name = "Chiba", Kanji = "千葉", Region = "Kanto" },
            new() { PrefectureID = 13, Name = "Tokyo", Kanji = "東京", Region = "Kanto" },
            new() { PrefectureID = 14, Name = "Kanagawa", Kanji = "神奈川", Region = "Kanto" },
            new() { PrefectureID = 15, Name = "Niigata", Kanji = "新潟", Region = "Chubu" },
            new() { PrefectureID = 16, Name = "Toyama", Kanji = "富山", Region = "Chubu" },
            new() { PrefectureID = 17, Name = "Ishikawa", Kanji = "石川", Region = "Chubu" },
            new() { PrefectureID = 18, Name = "Fukui", Kanji = "福井", Region = "Chubu" },
            new() { PrefectureID = 19, Name = "Yamanashi", Kanji = "山梨", Region = "Chubu" },
            new() { PrefectureID = 20, Name = "Nagano", Kanji = "長野", Region = "Chubu" },
            new() { PrefectureID = 21, Name = "Gifu", Kanji = "岐阜", Region = "Chubu" },
            new() { PrefectureID = 22, Name = "Shizuoka", Kanji = "静岡", Region = "Chubu" },
            new() { PrefectureID = 23, Name = "Aichi", Kanji = "愛知", Region = "Chubu" },
            new() { PrefectureID = 24, Name = "Mie", Kanji = "三重", Region = "Kansai" },
            new() { PrefectureID = 25, Name = "Shiga", Kanji = "滋賀", Region = "Kansai" },
            new() { PrefectureID = 26, Name = "Kyoto", Kanji = "京都", Region = "Kansai" },
            new() { PrefectureID = 27, Name = "Osaka", Kanji = "大阪", Region = "Kansai" },
            new() { PrefectureID = 28, Name = "Hyogo", Kanji = "兵庫", Region = "Kansai" },
            new() { PrefectureID = 29, Name = "Nara", Kanji = "奈良", Region = "Kansai" },
            new() { PrefectureID = 30, Name = "Wakayama", Kanji = "和歌山", Region = "Kansai" },
            new() { PrefectureID = 31, Name = "Tottori", Kanji = "鳥取", Region = "Chugoku" },
            new() { PrefectureID = 32, Name = "Shimane", Kanji = "島根", Region = "Chugoku" },
            new() { PrefectureID = 33, Name = "Okayama", Kanji = "岡山", Region = "Chugoku" },
            new() { PrefectureID = 34, Name = "Hiroshima", Kanji = "広島", Region = "Chugoku" },
            new() { PrefectureID = 35, Name = "Yamaguchi", Kanji = "山口", Region = "Chugoku" },
            new() { PrefectureID = 36, Name = "Tokushima", Kanji = "徳島", Region = "Shikoku" },
            new() { PrefectureID = 37, Name = "Kagawa", Kanji = "香川", Region = "Shikoku" },
            new() { PrefectureID = 38, Name = "Ehime", Kanji = "愛媛", Region = "Shikoku" },
            new() { PrefectureID = 39, Name = "Kochi", Kanji = "高知", Region = "Shikoku" },
            new() { PrefectureID = 40, Name = "Fukuoka", Kanji = "福岡", Region = "Kyushu" },
            new() { PrefectureID = 41, Name = "Saga", Kanji = "佐賀", Region = "Kyushu" },
            new() { PrefectureID = 42, Name = "Nagasaki", Kanji = "長崎", Region = "Kyushu" },
            new() { PrefectureID = 43, Name = "Kumamoto", Kanji = "熊本", Region = "Kyushu" },
            new() { PrefectureID = 44, Name = "Oita", Kanji = "大分", Region = "Kyushu" },
            new() { PrefectureID = 45, Name = "Miyazaki", Kanji = "宮崎", Region = "Kyushu" },
            new() { PrefectureID = 46, Name = "Kagoshima", Kanji = "鹿児島", Region = "Kyushu" },
            new() { PrefectureID = 47, Name = "Okinawa", Kanji = "沖縄", Region = "Kyushu" },
        };

        public static readonly Diet[] Diets =
        {
            new() { DietID = 1, Name = "Vegetarian" },
            new() { DietID = 2, Name = "Vegan" },
            new() { DietID = 3, Name = "Gluten-Free" },
        };

        public static readonly Allergen[] Allergens =
        {
            new() { AllergenID = 1, Name = "Wheat" },
            new() { AllergenID = 2, Name = "Milk" },
            new() { AllergenID = 3, Name = "Eggs" },
            new() { AllergenID = 4, Name = "Soy" },
            new() { AllergenID = 5, Name = "Peanuts" },
            new() { AllergenID = 6, Name = "Tree nuts" },
            new() { AllergenID = 7, Name = "Sesame" },
            new() { AllergenID = 8, Name = "Fish" },
            new() { AllergenID = 9, Name = "Crustacean shellfish" },
            new() { AllergenID = 10, Name = "Mollusk shellfish" },
            new() { AllergenID = 11, Name = "Alcohol" },
        };
    }
}
