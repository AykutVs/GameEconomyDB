# GameEconomyDB - İtemsatış Tarzı Oyun Pazarı ve Takas Otomasyonu

Merhaba, ben **Aykut**. Bu projeyi **Veri Tabanı Yönetim Sistemleri** dersi final projesi için hazırladım.

Projede **İtemsatış** mantığına benzer bir oyun pazarı (E-Pin, skin, oyun içi eşya satışı), üye çantası, karşılıklı güvenli takas ve arka planda çalışan denetim/loglama yapısını Microsoft SQL Server (T-SQL) üzerinde kurdum. Masaüstü tarafında ise sadece bir müşterinin (üyenin) görmesi gereken giriş, hızlı kayıt, ilan vitrini, satış, takas ve cüzdan ekranlarından oluşan koyu temalı bir **C# Windows Forms** uygulaması hazırladım.

## Klasör Yapısı

- **`GameEconomyDB.sql`**: Veritabanını, 8 tabloyu, indeksleri, view'ları, trigger'ları, stored procedure'leri, İtemsatış örnek verilerini (`Valorant`, `CS2`, `Metin2`, `Knight Online`, `League of Legends`) ve 8 test senaryosunu tek seferde kuran SQL dosyası.
- **`GameEconomyApp/`**: Veritabanıyla bağlantılı çalışan C# Windows Forms uygulaması (`.NET Framework 4.7.2`, harici NuGet paketi gerektirmez).
  - `GameEconomyApp.sln`: Visual Studio çözüm dosyası.
  - `GameEconomyApp/App.config`: SQL Server bağlantı cümlesi (`LOCALHOST` / `GameEconomyDB`).
  - `GameEconomyApp/Theme.cs`: Koyu tema renkleri, yuvarlatılmış panel/butonlar ve renkli tablo stilleri.
  - `GameEconomyApp/Form1.cs`: Üye giriş ve hızlı kayıt ekranı (banlı hesapları girişte otomatik engeller).
  - `GameEconomyApp/Form_Main.cs`: Müşteriye özel profil kartlı, 3 özet kartlı ve 4 ekranlı pazar uygulaması.

## Veritabanında Neler Var?

Projede birbirine `PRIMARY KEY` ve `FOREIGN KEY` ile bağlı **8 tablo** bulunuyor:

- **`Players`**: Kayıtlı üyeler, TL bakiyeleri (`gold_balance`) ve ban durumları (`is_banned`).
- **`Items`**: Oyun adı (`game_name`), kategori (`category`), ürün adı, nadirlik (`rarity`), taban fiyat (`base_price`) ve takas izni (`is_tradeable`).
- **`PlayerInventory`**: Hangi üyede hangi üründen kaç adet olduğu. `(player_id, item_id)` tekil tanımlı olduğu için aynı ürün aynı üyede iki ayrı satır olarak durmuyor.
- **`MarketListings`**: İlan başlığı (`title`), adet, birim fiyat (`unit_price`) ve ilan durumu (`ACTIVE`, `SOLD`, `CANCELLED`).
- **`Trades`** ve **`TradeItems`**: İki üye arasındaki takas isteği (`PENDING`, `COMPLETED`, `FAILED`) ve takasa koyulan ürünler.
- **`EconomyLogs`**: Tamamlanan pazar satışlarını, kesilen **%10 komisyonu** ve takas hareketlerini tutan log tablosu.
- **`AuditLogs`**: Şüpheli fiyatlı ilanları, bakiye değişikliklerini ve ban işlemlerini arka planda kaydeden denetim tablosu.

## Kullandığım SQL Yapıları (Hafta 1–12 Kapsamında)

- **Non-Clustered Index (3 farklı tabloda):**
  - `IX_MarketListings_Status` (`MarketListings`)
  - `IX_PlayerInventory_Player` (`PlayerInventory`)
  - `IX_AuditLogs_Severity` (`AuditLogs`)
- **View'lar:**
  - `v_player_net_worth`: Üyenin TL bakiyesi ile çantasındaki ürünlerin taban fiyat üzerinden toplam değerini hesaplar.
  - `v_suspicious_economy_events`: `AuditLogs` tablosundaki `HIGH` ve `SUSPICIOUS` seviyeli kayıtları listeler.
- **Trigger'lar:**
  - `trg_inventory_non_negative`: `PlayerInventory` tablosuna eksi (`< 0`) miktar yazılmaya çalışılırsa `ROLLBACK TRANSACTION` ile işlemi iptal eder.
  - `trg_market_price_anomaly`: İlan fiyatı ürünün `base_price` değerinin 5 katından fazlaysa `HIGH`, 0.1 katından azsa `SUSPICIOUS` olarak `AuditLogs` tablosuna otomatik kayıt atar.
  - `trg_players_audit`: Bir üyenin bakiyesi veya ban durumu güncellendiğinde `inserted` ve `deleted` tablolarını karşılaştırarak eski ve yeni değerleri `AuditLogs` tablosuna yazar.
- **Stored Procedure'ler & Transaction:**
  - `sp_buy_listing (@buyer_id, @listing_id, @buy_qty)`: İlanın aktifliğini, satıcının kendi ilanını almamasını, stok ve bakiye durumunu kontrol eder. Satıştan **%10 komisyon** hesaplar; bakiye yetmezse `ROLLBACK` yapar, sorun yoksa tutarları güncelleyip `COMMIT` eder ve `EconomyLogs` tablosuna yazar.
  - `sp_execute_trade (@trade_id)`: İki üye arasındaki takasta her iki tarafın da stoğunu kontrol eder. Taraflardan birinde ürün eksikse işlemi `ROLLBACK` ile geri alır ve takası `FAILED` yapar; her şey tamamsa ürünleri karşılıklı aktarır ve `COMPLETED` olarak kaydeder.

## Masaüstü Uygulaması (Müşteri Deneyimi)

Uygulama tamamen son kullanıcıya (müşteriye) göre tasarlandı; arka plandaki yönetim ve denetim logları kullanıcı ekranına yansıtılmaz, yalnızca veritabanında sessizce tutulur.

- **Giriş & Hızlı Kayıt (`Form1`)**: Kayıtlı hesaplardan biri seçilerek giriş yapılır (askıya alınmış/banlı hesapların girişi engellenir) veya başlangıç bakiyesiyle anında yeni üye oluşturulur.
- **Sol Profil & Üst Özet Kartları**: Giriş yapan üyenin adı, güncel cüzdan bakiyesi (`₺`), çantasındaki toplam ürün adedi ve yayındaki aktif ilan sayısı canlı gösterilir.
- **4 Müşteri Ekranı (`Form_Main`)**:
  1. **İlan Vitrini**: Yalnızca `ACTIVE` ilanları oyun filtresi ve arama çubuğuyla listeler; adet seçip **`sp_buy_listing`** ile güvenli satın alma yapar.
  2. **İlanlarım & Satış**: Yeni satış ilanı yayınlama ve yalnızca kendi yayındaki ilanlarını iptal etme (`CANCELLED`).
  3. **Güvenli Takas**: Kendi teklifini ve karşı taraftan istediğiniz ürünü seçip **`sp_execute_trade`** ile takas yapma (kendi takas geçmişini listeler).
  4. **Çantam & Cüzdanım**: Hızlı tutarlarla (`+250 ₺`, `+500 ₺`, `+1.000 ₺`) bakiye yükleme, `v_player_net_worth` üzerinden hesap değer özeti, çantadaki ürünler ve kişisel işlem geçmişi.

## Nasıl Çalıştırılır?

### 1. Veritabanını Kurma
1. Bilgisayarınızda **SQL Server** ve **SQL Server Management Studio (SSMS)** kurulu olmalıdır.
2. SSMS'i açıp sunucunuza bağlanın.
3. `File -> Open -> File...` üzerinden [`GameEconomyDB.sql`](./GameEconomyDB.sql) dosyasını açıp **Execute (F5)** tuşuna basın.

> **Not:** SQL dosyasının sonundaki Test 6 bilerek envantere `-10` yazmayı dener. Bu sırada `trg_inventory_non_negative` trigger'ı işlemi `ROLLBACK` ettiği için **Messages** sekmesinde kırmızı hata mesajı (`Msg 3609`) görünmesi normaldir. Hemen ardından gelen `SELECT` sorgusunda miktarın değişmediğini görebilirsiniz.

### 2. Masaüstü Uygulamasını Çalıştırma
1. [`GameEconomyApp/GameEconomyApp.sln`](./GameEconomyApp/GameEconomyApp.sln) dosyasını Visual Studio ile açın.
2. Gerekirse `GameEconomyApp/App.config` içindeki `Data Source=LOCALHOST;` kısmını kendi SQL Server adınıza göre (ör. `.\SQLEXPRESS`) düzenleyin.
3. **Start (F5)** tuşuna basıp hesabınızı seçerek **GİRİŞ YAP** butonuna tıklayın.
