/* ============================================================================
   Veri Tabanı Yönetim Sistemleri Final Projesi
   İtemsatış Tarzı Oyun Pazarı ve Güvenli Takas Otomasyonu
   Hazırlayan: Aykut

   Kullanım: SSMS üzerinde tek seferde F5 (Execute) ile çalıştırılabilir.
============================================================================ */

-- 1. VERİ TABANI OLUŞTURMA
IF DB_ID('GameEconomyDB') IS NULL
    CREATE DATABASE GameEconomyDB
GO

USE GameEconomyDB
GO

-- Tekrar çalıştırıldığında hata vermemesi için eski nesneleri temizle
DROP PROCEDURE IF EXISTS sp_execute_trade
DROP PROCEDURE IF EXISTS sp_buy_listing
DROP VIEW IF EXISTS v_suspicious_economy_events
DROP VIEW IF EXISTS v_player_net_worth
DROP TABLE IF EXISTS AuditLogs
DROP TABLE IF EXISTS EconomyLogs
DROP TABLE IF EXISTS TradeItems
DROP TABLE IF EXISTS Trades
DROP TABLE IF EXISTS MarketListings
DROP TABLE IF EXISTS PlayerInventory
DROP TABLE IF EXISTS Items
DROP TABLE IF EXISTS Players
GO

-- 2. TABLOLAR (3NF İLİŞKİSEL ŞEMA)

-- 2.1 Üyeler / Mağazalar
CREATE TABLE Players
(
    player_id    INT IDENTITY(1,1) PRIMARY KEY,
    username     NVARCHAR(50) NOT NULL UNIQUE,
    gold_balance DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    is_banned    BIT NOT NULL DEFAULT 0,
    created_at   DATETIME2 DEFAULT SYSDATETIME()
)
GO

-- 2.2 Oyun Ürünleri / Eşyalar / E-Pinler
CREATE TABLE Items
(
    item_id      INT IDENTITY(1,1) PRIMARY KEY,
    game_name    NVARCHAR(40) NOT NULL,
    category     NVARCHAR(30) NOT NULL,
    name         NVARCHAR(100) NOT NULL UNIQUE,
    rarity       NVARCHAR(20) NOT NULL,
    base_price   DECIMAL(10,2) NOT NULL,
    is_tradeable BIT NOT NULL DEFAULT 1
)
GO

-- 2.3 Üye Envanteri (player_id + item_id birlikte tekil)
CREATE TABLE PlayerInventory
(
    inventory_id INT IDENTITY(1,1) PRIMARY KEY,
    player_id    INT NOT NULL,
    item_id      INT NOT NULL,
    quantity     INT NOT NULL,
    updated_at   DATETIME2 DEFAULT SYSDATETIME(),
    FOREIGN KEY (player_id) REFERENCES Players(player_id),
    FOREIGN KEY (item_id)   REFERENCES Items(item_id),
    UNIQUE (player_id, item_id)
)
GO

-- 2.4 Pazar İlanları (status: ACTIVE / SOLD / CANCELLED)
CREATE TABLE MarketListings
(
    listing_id INT IDENTITY(1,1) PRIMARY KEY,
    seller_id  INT NOT NULL,
    item_id    INT NOT NULL,
    title      NVARCHAR(120) NOT NULL,
    quantity   INT NOT NULL,
    unit_price DECIMAL(10,2) NOT NULL,
    status     NVARCHAR(20) NOT NULL DEFAULT N'ACTIVE',
    created_at DATETIME2 DEFAULT SYSDATETIME(),
    FOREIGN KEY (seller_id) REFERENCES Players(player_id),
    FOREIGN KEY (item_id)   REFERENCES Items(item_id)
)
GO

-- 2.5 Takas Başlığı (status: PENDING / COMPLETED / FAILED)
CREATE TABLE Trades
(
    trade_id    INT IDENTITY(1,1) PRIMARY KEY,
    sender_id   INT NOT NULL,
    receiver_id INT NOT NULL,
    status      NVARCHAR(20) NOT NULL DEFAULT N'PENDING',
    created_at  DATETIME2 DEFAULT SYSDATETIME(),
    FOREIGN KEY (sender_id)   REFERENCES Players(player_id),
    FOREIGN KEY (receiver_id) REFERENCES Players(player_id)
)
GO

-- 2.6 Takas Eşyaları
CREATE TABLE TradeItems
(
    trade_item_id INT IDENTITY(1,1) PRIMARY KEY,
    trade_id      INT NOT NULL,
    player_id     INT NOT NULL,
    item_id       INT NOT NULL,
    quantity      INT NOT NULL,
    FOREIGN KEY (trade_id)  REFERENCES Trades(trade_id),
    FOREIGN KEY (player_id) REFERENCES Players(player_id),
    FOREIGN KEY (item_id)   REFERENCES Items(item_id)
)
GO

-- 2.7 Ekonomi Logları
CREATE TABLE EconomyLogs
(
    log_id     INT IDENTITY(1,1) PRIMARY KEY,
    event_type NVARCHAR(40) NOT NULL,
    actor_id   INT NULL,
    target_id  INT NULL,
    item_id    INT NULL,
    quantity   INT NULL,
    amount     DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    fee_amount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    note       NVARCHAR(250) NULL,
    created_at DATETIME2 DEFAULT SYSDATETIME(),
    FOREIGN KEY (actor_id)  REFERENCES Players(player_id),
    FOREIGN KEY (target_id) REFERENCES Players(player_id),
    FOREIGN KEY (item_id)   REFERENCES Items(item_id)
)
GO

-- 2.8 Güvenlik ve Denetim Logları
CREATE TABLE AuditLogs
(
    audit_id    INT IDENTITY(1,1) PRIMARY KEY,
    table_name  NVARCHAR(50) NOT NULL,
    action_type NVARCHAR(30) NOT NULL,
    record_id   INT NOT NULL,
    old_data    NVARCHAR(250) NULL,
    new_data    NVARCHAR(250) NULL,
    severity    NVARCHAR(20) NOT NULL,
    created_at  DATETIME2 DEFAULT SYSDATETIME()
)
GO

-- 3. NON-CLUSTERED INDEX'LER (3 farklı tabloda)
CREATE NONCLUSTERED INDEX IX_MarketListings_Status
ON MarketListings(status)
INCLUDE (item_id, unit_price, title)
GO

CREATE NONCLUSTERED INDEX IX_PlayerInventory_Player
ON PlayerInventory(player_id)
INCLUDE (item_id, quantity)
GO

CREATE NONCLUSTERED INDEX IX_AuditLogs_Severity
ON AuditLogs(severity)
INCLUDE (table_name, action_type, record_id)
GO

-- 4. VIEW'LAR

-- 4.1 Üyelerin TL bakiyesi + envanter tahmini toplam serveti
CREATE VIEW v_player_net_worth
AS
SELECT
    p.player_id    AS [ÜYE ID],
    p.username     AS [MAĞAZA / ÜYE],
    p.gold_balance AS [BAKİYE (TL)],
    SUM(pi.quantity * it.base_price) AS [ENVANTER DEĞERİ (TL)],
    p.gold_balance + SUM(pi.quantity * it.base_price) AS [TOPLAM SERVET (TL)]
FROM Players AS p
INNER JOIN PlayerInventory AS pi ON p.player_id = pi.player_id
INNER JOIN Items           AS it ON pi.item_id  = it.item_id
GROUP BY p.player_id, p.username, p.gold_balance
GO

-- 4.2 Şüpheli / yüksek riskli ekonomi olayları
CREATE VIEW v_suspicious_economy_events
AS
SELECT
    audit_id    AS [KAYIT ID],
    table_name  AS [TABLO],
    action_type AS [İŞLEM TİPİ],
    record_id   AS [KAYIT NO],
    old_data    AS [ESKİ DEĞER],
    new_data    AS [YENİ DEĞER],
    severity    AS [RİSK SEVİYESİ],
    created_at  AS [TARİH]
FROM AuditLogs
WHERE severity = N'HIGH' OR severity = N'SUSPICIOUS'
GO

-- 5. TRIGGER'LAR

-- 5.1 Envantere negatif miktar girişini engelleyen trigger
CREATE TRIGGER trg_inventory_non_negative
ON PlayerInventory
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT * FROM inserted WHERE quantity < 0)
    BEGIN
        PRINT N'HATA: Envanter miktarı (quantity) negatif olamaz! İşlem geri alındı.'
        ROLLBACK TRANSACTION
    END
END
GO

-- 5.2 İlan fiyatı taban fiyatın 5 katından büyükse HIGH, 0.1 katından küçükse SUSPICIOUS loglar
CREATE TRIGGER trg_market_price_anomaly
ON MarketListings
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON

    -- Fiyat 5 katından büyükse -> HIGH
    INSERT INTO AuditLogs (table_name, action_type, record_id, new_data, severity)
    SELECT
        N'MarketListings',
        N'PRICE_ANOMALY',
        i.listing_id,
        N'unit_price=' + CAST(i.unit_price AS NVARCHAR(20)) + N' / base_price=' + CAST(it.base_price AS NVARCHAR(20)),
        N'HIGH'
    FROM inserted AS i
    INNER JOIN Items AS it ON i.item_id = it.item_id
    WHERE i.unit_price > it.base_price * 5

    -- Fiyat 0.1 katından düşükse -> SUSPICIOUS
    INSERT INTO AuditLogs (table_name, action_type, record_id, new_data, severity)
    SELECT
        N'MarketListings',
        N'PRICE_ANOMALY',
        i.listing_id,
        N'unit_price=' + CAST(i.unit_price AS NVARCHAR(20)) + N' / base_price=' + CAST(it.base_price AS NVARCHAR(20)),
        N'SUSPICIOUS'
    FROM inserted AS i
    INNER JOIN Items AS it ON i.item_id = it.item_id
    WHERE i.unit_price < it.base_price * 0.1
END
GO

-- 5.3 Üye bakiyesi veya ban durumu değiştiğinde eski/yeni değeri AuditLogs'a yazar
CREATE TRIGGER trg_players_audit
ON Players
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON

    -- Bakiye değişimi logu
    INSERT INTO AuditLogs (table_name, action_type, record_id, old_data, new_data, severity)
    SELECT
        N'Players',
        N'GOLD_CHANGE',
        i.player_id,
        N'bakiye=' + CAST(d.gold_balance AS NVARCHAR(20)),
        N'bakiye=' + CAST(i.gold_balance AS NVARCHAR(20)),
        N'LOW'
    FROM inserted AS i
    INNER JOIN deleted AS d ON i.player_id = d.player_id
    WHERE i.gold_balance <> d.gold_balance

    -- Ban durumu değişimi logu
    INSERT INTO AuditLogs (table_name, action_type, record_id, old_data, new_data, severity)
    SELECT
        N'Players',
        N'BAN_CHANGE',
        i.player_id,
        N'is_banned=' + CAST(d.is_banned AS NVARCHAR(5)),
        N'is_banned=' + CAST(i.is_banned AS NVARCHAR(5)),
        N'HIGH'
    FROM inserted AS i
    INNER JOIN deleted AS d ON i.player_id = d.player_id
    WHERE i.is_banned <> d.is_banned
END
GO

-- 6. STORED PROCEDURE'LER (Transaction / ROLLBACK)

-- 6.1 Güvenli Pazar Satın Alma (%10 Komisyon + Hata/Yetersiz Bakiye ROLLBACK)
CREATE PROCEDURE sp_buy_listing
    @buyer_id   INT,
    @listing_id INT,
    @buy_qty    INT
AS
BEGIN
    SET NOCOUNT ON

    IF @buy_qty <= 0
    BEGIN
        PRINT N'HATA: Satın alma miktarı 0''dan büyük olmalıdır.'
        RETURN
    END

    DECLARE @seller_id    INT
    DECLARE @item_id      INT
    DECLARE @listing_qty  INT
    DECLARE @unit_price   DECIMAL(10,2)
    DECLARE @status       NVARCHAR(20)
    DECLARE @is_tradeable BIT
    DECLARE @buyer_gold   DECIMAL(10,2)
    DECLARE @buyer_ban    BIT
    DECLARE @seller_ban   BIT

    SELECT
        @seller_id    = ml.seller_id,
        @item_id      = ml.item_id,
        @listing_qty  = ml.quantity,
        @unit_price   = ml.unit_price,
        @status       = ml.status,
        @is_tradeable = it.is_tradeable
    FROM MarketListings AS ml
    INNER JOIN Items AS it ON ml.item_id = it.item_id
    WHERE ml.listing_id = @listing_id

    IF @seller_id IS NULL
    BEGIN
        PRINT N'HATA: İlan bulunamadı.'
        RETURN
    END

    IF @status <> N'ACTIVE'
    BEGIN
        PRINT N'HATA: İlan ACTIVE değil.'
        RETURN
    END

    IF @is_tradeable = 0
    BEGIN
        PRINT N'HATA: Bu ürün satışa/takasa kapalı.'
        RETURN
    END

    IF @seller_id = @buyer_id
    BEGIN
        PRINT N'HATA: Satıcı kendi ilanını satın alamaz.'
        RETURN
    END

    IF @buy_qty > @listing_qty
    BEGIN
        PRINT N'HATA: İlanda yeterli stok yok.'
        RETURN
    END

    SELECT @buyer_gold = gold_balance, @buyer_ban = is_banned FROM Players WHERE player_id = @buyer_id
    SELECT @seller_ban = is_banned FROM Players WHERE player_id = @seller_id

    IF @buyer_gold IS NULL OR @buyer_ban = 1 OR @seller_ban = 1
    BEGIN
        PRINT N'HATA: Üye bulunamadı veya hesap banlı.'
        RETURN
    END

    -- %10 İtemsatış komisyonu hesabı
    DECLARE @toplam_tutar DECIMAL(10,2)
    DECLARE @komisyon     DECIMAL(10,2)
    DECLARE @satici_net   DECIMAL(10,2)

    SET @toplam_tutar = @buy_qty * @unit_price
    SET @komisyon     = @toplam_tutar * 0.10
    SET @satici_net   = @toplam_tutar - @komisyon

    BEGIN TRANSACTION

    -- Alıcıdan tutarı düşmeden önce bakiye kontrolü, yetmezse ROLLBACK
    IF @buyer_gold < @toplam_tutar
    BEGIN
        ROLLBACK TRANSACTION
        PRINT N'HATA: Yetersiz bakiye! İşlem ROLLBACK ile geri alındı.'
        RETURN
    END

    UPDATE Players
    SET gold_balance = gold_balance - @toplam_tutar
    WHERE player_id = @buyer_id

    UPDATE Players
    SET gold_balance = gold_balance + @satici_net
    WHERE player_id = @seller_id

    -- İlan stoğunu güncelle (0 kalırsa SOLD yap)
    IF @listing_qty - @buy_qty = 0
        UPDATE MarketListings SET quantity = 0, status = N'SOLD' WHERE listing_id = @listing_id
    ELSE
        UPDATE MarketListings SET quantity = quantity - @buy_qty WHERE listing_id = @listing_id

    -- Alıcının envanterine ürünü ekle
    IF EXISTS (SELECT * FROM PlayerInventory WHERE player_id = @buyer_id AND item_id = @item_id)
        UPDATE PlayerInventory
        SET quantity = quantity + @buy_qty, updated_at = SYSDATETIME()
        WHERE player_id = @buyer_id AND item_id = @item_id
    ELSE
        INSERT INTO PlayerInventory (player_id, item_id, quantity)
        VALUES (@buyer_id, @item_id, @buy_qty)

    -- Ekonomi loguna kaydet
    INSERT INTO EconomyLogs (event_type, actor_id, target_id, item_id, quantity, amount, fee_amount, note)
    VALUES (N'MARKET_BUY', @buyer_id, @seller_id, @item_id, @buy_qty, @toplam_tutar, @komisyon, N'İlan satın alımı (%10 komisyon)')

    COMMIT TRANSACTION
    PRINT N'Satın alma işlemi başarıyla tamamlandı (COMMIT).'
END
GO

-- 6.2 Karşılıklı Atomik Eşya Takası (Stok eksikse ROLLBACK + FAILED)
CREATE PROCEDURE sp_execute_trade
    @trade_id INT
AS
BEGIN
    SET NOCOUNT ON

    DECLARE @sender_id    INT
    DECLARE @receiver_id  INT
    DECLARE @trade_status NVARCHAR(20)

    SELECT
        @sender_id    = sender_id,
        @receiver_id  = receiver_id,
        @trade_status = status
    FROM Trades
    WHERE trade_id = @trade_id

    IF @sender_id IS NULL
    BEGIN
        PRINT N'HATA: Takas kaydı bulunamadı.'
        RETURN
    END

    IF @trade_status <> N'PENDING'
    BEGIN
        PRINT N'HATA: Sadece PENDING durumundaki takaslar yapılabilir.'
        RETURN
    END

    IF EXISTS (SELECT * FROM Players WHERE player_id IN (@sender_id, @receiver_id) AND is_banned = 1)
    BEGIN
        PRINT N'HATA: Banlı üye takas yapamaz.'
        RETURN
    END

    IF EXISTS (
        SELECT * FROM TradeItems AS ti
        INNER JOIN Items AS it ON ti.item_id = it.item_id
        WHERE ti.trade_id = @trade_id AND it.is_tradeable = 0
    )
    BEGIN
        PRINT N'HATA: Takasa kapalı ürün bulunuyor.'
        RETURN
    END

    BEGIN TRANSACTION

    -- İki taraftan birinde yeterli stok yoksa ROLLBACK yap ve takası FAILED işaretle
    IF EXISTS (
        SELECT * FROM TradeItems AS ti
        WHERE ti.trade_id = @trade_id
          AND NOT EXISTS (
              SELECT * FROM PlayerInventory AS pi
              WHERE pi.player_id = ti.player_id
                AND pi.item_id   = ti.item_id
                AND pi.quantity >= ti.quantity
          )
    )
    BEGIN
        ROLLBACK TRANSACTION
        UPDATE Trades SET status = N'FAILED' WHERE trade_id = @trade_id
        PRINT N'HATA: Taraflardan birinde yeterli stok yok! Takas ROLLBACK ile geri alındı.'
        RETURN
    END

    -- 1) Eşyaları veren taraflardan düş
    UPDATE pi
    SET pi.quantity = pi.quantity - ti.quantity, pi.updated_at = SYSDATETIME()
    FROM PlayerInventory AS pi
    INNER JOIN TradeItems AS ti
        ON pi.player_id = ti.player_id AND pi.item_id = ti.item_id
    WHERE ti.trade_id = @trade_id

    -- 2) Gönderenin (sender) verdiği eşyaları alıcıya (receiver) ekle
    UPDATE pi
    SET pi.quantity = pi.quantity + ti.quantity, pi.updated_at = SYSDATETIME()
    FROM PlayerInventory AS pi
    INNER JOIN TradeItems AS ti ON pi.item_id = ti.item_id
    WHERE ti.trade_id = @trade_id AND ti.player_id = @sender_id AND pi.player_id = @receiver_id

    INSERT INTO PlayerInventory (player_id, item_id, quantity)
    SELECT @receiver_id, ti.item_id, ti.quantity
    FROM TradeItems AS ti
    WHERE ti.trade_id = @trade_id AND ti.player_id = @sender_id
      AND NOT EXISTS (
          SELECT * FROM PlayerInventory AS pi
          WHERE pi.player_id = @receiver_id AND pi.item_id = ti.item_id
      )

    -- 3) Alıcının (receiver) verdiği eşyaları gönderene (sender) ekle
    UPDATE pi
    SET pi.quantity = pi.quantity + ti.quantity, pi.updated_at = SYSDATETIME()
    FROM PlayerInventory AS pi
    INNER JOIN TradeItems AS ti ON pi.item_id = ti.item_id
    WHERE ti.trade_id = @trade_id AND ti.player_id = @receiver_id AND pi.player_id = @sender_id

    INSERT INTO PlayerInventory (player_id, item_id, quantity)
    SELECT @sender_id, ti.item_id, ti.quantity
    FROM TradeItems AS ti
    WHERE ti.trade_id = @trade_id AND ti.player_id = @receiver_id
      AND NOT EXISTS (
          SELECT * FROM PlayerInventory AS pi
          WHERE pi.player_id = @sender_id AND pi.item_id = ti.item_id
      )

    -- 4) Takas durumunu COMPLETED yap ve EconomyLogs'a yaz
    UPDATE Trades SET status = N'COMPLETED' WHERE trade_id = @trade_id

    INSERT INTO EconomyLogs (event_type, actor_id, target_id, item_id, quantity, amount, fee_amount, note)
    SELECT N'TRADE_COMPLETE', ti.player_id, @receiver_id, ti.item_id, ti.quantity, 0.00, 0.00, N'Takas tamamlandı'
    FROM TradeItems AS ti
    WHERE ti.trade_id = @trade_id AND ti.player_id = @sender_id

    INSERT INTO EconomyLogs (event_type, actor_id, target_id, item_id, quantity, amount, fee_amount, note)
    SELECT N'TRADE_COMPLETE', ti.player_id, @sender_id, ti.item_id, ti.quantity, 0.00, 0.00, N'Takas tamamlandı'
    FROM TradeItems AS ti
    WHERE ti.trade_id = @trade_id AND ti.player_id = @receiver_id

    COMMIT TRANSACTION
    PRINT N'Takas başarıyla tamamlandı (COMMIT).'
END
GO

-- 7. ÖRNEK VERİLER (İtemsatış Senaryosu)
INSERT INTO Players (username, gold_balance, is_banned) VALUES (N'AykutStore',     5000.00, 0)  -- id = 1
INSERT INTO Players (username, gold_balance, is_banned) VALUES (N'ProValorantTR',  2500.00, 0)  -- id = 2
INSERT INTO Players (username, gold_balance, is_banned) VALUES (N'CS2SkinPazari',  20000.00, 0) -- id = 3
INSERT INTO Players (username, gold_balance, is_banned) VALUES (N'YeniOyuncu',     50.00, 0)    -- id = 4

INSERT INTO Items (game_name, category, name, rarity, base_price, is_tradeable)
VALUES (N'Valorant',          N'E-Pin', N'1450 Valorant VP',         N'COMMON',    400.00,  1) -- id = 1
INSERT INTO Items (game_name, category, name, rarity, base_price, is_tradeable)
VALUES (N'CS2',               N'Skin',  N'Karambit Doppler',         N'LEGENDARY', 1500.00, 1) -- id = 2
INSERT INTO Items (game_name, category, name, rarity, base_price, is_tradeable)
VALUES (N'Metin2',            N'İtem',  N'Dolunay Kılıcı +9',        N'EPIC',      850.00,  1) -- id = 3
INSERT INTO Items (game_name, category, name, rarity, base_price, is_tradeable)
VALUES (N'Knight Online',     N'İtem',  N'Raptor +8',                N'EPIC',      1200.00, 1) -- id = 4
INSERT INTO Items (game_name, category, name, rarity, base_price, is_tradeable)
VALUES (N'League of Legends', N'E-Pin', N'1780 LoL RP',              N'RARE',      350.00,  1) -- id = 5
INSERT INTO Items (game_name, category, name, rarity, base_price, is_tradeable)
VALUES (N'Valorant',          N'Özel',  N'Turnuva Şampiyon Rozeti',  N'LEGENDARY', 500.00,  0) -- id = 6

INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (1, 1, 5)  -- AykutStore:    5x 1450 Valorant VP
INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (1, 5, 2)  -- AykutStore:    2x 1780 LoL RP
INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (2, 3, 1)  -- ProValorantTR: 1x Dolunay Kılıcı +9
INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (2, 1, 3)  -- ProValorantTR: 3x 1450 Valorant VP
INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (3, 2, 2)  -- CS2SkinPazari: 2x Karambit Doppler
INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (3, 4, 2)  -- CS2SkinPazari: 2x Raptor +8
INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (4, 5, 1)  -- YeniOyuncu:    1x 1780 LoL RP

-- Başlangıç aktif ilanları
INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status)
VALUES (3, 2, N'CS2 Factory New Karambit Doppler Anında Teslim', 2, 1500.00, N'ACTIVE') -- listing_id = 1
INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status)
VALUES (2, 1, N'Valorant 1450 VP TR Kod Hızlı Teslimat', 4, 410.00, N'ACTIVE')          -- listing_id = 2
INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status)
VALUES (3, 4, N'Knight Online Felis +8 Raptor Temiz', 2, 1250.00, N'ACTIVE')            -- listing_id = 3
GO

-- 8. TEST SENARYOLARI

-- TEST 1: Başarılı pazar alımı (%10 komisyon = 150, satıcıya net 1350 TL)
EXEC sp_buy_listing 1, 1, 1
SELECT player_id, username, gold_balance FROM Players WHERE player_id IN (1, 3)
SELECT listing_id, title, quantity, status FROM MarketListings WHERE listing_id = 1
SELECT * FROM EconomyLogs
GO

-- TEST 2: Yetersiz bakiye (YeniOyuncu 50 TL ile 1500 TL ilanı alamaz -> ROLLBACK)
EXEC sp_buy_listing 4, 1, 1
SELECT player_id, username, gold_balance FROM Players WHERE player_id IN (3, 4)
SELECT listing_id, quantity, status FROM MarketListings WHERE listing_id = 1
GO

-- TEST 3: Satıcı kendi ilanını alamaz
EXEC sp_buy_listing 3, 1, 1
GO

-- TEST 4: Başarılı karşılıklı takas (AykutStore 2x Valorant VP <-> ProValorantTR 1x Dolunay Kılıcı +9)
INSERT INTO Trades (sender_id, receiver_id, status) VALUES (1, 2, N'PENDING') -- trade_id = 1
INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (1, 1, 1, 2)
INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (1, 2, 3, 1)

EXEC sp_execute_trade 1
SELECT * FROM Trades WHERE trade_id = 1
SELECT p.username, it.game_name, it.name, pi.quantity
FROM PlayerInventory AS pi
INNER JOIN Players AS p  ON pi.player_id = p.player_id
INNER JOIN Items   AS it ON pi.item_id   = it.item_id
WHERE pi.player_id IN (1, 2)
GO

-- TEST 5: Eksik stoklu takas -> ROLLBACK + FAILED
INSERT INTO Trades (sender_id, receiver_id, status) VALUES (1, 2, N'PENDING') -- trade_id = 2
INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (2, 1, 1, 1) -- Stoğu var (3 adet)
INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (2, 2, 3, 5) -- Stoğu yok (0 adet)

EXEC sp_execute_trade 2
SELECT * FROM Trades WHERE trade_id = 2
SELECT player_id, item_id, quantity FROM PlayerInventory WHERE player_id = 1 AND item_id = 1
GO

-- TEST 6: Negatif envanter trigger testi (trg_inventory_non_negative ROLLBACK yapar)
UPDATE PlayerInventory SET quantity = -10 WHERE player_id = 1 AND item_id = 1
GO
SELECT player_id, item_id, quantity FROM PlayerInventory WHERE player_id = 1 AND item_id = 1
GO

-- TEST 7: Fiyat anomalisi (8x -> HIGH, 0.05x -> SUSPICIOUS) ve ban audit testi
INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status)
VALUES (1, 1, N'Aşırı Pahalı Şüpheli VP İlanı', 1, 3200.00, N'ACTIVE')
INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status)
VALUES (1, 2, N'Çok Ucuz Şüpheli Karambit İlanı', 1, 75.00, N'ACTIVE')
UPDATE Players SET is_banned = 1 WHERE player_id = 4
SELECT * FROM AuditLogs
GO

-- TEST 8: View sorguları
SELECT * FROM v_player_net_worth
SELECT * FROM v_suspicious_economy_events
GO
