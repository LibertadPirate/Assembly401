using System;
using System.Collections.Generic;
using EFT;
using EFT.Bots;
using EFT.UI;
using EFT.UI.Matchmaker;
using EFT.Weather;
using UnityEngine;

// Token: 0x02000817 RID: 2071
public class MatchmakerRaidSettingsSummaryView : UIElement
{
	// Token: 0x0600439D RID: 17309 RVA: 0x00379B6C File Offset: 0x00377D6C
	public void Show(RaidSettings raidSettings)
	{
		base.ShowGameObject();
		string text = "Enabled".Localized(null);
		string text2 = "Disabled".Localized(null);
		ERaidMode raidMode = raidSettings.RaidMode;
		foreach (CanvasGroup group in this._labelsCanvasGroups)
		{
			group.SetUnlockStatus(raidMode > ERaidMode.Online, true);
		}
		this._coopEnabledSetting.Refresh((raidSettings.RaidMode == ERaidMode.Coop) ? text : text2, raidMode == ERaidMode.Coop);
		this._playerSpawnSetting.Refresh(("PlayersSpawnPlace/" + raidSettings.PlayersSpawnPlace.ToStringNoBox<EPlayersSpawnPlace>()).Localized(null), raidMode == ERaidMode.Coop);
		this._FoodAndWaterSetting.Refresh(raidSettings.MetabolismDisabled ? text : text2, raidMode == ERaidMode.Coop);
		this._weatherSettings.Refresh(string.Concat(new string[]
		{
			("CloudinessType/" + raidSettings.TimeAndWeatherSettings.CloudinessType.ToStringNoBox<ECloudinessType>()).Localized(null),
			"/",
			("RainType/" + raidSettings.TimeAndWeatherSettings.RainType.ToStringNoBox<ERainType>()).Localized(null),
			"/",
			("WindSpeed/" + raidSettings.TimeAndWeatherSettings.WindType.ToStringNoBox<EWindSpeed>()).Localized(null),
			"/",
			("FogType/" + raidSettings.TimeAndWeatherSettings.FogType.ToStringNoBox<EFogType>()).Localized(null)
		}), raidMode == ERaidMode.Coop);
		this._dayTimeSettings.Refresh((raidSettings.TimeAndWeatherSettings.HourOfDay == -1) ? ("BotAmount/" + EBotAmount.AsOnline.ToStringNoBox<EBotAmount>()).Localized(null) : string.Format("{0:00}:00", raidSettings.TimeAndWeatherSettings.HourOfDay), raidMode == ERaidMode.Coop);
		this._randomWeatherSettings.Refresh(raidSettings.TimeAndWeatherSettings.IsRandomWeather ? text : text2, raidMode == ERaidMode.Local);
		this._randomTimeSettings.Refresh(raidSettings.TimeAndWeatherSettings.IsRandomTime ? text : text2, raidMode == ERaidMode.Local);
		this._timeFlowSettings.Refresh(("TimeFlowType/" + raidSettings.TimeAndWeatherSettings.TimeFlowType.ToStringNoBox<ETimeFlowType>()).Localized(null), false);
		this._freeCameraSettings.Refresh(text2, false);
		this._openedDoorsSettings.Refresh(text2, false);
		this._overloadSettings.Refresh(text2, false);
		this._armsStaminaSettings.Refresh(text2, false);
		this._legsStaminaSettings.Refresh(text2, false);
		this._healthSettings.Refresh("100%", false);
		this._aiAmountSettings.Refresh(("BotAmount/" + raidSettings.WavesSettings.BotAmount.ToStringNoBox<EBotAmount>()).Localized(null), raidMode > ERaidMode.Online);
		this._aiDifficultySettings.Refresh(("BotDifficulty/" + raidSettings.WavesSettings.BotDifficulty.ToStringNoBox<EBotDifficulty>()).Localized(null), raidMode != ERaidMode.Online && raidSettings.WavesSettings.BotAmount != EBotAmount.NoBots);
		this._silentBotsSettings.Refresh(text2, false);
		this._bossesEnabledSettings.Refresh(raidSettings.WavesSettings.IsBosses ? text : text2, raidMode == ERaidMode.Local);
		this._bossPickSettings.Refresh(("BotAmount/" + EBotAmount.AsOnline.ToStringNoBox<EBotAmount>()).Localized(null), false);
		this._friendlyScavsSettings.Refresh(text2, false);
		this._scavWarSettings.Refresh(raidSettings.BotSettings.IsScavWars ? text : text2, raidMode == ERaidMode.Local);
		this._cursedSettings.Refresh(raidSettings.WavesSettings.IsTaggedAndCursed ? text : text2, raidMode == ERaidMode.Local);
	}

	// Token: 0x0400377A RID: 14202
	private const string string_0 = "Enabled";

	// Token: 0x0400377B RID: 14203
	private const string string_1 = "Disabled";

	// Token: 0x0400377C RID: 14204
	[SerializeField]
	private List<CanvasGroup> _labelsCanvasGroups;

	// Token: 0x0400377D RID: 14205
	[SerializeField]
	private MatchmakerRaidSettingView _coopEnabledSetting;

	// Token: 0x0400377E RID: 14206
	[SerializeField]
	private MatchmakerRaidSettingView _playerSpawnSetting;

	// Token: 0x0400377F RID: 14207
	[SerializeField]
	private MatchmakerRaidSettingView _FoodAndWaterSetting;

	// Token: 0x04003780 RID: 14208
	[SerializeField]
	private MatchmakerRaidSettingView _weatherSettings;

	// Token: 0x04003781 RID: 14209
	[SerializeField]
	private MatchmakerRaidSettingView _dayTimeSettings;

	// Token: 0x04003782 RID: 14210
	[SerializeField]
	private MatchmakerRaidSettingView _randomWeatherSettings;

	// Token: 0x04003783 RID: 14211
	[SerializeField]
	private MatchmakerRaidSettingView _randomTimeSettings;

	// Token: 0x04003784 RID: 14212
	[SerializeField]
	private MatchmakerRaidSettingView _timeFlowSettings;

	// Token: 0x04003785 RID: 14213
	[SerializeField]
	private MatchmakerRaidSettingView _freeCameraSettings;

	// Token: 0x04003786 RID: 14214
	[SerializeField]
	private MatchmakerRaidSettingView _openedDoorsSettings;

	// Token: 0x04003787 RID: 14215
	[SerializeField]
	private MatchmakerRaidSettingView _healthSettings;

	// Token: 0x04003788 RID: 14216
	[SerializeField]
	private MatchmakerRaidSettingView _overloadSettings;

	// Token: 0x04003789 RID: 14217
	[SerializeField]
	private MatchmakerRaidSettingView _armsStaminaSettings;

	// Token: 0x0400378A RID: 14218
	[SerializeField]
	private MatchmakerRaidSettingView _legsStaminaSettings;

	// Token: 0x0400378B RID: 14219
	[SerializeField]
	private MatchmakerRaidSettingView _aiAmountSettings;

	// Token: 0x0400378C RID: 14220
	[SerializeField]
	private MatchmakerRaidSettingView _aiDifficultySettings;

	// Token: 0x0400378D RID: 14221
	[SerializeField]
	private MatchmakerRaidSettingView _silentBotsSettings;

	// Token: 0x0400378E RID: 14222
	[SerializeField]
	private MatchmakerRaidSettingView _bossesEnabledSettings;

	// Token: 0x0400378F RID: 14223
	[SerializeField]
	private MatchmakerRaidSettingView _bossPickSettings;

	// Token: 0x04003790 RID: 14224
	[SerializeField]
	private MatchmakerRaidSettingView _friendlyScavsSettings;

	// Token: 0x04003791 RID: 14225
	[SerializeField]
	private MatchmakerRaidSettingView _scavWarSettings;

	// Token: 0x04003792 RID: 14226
	[SerializeField]
	private MatchmakerRaidSettingView _cursedSettings;
}
