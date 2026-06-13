using System.Collections.Generic;

namespace FinaleProject.Services;

public static class ProductSpecsConfig
{
    public record SpecField(string DbColumn, string Label, string InputType, string Default = "");

    public record TableSpec(string TableName, List<SpecField> Fields);

    public static readonly Dictionary<string, List<TableSpec>> Config = new()
    {
        ["notebook"] = new()
        {
            new("hardware_specs", new()
            {
                new("cpu",             "Процесор",                   "text", "Intel Core i7"),
                new("ram_gb",          "Оперативна пам'ять (ГБ)",    "int",  "16"),
                new("gpu",             "Відеокарта",                 "text", "NVIDIA RTX 3060"),
                new("storage_type",    "Тип накопичувача",           "text", "SSD"),
                new("storage_size_gb", "Об'єм накопичувача (ГБ)",    "int",  "512"),
                new("operating_system","Операційна система",         "text", "Windows 11 Home"),
                new("usb_a_ports",     "USB-A портів",               "int",  "2"),
                new("usb_c_ports",     "USB-C портів",               "int",  "1"),
                new("hdmi_ports",      "HDMI портів",                "int",  "1"),
                new("ethernet_port",   "Ethernet порт",              "bool", "1"),
                new("audio_jack",      "Аудіо роз'єм",               "bool", "1"),
            }),
            new("display_specs", new()
            {
                new("size_inches",      "Діагональ екрану (дюйм)",   "text", "15.6"),
                new("resolution",       "Роздільна здатність",       "text", "1920x1080"),
                new("panel_type",       "Тип матриці",               "text", "IPS"),
                new("refresh_rate_hz",  "Частота оновлення (Гц)",    "int",  "60"),
                new("response_time_ms", "Час відгуку (мс)",          "int",  "5"),
            }),
            new("built_in_keyboard_specs", new()
            {
                new("switch_type", "Тип перемикачів",  "text", "membrane"),
                new("key_count",   "Кількість клавіш", "int",  "87"),
                new("has_numpad",  "Цифровий блок",    "bool", "0"),
                new("has_rgb",     "RGB підсвітка",    "bool", "0"),
            }),
            new("battery_specs", new()
            {
                new("capacity_mah",       "Ємність батареї (мАг)",  "int",  "5000"),
                new("battery_life_hours", "Час роботи (год)",       "text", "8.0"),
            }),
        },

        ["desktop"] = new()
        {
            new("hardware_specs", new()
            {
                new("cpu",             "Процесор",                "text", "Intel Core i9"),
                new("ram_gb",          "Оперативна пам'ять (ГБ)","int",  "32"),
                new("gpu",             "Відеокарта",             "text", "NVIDIA RTX 4080"),
                new("storage_type",    "Тип накопичувача",       "text", "SSD"),
                new("storage_size_gb", "Об'єм накопичувача (ГБ)","int",  "1000"),
                new("operating_system","Операційна система",     "text", "Windows 11 Pro"),
                new("usb_a_ports",     "USB-A портів",           "int",  "4"),
                new("usb_c_ports",     "USB-C портів",           "int",  "2"),
                new("hdmi_ports",      "HDMI портів",            "int",  "1"),
                new("displayport_count","DisplayPort портів",    "int",  "2"),
                new("ethernet_port",   "Ethernet порт",          "bool", "1"),
                new("audio_jack",      "Аудіо роз'єм",           "bool", "1"),
            }),
        },

        ["monoblock"] = new()
        {
            new("hardware_specs", new()
            {
                new("cpu",             "Процесор",                "text", "Intel Core i5"),
                new("ram_gb",          "Оперативна пам'ять (ГБ)","int",  "16"),
                new("gpu",             "Відеокарта",             "text", "Intel UHD"),
                new("storage_type",    "Тип накопичувача",       "text", "SSD"),
                new("storage_size_gb", "Об'єм накопичувача (ГБ)","int",  "512"),
                new("operating_system","Операційна система",     "text", "Windows 11 Home"),
            }),
            new("display_specs", new()
            {
                new("size_inches",      "Діагональ (дюйм)",         "text", "27"),
                new("resolution",       "Роздільна здатність",      "text", "1920x1080"),
                new("panel_type",       "Тип матриці",              "text", "IPS"),
                new("refresh_rate_hz",  "Частота оновлення (Гц)",   "int",  "60"),
                new("response_time_ms", "Час відгуку (мс)",         "int",  "5"),
            }),
        },

        ["monitor"] = new()
        {
            new("display_specs", new()
            {
                new("size_inches",      "Діагональ (дюйм)",         "text", "27"),
                new("resolution",       "Роздільна здатність",      "text", "2560x1440"),
                new("panel_type",       "Тип матриці",              "text", "IPS"),
                new("refresh_rate_hz",  "Частота оновлення (Гц)",   "int",  "144"),
                new("response_time_ms", "Час відгуку (мс)",         "int",  "1"),
            }),
            new("monitor_specs", new()
            {
                new("hdmi_inputs",       "HDMI входів",      "int",  "2"),
                new("displayport_inputs","DisplayPort входів","int",  "1"),
                new("usb_hub_ports",     "USB хаб портів",   "int",  "0"),
                new("vesa_mount",        "VESA кріплення",   "bool", "1"),
            }),
        },

        ["keyboard"] = new()
        {
            new("keyboard_specs", new()
            {
                new("switch_type",      "Тип перемикачів",   "text", "mechanical"),
                new("key_count",        "Кількість клавіш",  "int",  "104"),
                new("connection_type",  "Тип підключення",   "text", "wired"),
                new("has_numpad",       "Цифровий блок",     "bool", "1"),
                new("has_function_row", "Функціональний ряд","bool", "1"),
                new("has_rgb",          "RGB підсвітка",     "bool", "0"),
            }),
        },

        ["mouse"] = new()
        {
            new("mouse_specs", new()
            {
                new("connection_type", "Тип підключення",   "text", "wired"),
                new("dpi_max",         "Максимальний DPI",  "int",  "25600"),
                new("button_count",    "Кількість кнопок",  "int",  "7"),
                new("has_rgb",         "RGB підсвітка",     "bool", "0"),
            }),
        },

        ["headset"] = new()
        {
            new("headset_specs", new()
            {
                new("connection_type",      "Тип підключення",   "text", "wired"),
                new("headset_type",         "Тип навушників",    "text", "over-ear"),
                new("has_microphone",       "Мікрофон",          "bool", "1"),
                new("noise_cancellation",   "Шумозаглушення",    "bool", "0"),
            }),
        },

        ["microphone"] = new()
        {
            new("microphone_specs", new()
            {
                new("connection_type",  "Тип підключення",          "text", "USB"),
                new("frequency_range",  "Частотний діапазон",       "text", "20Hz-20kHz"),
                new("polar_pattern",    "Діаграма спрямованості",   "text", "cardioid"),
            }),
        },

        ["console"] = new()
        {
            new("console_specs", new()
            {
                new("model",           "Модель",              "text", "PlayStation 5"),
                new("generation",      "Покоління",           "text", "9th Gen"),
                new("storage_size_gb", "Об'єм пам'яті (ГБ)", "int",  "825"),
                new("is_portable",     "Портативна",          "bool", "0"),
                new("supports_4k",     "Підтримка 4K",        "bool", "1"),
            }),
        },

        ["controller"] = new()
        {
            new("controller_specs", new()
            {
                new("controller_type",      "Тип контролера",       "text", "gamepad"),
                new("compatible_platforms", "Сумісні платформи",    "text", "PS5, PC"),
                new("has_bluetooth",        "Bluetooth",            "bool", "1"),
                new("has_wireless_dongle",  "Бездротовий донгл",    "bool", "0"),
                new("has_wired_usb",        "USB підключення",      "bool", "1"),
                new("usb_type",             "Тип USB",              "text", "USB-C"),
                new("button_count",         "Кількість кнопок",     "int",  "16"),
                new("has_vibration",        "Вібрація",             "bool", "1"),
            }),
        },

        ["vr_headset"] = new()
        {
            new("vr_headset_specs", new()
            {
                new("model",              "Модель",                      "text", "Meta Quest 3"),
                new("resolution_per_eye", "Роздільність на око",         "text", "2064x2208"),
                new("refresh_rate_hz",    "Частота оновлення (Гц)",      "int",  "90"),
                new("tracking_type",      "Тип трекінгу",                "text", "inside-out"),
                new("is_standalone",      "Автономний (без ПК)",         "bool", "1"),
            }),
        },

        ["game"] = new()
        {
            new("game_specs", new()
            {
                new("platform",      "Платформа",     "text", "PS5"),
                new("genre",         "Жанр",          "text", "Action"),
                new("publisher",     "Видавець",      "text", ""),
                new("developer",     "Розробник",     "text", ""),
                new("pegi_rating",   "Рейтинг PEGI",  "text", "18"),
                new("release_year",  "Рік виходу",    "int",  "2024"),
            }),
        },

        ["chair"] = new()
        {
            new("chair_specs", new()
            {
                new("material",           "Матеріал",              "text", "leather"),
                new("max_weight_kg",      "Макс. навантаження (кг)","int", "120"),
                new("adjustable_height",  "Регулювання висоти",    "bool", "1"),
                new("has_armrests",       "Підлокітники",          "bool", "1"),
                new("has_lumbar_support", "Поперекова підтримка",  "bool", "1"),
            }),
        },

        ["desk"] = new()
        {
            new("desk_specs", new()
            {
                new("material",          "Матеріал",              "text", "wood"),
                new("width_cm",          "Ширина (см)",           "int",  "140"),
                new("depth_cm",          "Глибина (см)",          "int",  "60"),
                new("height_adjustable", "Регулювання висоти",    "bool", "0"),
                new("cable_management",  "Кабель-менеджмент",     "bool", "1"),
            }),
        },

        ["battery"] = new()
        {
            new("battery_accessories", new()
            {
                new("battery_type",   "Тип батарейки",          "text", "AA"),
                new("capacity_mah",   "Ємність (мАг)",          "int",  "2500"),
                new("rechargeable",   "Перезаряджувані",        "bool", "0"),
                new("pack_quantity",  "Кількість в упаковці",   "int",  "4"),
            }),
        },

        ["cable"] = new()
        {
            new("cable_specs", new()
            {
                new("cable_type",             "Тип кабелю",         "text", "USB-C to USB-C"),
                new("length_meters",          "Довжина (м)",        "text", "2.0"),
                new("supports_fast_charging", "Швидка зарядка",     "bool", "0"),
                new("max_power_watts",        "Макс. потужність (Вт)","int","100"),
                new("data_speed",             "Швидкість даних",    "text", "USB 3.2"),
            }),
        },

        ["usb_drive"] = new()
        {
            new("usb_drive_specs", new()
            {
                new("capacity_gb",      "Об'єм (ГБ)",              "int",  "128"),
                new("read_speed_mbps",  "Швидкість читання (МБ/с)", "int",  "400"),
                new("write_speed_mbps", "Швидкість запису (МБ/с)",  "int",  "200"),
                new("usb_version",      "USB версія",               "text", "USB 3.2"),
            }),
        },

        ["external_ssd"] = new()
        {
            new("external_ssd_specs", new()
            {
                new("capacity_gb",         "Об'єм (ГБ)",              "int",  "1000"),
                new("interface",           "Інтерфейс",               "text", "USB 3.2"),
                new("read_speed_mbps",     "Швидкість читання (МБ/с)", "int",  "1000"),
                new("write_speed_mbps",    "Швидкість запису (МБ/с)",  "int",  "900"),
                new("compatible_consoles", "Сумісні консолі",          "text", "PS5, Xbox"),
            }),
        },

        ["tshirt"] = new()
        {
            new("tshirt_specs", new()
            {
                new("size",      "Розмір",    "text", "M"),
                new("franchise", "Франшиза",  "text", ""),
                new("material",  "Матеріал",  "text", "cotton"),
            }),
        },

        ["mug"] = new()
        {
            new("mug_specs", new()
            {
                new("volume_ml",       "Об'єм (мл)",                "int",  "350"),
                new("material",        "Матеріал",                  "text", "ceramic"),
                new("franchise",       "Франшиза",                  "text", ""),
                new("dishwasher_safe", "Можна мити в посудомийці",  "bool", "1"),
            }),
        },

        ["figurine"] = new()
        {
            new("figurine_specs", new()
            {
                new("franchise",      "Франшиза",       "text", ""),
                new("character_name", "Персонаж",       "text", ""),
                new("material",       "Матеріал",       "text", "plastic"),
                new("height_cm",      "Висота (см)",    "text", "25.0"),
                new("articulated",    "Рухомі частини", "bool", "0"),
            }),
        },
    };

    public static readonly Dictionary<string, string> CategoryToType = new()
    {
        ["Ноутбук"] = "notebook",
        ["Настільний ПК"] = "desktop",
        ["Моноблок"] = "monoblock",
        ["Монітор"] = "monitor",
        ["Клавіатура"] = "keyboard",
        ["Миша"] = "mouse",
        ["Гарнітура"] = "headset",
        ["Мікрофон"] = "microphone",
        ["Консоль"] = "console",
        ["Контролер"] = "controller",
        ["VR-шолом"] = "vr_headset",
        ["Гра"] = "game",
        ["Крісло"] = "chair",
        ["Стіл"] = "desk",
        ["Батарейки"] = "battery",
        ["Кабель"] = "cable",
        ["USB-накопичувач"] = "usb_drive",
        ["Зовнішній SSD"] = "external_ssd",
        ["Футболка"] = "tshirt",
        ["Кружка"] = "mug",
        ["Фігурка"] = "figurine",
    };
}
