# GameEconomyDB - İtemsatış Tarzı Oyun Pazarı ve Takas Otomasyonu

Merhaba, ben **Aykut**. Bu projeyi **Veri Tabanı Yönetim Sistemleri** dersi final projesi için hazırladım.

Projede **İtemsatış** mantığına benzer bir oyun pazarı (E-Pin, skin, oyun içi eşya satışı), üye envanteri, karşılıklı güvenli takas ve güvenlik/denetim loglama altyapısını Microsoft SQL Server (T-SQL) üzerinde kurdum. Veritabanını SSMS açmadan rahatça yönetebilmek için yanına koyu temalı modern bir **C# Windows Forms** masaüstü uygulaması da ekledim.

## Klasör Yapısı

- **`GameEconomyDB.sql`**: Veritabanını, 8 tabloyu, indeksleri, view'ları, trigger'ları, stored procedure'leri, İtemsatış örnek verilerini (`Valorant`, `CS2`, `Metin2`, `Knight Online`, `League of Legends`) ve 8 test senaryosunu tek seferde kuran SQL dosyası.
- **`GameEconomyApp/`**: Veritabanıyla bağlantılı çalışan C# Windows Forms masaüstü uygulaması (`.NET Framework 4.7.2`, harici NuGet paketi gerektirmez).
  - `GameEconomyApp.sln`: Visual Studio çözüm dosyası.
  - `GameEconomyApp/App.config`: SQL Server bağlantı cümlesi (`LOCALHOST` / `GameEconomyDB`).
  - `GameEconomyApp/Theme.cs`: Koyu tema renkleri, yuvarlatılmış panel/butonlar ve renkli tablo stilleri.
  - `GameEconomyApp/Form1.cs`: Giriş ve bağlantı doğrulama ekranı.
  - `GameEconomyApp/Form_Main.cs`: Sol yan menülü, üstte canlı 4 özet (KPI) kartlı, 5 ekranlı ana yönetim paneli.

## Veritabanında Neler Var?

Projede birbirine `PRIMARY KEY` ve `FOREIGN KEY` ile bağlı **8 tablo** bulunuyor:

- **`Players`**: Kayıtlı mağazalar / üyeler, TL bakiyeleri (`gold_balance`) ve ban durumları (`is_banned`).
- **`Items`**: Oyun adı (`game_name`), kategori (`category`), ürün adı, nadirlik (`rarity`), taban fiyat (`base_price`) ve takas izni (`is_tradeable`).
- **`PlayerInventory`**: Hangi üyede hangi üründen kaç adet olduğu. `(player_id, item_id)` tekil tanımlı olduğu için aynı ürün aynı üyede iki ayrı satır olarak durmuyor.
- **`MarketListings`**: İlan başlığı (`title`), adet, birim fiyat (`unit_price`) ve ilan durumu (`ACTIVE`, `SOLD`, `CANCELLED`).
- **`Trades`** ve **`TradeItems`**: İki üye arasındaki takas isteği (`PENDING`, `COMPLETED`, `FAILED`) ve takasa koyulan ürünler.
- **`EconomyLogs`**: Tamamlanan pazar satışlarını, kesilen **%10 komisyonu** ve takas hareketlerini tutan log tablosu.
- **`AuditLogs`**: Şüpheli fiyatlı ilanları, bakiye değişikliklerini ve ban işlemlerini kaydeden denetim tablosu.

## Kullandığım SQL Yapıları (Hafta 1–12 Kapsamında)

- **Non-Clustered Index (3 farklı tabloda):**
  - `IX_MarketListings_Status` (`MarketListings`)
  - `IX_PlayerInventory_Player` (`PlayerInventory`)
  - `IX_AuditLogs_Severity` (`AuditLogs`)
- **View'lar:**
  - `v_player_net_worth`: Üyenin TL bakiyesi ile envanterindeki ürünlerin taban fiyat üzerinden toplam değerini hesaplar.
  - `v_suspicious_economy_events`: `AuditLogs` tablosundaki `HIGH` ve `SUSPICIOUS` seviyeli kayıtları listeler.
- **Trigger'lar:**
  - `trg_inventory_non_negative`: `PlayerInventory` tablosuna eksi (`< 0`) miktar yazılmaya çalışılırsa `ROLLBACK TRANSACTION` ile işlemi iptal eder.
  - `trg_market_price_anomaly`: İlan fiyatı ürünün `base_price` değerinin 5 katından fazlaysa `HIGH`, 0.1 katından azsa `SUSPICIOUS` olarak `AuditLogs` tablosuna kayıt atar.
  - `trg_players_audit`: Bir üyenin bakiyesi veya ban durumu güncellendiğinde `inserted` ve `deleted` tablolarını karşılaştırarak eski ve yeni değerleri `AuditLogs` tablosuna yazar.
- **Stored Procedure'ler & Transaction:**
  - `sp_buy_listing (@buyer_id, @listing_id, @buy_qty)`: İlanın aktifliğini, satıcının kendi ilanını almamasını, stok ve bakiye durumunu kontrol eder. Satıştan **%10 komisyon** hesaplar; bakiye yetmezse `ROLLBACK` yapar, sorun yoksa tutarları güncelleyip `COMMIT` eder ve `EconomyLogs` tablosuna yazar.
  - `sp_execute_trade (@trade_id)`: İki üye arasındaki takasta her iki tarafın da stoğunu kontrol eder. Taraflardan birinde ürün eksikse işlemi `ROLLBACK` ile geri alır ve takası `FAILED` yapar; her şey tamamsa ürünleri karşılıklı aktarır ve `COMPLETED` olarak kaydeder.

## Masaüstü Uygulaması (Windows Forms)

Uygulama açılışta `Form1` üzerinden `GameEconomyDB` bağlantısını test eder, ardından koyu temalı ana yönetim paneline (`Form_Main`) geçer. Üst kısımda **Aktif İlanlar**, **Kayıtlı Üyeler**, **İşlem Hacmi (₺)** ve **Güvenlik Uyarısı** kartları canlı olarak güncellenir. Sol menüde 5 ekran yer alır:

1. **İlan Vitrini**: Oyun filtresi ve arama çubuğuyla aktif ilanları listeleme, yeni ilan yayınlama (5x üstü / 0.1x altı fiyatta trigger otomatik uyarı yazar) ve seçili ilanı **`sp_buy_listing`** ile satın alma.
2. **Güvenli Takas**: İki üye, verecekleri ürünler ve adetleri seçip **`sp_execute_trade`** ile takas yapma (stok eksikse `ROLLBACK` ve `FAILED`).
3. **Envanter Yönetimi**: Üye envanterini listeleme ve miktar güncelleme; `-10` gibi eksi değer girildiğinde `trg_inventory_non_negative` trigger'ının engellemesini ekranda görme.
4. **Üyeler & Mağazalar**: Üye ekleme, güncelleme (bakiye/ban değişiminde `trg_players_audit` çalışır) ve onaylı silme.
5. **Raporlar & Güvenlik**: `v_player_net_worth`, `v_suspicious_economy_events`, `EconomyLogs` ve `AuditLogs` kayıtlarını tek tıkla inceleme.

## Nasıl Çalıştırılır?

### 1. Veritabanını Kurma
1. Bilgisayarınızda **SQL Server** ve **SQL Server Management Studio (SSMS)** kurulu olmalıdır.
2. SSMS'i açıp sunucunuza bağlanın.
3. `File -> Open -> File...` üzerinden [`GameEconomyDB.sql`](./GameEconomyDB.sql) dosyasını açıp **Execute (F5)** tuşuna basın.

> **Not:** SQL dosyasının sonundaki Test 6 bilerek envantere `-10` yazmayı dener. Bu sırada `trg_inventory_non_negative` trigger'ı işlemi `ROLLBACK` ettiği için **Messages** sekmesinde kırmızı hata mesajı (`Msg 3609`) görünmesi normaldir. Hemen ardından gelen `SELECT` sorgusunda miktarın değişmediğini görebilirsiniz.

### 2. Masaüstü Uygulamasını Çalıştırma
1. [`GameEconomyApp/GameEconomyApp.sln`](./GameEconomyApp/GameEconomyApp.sln) dosyasını Visual Studio ile açın.
2. Gerekirse `GameEconomyApp/App.config` içindeki `Data Source=LOCALHOST;` kısmını kendi SQL Server adınıza göre (ör. `.\SQLEXPRESS`) düzenleyin.
3. **Start (F5)** tuşuna basıp açılan ekranda **VERİTABANINA BAĞLAN** butonuna tıklayın.
