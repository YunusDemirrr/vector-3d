using UnityEngine;
namespace Vector3D
{
    public sealed class MissionData
    {
        public readonly string Name, Brief, Lesson;
        public readonly Vector3Int Delta;
        public MissionData(string name, string brief, Vector3Int delta, string lesson)
        { Name=name; Brief=brief; Delta=delta; Lesson=lesson; }
        public static MissionData[] Create() => new[] {
            new MissionData("Ön bilgi görevi", "Başlangıçtan verilen hareketi uygula. İlk denemeni kaydedeceğiz.", new Vector3Int(3,0,0), ""),
            new MissionData("Yatay ve derinlik", "Her ekseni ayrı düşün. İşaret, hareket yönünü gösterir.", new Vector3Int(-5,0,-2), "X yatay, Y yükseklik, Z derinliktir. Eksi işaret, eksenin negatif yönünde ilerlemek demektir."),
            new MissionData("Üst bakım platformu", "Başlangıç konumuna üç bileşeni ekle. Sıfır hareket yok demektir.", new Vector3Int(3,3,4), "Başlangıç konumunun her bileşenine aynı eksendeki yer değiştirmeyi ekle. Y pozitifse yüksel."),
            new MissionData("Karma rota", "İşaretçisiz ilerlemeyi dene. Gerekirse basamaklı ipucu al.", new Vector3Int(-4,-1,-1), "Örneğin X bir iken eksi dört birim hareket, X eksi üç sonucunu verir. Başlangıç ile hareketi karıştırma."),
            new MissionData("Vektör rotası", "Hareket miktarı sınırdan büyük olabilir. Sabit başlangıç noktasını kullan.", new Vector3Int(5,-1,-4), "Hareket miktarı hedef değildir. Başlangıç eksi üç ve hareket artı beş ise yeni X değeri ikidir."),
            new MissionData("Final sevkiyatı", "Yeni rotayı yardımsız çöz. Başarı: ilk onayda üç eksenin eşleşmesi.", new Vector3Int(-3,3,6), "")
        };
    }
}
