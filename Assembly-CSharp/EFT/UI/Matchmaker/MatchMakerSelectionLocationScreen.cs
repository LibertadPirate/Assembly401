using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Communications;
using EFT.InputSystem;
using EFT.UI.Map;
using EFT.UI.Screens;
using JsonType;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FFD RID: 8189
	public class MatchMakerSelectionLocationScreen : MatchmakerEftScreen<MatchMakerSelectionLocationScreen.GClass3918, MatchMakerSelectionLocationScreen>
	{
		// Token: 0x17002A3A RID: 10810
		// (get) Token: 0x0600FD88 RID: 64904 RVA: 0x0022384A File Offset: 0x00221A4A
		// (set) Token: 0x0600FD89 RID: 64905 RVA: 0x006022B0 File Offset: 0x006004B0
		public LocationSettingsClass.Location Location_0
		{
			get
			{
				return this.location_0;
			}
			set
			{
				this.location_0 = value;
				LocationSettingsClass.Location location = this.location_0;
				string a = (location != null) ? location.Id : null;
				if (!(a == "factory4_night"))
				{
					if (a == "factory4_day" || a == "laboratory")
					{
						this.edateTime_0 = EDateTime.CURR;
					}
				}
				else
				{
					this.edateTime_0 = EDateTime.PAST;
				}
				this.raidSettings_0.SelectedLocation = this.location_0;
				this.raidSettings_0.SelectedDateTime = this.edateTime_0;
				this.ScreenController.UpdateSelectedDateTime();
				bool flag = this.location_0 != null && !this.location_0.Locked && this.method_6() && (this.esideType_0 != ESideType.Savage || !this.location_0.DisabledForScav);
				this._acceptButton.gameObject.SetActive(flag);
				this._readyButton.gameObject.SetActive(flag);
				this._infoPanel.gameObject.SetActive(this.location_0 != null);
				if (!flag)
				{
					this._conditions.Close();
				}
				MapPoints x = (this.location_0 != null) ? CacheResourcesPopAbstractClass.Pop<MapPoints>("MapPointConfigs/" + this.location_0.Id + ((this.esideType_0 == ESideType.Savage) ? "_scav" : string.Empty)) : null;
				GameObject gameObject = this._pocketMapButton.gameObject;
				bool active;
				if (x != null)
				{
					LocationSettingsClass.Location location2 = this.location_0;
					active = (location2 == null || !location2.Locked);
				}
				else
				{
					active = false;
				}
				gameObject.SetActive(active);
				int minPlayerLevel = this.MatchmakerPlayersController.GroupPlayers.Min(new Func<GroupPlayerViewModelClass, int>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_0));
				int maxPlayerLevel = this.MatchmakerPlayersController.GroupPlayers.Max(new Func<GroupPlayerViewModelClass, int>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_1));
				if (this.raidSettings_0.transitionType.HasFlagNoBox(ELocationTransition.Event))
				{
					this._infoPanel.SetSpecial(0);
					return;
				}
				this._infoPanel.Set(this.location_0, this.esideType_0, this.profile_0.Info.Level, minPlayerLevel, maxPlayerLevel, this.iSession.SessionMode, this.matchmakerPlayerControllerClass, this.raidSettings_0, this.iSession);
			}
		}

		// Token: 0x0600FD8A RID: 64906 RVA: 0x006024F8 File Offset: 0x006006F8
		public void Awake()
		{
			this._acceptButton.OnClick.AddListener(new UnityAction(this.method_14));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_15));
			this._readyButton.OnClick.AddListener(new UnityAction(this.method_16));
			this._pocketMapButton.OnClick.AddListener(new UnityAction(this.method_17));
		}

		// Token: 0x0600FD8B RID: 64907 RVA: 0x00223852 File Offset: 0x00221A52
		public override void Show(MatchMakerSelectionLocationScreen.GClass3918 controller)
		{
			this.UI.Dispose();
			base.Show(controller);
			this.Show(controller.Session, controller.RaidSettings, controller.MatchmakerPlayersController);
		}

		// Token: 0x0600FD8C RID: 64908 RVA: 0x00602578 File Offset: 0x00600778
		public void Show(ISession session, RaidSettings raidSettings, MatchmakerPlayerControllerClass matchmaker)
		{
			this.iSession = session;
			this.matchmakerPlayerControllerClass = matchmaker;
			this.profile_0 = session.Profile;
			this.raidSettings_0 = raidSettings;
			this.esideType_0 = raidSettings.Side;
			this.edateTime_0 = raidSettings.SelectedDateTime;
			this.method_5(raidSettings);
		}

		// Token: 0x0600FD8D RID: 64909 RVA: 0x006025C8 File Offset: 0x006007C8
		public void method_5(RaidSettings raidSettings)
		{
			MatchMakerSelectionLocationScreen.Class3324 @class = new MatchMakerSelectionLocationScreen.Class3324();
			@class.matchMakerSelectionLocationScreen_0 = this;
			ref raidSettings.transitionType.AddFlag(ELocationTransition.Common);
			this._marathonButton.Show(raidSettings, this.esideType_0, new Action<RaidSettings>(this.method_5));
			@class.transitionEvent = raidSettings.transitionType.HasFlagNoBox(ELocationTransition.Event);
			this._mainCapture.SetActive(!@class.transitionEvent);
			this._marathonCapture.SetActive(@class.transitionEvent);
			@class.locations = this.iSession.LocationSettings;
			@class.selectedLocation = this.raidSettings_0.SelectedLocation;
			if (@class.transitionEvent && @class.selectedLocation != null && !this.method_12(@class.selectedLocation))
			{
				@class.selectedLocation = null;
			}
			this.method_7(@class.selectedLocation);
			this.ShowGameObject(false);
			IEnumerable<Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>> source = @class.locations.paths.Where(new Func<LocationSettingsClass.GClass1429, bool>(@class.method_0)).Select(new Func<LocationSettingsClass.GClass1429, Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>>(@class.method_1));
			this.UI.AddViewList<Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>, LocationPath>(source.Where(new Func<Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_2)), this._locationPathTemplate, this._locationPathsContainer, new Action<Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>, LocationPath>(@class.method_2));
			if (@class.transitionEvent)
			{
				this.UI.AddViewList<LocationSettingsClass.Location, LocationLabel>(@class.locations.locations.Values.Where(new Func<LocationSettingsClass.Location, bool>(this.method_13)), this._locationLabelTemplate, this._locationButtonsContainer, new Action<LocationSettingsClass.Location, LocationLabel>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_3));
				this.UI.AddViewList<LocationSettingsClass.Location, LocationButton>(@class.locations.locations.Values.Where(new Func<LocationSettingsClass.Location, bool>(this.method_12)), this._locationButtonTemplate, this._locationButtonsContainer, new Action<LocationSettingsClass.Location, LocationButton>(@class.method_3));
			}
			else
			{
				this.UI.AddViewList<LocationSettingsClass.Location, LocationButton>(@class.locations.locations.Values.Where(new Func<LocationSettingsClass.Location, bool>(this.method_11)), this._locationButtonTemplate, this._locationButtonsContainer, new Action<LocationSettingsClass.Location, LocationButton>(@class.method_4));
			}
			this._conditions.OnTimeChanged += this.method_8;
			this.UI.AddDisposable(new Action(@class.method_5));
			this.UI.AddDisposable(this.MatchmakerPlayersController.GroupPlayers.ItemsChanged.Subscribe(new Action(@class.method_6)));
		}

		// Token: 0x0600FD8E RID: 64910 RVA: 0x00602860 File Offset: 0x00600A60
		public bool method_6()
		{
			if (this.esideType_0 == ESideType.Savage)
			{
				return true;
			}
			int num = this.MatchmakerPlayersController.GroupPlayers.Min(new Func<GroupPlayerViewModelClass, int>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_8));
			int num2 = this.MatchmakerPlayersController.GroupPlayers.Max(new Func<GroupPlayerViewModelClass, int>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_9));
			int result;
			if (num >= this.location_0.RequiredPlayerLevelMin)
			{
				if ((result = ((num2 <= this.location_0.RequiredPlayerLevelMax) ? 1 : 0)) != 0)
				{
					return result != 0;
				}
			}
			else
			{
				result = 0;
			}
			if (this.MatchmakerPlayersController.GroupPlayers.Count > 1)
			{
				string message = string.Empty;
				if (num < this.location_0.RequiredPlayerLevelMin)
				{
					message = string.Format("Group member level below".Localized(null), this.location_0.RequiredPlayerLevelMin);
				}
				else if (num2 > this.location_0.RequiredPlayerLevelMax)
				{
					message = string.Format("Group member level above".Localized(null), this.location_0.RequiredPlayerLevelMax);
				}
				NotificationManagerClass.DisplayMessageNotification(message, ENotificationDurationType.Default, ENotificationIconType.Default, null);
			}
			return result != 0;
		}

		// Token: 0x0600FD8F RID: 64911 RVA: 0x0060298C File Offset: 0x00600B8C
		public void method_7(LocationSettingsClass.Location location)
		{
			if (location == null)
			{
				this.Location_0 = null;
				return;
			}
			ISession session = this.ScreenController.Session;
			LocationSettingsClass.Location location2 = this.method_9(location, this.raidSettings_0.SelectedDateTime);
			location2 = this.method_10(location2);
			this.Location_0 = location2;
			if (LocationSettingsClass.Location.NightTimeAllowedLocations.Contains(this.Location_0.Id))
			{
				this._conditions.Set(session, this.raidSettings_0, true);
				return;
			}
			this._conditions.Close();
		}

		// Token: 0x0600FD90 RID: 64912 RVA: 0x00602A08 File Offset: 0x00600C08
		public void method_8(EDateTime time)
		{
			this.edateTime_0 = time;
			this.raidSettings_0.SelectedDateTime = this.edateTime_0;
			this.ScreenController.UpdateSelectedDateTime();
			this.Location_0 = this.method_9(this.raidSettings_0.SelectedLocation, this.edateTime_0);
		}

		// Token: 0x0600FD91 RID: 64913 RVA: 0x00602A58 File Offset: 0x00600C58
		public LocationSettingsClass.Location method_9(LocationSettingsClass.Location location, EDateTime time)
		{
			if (location.Id != "factory4_day" && location.Id != "factory4_night")
			{
				return location;
			}
			LocationSettingsClass locationSettings = this.ScreenController.Session.LocationSettings;
			LocationSettingsClass.Location result = locationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_10));
			LocationSettingsClass.Location result2 = locationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_11));
			if (time != EDateTime.CURR)
			{
				return result2;
			}
			return result;
		}

		// Token: 0x0600FD92 RID: 64914 RVA: 0x00602B00 File Offset: 0x00600D00
		public LocationSettingsClass.Location method_10(LocationSettingsClass.Location location)
		{
			if (location != null && location.Id != "Sandbox" && location.Id != "Sandbox_high")
			{
				return location;
			}
			LocationSettingsClass locationSettings = this.ScreenController.Session.LocationSettings;
			LocationSettingsClass.Location location2 = locationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_12));
			LocationSettingsClass.Location location3 = locationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_13));
			if (location2 == null || location3 == null)
			{
				return location;
			}
			if (this.esideType_0 == ESideType.Savage)
			{
				if (UnityEngine.Random.Range(0, 2) != 0)
				{
					return location3;
				}
				return location2;
			}
			else
			{
				if (this.MatchmakerPlayersController.GroupPlayers.Max(new Func<GroupPlayerViewModelClass, int>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_14)) <= location2.RequiredPlayerLevelMax)
				{
					return location2;
				}
				return location3;
			}
		}

		// Token: 0x0600FD93 RID: 64915 RVA: 0x0022387E File Offset: 0x00221A7E
		public bool method_11(LocationSettingsClass.Location location)
		{
			return location.Enabled && location.Id != "factory4_night" && location.Id != "Sandbox_high";
		}

		// Token: 0x0600FD94 RID: 64916 RVA: 0x002238AC File Offset: 0x00221AAC
		public bool method_12(LocationSettingsClass.Location location)
		{
			return location.Enabled && Singleton<BackendConfigSettingsClass>.Instance.runddansSettings.locations.Contains(location.Id);
		}

		// Token: 0x0600FD95 RID: 64917 RVA: 0x002238D2 File Offset: 0x00221AD2
		public bool method_13(LocationSettingsClass.Location location)
		{
			return !this.method_12(location) && this.method_11(location);
		}

		// Token: 0x0600FD96 RID: 64918 RVA: 0x002238E6 File Offset: 0x00221AE6
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FD97 RID: 64919 RVA: 0x00223911 File Offset: 0x00221B11
		public override void Close()
		{
			base.Close();
			this._infoPanel.Close();
		}

		// Token: 0x0600FD99 RID: 64921 RVA: 0x0022392C File Offset: 0x00221B2C
		[CompilerGenerated]
		public void method_14()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FD9A RID: 64922 RVA: 0x00223939 File Offset: 0x00221B39
		[CompilerGenerated]
		public void method_15()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FD9B RID: 64923 RVA: 0x00223946 File Offset: 0x00221B46
		[CompilerGenerated]
		public void method_16()
		{
			this.ScreenController.method_11();
		}

		// Token: 0x0600FD9C RID: 64924 RVA: 0x00223953 File Offset: 0x00221B53
		[CompilerGenerated]
		public void method_17()
		{
			this.ScreenController.method_13();
		}

		// Token: 0x0400C2B3 RID: 49843
		private const string string_0 = "MapPointConfigs/";

		// Token: 0x0400C2B4 RID: 49844
		[SerializeField]
		private GameObject _mainCapture;

		// Token: 0x0400C2B5 RID: 49845
		[SerializeField]
		private GameObject _marathonCapture;

		// Token: 0x0400C2B6 RID: 49846
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400C2B7 RID: 49847
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C2B8 RID: 49848
		[SerializeField]
		private DefaultUIButton _readyButton;

		// Token: 0x0400C2B9 RID: 49849
		[SerializeField]
		private DefaultUIButton _pocketMapButton;

		// Token: 0x0400C2BA RID: 49850
		[SerializeField]
		private LocationButton _locationButtonTemplate;

		// Token: 0x0400C2BB RID: 49851
		[SerializeField]
		private LocationLabel _locationLabelTemplate;

		// Token: 0x0400C2BC RID: 49852
		[SerializeField]
		private LocationPath _locationPathTemplate;

		// Token: 0x0400C2BD RID: 49853
		[SerializeField]
		private Transform _locationButtonsContainer;

		// Token: 0x0400C2BE RID: 49854
		[SerializeField]
		private Transform _locationPathsContainer;

		// Token: 0x0400C2BF RID: 49855
		[SerializeField]
		private MarathonButton _marathonButton;

		// Token: 0x0400C2C0 RID: 49856
		[SerializeField]
		private LocationInfoPanel _infoPanel;

		// Token: 0x0400C2C1 RID: 49857
		[SerializeField]
		private LocationConditionsPanel _conditions;

		// Token: 0x0400C2C2 RID: 49858
		private LocationSettingsClass.Location location_0;

		// Token: 0x0400C2C3 RID: 49859
		private Profile profile_0;

		// Token: 0x0400C2C4 RID: 49860
		private ESideType esideType_0;

		// Token: 0x0400C2C5 RID: 49861
		private EDateTime edateTime_0;

		// Token: 0x0400C2C6 RID: 49862
		private ISession iSession;

		// Token: 0x0400C2C7 RID: 49863
		private RaidSettings raidSettings_0;

		// Token: 0x0400C2C8 RID: 49864
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0200374E RID: 14158
		public class GClass3918 : GClass3912<MatchMakerSelectionLocationScreen.GClass3918, MatchMakerSelectionLocationScreen>
		{
			// Token: 0x170034E7 RID: 13543
			// (get) Token: 0x0601544D RID: 87117 RVA: 0x0025F22F File Offset: 0x0025D42F
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.SelectLocation;
				}
			}

			// Token: 0x140004B3 RID: 1203
			// (add) Token: 0x0601544E RID: 87118 RVA: 0x007109E4 File Offset: 0x0070EBE4
			// (remove) Token: 0x0601544F RID: 87119 RVA: 0x00710A1C File Offset: 0x0070EC1C
			public event Action OnShowPocketMapScreen
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_4;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_4;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x170034E8 RID: 13544
			// (get) Token: 0x06015450 RID: 87120 RVA: 0x0025F233 File Offset: 0x0025D433
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06015451 RID: 87121 RVA: 0x0025F236 File Offset: 0x0025D436
			public GClass3918(ISession session, ref RaidSettings raidSettings, MatchmakerPlayerControllerClass matchmakerPlayersController) : base(matchmakerPlayersController, session.SessionMode)
			{
				this.Session = session;
				this.RaidSettings = raidSettings;
				this.UpdateSelectedDateTime();
			}

			// Token: 0x06015452 RID: 87122 RVA: 0x0025F25A File Offset: 0x0025D45A
			public void method_13()
			{
				Action action = this.action_4;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06015453 RID: 87123 RVA: 0x0025F26C File Offset: 0x0025D46C
			public void UpdateSelectedDateTime()
			{
				RaidSettings raidSettings = this.RaidSettings;
				IEnumerable<string> availableMaps = LocationSettingsClass.Location.AvailableMaps;
				LocationSettingsClass.Location selectedLocation = this.RaidSettings.SelectedLocation;
				raidSettings.SelectedDateTime = (availableMaps.Contains((selectedLocation != null) ? selectedLocation.Id : null) ? this.RaidSettings.SelectedDateTime : EDateTime.CURR);
			}

			// Token: 0x04012011 RID: 73745
			public readonly ISession Session;

			// Token: 0x04012012 RID: 73746
			public readonly RaidSettings RaidSettings;

			// Token: 0x04012013 RID: 73747
			[CompilerGenerated]
			private Action action_4;
		}

		// Token: 0x0200374F RID: 14159
		[CompilerGenerated]
		[Serializable]
		public class Class3323
		{
			// Token: 0x06015456 RID: 87126 RVA: 0x0025F2BE File Offset: 0x0025D4BE
			public int method_0(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x06015457 RID: 87127 RVA: 0x0025F2CB File Offset: 0x0025D4CB
			public int method_1(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x06015458 RID: 87128 RVA: 0x0025F2D8 File Offset: 0x0025D4D8
			public bool method_2(Class89<LocationSettingsClass.Location, LocationSettingsClass.Location> x)
			{
				return x.Source.Enabled && x.Destination.Enabled;
			}

			// Token: 0x06015459 RID: 87129 RVA: 0x0025F2F4 File Offset: 0x0025D4F4
			public void method_3(LocationSettingsClass.Location location, LocationLabel locationButton)
			{
				locationButton.Show(location, false);
			}

			// Token: 0x0601545A RID: 87130 RVA: 0x0025F2FE File Offset: 0x0025D4FE
			public bool method_4(BossLocationSpawn x)
			{
				return x.ShowOnTarkovMapPvE;
			}

			// Token: 0x0601545B RID: 87131 RVA: 0x0025F306 File Offset: 0x0025D506
			public bool method_5(BossLocationSpawn x)
			{
				return x.ShowOnTarkovMap;
			}

			// Token: 0x0601545C RID: 87132 RVA: 0x0025F30E File Offset: 0x0025D50E
			public bool method_6(BossLocationSpawn x)
			{
				return x.ShowOnTarkovMapPvE;
			}

			// Token: 0x0601545D RID: 87133 RVA: 0x0025F316 File Offset: 0x0025D516
			public bool method_7(BossLocationSpawn x)
			{
				return x.ShowOnTarkovMap;
			}

			// Token: 0x0601545E RID: 87134 RVA: 0x0025F31E File Offset: 0x0025D51E
			public int method_8(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x0601545F RID: 87135 RVA: 0x0025F32B File Offset: 0x0025D52B
			public int method_9(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x06015460 RID: 87136 RVA: 0x0025F338 File Offset: 0x0025D538
			public bool method_10(LocationSettingsClass.Location x)
			{
				return x.Id == "factory4_day";
			}

			// Token: 0x06015461 RID: 87137 RVA: 0x0025F34A File Offset: 0x0025D54A
			public bool method_11(LocationSettingsClass.Location x)
			{
				return x.Id == "factory4_night";
			}

			// Token: 0x06015462 RID: 87138 RVA: 0x0025F35C File Offset: 0x0025D55C
			public bool method_12(LocationSettingsClass.Location x)
			{
				return x.Id == "Sandbox";
			}

			// Token: 0x06015463 RID: 87139 RVA: 0x0025F36E File Offset: 0x0025D56E
			public bool method_13(LocationSettingsClass.Location x)
			{
				return x.Id == "Sandbox_high";
			}

			// Token: 0x06015464 RID: 87140 RVA: 0x0025F380 File Offset: 0x0025D580
			public int method_14(GroupPlayerViewModelClass p)
			{
				return p.Info.Level;
			}

			// Token: 0x04012014 RID: 73748
			public static readonly MatchMakerSelectionLocationScreen.Class3323 class3323_0 = new MatchMakerSelectionLocationScreen.Class3323();

			// Token: 0x04012015 RID: 73749
			public static Func<GroupPlayerViewModelClass, int> func_0;

			// Token: 0x04012016 RID: 73750
			public static Func<GroupPlayerViewModelClass, int> func_1;

			// Token: 0x04012017 RID: 73751
			public static Func<Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>, bool> func_2;

			// Token: 0x04012018 RID: 73752
			public static Action<LocationSettingsClass.Location, LocationLabel> action_0;

			// Token: 0x04012019 RID: 73753
			public static Func<BossLocationSpawn, bool> func_3;

			// Token: 0x0401201A RID: 73754
			public static Func<BossLocationSpawn, bool> func_4;

			// Token: 0x0401201B RID: 73755
			public static Func<BossLocationSpawn, bool> func_5;

			// Token: 0x0401201C RID: 73756
			public static Func<BossLocationSpawn, bool> func_6;

			// Token: 0x0401201D RID: 73757
			public static Func<GroupPlayerViewModelClass, int> func_7;

			// Token: 0x0401201E RID: 73758
			public static Func<GroupPlayerViewModelClass, int> func_8;

			// Token: 0x0401201F RID: 73759
			public static Func<LocationSettingsClass.Location, bool> func_9;

			// Token: 0x04012020 RID: 73760
			public static Func<LocationSettingsClass.Location, bool> func_10;

			// Token: 0x04012021 RID: 73761
			public static Func<LocationSettingsClass.Location, bool> func_11;

			// Token: 0x04012022 RID: 73762
			public static Func<LocationSettingsClass.Location, bool> func_12;

			// Token: 0x04012023 RID: 73763
			public static Func<GroupPlayerViewModelClass, int> func_13;
		}

		// Token: 0x02003750 RID: 14160
		[CompilerGenerated]
		public class Class3324
		{
			// Token: 0x06015466 RID: 87142 RVA: 0x0025F395 File Offset: 0x0025D595
			public bool method_0(LocationSettingsClass.GClass1429 x)
			{
				return x.Event == this.transitionEvent;
			}

			// Token: 0x06015467 RID: 87143 RVA: 0x0025F3A5 File Offset: 0x0025D5A5
			public Class89<LocationSettingsClass.Location, LocationSettingsClass.Location> method_1(LocationSettingsClass.GClass1429 x)
			{
				return new Class89<LocationSettingsClass.Location, LocationSettingsClass.Location>(this.locations.locations[x.Source], this.locations.locations[x.Destination]);
			}

			// Token: 0x06015468 RID: 87144 RVA: 0x0025F3D8 File Offset: 0x0025D5D8
			public void method_2(Class89<LocationSettingsClass.Location, LocationSettingsClass.Location> path, LocationPath pathView)
			{
				pathView.Show(path.Source, path.Destination, this.transitionEvent);
			}

			// Token: 0x06015469 RID: 87145 RVA: 0x00710A54 File Offset: 0x0070EC54
			public void method_3(LocationSettingsClass.Location location, LocationButton locationButton)
			{
				bool flag;
				if (this.matchMakerSelectionLocationScreen_0.iSession.SessionMode != ESessionMode.Pve)
				{
					flag = location.BossLocationSpawn.Any(new Func<BossLocationSpawn, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_5));
				}
				else
				{
					flag = location.BossLocationSpawn.Any(new Func<BossLocationSpawn, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_4));
				}
				bool showBoss = flag;
				locationButton.Show(location, this.matchMakerSelectionLocationScreen_0.esideType_0, location == this.selectedLocation || (this.selectedLocation != null && ((location.Id == "factory4_day" && this.selectedLocation.Id == "factory4_night") || (location.Id == "Sandbox" && this.selectedLocation.Id == "Sandbox_high"))), this.matchMakerSelectionLocationScreen_0.profile_0.Info.Level, false, false, new Action<LocationSettingsClass.Location>(this.matchMakerSelectionLocationScreen_0.method_7), true, showBoss);
				if (location == this.matchMakerSelectionLocationScreen_0.Location_0)
				{
					locationButton.Select(true);
				}
			}

			// Token: 0x0601546A RID: 87146 RVA: 0x00710B8C File Offset: 0x0070ED8C
			public void method_4(LocationSettingsClass.Location location, LocationButton locationButton)
			{
				bool flag;
				if (this.matchMakerSelectionLocationScreen_0.iSession.SessionMode != ESessionMode.Pve)
				{
					flag = location.BossLocationSpawn.Any(new Func<BossLocationSpawn, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_7));
				}
				else
				{
					flag = location.BossLocationSpawn.Any(new Func<BossLocationSpawn, bool>(MatchMakerSelectionLocationScreen.Class3323.class3323_0.method_6));
				}
				bool showBoss = flag;
				locationButton.Show(location, this.matchMakerSelectionLocationScreen_0.esideType_0, location == this.selectedLocation || (this.selectedLocation != null && ((location.Id == "factory4_day" && this.selectedLocation.Id == "factory4_night") || (location.Id == "Sandbox" && this.selectedLocation.Id == "Sandbox_high"))), this.matchMakerSelectionLocationScreen_0.profile_0.Info.Level, false, false, new Action<LocationSettingsClass.Location>(this.matchMakerSelectionLocationScreen_0.method_7), false, showBoss);
				if (location == this.matchMakerSelectionLocationScreen_0.Location_0)
				{
					locationButton.Select(true);
				}
			}

			// Token: 0x0601546B RID: 87147 RVA: 0x0025F3F2 File Offset: 0x0025D5F2
			public void method_5()
			{
				this.matchMakerSelectionLocationScreen_0._conditions.OnTimeChanged -= this.matchMakerSelectionLocationScreen_0.method_8;
			}

			// Token: 0x0601546C RID: 87148 RVA: 0x0025F415 File Offset: 0x0025D615
			public void method_6()
			{
				if (this.matchMakerSelectionLocationScreen_0.MatchmakerPlayersController.GroupPlayers.Count > 0)
				{
					this.matchMakerSelectionLocationScreen_0.Location_0 = this.matchMakerSelectionLocationScreen_0.method_10(this.matchMakerSelectionLocationScreen_0.Location_0);
				}
			}

			// Token: 0x04012024 RID: 73764
			public bool transitionEvent;

			// Token: 0x04012025 RID: 73765
			public LocationSettingsClass locations;

			// Token: 0x04012026 RID: 73766
			public MatchMakerSelectionLocationScreen matchMakerSelectionLocationScreen_0;

			// Token: 0x04012027 RID: 73767
			public LocationSettingsClass.Location selectedLocation;
		}
	}
}
