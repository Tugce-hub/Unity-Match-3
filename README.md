# Match-3 Puzzle (Unity / C#)

Basit bir match-3 bulmaca oyunu. Mobil puzzle oyunlarına (Royal Match, Candy Crush vb.) ilgi duyduğum için, bu tarz oyunların temel mekaniğini sıfırdan kurup grid yönetimi, eşleşme algoritması ve cascade (zincirleme patlama) mantığını kendim yazmak istedim.

## Oynanış

- 8x8'lik bir grid üzerinde komşu taşları yer değiştirerek 3 veya daha fazla aynı renkte taş yan yana getirmeye çalışıyorsun.
- Eşleşme oluşturmayan bir swap otomatik olarak geri alınıyor.
- Bir eşleşme oluştuğunda taşlar patlıyor, üstteki taşlar düşüyor, boşluklar yeni taşlarla dolduruluyor. Bu yeni dizilim başka bir eşleşme doğurursa zincirleme (cascade) olarak devam ediyor.
- Belirlenen hamle sayısı bitmeden hedef puana ulaşırsan kazanıyorsun, ulaşamazsan kaybediyorsun.

## Neden bu mimariyi seçtim

- `MatchFinder` sınıfını tamamen Unity'den bağımsız (sadece `TileType?[,]` üzerinde çalışan statik bir sınıf) tuttum, böylece eşleşme kuralını Unity açmadan da unit test edebiliyorum.
- `GridManager` sahnedeki taşların görsel/animasyon tarafını, `GameManager` ise skor/hamle/oyun durumu gibi oyun kurallarını yönetiyor. İkisi birbirine doğrudan referans vermiyor, `GameManager.Instance` üzerinden tek yönlü konuşuyorlar.
- UI tarafı (`UIManager`) tamamen `UnityEvent` callback'leriyle besleniyor, GameManager'ın UI'dan haberi yok. Bu sayede UI'ı değiştirmek mantığı bozmuyor.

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
      TileInputHandler.cs-> taşa tıklama/dokunma input'u
      GameManager.cs     -> skor, hamle sayacı, kazanma/kaybetme durumu
    UI/
      UIManager.cs       -> skor/hamle text'leri ve game-over paneli
```

## Kurulum (Unity Editor)

1. Unity Hub üzerinden bu klasörü proje olarak aç (2022 LTS ile test ettim, daha yeni sürümlerde de çalışması gerekiyor).
2. Sahnede bir `GridManager` GameObject'i oluştur, `Tile` prefab'ını ve renklerine karşılık gelen sprite'ları Inspector'dan ata.
3. `Tile` prefab'ına `BoxCollider2D` ve `TileInputHandler` ekle (tıklama algılaması için).
4. Boş bir GameObject'e `GameManager` ekle.
5. Canvas içine skor/hamle `Text` öğeleri ve bir game-over paneli koy, bunları `UIManager`'a bağla.
6. `GameManager`'ın `OnScoreChanged`, `OnMovesChanged`, `OnGameStateChanged` event'lerini Inspector'dan `UIManager`'daki ilgili metodlara bağla.

## Eklemeyi planladığım şeyler

- Patlama anında particle efekti
- Ses efektleri (match, swap, win/lose)
- Özel taşlar (bomba, satır/sütun temizleyici) — klasik match-3'lerin olmazsa olmazı
