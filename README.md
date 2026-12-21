# GameEconomyDB - Oyun İçi Ekonomi ve Takas Veritabanı

Merhaba, ben **Aykut**. Bu projeyi **Veri Tabanı Yönetim Sistemleri** dersi final projesi için hazırladım.

Projede basit bir çevrimiçi oyunun pazar yeri (market), oyuncu çantası (envanter), karşılıklı eşya takası ve loglama altyapısını Microsoft SQL Server (T-SQL) üzerinde kurdum. Amacım hem verileri düzenli (3NF) tutmak hem de oyun ekonomisinde sık karşılaşılan **stokların eksiye düşmesi, eşya kopyalanması (dupe) ve saçma fiyatlı ilanlarla para aktarımı** gibi sorunları doğrudan veritabanı tarafında yakalamaktı.

## Veritabanında Neler Var?

Projede birbirine `PRIMARY KEY` ve `FOREIGN KEY` ile bağlı **8 tablo** bulunuyor:

- **`Players`**: Oyuncular, altın bakiyeleri (`gold_balance`) ve ban durumları (`is_banned`).
- **`Items`**: Oyundaki eşyalar, nadirlik seviyesi (`rarity`), taban fiyat (`base_price`) ve takasa açık olup olmadığı (`is_tradeable`).
- **`PlayerInventory`**: Hangi oyuncuda hangi eşyadan kaç adet olduğu. `(player_id, item_id)` tekil tanımlı olduğu için aynı eşya aynı oyuncuda iki ayrı satır olarak durmuyor.
- **`MarketListings`**: Pazara koyulan satış ilanları (`ACTIVE`, `SOLD`, `CANCELLED`).
- **`Trades`** ve **`TradeItems`**: İki oyuncu arasındaki takas isteği (`PENDING`, `COMPLETED`, `FAILED`) ve takasa koyulan eşyalar.
- **`EconomyLogs`**: Tamamlanan pazar satışlarını, kesilen komisyonu ve takas hareketlerini tutan log tablosu.
- **`AuditLogs`**: Şüpheli fiyatlı ilanları, bakiye değişikliklerini ve ban işlemlerini kaydeden denetim tablosu.

## Kullandığım Yapılar

Ders boyunca işlediğimiz konuları projeye şu şekilde dağıttım:

- **Non-Clustered Index (3 farklı tabloda):**
  - `IX_MarketListings_Status` (`MarketListings`)
  - `IX_PlayerInventory_Player` (`PlayerInventory`)
  - `IX_AuditLogs_Severity` (`AuditLogs`)
- **View'lar:**
  - `v_player_net_worth`: Oyuncunun elindeki altın ile envanterindeki eşyaların taban fiyat üzerinden toplam değerini hesaplar.
  - `v_suspicious_economy_events`: `AuditLogs` tablosundaki `HIGH` ve `SUSPICIOUS` seviyeli kayıtları listeler.
- **Trigger'lar:**
  - `trg_inventory_non_negative`: `PlayerInventory` tablosuna eksi (`< 0`) miktar yazılmaya çalışılırsa `ROLLBACK TRANSACTION` ile işlemi iptal eder.
  - `trg_market_price_anomaly`: İlan fiyatı eşyanın `base_price` değerinin 5 katından fazlaysa `HIGH`, 0.1 katından azsa `SUSPICIOUS` olarak `AuditLogs` tablosuna kayıt atar.
  - `trg_players_audit`: Bir oyuncunun altını veya ban durumu güncellendiğinde `inserted` ve `deleted` tablolarını karşılaştırarak eski ve yeni değerleri `AuditLogs` tablosuna yazar.
- **Stored Procedure'ler & Transaction:**
  - `sp_buy_listing (@buyer_id, @listing_id, @buy_qty)`: İlanın aktifliğini, satıcının kendi ilanını almamasını, stok ve bakiye durumunu kontrol eder. Satıştan **%10 komisyon** hesaplar; bakiye yetmezse `ROLLBACK` yapar, sorun yoksa tutarları güncelleyip `COMMIT` eder ve `EconomyLogs` tablosuna yazar.
  - `sp_execute_trade (@trade_id)`: İki oyuncu arasındaki takasta her iki tarafın da stoğunu kontrol eder. Taraflardan birinde eşya eksikse işlemi `ROLLBACK` ile geri alır ve takası `FAILED` yapar; her şey tamamsa eşyaları karşılıklı aktarır ve `COMPLETED` olarak kaydeder.

## Nasıl Çalıştırılır?

Projenin tamamı tek dosya halindedir: [`GameEconomyDB.sql`](./GameEconomyDB.sql)

1. Bilgisayarınızda **SQL Server** ve **SQL Server Management Studio (SSMS)** kurulu olmalıdır.
2. SSMS'i açıp sunucunuza bağlanın.
3. `File -> Open -> File...` üzerinden `GameEconomyDB.sql` dosyasını açın.
4. **Execute (F5)** tuşuna basın.

Dosya çalıştığında veritabanını (`GameEconomyDB`), tabloları, indeksleri, view'ları, trigger'ları, stored procedure'leri, örnek verileri ve en alttaki **8 test senaryosunu** sırayla çalıştırır.

> **Not:** Test 6 bilerek envantere `-10` yazmayı dener. Bu sırada `trg_inventory_non_negative` trigger'ı devreye girip işlemi `ROLLBACK` ettiği için **Messages** sekmesinde kırmızı hata mesajı (`Msg 3609`) görünmesi normaldir. Hemen ardından gelen `SELECT` sorgusunda miktarın değişmediğini görebilirsiniz.

## Test Senaryoları

Dosyanın sonunda otomatik çalışan 8 test bulunur:
1. Başarılı pazar alımı (`DragonSlayer`, 1000 altına zırh alır; %10 komisyon = 100, satıcıya net 900 geçer).
2. Yetersiz bakiye testi (`BrokeNoob` 50 altın ile 1000 altınlık ilanı alamaz, `ROLLBACK` çalışır).
3. Satıcının kendi ilanını almasının engellenmesi.
4. İki oyuncu arasında başarılı eşya takası (`sp_execute_trade`).
5. Taraflardan birinde stok eksik olduğunda takasın `ROLLBACK` edilmesi ve `FAILED` olması.
6. Negatif envanter girişinin trigger tarafından engellenmesi.
7. Anormal fiyatlı ilanlar (`8x` ve `0.05x`) ile ban değişiminin `AuditLogs` tablosuna düşmesi.
8. `v_player_net_worth` ve `v_suspicious_economy_events` view çıktılarının görüntülenmesi.
