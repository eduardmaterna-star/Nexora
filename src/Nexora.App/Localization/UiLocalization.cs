using System.Globalization;

namespace Nexora.App.Localization;

public enum UiLanguage
{
    Czech,
    English
}

/// <summary>Small, dependency-free localization catalog for the desktop shell.</summary>
public sealed class UiLocalization
{
    private static readonly IReadOnlyDictionary<UiLanguage, IReadOnlyDictionary<string, string>> Catalog =
        new Dictionary<UiLanguage, IReadOnlyDictionary<string, string>>
        {
            [UiLanguage.Czech] = new Dictionary<string, string>
            {
                ["language"] = "Jazyk",
                ["workspace"] = "PRACOVNÍ PROSTOR",
                ["dashboard"] = "Přehled",
                ["diagnostics"] = "Diagnostika",
                ["history"] = "Historie operací",
                ["settings"] = "Nastavení",
                ["modulesNote"] = "Další moduly zpřístupníme po dokončení testování.",
                ["headline"] = "Mějte svůj počítač pod kontrolou.",
                ["description"] = "Nejprve pouze diagnostika. Každá změna systému bude předem zobrazena a vyžádá si vaše schválení.",
                ["cpu"] = "Procesor",
                ["availableRam"] = "Volná paměť RAM",
                ["freeDisk"] = "Volné místo na systémovém disku",
                ["scanTitle"] = "Diagnostická kontrola",
                ["scanDescription"] = "Získá základní informace o hardwaru a úložišti Windows. Tato kontrola nic nemění.",
                ["runScan"] = "Spustit bezpečnou kontrolu",
                ["ready"] = "Připraveno. Zatím nebyly provedeny žádné změny.",
                ["systemReport"] = "Přehled systému",
                ["scanToDisplay"] = "Spusťte kontrolu pro zobrazení informací o systému.",
                ["footer"] = "NEXORA · Raná fáze vývoje · Nejedná se o finální verzi",
                ["scanning"] = "Probíhá kontrola informací o systému…",
                ["scanSucceeded"] = "Kontrola dokončena. Nastavení systému nebylo změněno.",
                ["scanFailed"] = "Kontrola selhala:",
                ["historyEmpty"] = "Zatím nebyly zaznamenány žádné operace.",
                ["historyTitle"] = "NEXORA · Historie operací",
                ["historyLoadFailed"] = "Historii se nepodařilo načíst.",
                ["historyErrorTitle"] = "NEXORA · Chyba historie",
                ["historySaveFailed"] = " Historii se nepodařilo uložit:",
                ["dashboardSelected"] = "Zobrazen přehled.",
                ["settingsInfo"] = "Nastavení jazyka lze změnit v nabídce vpravo nahoře.",
                ["notScanned"] = "Bez kontroly",
                ["engineeringPreview"] = "TECHNICKÁ UKÁZKA · F0",
                ["cpuName"] = "Procesor",
                ["gpuName"] = "Grafická karta",
                ["logicalProcessors"] = "Logická jádra",
                ["installedRam"] = "Instalovaná RAM",
                ["systemDrive"] = "Systémový disk"
            },
            [UiLanguage.English] = new Dictionary<string, string>
            {
                ["language"] = "Language",
                ["workspace"] = "WORKSPACE",
                ["dashboard"] = "Dashboard",
                ["diagnostics"] = "Diagnostics",
                ["history"] = "Operation history",
                ["settings"] = "Settings",
                ["modulesNote"] = "More modules will be enabled as they pass testing.",
                ["headline"] = "Your PC, clearly understood.",
                ["description"] = "Read-only diagnostics first. System changes will always be previewed and approved.",
                ["cpu"] = "CPU",
                ["availableRam"] = "Available RAM",
                ["freeDisk"] = "Free system disk",
                ["scanTitle"] = "Diagnostic scan",
                ["scanDescription"] = "Collects basic Windows hardware and storage information. This scan does not modify your system.",
                ["runScan"] = "Run read-only scan",
                ["ready"] = "Ready. No changes have been made.",
                ["systemReport"] = "System report",
                ["scanToDisplay"] = "Run a scan to display system details.",
                ["footer"] = "NEXORA · Early development · Not a release build",
                ["scanning"] = "Scanning system information…",
                ["scanSucceeded"] = "Scan completed. It did not change system settings.",
                ["scanFailed"] = "Scan failed:",
                ["historyEmpty"] = "No recorded operations yet.",
                ["historyTitle"] = "NEXORA · Operation history",
                ["historyLoadFailed"] = "History could not be loaded.",
                ["historyErrorTitle"] = "NEXORA · History error",
                ["historySaveFailed"] = " History could not be saved:",
                ["dashboardSelected"] = "Dashboard selected.",
                ["settingsInfo"] = "Change the interface language using the menu in the upper-right corner.",
                ["notScanned"] = "Not scanned",
                ["engineeringPreview"] = "ENGINEERING PREVIEW · F0",
                ["cpuName"] = "CPU",
                ["gpuName"] = "GPU",
                ["logicalProcessors"] = "Logical processors",
                ["installedRam"] = "Installed RAM",
                ["systemDrive"] = "System drive"
            }
        };

    public UiLanguage CurrentLanguage { get; private set; }

    public UiLocalization()
    {
        CurrentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("cs", StringComparison.OrdinalIgnoreCase)
            ? UiLanguage.Czech
            : UiLanguage.English;
    }

    public void SetLanguage(UiLanguage language)
    {
        if (!Catalog.ContainsKey(language))
            throw new ArgumentOutOfRangeException(nameof(language));
        CurrentLanguage = language;
    }

    public string Get(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return Catalog[CurrentLanguage].TryGetValue(key, out var value)
            ? value
            : Catalog[UiLanguage.English].GetValueOrDefault(key, key);
    }
}
