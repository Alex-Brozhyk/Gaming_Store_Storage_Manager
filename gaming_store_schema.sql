-- ============================================================
-- БАЗА ДАНИХ: ОБЛІК СКЛАДУ МАГАЗИНУ ТОВАРІВ ДЛЯ ГЕЙМЕРІВ
-- ============================================================

-- Створення БД
CREATE DATABASE IF NOT EXISTS gaming_store 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;

USE gaming_store;

-- ============================================================
-- ДОВІДКОВІ ТАБЛИЦІ (Reference Tables)
-- ============================================================

-- Виробники
CREATE TABLE manufacturers (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    country VARCHAR(50),
    website VARCHAR(255),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Категорії товарів
CREATE TABLE categories (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    description TEXT,
    parent_category_id INT NULL,
    FOREIGN KEY (parent_category_id) REFERENCES categories(id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- ============================================================
-- ОСНОВНІ ТАБЛИЦІ
-- ============================================================

-- Товари (базова таблиця)
CREATE TABLE products (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(200) NOT NULL,
    original_price DECIMAL(10,2) NOT NULL,
    discount_percent DECIMAL(5,2) DEFAULT 0.00,
    final_price DECIMAL(10,2) NOT NULL,
    stock_quantity INT DEFAULT 0,
    is_active BOOLEAN DEFAULT TRUE,
    warranty_months INT DEFAULT 12,
    product_type VARCHAR(50) NOT NULL, -- 'desktop', 'notebook', 'console_bundle', 'controller', etc.
    category_id INT NOT NULL,
    manufacturer_id INT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (category_id) REFERENCES categories(id),
    FOREIGN KEY (manufacturer_id) REFERENCES manufacturers(id) ON DELETE SET NULL,
    INDEX idx_product_type (product_type),
    INDEX idx_is_active (is_active)
) ENGINE=InnoDB;

-- ============================================================
-- ХАРАКТЕРИСТИКИ КОМП'ЮТЕРІВ
-- ============================================================

-- Загальні характеристики заліза
CREATE TABLE hardware_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    cpu VARCHAR(100) NOT NULL,
    ram_gb INT NOT NULL,
    gpu VARCHAR(100),
    storage_type VARCHAR(20) NOT NULL, -- 'SSD', 'HDD', 'SSD+HDD'
    storage_size_gb INT NOT NULL,
    operating_system VARCHAR(50), -- 'Windows 11 Home', 'Ubuntu 24.04', 'No OS'
    usb_a_ports INT DEFAULT 0,
    usb_c_ports INT DEFAULT 0,
    hdmi_ports INT DEFAULT 0,
    displayport_count INT DEFAULT 0,
    ethernet_port BOOLEAN DEFAULT TRUE,
    audio_jack BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Характеристики дисплеїв (для ноутбуків, моноблоків, моніторів)
CREATE TABLE display_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    resolution VARCHAR(20) NOT NULL, -- '1920x1080', '2560x1440', '3840x2160'
    panel_type VARCHAR(20) NOT NULL, -- 'IPS', 'OLED', 'VA', 'TN'
    refresh_rate_hz INT DEFAULT 60,
    response_time_ms INT DEFAULT 5,
    size_inches DECIMAL(4,1) NOT NULL,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Характеристики вбудованих клавіатур (для ноутбуків)
CREATE TABLE built_in_keyboard_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    switch_type VARCHAR(20), -- 'mechanical', 'membrane', 'scissor'
    key_count INT NOT NULL,
    has_numpad BOOLEAN DEFAULT FALSE,
    has_rgb BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Батареї для портативних пристроїв (ноутбуки, портативні консолі)
CREATE TABLE battery_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    capacity_mah INT NOT NULL,
    battery_life_hours DECIMAL(3,1),
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- ХАРАКТЕРИСТИКИ ПЕРИФЕРІЇ
-- ============================================================

-- Мишки
CREATE TABLE mouse_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    connection_type VARCHAR(20) NOT NULL, -- 'wired', 'wireless', 'bluetooth'
    dpi_max INT NOT NULL,
    button_count INT DEFAULT 5,
    has_rgb BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Клавіатури (окремі товари)
CREATE TABLE keyboard_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    switch_type VARCHAR(20) NOT NULL, -- 'mechanical', 'membrane'
    key_count INT NOT NULL,
    has_numpad BOOLEAN DEFAULT TRUE,
    has_function_row BOOLEAN DEFAULT TRUE,
    has_rgb BOOLEAN DEFAULT FALSE,
    connection_type VARCHAR(20) NOT NULL, -- 'wired', 'wireless', 'bluetooth'
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Монітори (використовують display_specs + додаткові поля)
CREATE TABLE monitor_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    usb_hub_ports INT DEFAULT 0,
    hdmi_inputs INT DEFAULT 1,
    displayport_inputs INT DEFAULT 1,
    vesa_mount BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Навушники
CREATE TABLE headset_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    connection_type VARCHAR(20) NOT NULL, -- 'wired', 'wireless', 'bluetooth'
    noise_cancellation BOOLEAN DEFAULT FALSE,
    headset_type VARCHAR(20) NOT NULL, -- 'over-ear', 'on-ear', 'in-ear'
    has_microphone BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Мікрофони
CREATE TABLE microphone_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    connection_type VARCHAR(20) NOT NULL, -- 'USB', 'XLR', '3.5mm'
    frequency_range VARCHAR(50), -- '20Hz-20kHz'
    polar_pattern VARCHAR(30), -- 'cardioid', 'omnidirectional', 'bidirectional'
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- КОНСОЛІ ТА КОНТРОЛЕРИ
-- ============================================================

-- Консолі (стаціонарні та портативні)
CREATE TABLE console_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    console_manufacturer VARCHAR(50) NOT NULL, -- 'Sony', 'Microsoft', 'Valve', 'Nintendo'
    model VARCHAR(100) NOT NULL, -- 'PlayStation 5', 'Xbox Series X', 'Steam Deck'
    generation VARCHAR(20), -- '9th Gen', 'Portable'
    is_portable BOOLEAN DEFAULT FALSE,
    storage_size_gb INT NOT NULL,
    supports_4k BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Контролери
CREATE TABLE controller_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    controller_type VARCHAR(30) NOT NULL, -- 'gamepad', 'steering_wheel', 'vr_controller', 'arcade_stick'
    compatible_platforms VARCHAR(100) NOT NULL, -- 'PC, PS5, Xbox Series X'
    has_bluetooth BOOLEAN DEFAULT FALSE,
    has_wireless_dongle BOOLEAN DEFAULT FALSE,
    has_wired_usb BOOLEAN DEFAULT TRUE,
    usb_type VARCHAR(20), -- 'USB-C', 'Micro-USB'
    button_count INT,
    has_vibration BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Рулі (додаткові характеристики)
CREATE TABLE steering_wheel_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    rotation_degrees INT NOT NULL, -- 270, 900, 1080
    has_force_feedback BOOLEAN DEFAULT FALSE,
    pedals_included BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- VR контролери (додаткові характеристики)
CREATE TABLE vr_controller_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    vr_system VARCHAR(50) NOT NULL, -- 'Meta Quest 3', 'PSVR2', 'HTC Vive'
    has_6dof_tracking BOOLEAN DEFAULT TRUE,
    has_haptic_feedback BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Аркадні стіки
CREATE TABLE arcade_stick_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    joystick_type VARCHAR(20), -- 'ball-top', 'bat-top', 'buttonless'
    has_turbo BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- VR ГАРНІТУРИ
-- ============================================================

CREATE TABLE vr_headset_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    vr_manufacturer VARCHAR(50) NOT NULL, -- 'Meta', 'Sony', 'HTC', 'Valve'
    model VARCHAR(100) NOT NULL,
    resolution_per_eye VARCHAR(20) NOT NULL, -- '2064x2208'
    refresh_rate_hz INT NOT NULL,
    tracking_type VARCHAR(30) NOT NULL, -- 'inside-out', 'outside-in', 'lighthouse'
    is_standalone BOOLEAN DEFAULT FALSE, -- Чи працює без ПК
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- ІГРИ
-- ============================================================

CREATE TABLE game_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    platform VARCHAR(50) NOT NULL, -- 'PS5', 'Xbox Series X', 'PC', 'Nintendo Switch'
    genre VARCHAR(50) NOT NULL, -- 'Action', 'RPG', 'Shooter', 'Racing'
    publisher VARCHAR(100),
    developer VARCHAR(100),
    pegi_rating VARCHAR(10), -- '3', '7', '12', '16', '18'
    release_year INT,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- МЕБЛІ
-- ============================================================

-- Геймерські крісла
CREATE TABLE chair_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    material VARCHAR(50) NOT NULL, -- 'leather', 'fabric', 'mesh'
    max_weight_kg INT NOT NULL,
    adjustable_height BOOLEAN DEFAULT TRUE,
    has_armrests BOOLEAN DEFAULT TRUE,
    has_lumbar_support BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Геймерські столи
CREATE TABLE desk_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    material VARCHAR(50) NOT NULL, -- 'wood', 'metal', 'glass'
    width_cm INT NOT NULL,
    depth_cm INT NOT NULL,
    height_adjustable BOOLEAN DEFAULT FALSE,
    cable_management BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- АКСЕСУАРИ
-- ============================================================

-- Батарейки
CREATE TABLE battery_accessories (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    battery_type VARCHAR(10) NOT NULL, -- 'AA', 'AAA', '9V'
    capacity_mah INT,
    rechargeable BOOLEAN DEFAULT FALSE,
    pack_quantity INT DEFAULT 4, -- Кількість в упаковці
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Кабелі та зарядки
CREATE TABLE cable_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    cable_type VARCHAR(50) NOT NULL, -- 'USB-C to USB-C', 'HDMI 2.1', 'DisplayPort 1.4'
    length_meters DECIMAL(3,1) NOT NULL,
    supports_fast_charging BOOLEAN DEFAULT FALSE,
    max_power_watts INT,
    data_speed VARCHAR(30), -- 'USB 2.0', 'USB 3.2 Gen 2', 'Thunderbolt 4'
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Флешки
CREATE TABLE usb_drive_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    capacity_gb INT NOT NULL,
    read_speed_mbps INT NOT NULL,
    write_speed_mbps INT NOT NULL,
    usb_version VARCHAR(20) NOT NULL, -- 'USB 3.0', 'USB 3.1', 'USB 3.2'
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Зовнішні SSD для консолей
CREATE TABLE external_ssd_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    capacity_gb INT NOT NULL,
    interface VARCHAR(20) NOT NULL, -- 'USB 3.2', 'NVMe', 'Thunderbolt'
    read_speed_mbps INT NOT NULL,
    write_speed_mbps INT NOT NULL,
    compatible_consoles VARCHAR(100), -- 'PS5, Xbox Series X'
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- МЕРЧ
-- ============================================================

-- Футболки
CREATE TABLE tshirt_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    size VARCHAR(10) NOT NULL, -- 'S', 'M', 'L', 'XL', 'XXL'
    franchise VARCHAR(100), -- 'Super Mario', 'The Legend of Zelda', 'Halo'
    material VARCHAR(50) NOT NULL, -- 'cotton', 'polyester', 'cotton-blend'
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Чашки
CREATE TABLE mug_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    volume_ml INT NOT NULL,
    material VARCHAR(30) NOT NULL, -- 'ceramic', 'glass', 'stainless-steel'
    franchise VARCHAR(100),
    dishwasher_safe BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Фігурки
CREATE TABLE figurine_specs (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL UNIQUE,
    franchise VARCHAR(100) NOT NULL,
    character_name VARCHAR(100),
    material VARCHAR(30) NOT NULL, -- 'plastic', 'resin', 'vinyl'
    height_cm DECIMAL(5,1) NOT NULL,
    articulated BOOLEAN DEFAULT FALSE, -- Рухомі частини
    FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- БАНДЛИ (Комплекти)
-- ============================================================

-- Склад бандлів (консоль + контролери + ігри)
CREATE TABLE bundle_items (
    id INT PRIMARY KEY AUTO_INCREMENT,
    bundle_id INT NOT NULL,
    item_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,
    FOREIGN KEY (bundle_id) REFERENCES products(id) ON DELETE CASCADE,
    FOREIGN KEY (item_id) REFERENCES products(id) ON DELETE CASCADE,
    UNIQUE KEY unique_bundle_item (bundle_id, item_id)
) ENGINE=InnoDB;

-- ============================================================
-- КЛІЄНТИ ТА ЗАМОВЛЕННЯ
-- ============================================================

-- Клієнти
CREATE TABLE customers (
    id INT PRIMARY KEY AUTO_INCREMENT,
    name VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE,
    phone VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Замовлення
CREATE TABLE orders (
    id INT PRIMARY KEY AUTO_INCREMENT,
    customer_id INT NOT NULL,
    order_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    status VARCHAR(20) NOT NULL DEFAULT 'pending', -- 'pending', 'confirmed', 'completed', 'cancelled', 'returned'
    total_price DECIMAL(10,2) NOT NULL,
    notes TEXT,
    FOREIGN KEY (customer_id) REFERENCES customers(id),
    INDEX idx_status (status),
    INDEX idx_order_date (order_date)
) ENGINE=InnoDB;

-- Позиції замовлення (чек)
CREATE TABLE order_items (
    id INT PRIMARY KEY AUTO_INCREMENT,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    price_at_purchase DECIMAL(10,2) NOT NULL, -- Ціна на момент покупки
    FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES products(id)
) ENGINE=InnoDB;

-- Історія руху товарів на складі
CREATE TABLE stock_movements (
    id INT PRIMARY KEY AUTO_INCREMENT,
    product_id INT NOT NULL,
    quantity_change INT NOT NULL, -- +10 (закупівля), -5 (продаж)
    movement_type VARCHAR(20) NOT NULL, -- 'purchase', 'sale', 'return', 'reservation'
    order_id INT NULL,
    movement_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    notes TEXT,
    FOREIGN KEY (product_id) REFERENCES products(id),
    FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE SET NULL,
    INDEX idx_movement_type (movement_type),
    INDEX idx_movement_date (movement_date)
) ENGINE=InnoDB;

-- ============================================================
-- КІНЕЦЬ СХЕМИ
-- ============================================================
