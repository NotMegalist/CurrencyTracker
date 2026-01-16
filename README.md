# CurrencyTracker

CurrencyTracker, Frankfurter FREE API kullanarak Türk Lirası (TRY) bazlı döviz kurlarını takip eden basit bir konsol uygulamasıdır. Bu proje, görsel programlama final ödevi kapsamında geliştirilmiştir.

## Özellikler

- **Veri Çekme**: Frankfurter API üzerinden güncel döviz kurlarını çeker.
- **Listeleme**: Tüm dövizleri ve kurlarını listeler.
- **Arama**: Döviz koduna göre arama yapabilir (Örn: USD, EUR).
- **Filtreleme**: Belirli bir değerin üzerindeki dövizleri filtreler.
- **Sıralama**: Dövizleri değerlerine göre artan veya azalan şekilde sıralar.
- **İstatistik**: Toplam döviz sayısı, en yüksek, en düşük ve ortalama kur bilgilerini gösterir.

## Teknolojiler

- .NET 8.0 (C#)
- HttpClient (API iletişimi için)
- System.Text.Json (JSON işleme için)
- LINQ (Veri sorgulama için)

## Kurulum ve Çalıştırma

1. Projeyi klonlayın:
   ```bash
   git clone <REPO_URL>
   cd CurrencyTracker
   ```

2. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

Uygulama açıldığında aşağıdaki menü görüntülenir:

```
===== CurrencyTracker ===== 
1. Tüm dövizleri listele 
2. Koda göre döviz ara 
3. Belirli bir değerden büyük dövizleri listele 
4. Dövizleri değere göre sırala 
5. İstatistiksel özet göster 
0. Çıkış 
```

Seçiminizi yaparak ilgili işlemi gerçekleştirebilirsiniz.

## Geliştirici

- **Ad Soyad:** Emrah SARIÇİÇEK
- **Öğrenci Numarası:** BIP2033 (1. section - 50)
