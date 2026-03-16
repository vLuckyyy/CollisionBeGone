using System.Collections.Generic;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;

namespace CollisionBeGone
{
    [FileLocation(nameof(CollisionBeGone))]
    [SettingsUIGroupOrder(kGeneralGroup, kIgnoredBlockersGroup)]
    [SettingsUIShowGroupName(kGeneralGroup, kIgnoredBlockersGroup)]
    public class Setting : ModSetting
    {
        public const string kSection = "Main";
        public const string kGeneralGroup = "General";
        public const string kIgnoredBlockersGroup = "Ignored blockers";

        public Setting(IMod mod) : base(mod)
        {
        }

        /// <summary>
        /// 启用/禁用 CollisionBeGone 功能
        /// </summary>
        [SettingsUISection(kSection, kGeneralGroup)]
        public bool Enabled { get; set; } = true;

        [SettingsUISection(kSection, kIgnoredBlockersGroup)]
        public bool IgnoreCars { get; set; } = true;

        [SettingsUISection(kSection, kIgnoredBlockersGroup)]
        public bool IgnoreBicycles { get; set; } = true;

        [SettingsUISection(kSection, kIgnoredBlockersGroup)]
        public bool IgnorePedestrians { get; set; } = true;

        public override void SetDefaults()
        {
            Enabled = true;
            IgnoreCars = true;
            IgnoreBicycles = true;
            IgnorePedestrians = true;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Collision Be Gone" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "Main" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kGeneralGroup), "General" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kIgnoredBlockersGroup), "Ignored blockers" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.Enabled)), "Enable Collision Be Gone" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.Enabled)), "Master switch for the mod." },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.IgnoreCars)), "Ignore cars" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.IgnoreCars)), "Vehicles will ignore regular cars and trucks. Emergency vehicles are still respected." },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.IgnoreBicycles)), "Ignore bicycles" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.IgnoreBicycles)), "Vehicles will ignore bicycles blocking their path." },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.IgnorePedestrians)), "Ignore pedestrians" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.IgnorePedestrians)), "Vehicles will ignore pedestrians and other creatures blocking their path." },
            };
        }

        public void Unload()
        {
        }
    }
}
