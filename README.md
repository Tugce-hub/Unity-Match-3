# Match-3 Puzzle (Unity / C#)

![Unity](https://img.shields.io/badge/Unity-6%20LTS-black?logo=unity)
![Language](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)

Sıfırdan yazılmış, klasik mobil bulmaca oyunlarından (Royal Match, Candy Crush vb.) ilham alan bir **match-3** oyunu. Bu proje, grid yönetimi, eşleşme algoritması ve cascade (zincirleme patlama) mantığının nasıl çalıştığını anlamak/uygulamak için baştan sona kendim geliştirdim.

![Oyun ekran görüntüsü](docs/screenshot.png)

## Özellikler

- 8x8 grid üzerinde komşu taş takası (swap) ile eşleşme oluşturma
- Geçersiz swap'larda otomatik geri alma
- Eşleşen taşların patlaması, üstteki taşların düşmesi ve boşlukların yeni taşlarla dolması
- Zincirleme (cascade) eşleşme desteği
- Hamle bazlı kazanma/kaybetme koşulu
- `PlayerPrefs` ile cihazda kalıcı en yüksek skor takibi
- Tek tıkla otomatik sahne kurulumu (editor script'i)

## Oynanış

- 8x8'lik bir grid üzerinde komşu taşları yer değiştirerek 3 veya daha fazla aynı renkte taş yan yana getirmeye çalışıyorsun.
- Eşleşme oluşturmayan bir swap otomatik olarak geri alınıyor.
- Bir eşleşme oluştuğunda taşlar patlıyor, üstteki taşlar düşüyor, boşluklar yeni taşlarla dolduruluyor. Bu yeni dizilim başka bir eşleşme doğurursa zincirleme (cascade) olarak devam ediyor.
- Hamle sayısı bitince skor hedefe (500 puan) ulaşmışsan kazanıyorsun, ulaşamamışsan kaybediyorsun — yani hedefe erken ulaşman oyunu bitirmiyor, kalan hamleleri puanını artırmak için kullanabiliyorsun.
- En yüksek skor `PlayerPrefs` ile cihazda kalıcı olarak saklanıyor ve oyun boyunca ekranın üstünde gösteriliyor.

## Mimari kararlar

- **`MatchFinder`** tamamen Unity'den bağımsız, sadece `TileType?[,]` üzerinde çalışan statik bir sınıf. Eşleşme kuralını Unity Editor açmadan da unit test edebilmek için bu şekilde ayrıştırdım.
- **`GridManager`** sahnedeki taşların görsel/animasyon tarafını, **`GameManager`** ise skor/hamle/oyun durumu gibi kuralları yönetiyor. İkisi birbirine doğrudan referans vermiyor; `GameManager.Instance` üzerinden tek yönlü konuşuyorlar.
- **`UIManager`**, `UnityEvent` callback'leriyle besleniyor ve arayüzü `OnGUI` ile çiziyor. Canvas/uGUI `Text` yerine bunu seçtim: editor-otomasyonuyla kurulan bir Canvas'ta Unity 6'ya özgü font/scale render sorunlarıyla karşılaştım; `OnGUI` hiçbir font asset'ine bağımlı olmadığı için garanti render ediyor.

## Proje yapısı

```
Assets/
  Scripts/
    Core/
      TileType.cs          -> taş renklerinin enum tanımı
      Tile.cs               -> tek bir taşın görseli, koordinatı ve hareket animasyonu
    Gameplay/
      MatchFinder.cs        -> saf eşleşme algoritması (Unity bağımsız)
      GridManager.cs        -> board oluşturma, swap, collapse/refill, cascade
      TileInputHandler.cs   -> taşa tıklama/dokunma input'u (Update + Physics2D raycast)
      GameManager.cs        -> skor, en iyi skor, hamle sayacı, kazanma/kaybetme durumu
    UI/
      UIManager.cs          -> skor/hamle/en iyi skor ve game-over ekranı (OnGUI)
    Editor/
      Match3SceneSetup.cs   -> sahneyi, taş prefabını ve sprite'ları tek tıkla kuran editor aracı
```

## Kurulum

1. Unity Hub üzerinden bu klasörü proje olarak aç (Unity 6 LTS ile test edildi).
2. Projede `UnityEngine.UI` paketi (`com.unity.ugui`) kurulu olmalı; değilse Package Manager'dan ekle.
3. Unity Editor'de üst menüden **Match3 → Setup Scene**'e tıkla. Bu, tek tıkla:
   - taş renklerine karşılık gelen sprite'ları (`Assets/Resources/Sprites`) üretir,
   - `Tile` prefab'ını (`Assets/Prefabs/Tile.prefab`) oluşturur,
   - `GridManager`, `GameManager`, `UIManager` GameObject'lerini sahneye ekler,
   - sahneyi `Assets/Scenes/Match3.unity` olarak kaydeder ve Build Settings'e ekler.
4. **Play**'e bas, taşlara tıklayarak oyna.

Bu otomasyonu manuel olarak elle kurmak istersen, `Match3SceneSetup.cs` script'i hangi component'lerin hangi ayarlarla eklendiğini adım adım referans olarak gösteriyor.

## Yol haritası

- [ ] Patlama anında particle efekti
- [ ] Ses efektleri (match, swap, win/lose)
- [ ] Özel taşlar (bomba, satır/sütun temizleyici)
