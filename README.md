# GameEconomyDB

Selam, ben Aykut. Bunu Veri Tabanı Yönetim Sistemleri dersinin final projesi olarak yaptım. İtemsatış tarzı bir oyun pazarı: E-Pin, skin ve oyun içi eşya alıp satabiliyorsun, başka üyelerle takas yapabiliyorsun.

Veritabanı tarafı Microsoft SQL Server (T-SQL). Üstüne de C# Windows Forms ile koyu temalı bir masaüstü uygulaması yazdım. Uygulama sadece üyenin göreceği ekranlardan oluşuyor; loglar ve denetim kayıtları arka planda veritabanında tutuluyor.

## Dosyalar

- `GameEconomyDB.sql`: Her şeyi tek seferde kuruyor. Tablolar, indeksler, view'lar, trigger'lar, procedure'ler, örnek veriler (Valorant, CS2, Metin2, Knight Online, LoL) ve 8 test senaryosu içinde.
- `GameEconomyApp.sln`: Visual Studio çözüm dosyası.
- `GameEconomyApp/`: Uygulamanın kendisi (.NET Framework 4.7.2, NuGet paketi gerekmiyor).
  - `App.config`: Bağlantı cümlesi
  - `Theme.cs`: Renkler, yuvarlak butonlar, tablo stilleri
  - `Form1.cs`: Giriş ve hızlı kayıt
  - `Form_Main.cs`: Pazarın ana ekranı

## Veritabanı

8 tablo var, birbirlerine PK/FK ile bağlı:

| Tablo | Ne tutuyor |
|---|---|
| `Players` | Üyeler, TL bakiyesi (`gold_balance`), ban durumu |
| `Items` | Oyun, kategori, ürün adı, nadirlik, taban fiyat, takas izni |
| `PlayerInventory` | Kimde hangi üründen kaç tane var (aynı ürün için ikinci satır açılmıyor) |
| `MarketListings` | İlanlar ve durumları (ACTIVE, SOLD, CANCELLED) |
| `Trades`, `TradeItems` | Takas istekleri (PENDING, COMPLETED, FAILED) ve takastaki ürünler |
| `EconomyLogs` | Satışlar, %10 komisyon, takas hareketleri |
| `AuditLogs` | Şüpheli fiyatlar, bakiye değişiklikleri, banlar |

**İndeksler:** `IX_MarketListings_Status`, `IX_PlayerInventory_Player`, `IX_AuditLogs_Severity`

**View'lar**
- `v_player_net_worth`: Üyenin bakiyesi ve çantasındaki ürünlerin taban fiyattan toplam değeri.
- `v_suspicious_economy_events`: `AuditLogs` içindeki HIGH ve SUSPICIOUS kayıtlar.

**Trigger'lar**
- `trg_inventory_non_negative`: Envanter eksiye düşecek olursa işlemi geri alıyor.
- `trg_market_price_anomaly`: İlan fiyatı taban fiyatın 5 katını geçerse HIGH, onda birinin altındaysa SUSPICIOUS olarak logluyor.
- `trg_players_audit`: Bakiye ya da ban durumu değişince eski ve yeni değeri kaydediyor.

**Stored procedure'ler**
- `sp_buy_listing`: İlan aktif mi, kendi ilanını mı alıyorsun, stok ve bakiye yeterli mi diye bakıyor. Sorun yoksa %10 komisyonu hesaplayıp satışı tamamlıyor, bakiye yetmezse ROLLBACK.
- `sp_execute_trade`: İki tarafın da ürünü gerçekten var mı kontrol ediyor. Biri eksikse takas geri alınıp FAILED oluyor, yoksa ürünler karşılıklı aktarılıyor.

## Uygulamada neler yapılabiliyor?

Girişte kayıtlı bir hesap seçiyorsun (banlı hesaplar giremiyor) ya da başlangıç bakiyesiyle yeni üye açıyorsun. İçeride bakiyen, çantandaki ürün sayısı ve aktif ilanların hep görünüyor.

- **İlan Vitrini:** Aktif ilanları oyuna göre filtrele veya ara, adet seçip satın al.
- **İlanlarım & Satış:** İlan aç, kendi ilanını iptal et.
- **Güvenli Takas:** Ne vereceğini ve ne istediğini seç, takas yap. Geçmiş takasların da burada.
- **Çantam & Cüzdanım:** Bakiye yükle (+250, +500, +1.000 ₺), toplam değerini, ürünlerini ve işlem geçmişini gör.

## Kurulum

SQL Server, SSMS ve Visual Studio lazım.

1. SSMS'te [`GameEconomyDB.sql`](https://github.com/AykutVs/GameEconomyDB/blob/main/GameEconomyDB.sql) dosyasını açıp F5'e bas.
2. [`GameEconomyApp.sln`](https://github.com/AykutVs/GameEconomyDB/blob/main/GameEconomyApp/GameEconomyApp.sln) dosyasını Visual Studio ile aç.
3. SQL Server adın farklıysa `App.config` içindeki `Data Source=LOCALHOST` kısmını değiştir (ör. `.\SQLEXPRESS`).
4. F5, hesabını seç, **GİRİŞ YAP**.

> **Not:** SQL dosyasındaki Test 6 bilerek envantere -10 yazmaya çalışıyor. Kırmızı hata (Msg 3609) görürsen panik yok, trigger işini yapıyor demek. Alttaki SELECT'te miktarın değişmediğini görebilirsin.
