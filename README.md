# Match-3 Puzzle (Unity / C#)

Basit bir match-3 bulmaca oyunu. Mobil puzzle oyunlarına (Royal Match, Candy Crush vb.) ilgi duyduğum için, bu tarz oyunların temel mekaniğini sıfırdan kurup grid yönetimi, eşleşme algoritması ve cascade (zincirleme patlama) mantığını kendim yazmak istedim.

## Oynanış

- 8x8'lik bir grid üzerinde komşu taşları yer değiştirerek 3 veya daha fazla aynı renkte taş yan yana getirmeye çalışıyorsun.
- Eşleşme oluşturmayan bir swap otomatik olarak geri alınıyor.
- Bir eşleşme oluştuğunda taşlar patlıyor, üstteki taşlar düşüyor, boşluklar yeni taşlarla dolduruluyor. Bu yeni dizilim başka bir eşleşme doğurursa zincirleme (cascade) olarak devam ediyor.
- Hamle sayısı bitince skor hedefe (500 puan) ulaşmışsan kazanıyorsun, ulaşamamışsan kaybediyorsun — yani hedefe erken ulaşman oyunu bitirmiyor, kalan hamleleri puanını artırmak için kullanabiliyorsun.
- En yüksek skor `PlayerPrefs` ile cihazda kalıcı olarak saklanıyor ve oyun boyunca ekranın üstünde gösteriliyor.

## Neden bu mimariyi seçtim

- `MatchFinder` sınıfını tamamen Unity'den bağımsız (sadece `TileType?[,]` üzerinde çalışan statik bir sınıf) tuttum, böylece eşleşme kuralını Unity açmadan da unit test edebiliyorum.
- `GridManager` sahnedeki taşların görsel/animasyon tarafını, `GameManager` ise skor/hamle/oyun durumu gibi oyun kurallarını yönetiyor. İkisi birbirine doğrudan referans vermiyor, `GameManager.Instance` üzerinden tek yönlü konuşuyorlar.
- UI tarafı (`UIManager`) `UnityEvent` callback'leriyle beslenip ekrana `OnGUI` ile çiziliyor. Canvas/uGUI Text yerine bunu seçtim çünkü editor-otomasyonuyla kurulan bir Canvas'ta font/scale ile ilgili Unity 6'ya özgü ciddi sorunlar yaşadım; `OnGUI` hiçbir font asset'ine bağımlı olmadığı için garanti render ediyor.

## Proje yapısı

```
Assets/
  Scripts/
    Core/
      TileType.cs       -> taş renklerinin enum tanımı
      Tile.cs            -> tek bir taşın görseli, koordinatı ve hareket animasyonu
    Gameplay/
      MatchFinder.cs     -> saf eşleşme algoritması (Unity bağımsız)
      GridManager.cs     -> board oluşturma, swap, collapse/refill, cascade
      TileInputHandler.cs-> taşa tıklama/dokunma input'u (Update + Physics2D raycast)
      GameManager.cs     -> skor, en iyi skor, hamle sayacı, kazanma/kaybetme durumu
    UI/
      UIManager.cs       -> skor/hamle/en iyi skor ve game-over ekranı (OnGUI)
    Editor/
      Match3SceneSetup.cs -> sahneyi, taş prefabını ve sprite'ları tek tıkla kuran editor aracı
```

## Kurulum (Unity Editor)

1. Unity Hub üzerinden bu klasörü proje olarak aç (Unity 6 LTS ile test edildi).
2. Projede `UnityEngine.UI` paketi (`com.unity.ugui`) kurulu olmalı; değilse Package Manager'dan ekle.
3. Unity Editor'de üst menüden **Match3 > Setup Scene**'e tıkla. Bu, tek tıkla:
   - taş renklerine karşılık gelen sprite'ları (`Assets/Resources/Sprites`) üretir,
   - `Tile` prefab'ını (`Assets/Prefabs/Tile.prefab`) oluşturur,
   - `GridManager`, `GameManager`, `UIManager` GameObject'lerini sahneye ekler,
   - sahneyi `Assets/Scenes/Match3.unity` olarak kaydeder ve Build Settings'e ekler.
4. **Play**'e bas, taşlara tıklayarak oyna.

Bu otomasyonu manuel olarak elle kurmak istersen, `Match3SceneSetup.cs` script'i adım adım hangi component'lerin hangi ayarlarla eklendiğini referans olarak gösteriyor.

## Eklemeyi planladığım şeyler

- Patlama anında particle efekti
- Ses efektleri (match, swap, win/lose)
- Özel taşlar (bomba, satır/sütun temizleyici) — klasik match-3'lerin olmazsa olmazı
