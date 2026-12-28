namespace POE2Radar.Overlay;

/// <summary>In-overlay / tray UI translation. The Russian dictionary is opt-in via
/// <see cref="Config.RadarSettings.RussianLanguage"/> ("Special for silly Fotoshka"). Game data
/// (map names, item names, content tags) is left untouched.</summary>
internal static class UiText
{
    public static volatile bool Russian;

    private static readonly Dictionary<string, string> Ru = new(StringComparer.Ordinal)
    {
        ["Atlas Hideout"] = "Убежище атласа",
        ["Player Hideout"] = "Убежище игрока",
        ["Castle"] = "Замок",
        ["Usable Outpost"] = "Доступный форпост",
        ["Citadel"] = "Цитадель",
        ["Boss"] = "Босс",
        ["Tower"] = "Башня",
        ["Unique"] = "Уникальное",
        ["Merchant"] = "Торговец",
        ["Monoliths"] = "Монолиты",
        ["no priced rewards"] = "нет оценённых наград",
        ["+ Sell Guide"] = "+ Гайд продажи",
        ["Currency Exchange"] = "Обмен валюты",
        ["want:have"] = "хочу:есть",
        ["stock (total)"] = "запас (всего)",
        ["More targets in dashboard"] = "Больше целей в дашборде",
        ["Auto on"] = "Авто вкл",
        ["Auto off"] = "Авто выкл",
        ["Exit"] = "Выход",
        ["WP"] = "ТП",
        ["Check"] = "Чек",
        ["Mechanics"] = "Механики",
        ["Battlefield placement suggestions"] = "Рекомендации по расстановке",
        ["F front · B back · lane 1 top-left"] = "F фронт · B тыл · линия 1 сверху-слева",
        ["Recommended next"] = "Рекомендуется далее",
        ["Unrevealed room"] = "Скрытая комната",
        ["Reward"] = "Награда",
        ["Affliction"] = "Проклятие",
        ["None shown"] = "Не показано",
        ["Unrevealed"] = "Скрыто",
        ["Revealed route"] = "Открытый маршрут",
        ["Unrevealed route"] = "Скрытый маршрут",
        ["Balanced"] = "Баланс",
        ["Preserve honour"] = "Беречь честь",
        ["Rewards"] = "Награды",
        ["No-hit"] = "Без урона",
        ["POE2Radar — right-click to Exit"] = "POE2Radar — ПКМ для выхода",
        ["Exit POE2Radar"] = "Выход POE2Radar",
    };

    public static string T(string text) => Russian && Ru.TryGetValue(text, out var ru) ? ru : text;
}
