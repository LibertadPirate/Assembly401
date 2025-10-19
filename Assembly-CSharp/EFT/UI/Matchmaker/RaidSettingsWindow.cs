using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Bots;
using EFT.Weather;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02002000 RID: 8192
	public class RaidSettingsWindow : BaseUiWindow
	{
		// Token: 0x0600FDCA RID: 64970 RVA: 0x006038C4 File Offset: 0x00601AC4
		public override void Awake()
		{
			base.Awake();
			this._coopModeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_5));
			this._aiAmountDropdown.OnValueChanged.Subscribe(new Action<int>(this.method_9));
			this.list_0.AddRange(this._timeCanvasGroups);
			this.list_0.AddRange(this._weatherCanvasGroups);
			this.list_0.AddRange(this._wavesCanvasGroups);
			this.list_0.Add(this._aiDifficultyCanvasGroup);
			this.list_0.Add(this._aiAmountCanvasGroup);
			this.list_0.AddRange(this._playersSpawnPlaceCanvasGroups);
			this.list_0.AddRange(this._randomTimeAndWeatherCanvasGroups);
			this.list_0.AddRange(this._waterAndFoodCanvasGroups);
		}

		// Token: 0x0600FDCB RID: 64971 RVA: 0x00603998 File Offset: 0x00601B98
		public void Show(RaidSettings raidSettings, InfoClass profileInfo, MatchmakerPlayerControllerClass matchmaker)
		{
			base.ShowGameObject();
			this.raidSettings_0 = raidSettings;
			this.raidSettings_1 = this.raidSettings_0.Clone();
			this.infoClass = profileInfo;
			this.matchmakerPlayerControllerClass = matchmaker;
			this.method_2(this._aiDifficultyDropdown, GClass866<EBotDifficulty>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_0)), (int)this.raidSettings_0.WavesSettings.BotDifficulty);
			this.method_2(this._aiAmountDropdown, GClass866<EBotAmount>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_1)), (int)this.raidSettings_0.WavesSettings.BotAmount);
			this.method_2(this._playersSpawnPlaceDropdown, GClass866<EPlayersSpawnPlace>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_2)), (int)this.raidSettings_0.PlayersSpawnPlace);
			this.method_2(this._cloudinessDropdown, GClass866<ECloudinessType>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_3)), (int)this.raidSettings_0.TimeAndWeatherSettings.CloudinessType);
			this.method_2(this._rainDropdown, GClass866<ERainType>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_4)), (int)this.raidSettings_0.TimeAndWeatherSettings.RainType);
			this.method_2(this._windSpeedDropdown, GClass866<EWindSpeed>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_5)), (int)this.raidSettings_0.TimeAndWeatherSettings.WindType);
			this.method_2(this._fogDropdown, GClass866<EFogType>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_6)), (int)this.raidSettings_0.TimeAndWeatherSettings.FogType);
			this.method_2(this._timeFlowDropdown, GClass866<ETimeFlowType>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_7)), (int)this.raidSettings_0.TimeAndWeatherSettings.TimeFlowType);
			this.method_2(this._bossPickDropdown, GClass866<EBossType>.Names.Select(new Func<string, string>(RaidSettingsWindow.Class3327.class3327_0.method_8)), (int)this.raidSettings_0.WavesSettings.BotDifficulty);
			List<string> list = new List<string>
			{
				("BotDifficulty/" + EBotDifficulty.AsOnline.ToStringNoBox<EBotDifficulty>()).Localized(null)
			};
			for (int i = 0; i < 24; i++)
			{
				list.Add(i.ToString());
			}
			this.method_2(this._timeOfDayDropdown, list, this.raidSettings_0.TimeAndWeatherSettings.HourOfDay + 1);
			this.method_1(this._coopModeToggle, this.raidSettings_0.RaidMode == ERaidMode.Coop);
			this.method_1(this._metabolismDisabledToggle, this.raidSettings_0.MetabolismDisabled);
			this.method_1(this._randomTimeToggle, this.raidSettings_0.TimeAndWeatherSettings.IsRandomTime);
			this.method_1(this._randomWeatherToggle, this.raidSettings_0.TimeAndWeatherSettings.IsRandomWeather);
			this.method_1(this._enableBosses, this.raidSettings_0.WavesSettings.IsBosses);
			this.method_1(this._taggedAndCursed, this.raidSettings_0.WavesSettings.IsTaggedAndCursed);
			this.method_1(this._scavWars, this.raidSettings_0.BotSettings.IsScavWars);
			this.method_5(this.raidSettings_0.RaidMode == ERaidMode.Coop);
			this.infoClass.OnBanChanged += this.method_0;
			this.method_0(EBanType.Online);
			this.UI.AddDisposable(new Action(this.method_10));
			this.UI.BindEvent(this.matchmakerPlayerControllerClass.GroupPlayers.ItemsChanged, new Action(this.method_3));
		}

		// Token: 0x0600FDCC RID: 64972 RVA: 0x00603DC4 File Offset: 0x00601FC4
		public void method_0(EBanType banType = EBanType.Online)
		{
			if (banType != EBanType.Online)
			{
				return;
			}
			this.vOIPBanDataClass = this.infoClass.GetBan(EBanType.Online);
			this._coopModeBlocker.SetBlock(this.vOIPBanDataClass != null, null);
			if (this.vOIPBanDataClass == null)
			{
				return;
			}
			this._coopModeToggle.UpdateValue(false, true, null, null);
		}

		// Token: 0x0600FDCD RID: 64973 RVA: 0x00603E28 File Offset: 0x00602028
		public void method_1(UpdatableToggle toggle, bool initValue)
		{
			toggle.UpdateValue(initValue, true, null, null);
			toggle.Bind(new Action<bool>(this.method_11));
		}

		// Token: 0x0600FDCE RID: 64974 RVA: 0x00603E64 File Offset: 0x00602064
		public void method_2(DropDownBox dropDown, IEnumerable<string> values, int initValue)
		{
			dropDown.Show(values, null);
			dropDown.UpdateValue(initValue, false, null, null);
			this.UI.SubscribeEvent<int>(dropDown.OnValueChanged, new Action<int>(this.method_12));
			this.UI.AddDisposable<DropDownBox>(dropDown);
		}

		// Token: 0x0600FDCF RID: 64975 RVA: 0x00603EC0 File Offset: 0x006020C0
		public void method_3()
		{
			ECoopBlock ecoopBlock;
			bool coopBlockReason = this.matchmakerPlayerControllerClass.GetCoopBlockReason(out ecoopBlock);
			bool flag = this.matchmakerPlayerControllerClass.GroupPlayers.Count == 1;
			string reasonKey = (ecoopBlock == ECoopBlock.NoBlock) ? string.Empty : ecoopBlock.LocalizedEnum(null);
			if (!coopBlockReason)
			{
				this._coopModeToggle.UpdateValue(false, true, null, null);
			}
			this._coopModeBlocker.SetBlock(!coopBlockReason || !flag, reasonKey);
		}

		// Token: 0x0600FDD0 RID: 64976 RVA: 0x00603F3C File Offset: 0x0060213C
		public void method_4()
		{
			this.raidSettings_0.RaidMode = (this._coopModeToggle.isOn ? ERaidMode.Coop : ERaidMode.Local);
			this.raidSettings_0.PlayersSpawnPlace = (EPlayersSpawnPlace)this._playersSpawnPlaceDropdown.CurrentIndex;
			this.raidSettings_0.MetabolismDisabled = this._metabolismDisabledToggle.isOn;
			this.raidSettings_0.TimeAndWeatherSettings = new TimeAndWeatherSettings(this._randomTimeToggle.isOn, this._randomWeatherToggle.isOn, this._cloudinessDropdown.CurrentIndex, this._rainDropdown.CurrentIndex, this._windSpeedDropdown.CurrentIndex, this._fogDropdown.CurrentIndex, this._timeFlowDropdown.CurrentIndex, this._timeOfDayDropdown.CurrentIndex - 1);
			this.raidSettings_0.BotSettings = new BotControllerSettings(this._scavWars.isOn, (EBotAmount)this._aiAmountDropdown.CurrentIndex, EBossType.AsOnline, null);
			this.raidSettings_0.WavesSettings = new WavesSettings((EBotAmount)this._aiAmountDropdown.CurrentIndex, (EBotDifficulty)this._aiDifficultyDropdown.CurrentIndex, this._enableBosses.isOn, this._taggedAndCursed.isOn);
			UnityEvent onRaidSettingsChanged = this.OnRaidSettingsChanged;
			if (onRaidSettingsChanged == null)
			{
				return;
			}
			onRaidSettingsChanged.Invoke();
		}

		// Token: 0x0600FDD1 RID: 64977 RVA: 0x00604070 File Offset: 0x00602270
		public void method_5(bool value)
		{
			if (value)
			{
				this.raidSettings_1.Apply(this.raidSettings_0);
				foreach (CanvasGroup group in this.list_0)
				{
					group.SetUnlockStatus(false, true);
				}
				this._randomWeatherToggle.UpdateValue(false, false, null, null);
				this._randomTimeToggle.UpdateValue(false, false, null, null);
				this._enableBosses.UpdateValue(true, false, null, null);
				this._scavWars.UpdateValue(false, false, null, null);
				this._taggedAndCursed.UpdateValue(false, false, null, null);
				this.method_8(false);
				foreach (CanvasGroup group2 in this._weatherCanvasGroups)
				{
					group2.SetUnlockStatus(true, true);
				}
				foreach (CanvasGroup group3 in this._timeCanvasGroups)
				{
					group3.SetUnlockStatus(true, true);
				}
				foreach (CanvasGroup group4 in this._randomTimeAndWeatherCanvasGroups)
				{
					group4.SetUnlockStatus(false, true);
				}
				foreach (CanvasGroup group5 in this._playersSpawnPlaceCanvasGroups)
				{
					group5.SetUnlockStatus(true, true);
				}
				foreach (CanvasGroup group6 in this._waterAndFoodCanvasGroups)
				{
					group6.SetUnlockStatus(true, true);
				}
				this.method_4();
				return;
			}
			this.RestoreOriginalOfflineSettings();
			this.method_6(this.raidSettings_0.Local);
		}

		// Token: 0x0600FDD2 RID: 64978 RVA: 0x006042E4 File Offset: 0x006024E4
		public void method_6(bool value)
		{
			foreach (CanvasGroup group in this.list_0)
			{
				group.SetUnlockStatus(false, true);
			}
			this.method_3();
			this.method_8(value);
			this.method_7(value && !this._coopModeToggle.isOn);
		}

		// Token: 0x0600FDD3 RID: 64979 RVA: 0x00604360 File Offset: 0x00602560
		public void method_7(bool val)
		{
			foreach (CanvasGroup group in this._randomTimeAndWeatherCanvasGroups)
			{
				group.SetUnlockStatus(val, true);
			}
		}

		// Token: 0x0600FDD4 RID: 64980 RVA: 0x006043B4 File Offset: 0x006025B4
		public void RestoreOriginalOfflineSettings()
		{
			if (this.raidSettings_0 == null)
			{
				return;
			}
			this.raidSettings_0.Apply(this.raidSettings_1);
			this._enableBosses.UpdateValue(this.raidSettings_0.WavesSettings.IsBosses, false, null, null);
			this._scavWars.UpdateValue(this.raidSettings_0.BotSettings.IsScavWars, false, null, null);
			this._randomTimeToggle.UpdateValue(this.raidSettings_0.TimeAndWeatherSettings.IsRandomTime, false, null, null);
			this._randomWeatherToggle.UpdateValue(this.raidSettings_0.TimeAndWeatherSettings.IsRandomWeather, false, null, null);
			this._taggedAndCursed.UpdateValue(this.raidSettings_0.WavesSettings.IsTaggedAndCursed, false, null, null);
			this._metabolismDisabledToggle.UpdateValue(this.raidSettings_0.MetabolismDisabled, false, null, null);
			this._aiDifficultyDropdown.UpdateValue((int)this.raidSettings_0.WavesSettings.BotDifficulty, false, null, null);
			this._aiAmountDropdown.UpdateValue((int)this.raidSettings_0.WavesSettings.BotAmount, false, null, null);
			this._playersSpawnPlaceDropdown.UpdateValue((int)this.raidSettings_0.PlayersSpawnPlace, false, null, null);
			this._cloudinessDropdown.UpdateValue((int)this.raidSettings_0.TimeAndWeatherSettings.CloudinessType, true, null, null);
			this._rainDropdown.UpdateValue((int)this.raidSettings_0.TimeAndWeatherSettings.RainType, true, null, null);
			this._windSpeedDropdown.UpdateValue((int)this.raidSettings_0.TimeAndWeatherSettings.WindType, true, null, null);
			this._fogDropdown.UpdateValue((int)this.raidSettings_0.TimeAndWeatherSettings.FogType, true, null, null);
			this._timeFlowDropdown.UpdateValue((int)this.raidSettings_0.TimeAndWeatherSettings.TimeFlowType, true, null, null);
			this._timeOfDayDropdown.UpdateValue(this.raidSettings_0.TimeAndWeatherSettings.HourOfDay, true, null, null);
			this.method_4();
		}

		// Token: 0x0600FDD5 RID: 64981 RVA: 0x0060468C File Offset: 0x0060288C
		public void method_8(bool value)
		{
			bool flag = value;
			if (this._coopModeToggle.isOn || this._aiAmountDropdown.CurrentIndex == 1)
			{
				flag = false;
			}
			foreach (CanvasGroup canvasGroup in this._wavesCanvasGroups)
			{
				canvasGroup.interactable = (flag && !LocalBotSettingsProviderClass.Core.WAVE_ONLY_AS_ONLINE);
				canvasGroup.blocksRaycasts = flag;
				canvasGroup.alpha = ((!flag || LocalBotSettingsProviderClass.Core.WAVE_ONLY_AS_ONLINE) ? 0.3f : 1f);
			}
			this._aiDifficultyCanvasGroup.SetUnlockStatus(this._aiAmountDropdown.CurrentIndex != 1, true);
			this._aiAmountCanvasGroup.SetUnlockStatus(true, true);
		}

		// Token: 0x0600FDD7 RID: 64983 RVA: 0x00223C2D File Offset: 0x00221E2D
		[CompilerGenerated]
		public void method_9(int index)
		{
			this.method_8(this._aiAmountDropdown.CurrentIndex != 1);
		}

		// Token: 0x0600FDD8 RID: 64984 RVA: 0x00223C46 File Offset: 0x00221E46
		[CompilerGenerated]
		public void method_10()
		{
			this.infoClass.OnBanChanged -= this.method_0;
		}

		// Token: 0x0600FDD9 RID: 64985 RVA: 0x00223C5F File Offset: 0x00221E5F
		[CompilerGenerated]
		public void method_11(bool _)
		{
			this.method_4();
		}

		// Token: 0x0600FDDA RID: 64986 RVA: 0x00223C67 File Offset: 0x00221E67
		[CompilerGenerated]
		public void method_12(int _)
		{
			this.method_4();
		}

		// Token: 0x0400C2FE RID: 49918
		[HideInInspector]
		public readonly UnityEvent OnRaidSettingsChanged = new UnityEvent();

		// Token: 0x0400C2FF RID: 49919
		[SerializeField]
		private UpdatableToggle _coopModeToggle;

		// Token: 0x0400C300 RID: 49920
		[SerializeField]
		private UiElementBlocker _coopModeBlocker;

		// Token: 0x0400C301 RID: 49921
		[Header("Game settings")]
		[SerializeField]
		private UpdatableToggle _metabolismDisabledToggle;

		// Token: 0x0400C302 RID: 49922
		[SerializeField]
		private UpdatableToggle _randomTimeToggle;

		// Token: 0x0400C303 RID: 49923
		[SerializeField]
		private UpdatableToggle _randomWeatherToggle;

		// Token: 0x0400C304 RID: 49924
		[SerializeField]
		private DropDownBox _playersSpawnPlaceDropdown;

		// Token: 0x0400C305 RID: 49925
		[SerializeField]
		private DropDownBox _cloudinessDropdown;

		// Token: 0x0400C306 RID: 49926
		[SerializeField]
		private DropDownBox _rainDropdown;

		// Token: 0x0400C307 RID: 49927
		[SerializeField]
		private DropDownBox _windSpeedDropdown;

		// Token: 0x0400C308 RID: 49928
		[SerializeField]
		private DropDownBox _fogDropdown;

		// Token: 0x0400C309 RID: 49929
		[SerializeField]
		private DropDownBox _timeFlowDropdown;

		// Token: 0x0400C30A RID: 49930
		[SerializeField]
		private DropDownBox _timeOfDayDropdown;

		// Token: 0x0400C30B RID: 49931
		[SerializeField]
		private List<CanvasGroup> _playersSpawnPlaceCanvasGroups;

		// Token: 0x0400C30C RID: 49932
		[SerializeField]
		private List<CanvasGroup> _randomTimeAndWeatherCanvasGroups;

		// Token: 0x0400C30D RID: 49933
		[SerializeField]
		private List<CanvasGroup> _waterAndFoodCanvasGroups;

		// Token: 0x0400C30E RID: 49934
		[SerializeField]
		private List<CanvasGroup> _timeCanvasGroups;

		// Token: 0x0400C30F RID: 49935
		[SerializeField]
		private List<CanvasGroup> _weatherCanvasGroups;

		// Token: 0x0400C310 RID: 49936
		[Header("PVE settings")]
		[SerializeField]
		private UpdatableToggle _enableBosses;

		// Token: 0x0400C311 RID: 49937
		[SerializeField]
		private UpdatableToggle _taggedAndCursed;

		// Token: 0x0400C312 RID: 49938
		[SerializeField]
		private UpdatableToggle _scavWars;

		// Token: 0x0400C313 RID: 49939
		[SerializeField]
		private DropDownBox _bossPickDropdown;

		// Token: 0x0400C314 RID: 49940
		[SerializeField]
		private DropDownBox _aiDifficultyDropdown;

		// Token: 0x0400C315 RID: 49941
		[SerializeField]
		private DropDownBox _aiAmountDropdown;

		// Token: 0x0400C316 RID: 49942
		[SerializeField]
		private CanvasGroup _aiAmountCanvasGroup;

		// Token: 0x0400C317 RID: 49943
		[SerializeField]
		private CanvasGroup _aiDifficultyCanvasGroup;

		// Token: 0x0400C318 RID: 49944
		[SerializeField]
		private List<CanvasGroup> _wavesCanvasGroups;

		// Token: 0x0400C319 RID: 49945
		private readonly List<CanvasGroup> list_0 = new List<CanvasGroup>();

		// Token: 0x0400C31A RID: 49946
		private RaidSettings raidSettings_0;

		// Token: 0x0400C31B RID: 49947
		private RaidSettings raidSettings_1;

		// Token: 0x0400C31C RID: 49948
		private InfoClass infoClass;

		// Token: 0x0400C31D RID: 49949
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400C31E RID: 49950
		private VOIPBanDataClass vOIPBanDataClass;

		// Token: 0x02003758 RID: 14168
		[CompilerGenerated]
		[Serializable]
		public class Class3327
		{
			// Token: 0x0601548E RID: 87182 RVA: 0x0025F5C8 File Offset: 0x0025D7C8
			public string method_0(string difficulty)
			{
				return ("BotDifficulty/" + difficulty).Localized(null);
			}

			// Token: 0x0601548F RID: 87183 RVA: 0x0025F5DB File Offset: 0x0025D7DB
			public string method_1(string amount)
			{
				return ("BotAmount/" + amount).Localized(null);
			}

			// Token: 0x06015490 RID: 87184 RVA: 0x0025F5EE File Offset: 0x0025D7EE
			public string method_2(string place)
			{
				return ("PlayersSpawnPlace/" + place).Localized(null);
			}

			// Token: 0x06015491 RID: 87185 RVA: 0x0025F601 File Offset: 0x0025D801
			public string method_3(string clouds)
			{
				return ("CloudinessType/" + clouds).Localized(null);
			}

			// Token: 0x06015492 RID: 87186 RVA: 0x0025F614 File Offset: 0x0025D814
			public string method_4(string rain)
			{
				return ("RainType/" + rain).Localized(null);
			}

			// Token: 0x06015493 RID: 87187 RVA: 0x0025F627 File Offset: 0x0025D827
			public string method_5(string wind)
			{
				return ("WindSpeed/" + wind).Localized(null);
			}

			// Token: 0x06015494 RID: 87188 RVA: 0x0025F63A File Offset: 0x0025D83A
			public string method_6(string fog)
			{
				return ("FogType/" + fog).Localized(null);
			}

			// Token: 0x06015495 RID: 87189 RVA: 0x0025F64D File Offset: 0x0025D84D
			public string method_7(string timeFlow)
			{
				return ("TimeFlowType/" + timeFlow).Localized(null);
			}

			// Token: 0x06015496 RID: 87190 RVA: 0x0025F660 File Offset: 0x0025D860
			public string method_8(string bossType)
			{
				return ("BossType/" + bossType).Localized(null);
			}

			// Token: 0x04012044 RID: 73796
			public static readonly RaidSettingsWindow.Class3327 class3327_0 = new RaidSettingsWindow.Class3327();

			// Token: 0x04012045 RID: 73797
			public static Func<string, string> func_0;

			// Token: 0x04012046 RID: 73798
			public static Func<string, string> func_1;

			// Token: 0x04012047 RID: 73799
			public static Func<string, string> func_2;

			// Token: 0x04012048 RID: 73800
			public static Func<string, string> func_3;

			// Token: 0x04012049 RID: 73801
			public static Func<string, string> func_4;

			// Token: 0x0401204A RID: 73802
			public static Func<string, string> func_5;

			// Token: 0x0401204B RID: 73803
			public static Func<string, string> func_6;

			// Token: 0x0401204C RID: 73804
			public static Func<string, string> func_7;

			// Token: 0x0401204D RID: 73805
			public static Func<string, string> func_8;
		}
	}
}
