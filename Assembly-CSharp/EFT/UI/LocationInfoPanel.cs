using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E53 RID: 7763
	public class LocationInfoPanel : UIElement
	{
		// Token: 0x0600EEE5 RID: 61157 RVA: 0x005CC928 File Offset: 0x005CAB28
		public void Set([CanBeNull] LocationSettingsClass.Location location, ESideType chosenSideType, int selfLevel, int minPlayerLevel, int maxPlayerLevel, ESessionMode sessionMode, MatchmakerPlayerControllerClass matchmaker, RaidSettings raidSettings, ISession session)
		{
			if (location != null)
			{
				base.ShowGameObject();
			}
			this.location_0 = location;
			this.esideType_0 = chosenSideType;
			this.matchmakerPlayerControllerClass = matchmaker;
			this.raidSettings_0 = raidSettings;
			this._bottomPanel.SetActive(location != null);
			if (location == null)
			{
				this.method_3();
				return;
			}
			this._name.text = location.LocalizedName;
			this.bool_0 = (chosenSideType == ESideType.Pmc && (minPlayerLevel < location.RequiredPlayerLevelMin || maxPlayerLevel > location.RequiredPlayerLevelMax) && !(location.Id == "Sandbox") && !(location.Id == "Sandbox_high"));
			bool flag = chosenSideType == ESideType.Savage && location.DisabledForScav;
			bool flag2 = location.Locked || this.bool_0 || flag;
			this._lockedPanel.SetActive(flag2);
			this._availableOnLevelLabel.text = this.method_4(this.location_0, this.bool_0, chosenSideType);
			this._watchIntro.SetActive(!flag2 && !GClass842.DisabledForNow);
			this._description.text = (location._Id + " Description").Localized(null);
			this._area.text = location.Area.ToString() + " KM²";
			this._playTime.text = location.AveragePlayTime.ToString() + " MIN";
			this._players.text = location.MinPlayers.ToString() + "-" + location.MaxPlayers.ToString();
			this._warningPanel.SetByRules(location.Rules);
			this._levelWarningPanel.SetByLevel(this.bool_0, location.RequiredPlayerLevelMin, location.RequiredPlayerLevelMax, minPlayerLevel, maxPlayerLevel);
			int num = location.AveragePlayerLevel - selfLevel;
			if (num < -20)
			{
				this._difficulty.text = "BREEZE";
			}
			else if (num < -10)
			{
				this._difficulty.text = "EASY";
			}
			else if (num < 0)
			{
				this._difficulty.text = "NORMAL";
			}
			else if (num < 15)
			{
				this._difficulty.text = "HARD";
			}
			else
			{
				this._difficulty.text = "INSANE";
			}
			if (location.Banners.Length != 0)
			{
				location.Banners.First<LocationSettingsClass.Location.GClass1428>().GetAndAssignSprite(session, this._banner, true, this.UI.CancellationToken);
			}
			else
			{
				this._banner.sprite = this._defaultImage;
			}
			bool isPve;
			bool flag3;
			if (!(isPve = (sessionMode == ESessionMode.Pve)))
			{
				flag3 = location.BossLocationSpawn.Any(new Func<BossLocationSpawn, bool>(LocationInfoPanel.Class2947.class2947_0.method_1));
			}
			else
			{
				flag3 = location.BossLocationSpawn.Any(new Func<BossLocationSpawn, bool>(LocationInfoPanel.Class2947.class2947_0.method_0));
			}
			bool active = flag3;
			this._boss.gameObject.SetActive(active);
			this.method_0(isPve);
		}

		// Token: 0x0600EEE6 RID: 61158 RVA: 0x005CCC20 File Offset: 0x005CAE20
		public void method_0(bool isPve)
		{
			if (this._pveServerModePanel == null)
			{
				return;
			}
			this._pveServerModePanel.SetActive(isPve);
			if (!isPve)
			{
				return;
			}
			if (this.location_0.ForceOnlineRaidInPVE)
			{
				this.method_1();
				return;
			}
			this._onlineModeToggle.Set(this.raidSettings_0.OnlinePveRaid, false);
			this.UI.SubscribeEvent<bool>(this._onlineModeToggle.onValueChanged, new UnityAction<bool>(this.method_2));
			this.method_1();
			this.UI.AddDisposable(this.matchmakerPlayerControllerClass.GroupPlayers.ItemsChanged.Subscribe(new Action(this.method_1)));
		}

		// Token: 0x0600EEE7 RID: 61159 RVA: 0x005CCCCC File Offset: 0x005CAECC
		public void method_1()
		{
			bool forceOnlineRaidInPVE = this.location_0.ForceOnlineRaidInPVE;
			bool isMeInGroup = this.matchmakerPlayerControllerClass.IsMeInGroup;
			string text = this.method_4(this.location_0, this.bool_0, this.esideType_0);
			if (!text.IsNullOrEmpty())
			{
				this._pveServerModeBlocker.SetBlock(true, text);
				return;
			}
			if (this.raidSettings_0.IsScav)
			{
				this._pveServerModeBlocker.SetBlock(true, "PveServerMode/IsScav");
				this._onlineModeToggle.Set(true, false);
				return;
			}
			if (isMeInGroup)
			{
				this._pveServerModeBlocker.SetBlock(true, "PveServerMode/IsInGroup");
				this._onlineModeToggle.Set(true, false);
				return;
			}
			if (forceOnlineRaidInPVE)
			{
				this._pveServerModeBlocker.SetBlock(true, "PveServerMode/ForceOnlineRaidInPVE");
				this._onlineModeToggle.Set(true, false);
				return;
			}
			this._pveServerModeBlocker.SetBlock(false, null);
		}

		// Token: 0x0600EEE8 RID: 61160 RVA: 0x002181ED File Offset: 0x002163ED
		public void method_2(bool isOn)
		{
			if (this.location_0.ForceOnlineRaidInPVE)
			{
				return;
			}
			this.raidSettings_0.OnlinePveRaid = isOn;
		}

		// Token: 0x0600EEE9 RID: 61161 RVA: 0x005CCDA0 File Offset: 0x005CAFA0
		public void SetSpecial(int id)
		{
			this._bottomPanel.SetActive(false);
			LocationInfoPanel.SpecialInfo specialInfo;
			if (!this._specialInfos.TryGetValue(id, out specialInfo))
			{
				this.method_3();
				return;
			}
			this._name.text = specialInfo.name.Localized(null);
			this._description.text = specialInfo.description.Localized(null);
			this._banner.sprite = specialInfo.banner;
			this._lockedPanel.SetActive(false);
			this._watchIntro.SetActive(false);
		}

		// Token: 0x0600EEEA RID: 61162 RVA: 0x005CCE28 File Offset: 0x005CB028
		public void method_3()
		{
			this._name.text = "RANDOM".Localized(null);
			this._description.text = "Just some random location";
			this._lockedPanel.SetActive(false);
			this._watchIntro.SetActive(false);
			this._onlineModeToggle.isOn = false;
		}

		// Token: 0x0600EEEB RID: 61163 RVA: 0x005CCE80 File Offset: 0x005CB080
		public string method_4(LocationSettingsClass.Location location, bool unavailableByLevel, ESideType side)
		{
			if (location.Locked)
			{
				return "Location Locked".Localized(null);
			}
			if (unavailableByLevel)
			{
				return string.Format("AVAILABLE ON LEVEL {0}-{1}".Localized(null), location.RequiredPlayerLevelMin, location.RequiredPlayerLevelMax);
			}
			if (side == ESideType.Savage && location.DisabledForScav)
			{
				return "This location is not available for SCAV".Localized(null);
			}
			return string.Empty;
		}

		// Token: 0x0400B5B7 RID: 46519
		[SerializeField]
		private CustomTextMeshProUGUI _name;

		// Token: 0x0400B5B8 RID: 46520
		[SerializeField]
		private GameObject _lockedPanel;

		// Token: 0x0400B5B9 RID: 46521
		[SerializeField]
		private CustomTextMeshProUGUI _availableOnLevelLabel;

		// Token: 0x0400B5BA RID: 46522
		[SerializeField]
		private GameObject _watchIntro;

		// Token: 0x0400B5BB RID: 46523
		[SerializeField]
		private Sprite _defaultImage;

		// Token: 0x0400B5BC RID: 46524
		[SerializeField]
		private Image _banner;

		// Token: 0x0400B5BD RID: 46525
		[SerializeField]
		private CustomTextMeshProUGUI _description;

		// Token: 0x0400B5BE RID: 46526
		[SerializeField]
		private CustomTextMeshProUGUI _area;

		// Token: 0x0400B5BF RID: 46527
		[SerializeField]
		private CustomTextMeshProUGUI _playTime;

		// Token: 0x0400B5C0 RID: 46528
		[SerializeField]
		private CustomTextMeshProUGUI _difficulty;

		// Token: 0x0400B5C1 RID: 46529
		[SerializeField]
		private CustomTextMeshProUGUI _players;

		// Token: 0x0400B5C2 RID: 46530
		[SerializeField]
		private GameObject _boss;

		// Token: 0x0400B5C3 RID: 46531
		[SerializeField]
		private LocationWarningPanel _warningPanel;

		// Token: 0x0400B5C4 RID: 46532
		[SerializeField]
		private LocationWarningPanel _levelWarningPanel;

		// Token: 0x0400B5C5 RID: 46533
		[SerializeField]
		private GameObject _bottomPanel;

		// Token: 0x0400B5C6 RID: 46534
		[SerializeField]
		private Dictionary<int, LocationInfoPanel.SpecialInfo> _specialInfos = new Dictionary<int, LocationInfoPanel.SpecialInfo>();

		// Token: 0x0400B5C7 RID: 46535
		[Space]
		[Header("PveServerMode")]
		[SerializeField]
		private GameObject _pveServerModePanel;

		// Token: 0x0400B5C8 RID: 46536
		[SerializeField]
		private UpdatableToggle _onlineModeToggle;

		// Token: 0x0400B5C9 RID: 46537
		[SerializeField]
		private UiElementBlocker _pveServerModeBlocker;

		// Token: 0x0400B5CA RID: 46538
		private LocationSettingsClass.Location location_0;

		// Token: 0x0400B5CB RID: 46539
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400B5CC RID: 46540
		private RaidSettings raidSettings_0;

		// Token: 0x0400B5CD RID: 46541
		private ESideType esideType_0;

		// Token: 0x0400B5CE RID: 46542
		private bool bool_0;

		// Token: 0x02003519 RID: 13593
		[Serializable]
		public class SpecialInfo
		{
			// Token: 0x040118E2 RID: 71906
			public Sprite banner;

			// Token: 0x040118E3 RID: 71907
			public string name;

			// Token: 0x040118E4 RID: 71908
			public string description;
		}

		// Token: 0x0200351A RID: 13594
		[CompilerGenerated]
		[Serializable]
		public class Class2947
		{
			// Token: 0x06014D96 RID: 85398 RVA: 0x0025A5D9 File Offset: 0x002587D9
			public bool method_0(BossLocationSpawn x)
			{
				return x.ShowOnTarkovMapPvE;
			}

			// Token: 0x06014D97 RID: 85399 RVA: 0x0025A5E1 File Offset: 0x002587E1
			public bool method_1(BossLocationSpawn x)
			{
				return x.ShowOnTarkovMap;
			}

			// Token: 0x040118E5 RID: 71909
			public static readonly LocationInfoPanel.Class2947 class2947_0 = new LocationInfoPanel.Class2947();

			// Token: 0x040118E6 RID: 71910
			public static Func<BossLocationSpawn, bool> func_0;

			// Token: 0x040118E7 RID: 71911
			public static Func<BossLocationSpawn, bool> func_1;
		}
	}
}
