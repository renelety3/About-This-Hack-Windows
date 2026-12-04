using System.Collections.Generic;

namespace AboutThisHack.Windows;

public enum AppLanguage { English, Russian, Spanish, French }

/// <summary>
/// Small gettext-style localizer. The language is fixed at startup, so XAML can safely use
/// {x:Static loc:Loc.SomeKey} bindings.
/// </summary>
public static class Loc
{
    public static AppLanguage Language { get; set; } = AppLanguage.English;

    private static readonly Dictionary<string, string> English = new()
    {
        ["AppName"] = "About This Hack",
        ["Overview"] = "Overview",
        ["Displays"] = "Displays",
        ["Storage"] = "Storage",
        ["Support"] = "Support",
        ["Processor"] = "Processor",
        ["Memory"] = "Memory",
        ["StartupDisk"] = "Startup Disk",
        ["Display"] = "Display",
        ["Graphics"] = "Graphics",
        ["SerialNumber"] = "Serial Number",
        ["Bootloader"] = "Bootloader",
        ["SystemReport"] = "System Report…",
        ["SoftwareUpdate"] = "Software Update…",
        ["DisplayPreferences"] = "Display Settings…",
        ["StorageSettings"] = "Storage Settings…",
        ["CopySystemInfo"] = "Copy System Info",
        ["Copy"] = "Copy",
        ["HideSerial"] = "Hide Serial Number",
        ["ShowSerial"] = "Show Serial Number",
        ["Settings"] = "Settings…",
        ["CheckUpdates"] = "Check for Updates…",
        ["Exit"] = "Exit",
        ["About"] = "About",
        ["View"] = "View",
        ["Edit"] = "Edit",
        ["Help"] = "Help",
        ["SelectAll"] = "Select All",
        ["Repo"] = "GitHub Repository",
        ["WindowsPortRepo"] = "Windows Port GitHub",
        ["Issues"] = "Report an Issue…",
        ["HelpSupport"] = "About This Hack Help",
        ["SupportMacOS"] = "macOS Help",
        ["SupportHardware"] = "Hardware Help",
        ["MacOSUserGuide"] = "macOS User Guide",
        ["WhatsNew"] = "What's New in macOS",
        ["AppleSupport"] = "Apple Support",
        ["HackintoshGuide"] = "Hackintosh Guide",
        ["MacBasics"] = "Mac Basics",
        ["MacUserGuide"] = "Mac User Guide",
        ["Credit"] = "Made with ❤️ by Alexander Skula, MDNich, and matxpa",
        ["Footer"] = "™ and © 2021-2026 Alexander Skula et al. All Rights Reserved.",
        ["Type"] = "Type",
        ["Connection"] = "Connection",
        ["Capacity"] = "Capacity",
        ["Available"] = "Available",
        ["Used"] = "used",
        ["Internal"] = "Internal",
        ["External"] = "External",
        ["UnknownMedium"] = "Drive",
        ["NoDisplays"] = "No displays found",
        ["Resolution"] = "Resolution:",
        ["LooksLike"] = "Looks like:",
        ["BuiltIn"] = "Built-In:",
        ["Yes"] = "Yes",
        ["No"] = "No",
        ["RefreshRate"] = "Refresh Rate:",
        ["Scale"] = "Scale:",
        ["UnknownDisplay"] = "Unknown Display",
        ["UnknownGpu"] = "Unknown GPU",
        ["Unavailable"] = "Unavailable",
        ["CustomLogoTitle"] = "Custom logo settings",
        ["CustomLogoInfo"] = "Drag and drop a PNG image to customize\nthe macOS logo in the Overview tab",
        ["ChooseLogo"] = "Choose…",
        ["ResetLogo"] = "Reset to Default",
        ["CustomActive"] = "Custom logo active",
        ["DefaultActive"] = "Default logo active",
        ["ResetSuccess"] = "Logo reset to default",
        ["LogoSuccess"] = "Custom logo applied successfully",
        ["LogoError"] = "The file must be a readable PNG image.",
        ["VersionFormat"] = "Version {0} ({1})",
        ["UpToDate"] = "You're up to date",
        ["UpToDateDetail"] = "About This Hack {0} is currently the newest version available.",
        ["UpdateFound"] = "Update found!",
        ["UpdateFoundDetail"] = "The latest version is {0}.\nYou are currently running {1}.",
        ["UpdateNow"] = "Update",
        ["Skip"] = "Skip",
        ["Return"] = "Return",
        ["UpdateError"] = "Can't check for updates right now.",
        ["SystemInfoCopied"] = "System information copied to the clipboard.",
        ["Close"] = "Close",
        ["Minimize"] = "Minimize",
        ["MacModel"] = "Model",
        ["DarkTheme"] = "Dark Mode",
        ["InstallMacOS"] = "Install macOS…",
        ["InstallTitle"] = "Install macOS",
        ["InstallInfo"] = "Choose a macOS release to switch this Mac to. The hardware stays the same.",
        ["Install"] = "Install",
        ["Installing"] = "Installing {0}…",
        ["Installed"] = "{0} is now installed.",
        ["OpenDownloads"] = "Open Apple downloads",
        ["Cancel"] = "Cancel",
        ["CurrentVersion"] = "Current: {0}",
        ["EditIdentity"] = "Edit model & serial…",
        ["EditIdentityTitle"] = "Custom Mac identity",
        ["ModelName"] = "Model name",
        ["ModelIdentifier"] = "Model identifier",
        ["CustomSerial"] = "Serial number",
        ["CustomSerialHint"] = "Leave empty to use the hardware serial",
        ["Apply"] = "Apply",
        ["ResetIdentity"] = "Reset",
        ["EditHardware"] = "Edit hardware…",
        ["EditHardwareTitle"] = "Custom hardware",
        ["CustomCpu"] = "Processor",
        ["CustomMemory"] = "Memory",
        ["CustomStartupDisk"] = "Startup Disk",
        ["CustomGraphics"] = "Graphics",
        ["CustomBootloader"] = "Bootloader",
        ["CustomHardwareHint"] = "Leave empty to use values read from this machine",
    };

    private static readonly Dictionary<string, string> Russian = new()
    {
        ["AppName"] = "Об этом взломе",
        ["Overview"] = "Обзор",
        ["Displays"] = "Мониторы",
        ["Storage"] = "Накопители",
        ["Support"] = "Поддержка",
        ["Processor"] = "Процессор",
        ["Memory"] = "Память",
        ["StartupDisk"] = "Загрузочный диск",
        ["Display"] = "Дисплей",
        ["Graphics"] = "Графика",
        ["SerialNumber"] = "Серийный номер",
        ["Bootloader"] = "Загрузчик",
        ["SystemReport"] = "Отчёт о системе…",
        ["SoftwareUpdate"] = "Обновление ПО…",
        ["DisplayPreferences"] = "Настройки монитора…",
        ["StorageSettings"] = "Настройки накопителя…",
        ["CopySystemInfo"] = "Копировать данные системы",
        ["Copy"] = "Копировать",
        ["HideSerial"] = "Скрыть серийный номер",
        ["ShowSerial"] = "Показать серийный номер",
        ["Settings"] = "Настройки…",
        ["CheckUpdates"] = "Проверить обновления…",
        ["Exit"] = "Выход",
        ["About"] = "О программе",
        ["View"] = "Вид",
        ["Edit"] = "Правка",
        ["Help"] = "Справка",
        ["SelectAll"] = "Выделить всё",
        ["Repo"] = "Репозиторий GitHub",
        ["WindowsPortRepo"] = "Windows Port GitHub",
        ["Issues"] = "Сообщить об ошибке…",
        ["HelpSupport"] = "Справка: Об этом взломе",
        ["SupportMacOS"] = "Справка по macOS",
        ["SupportHardware"] = "Справка по железу",
        ["MacOSUserGuide"] = "Руководство пользователя macOS",
        ["WhatsNew"] = "Что нового в macOS",
        ["AppleSupport"] = "Поддержка Apple",
        ["HackintoshGuide"] = "Руководство Hackintosh",
        ["MacBasics"] = "Основы Mac",
        ["MacUserGuide"] = "Руководство по Mac",
        ["Credit"] = "Сделано с ❤️ Александром Скула, MDNich и matxpa",
        ["Footer"] = "™ и © 2021–2026 Александр Скула и др. Все права защищены.",
        ["Type"] = "Тип",
        ["Connection"] = "Подключение",
        ["Capacity"] = "Ёмкость",
        ["Available"] = "доступно",
        ["Used"] = "использовано",
        ["Internal"] = "Внутренний",
        ["External"] = "Внешний",
        ["UnknownMedium"] = "Диск",
        ["NoDisplays"] = "Мониторы не найдены",
        ["Resolution"] = "Разрешение:",
        ["LooksLike"] = "Как выглядит:",
        ["BuiltIn"] = "Встроенный:",
        ["Yes"] = "Да",
        ["No"] = "Нет",
        ["RefreshRate"] = "Частота:",
        ["Scale"] = "Масштаб:",
        ["UnknownDisplay"] = "Неизвестный монитор",
        ["UnknownGpu"] = "Неизвестный GPU",
        ["Unavailable"] = "Недоступно",
        ["CustomLogoTitle"] = "Настройки логотипа",
        ["CustomLogoInfo"] = "Перетащите PNG-изображение, чтобы изменить\nлоготип macOS на вкладке «Обзор»",
        ["ChooseLogo"] = "Выбрать…",
        ["ResetLogo"] = "Сбросить",
        ["CustomActive"] = "Свой логотип активен",
        ["DefaultActive"] = "Логотип по умолчанию",
        ["ResetSuccess"] = "Логотип сброшен",
        ["LogoSuccess"] = "Логотип применён",
        ["LogoError"] = "Файл должен быть читаемым PNG-изображением.",
        ["VersionFormat"] = "Версия {0} ({1})",
        ["UpToDate"] = "У вас последняя версия",
        ["UpToDateDetail"] = "About This Hack {0} — последняя доступная версия.",
        ["UpdateFound"] = "Найдено обновление!",
        ["UpdateFoundDetail"] = "Последняя версия — {0}.\nУ вас установлена {1}.",
        ["UpdateNow"] = "Обновить",
        ["Skip"] = "Пропустить",
        ["Return"] = "Вернуться",
        ["UpdateError"] = "Не удалось проверить обновления.",
        ["SystemInfoCopied"] = "Данные системы скопированы в буфер обмена.",
        ["Close"] = "Закрыть",
        ["Minimize"] = "Свернуть",
        ["MacModel"] = "Модель",
        ["DarkTheme"] = "Тёмная тема",
        ["InstallMacOS"] = "Установить macOS…",
        ["InstallTitle"] = "Установка macOS",
        ["InstallInfo"] = "Выберите версию macOS — приложение переключится на неё. Железо остаётся прежним.",
        ["Install"] = "Установить",
        ["Installing"] = "Установка {0}…",
        ["Installed"] = "{0} установлена.",
        ["OpenDownloads"] = "Загрузки Apple",
        ["Cancel"] = "Отмена",
        ["CurrentVersion"] = "Сейчас: {0}",
        ["EditIdentity"] = "Изменить модель и серийник…",
        ["EditIdentityTitle"] = "Своя идентичность Mac",
        ["ModelName"] = "Название модели",
        ["ModelIdentifier"] = "Идентификатор модели",
        ["CustomSerial"] = "Серийный номер",
        ["CustomSerialHint"] = "Оставьте пустым, чтобы брать серийник железа",
        ["Apply"] = "Применить",
        ["ResetIdentity"] = "Сбросить",
        ["EditHardware"] = "Изменить железо…",
        ["EditHardwareTitle"] = "Свои данные о железе",
        ["CustomCpu"] = "Процессор",
        ["CustomMemory"] = "Память",
        ["CustomStartupDisk"] = "Загрузочный диск",
        ["CustomGraphics"] = "Графика",
        ["CustomBootloader"] = "Загрузчик",
        ["CustomHardwareHint"] = "Оставьте пустым, чтобы брать значения этой машины",
    };

    private static readonly Dictionary<string, string> Spanish = new()
    {
        ["Overview"] = "Resumen", ["Displays"] = "Pantallas", ["Storage"] = "Almacenamiento", ["Support"] = "Soporte",
        ["Processor"] = "Procesador", ["Memory"] = "Memoria", ["StartupDisk"] = "Disco de inicio", ["Display"] = "Pantalla",
        ["Graphics"] = "Gráficos", ["SerialNumber"] = "Número de serie", ["Bootloader"] = "Gestor de arranque",
        ["SystemReport"] = "Informe del sistema…", ["SoftwareUpdate"] = "Actualización de software…",
        ["CopySystemInfo"] = "Copiar información del sistema", ["HideSerial"] = "Ocultar número de serie", ["ShowSerial"] = "Mostrar número de serie",
        ["Settings"] = "Ajustes…", ["CheckUpdates"] = "Buscar actualizaciones…", ["Exit"] = "Salir", ["About"] = "Acerca de",
        ["View"] = "Ver", ["Edit"] = "Editar", ["Help"] = "Ayuda", ["Repo"] = "Repositorio de GitHub", ["Issues"] = "Informar de un problema…",
        ["NoDisplays"] = "No se encontraron pantallas", ["UnknownDisplay"] = "Pantalla desconocida", ["UnknownGpu"] = "GPU desconocida",
        ["Unavailable"] = "No disponible", ["CustomLogoTitle"] = "Ajustes del logotipo", ["ChooseLogo"] = "Elegir…",
        ["ResetLogo"] = "Restablecer", ["VersionFormat"] = "Versión {0} ({1})", ["Available"] = "disponible", ["Used"] = "usado",
        ["Internal"] = "Interno", ["External"] = "Externo", ["Type"] = "Tipo", ["Connection"] = "Conexión", ["Capacity"] = "Capacidad",
        ["SystemInfoCopied"] = "Información del sistema copiada al portapapeles.", ["UpToDate"] = "Estás al día", ["UpdateFound"] = "¡Actualización encontrada!",
        ["DarkTheme"] = "Modo oscuro", ["InstallMacOS"] = "Instalar macOS…", ["InstallTitle"] = "Instalar macOS",
        ["InstallInfo"] = "Elige una versión de macOS para cambiar este Mac. El hardware no cambia.",
        ["Install"] = "Instalar", ["Installed"] = "{0} está instalada.", ["OpenDownloads"] = "Descargas de Apple", ["Cancel"] = "Cancelar",
    };

    private static readonly Dictionary<string, string> French = new()
    {
        ["Overview"] = "Vue d'ensemble", ["Displays"] = "Écrans", ["Storage"] = "Stockage", ["Support"] = "Assistance",
        ["Processor"] = "Processeur", ["Memory"] = "Mémoire", ["StartupDisk"] = "Disque de démarrage", ["Display"] = "Écran",
        ["Graphics"] = "Graphiques", ["SerialNumber"] = "Numéro de série", ["Bootloader"] = "Chargeur d'amorçage",
        ["SystemReport"] = "Rapport système…", ["SoftwareUpdate"] = "Mise à jour logicielle…",
        ["CopySystemInfo"] = "Copier les informations système", ["HideSerial"] = "Masquer le numéro de série", ["ShowSerial"] = "Afficher le numéro de série",
        ["Settings"] = "Réglages…", ["CheckUpdates"] = "Rechercher des mises à jour…", ["Exit"] = "Quitter", ["About"] = "À propos",
        ["View"] = "Affichage", ["Edit"] = "Édition", ["Help"] = "Aide", ["Repo"] = "Dépôt GitHub", ["Issues"] = "Signaler un problème…",
        ["NoDisplays"] = "Aucun écran détecté", ["UnknownDisplay"] = "Écran inconnu", ["UnknownGpu"] = "GPU inconnu",
        ["Unavailable"] = "Indisponible", ["CustomLogoTitle"] = "Réglages du logo", ["ChooseLogo"] = "Choisir…",
        ["ResetLogo"] = "Réinitialiser", ["VersionFormat"] = "Version {0} ({1})", ["Available"] = "disponible", ["Used"] = "utilisé",
        ["Internal"] = "Interne", ["External"] = "Externe", ["Type"] = "Type", ["Connection"] = "Connexion", ["Capacity"] = "Capacité",
        ["SystemInfoCopied"] = "Informations système copiées dans le presse-papiers.", ["UpToDate"] = "Vous êtes à jour", ["UpdateFound"] = "Mise à jour trouvée !",
        ["DarkTheme"] = "Mode sombre", ["InstallMacOS"] = "Installer macOS…", ["InstallTitle"] = "Installer macOS",
        ["InstallInfo"] = "Choisissez une version de macOS pour basculer ce Mac. Le matériel reste inchangé.",
        ["Install"] = "Installer", ["Installed"] = "{0} est installée.", ["OpenDownloads"] = "Téléchargements Apple", ["Cancel"] = "Annuler",
    };

    public static string Get(string key)
    {
        var table = Language switch
        {
            AppLanguage.Russian => Russian,
            AppLanguage.Spanish => Spanish,
            AppLanguage.French => French,
            _ => English,
        };
        return table.TryGetValue(key, out var value) ? value
            : English.TryGetValue(key, out var fallback) ? fallback : key;
    }

    public static string AppName => Get("AppName");
    public static string Overview => Get("Overview");
    public static string Displays => Get("Displays");
    public static string Storage => Get("Storage");
    public static string Support => Get("Support");
    public static string Processor => Get("Processor");
    public static string Memory => Get("Memory");
    public static string StartupDisk => Get("StartupDisk");
    public static string Display => Get("Display");
    public static string Graphics => Get("Graphics");
    public static string SerialNumber => Get("SerialNumber");
    public static string Bootloader => Get("Bootloader");
    public static string SystemReport => Get("SystemReport");
    public static string SoftwareUpdate => Get("SoftwareUpdate");
    public static string DisplayPreferences => Get("DisplayPreferences");
    public static string StorageSettings => Get("StorageSettings");
    public static string CopySystemInfo => Get("CopySystemInfo");
    public static string Copy => Get("Copy");
    public static string HideSerial => Get("HideSerial");
    public static string ShowSerial => Get("ShowSerial");
    public static string Settings => Get("Settings");
    public static string CheckUpdates => Get("CheckUpdates");
    public static string Exit => Get("Exit");
    public static string About => Get("About");
    public static string View => Get("View");
    public static string Edit => Get("Edit");
    public static string Help => Get("Help");
    public static string SelectAll => Get("SelectAll");
    public static string Repo => Get("Repo");
    public static string WindowsPortRepo => Get("WindowsPortRepo");
    public static string Issues => Get("Issues");
    public static string HelpSupport => Get("HelpSupport");
    public static string SupportMacOS => Get("SupportMacOS");
    public static string SupportHardware => Get("SupportHardware");
    public static string MacOSUserGuide => Get("MacOSUserGuide");
    public static string WhatsNew => Get("WhatsNew");
    public static string AppleSupport => Get("AppleSupport");
    public static string HackintoshGuide => Get("HackintoshGuide");
    public static string MacBasics => Get("MacBasics");
    public static string MacUserGuide => Get("MacUserGuide");
    public static string Credit => Get("Credit");
    public static string Footer => Get("Footer");
    public static string Type => Get("Type");
    public static string Connection => Get("Connection");
    public static string Capacity => Get("Capacity");
    public static string Available => Get("Available");
    public static string Used => Get("Used");
    public static string Internal => Get("Internal");
    public static string External => Get("External");
    public static string UnknownMedium => Get("UnknownMedium");
    public static string NoDisplays => Get("NoDisplays");
    public static string Resolution => Get("Resolution");
    public static string LooksLike => Get("LooksLike");
    public static string BuiltIn => Get("BuiltIn");
    public static string Yes => Get("Yes");
    public static string No => Get("No");
    public static string RefreshRate => Get("RefreshRate");
    public static string Scale => Get("Scale");
    public static string UnknownDisplay => Get("UnknownDisplay");
    public static string UnknownGpu => Get("UnknownGpu");
    public static string Unavailable => Get("Unavailable");
    public static string CustomLogoTitle => Get("CustomLogoTitle");
    public static string CustomLogoInfo => Get("CustomLogoInfo");
    public static string ChooseLogo => Get("ChooseLogo");
    public static string ResetLogo => Get("ResetLogo");
    public static string CustomActive => Get("CustomActive");
    public static string DefaultActive => Get("DefaultActive");
    public static string ResetSuccess => Get("ResetSuccess");
    public static string LogoSuccess => Get("LogoSuccess");
    public static string LogoError => Get("LogoError");
    public static string VersionFormat => Get("VersionFormat");
    public static string UpToDate => Get("UpToDate");
    public static string UpToDateDetail => Get("UpToDateDetail");
    public static string UpdateFound => Get("UpdateFound");
    public static string UpdateFoundDetail => Get("UpdateFoundDetail");
    public static string UpdateNow => Get("UpdateNow");
    public static string Skip => Get("Skip");
    public static string Return => Get("Return");
    public static string UpdateError => Get("UpdateError");
    public static string SystemInfoCopied => Get("SystemInfoCopied");
    public static string Close => Get("Close");
    public static string Minimize => Get("Minimize");
    public static string MacModel => Get("MacModel");
    public static string DarkTheme => Get("DarkTheme");
    public static string InstallMacOS => Get("InstallMacOS");
    public static string InstallTitle => Get("InstallTitle");
    public static string InstallInfo => Get("InstallInfo");
    public static string Install => Get("Install");
    public static string Installing => Get("Installing");
    public static string Installed => Get("Installed");
    public static string OpenDownloads => Get("OpenDownloads");
    public static string Cancel => Get("Cancel");
    public static string CurrentVersion => Get("CurrentVersion");
    public static string EditIdentity => Get("EditIdentity");
    public static string EditIdentityTitle => Get("EditIdentityTitle");
    public static string ModelName => Get("ModelName");
    public static string ModelIdentifier => Get("ModelIdentifier");
    public static string CustomSerial => Get("CustomSerial");
    public static string CustomSerialHint => Get("CustomSerialHint");
    public static string Apply => Get("Apply");
    public static string ResetIdentity => Get("ResetIdentity");
    public static string EditHardware => Get("EditHardware");
    public static string EditHardwareTitle => Get("EditHardwareTitle");
    public static string CustomCpu => Get("CustomCpu");
    public static string CustomMemory => Get("CustomMemory");
    public static string CustomStartupDisk => Get("CustomStartupDisk");
    public static string CustomGraphics => Get("CustomGraphics");
    public static string CustomBootloader => Get("CustomBootloader");
    public static string CustomHardwareHint => Get("CustomHardwareHint");
}
