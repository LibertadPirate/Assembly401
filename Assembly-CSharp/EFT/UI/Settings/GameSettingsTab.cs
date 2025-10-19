using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA4 RID: 8100
	public class GameSettingsTab : SettingsTab
	{
		// Token: 0x0600F9B4 RID: 63924 RVA: 0x005F4A64 File Offset: 0x005F2C64
		public void Awake()
		{
			this._editInterfaceLayout.OnClick.AddListener(new UnityAction(GameSettingsTab.Class3211.class3211_0.method_0));
			this._changeNicknameButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._nicknameInput.onValueChanged.AddListener(new UnityAction<string>(this.method_8));
			this._nicknameInput.onSelect.AddListener(new UnityAction<string>(this.method_9));
			this._nicknameInput.onDeselect.AddListener(new UnityAction<string>(this.method_10));
			this._subtitlesBlocker.Group.gameObject.SetActive(false);
			this._bloodBlocker.StartBlock("Not available in alpha");
			this._tutorialHintsBlocker.StartBlock("Not available in alpha");
		}

		// Token: 0x0600F9B5 RID: 63925 RVA: 0x005F4B48 File Offset: 0x005F2D48
		public void Update()
		{
			if (this.nullable_0 != null && this.nullable_0 <= EFTDateTimeClass.UtcNow)
			{
				this._nicknameBlocker.SetActive(false);
				this._nicknameInput.ValidateCurrentInput();
				this.nullable_0 = null;
			}
		}

		// Token: 0x0600F9B6 RID: 63926 RVA: 0x005F4BB0 File Offset: 0x005F2DB0
		public void Show(GClass1085 gameSettings, ISession backEndSession, bool isUiBlockersActive)
		{
			GameSettingsTab.Class3212 @class = new GameSettingsTab.Class3212();
			@class.gameSettingsTab_0 = this;
			this.iSession = backEndSession;
			this.gclass1085_0 = gameSettings;
			this.profile_0 = this.iSession.Profile;
			Profile profile = this.profile_0;
			string text;
			if (profile != null)
			{
				if ((text = profile.Nickname) != null)
				{
					goto IL_48;
				}
			}
			text = "ERROR";
			IL_48:
			this.string_4 = text;
			this.gclass1076_0 = new GClass1076();
			this.gclass1076_0.BindTo(this.gclass1085_0, true);
			this.UI.BindState<bool>(this._nicknameInput.HasError, new Action<bool>(@class.method_0));
			UiElementBlocker[] inRaidBlockers = this._inRaidBlockers;
			for (int i = 0; i < inRaidBlockers.Length; i++)
			{
				inRaidBlockers[i].SetBlock(isUiBlockersActive, "Not available in raid");
			}
			if (this.profile_0 != null)
			{
				this.gclass1076_0.SetLocalProfile(this.profile_0);
				bool isStreamerModeAvailable = this.profile_0.Info.IsStreamerModeAvailable;
				this._streamerModeBlocker.Group.gameObject.SetActive(isStreamerModeAvailable);
				if (isStreamerModeAvailable)
				{
					this.UI.BindState<bool>(this.gclass1085_0.StreamerModeEnabled, new Action<bool>(@class.method_1));
				}
				else
				{
					this.method_5(false);
				}
				this._nicknameInput.ValidateCurrentInput();
				this.method_7(this.profile_0.Info.NicknameChangeDate);
			}
			else
			{
				this.method_5(false);
				this._nicknameBlocker.SetActive(true);
				UnityEngine.Debug.LogError("Profile must not be null!");
			}
			this.method_1();
			@class.languages = LocaleManagerClass.LocaleManagerClass.AvailableLanguages;
			this.UI.SubscribeEvent<int>(this._interfaceLanguage.OnValueChanged, new Action<int>(@class.method_2));
			base.RegisterDropDown(this._interfaceLanguage);
			this.UI.SubscribeState<string>(this.gclass1085_0.Language, new Action<string>(@class.method_3));
			if (MonoBehaviourSingleton<EnvironmentUI>.Instantiated)
			{
				HashSet<EEnvironmentUIType> hashSet = Singleton<CustomizationSolverClass>.Instance.GetAvailableEnvironmentUIs(this.profile_0.Side).Select(new Func<GClass3676, EEnvironmentUIType>(GameSettingsTab.Class3211.class3211_0.method_1)).ToHashSet<EEnvironmentUIType>();
				List<bool> list = new List<bool>();
				foreach (EEnvironmentUIType item in GClass866<EEnvironmentUIType>.Values)
				{
					list.Add(hashSet.Contains(item));
				}
				base.ShowEnumDropDownWithAvailability<EEnvironmentUIType>(this._interfaceEnvironmentType, this.gclass1085_0.EnvironmentUiType, list, null, new Action(@class.method_4));
				this.UI.SubscribeState<EEnvironmentUIType>(this.gclass1085_0.EnvironmentUiType, new Action<EEnvironmentUIType>(@class.method_5));
			}
			this.method_0(backEndSession.Profile.Info);
			base.ShowEnumDropDown<EVisibilityMode>(this._quickSlotsDropdown, this.gclass1085_0.QuickSlotsVisibility, "Ui/Settings/Visibility/", null);
			base.ShowEnumDropDown<EVisibilityMode>(this._staminaDropdown, this.gclass1085_0.StaminaVisibility, "Ui/Settings/Visibility/", null);
			base.ShowEnumDropDown<EVisibilityMode>(this._healthDropdown, this.gclass1085_0.HealthVisibility, "Ui/Settings/Visibility/", null);
			base.ShowEnumDropDown<EHealthColorScheme>(this._healthColorDropdown, this.gclass1085_0.HealthColor, "Ui/Settings/ColorScheme/", null);
			base.ShowEnumDropDown<EHighlightScope>(this._highlightScopeDropdown, this.gclass1085_0.HighlightScope, "Ui/Settings/HighlightScope/", null);
			base.ShowEnumDropDown<GClass1085.EPriorityWindowMode>(this._priorityWindowMode, this.gclass1085_0.PriorityWindowMode, "Ui/Settings/PriorityWindowMode/", null);
			base.ShowEnumDropDown<ENotificationTransportType>(this._notificationTypeDropdown, this.gclass1085_0.NotificationTransportType, "Ui/Settings/NotificationType/", null);
			base.ShowEnumDropDown<GClass651.EConnectionType>(this._connectionTypeDropdown, this.gclass1085_0.ConnectionType, "EConnectionType/", null);
			base.ShowEnumDropDown<GClass1085.EItemQuickUseMode>(this._itemUseTypeDropdown, this.gclass1085_0.ItemQuickUseMode, "EItemQuickUseMode/", null);
			base.ShowEnumDropDown<GClass1085.EAutoVaultingUseMode>(this._autoVaultingTypeDropdown, this.gclass1085_0.AutoVaultingMode, "EAutoVaultingUseMode/", null);
			base.ShowEnumDropDown<GClass1085.EContinuousHealMode>(this._continuousHealDropdown, this.gclass1085_0.ContinuousHealMode, "EContinuousHealMode/", null);
			base.ShowEnumDropDown<GClass1085.EWishlistNotificationsType>(this._wishlistNotificationsDropdown, this.gclass1085_0.WishlistNotificationsType, "EWishlistNotificationsType/", null);
			base.ShowEnumDropDown<GClass1085.EAutoAddToWishlist>(this._autoAddToWishlistDropdown, this.gclass1085_0.AutoAddToWishlist, "EAutoAddToWishlist/", null);
			base.ShowEnumDropDown<GClass1085.EQuestItemNotificationMode>(this._questItemNotificationDropdown, this.gclass1085_0.QuestItemNotificationMode, "QuestItemNotificationMode/", null);
			this.UI.SubscribeEvent(this._clearWishlistButton.OnClick, new Action(this.method_4));
			SettingsTab.ShowFakeToggle(this._subtitles);
			SettingsTab.ShowFakeToggle(this._tutorialHints);
			SettingsTab.ShowFakeToggle(this._dontAllowToAddMe);
			SettingsTab.ShowFakeToggle(this._blood);
			SettingsTab.ShowFakeToggle(this._badLanguage);
			base.ShowFakeSlider(this._aimingDeadzone);
			SettingsTab.BindNumberSliderToSetting(this._fov, this.gclass1085_0.FieldOfView, 50f, 75f);
			SettingsTab.BindNumberSliderToSetting(this._headbobbing, this.gclass1085_0.HeadBobbing, 0.2f, 1f, "F1");
			SettingsTab.BindToggleToSetting(this._clearRAM, this.gclass1085_0.AutoEmptyWorkingSet, null);
			SettingsTab.BindToggleToSetting(this._setAffinityToLogicalCores, this.gclass1085_0.SetAffinityToLogicalCores, null);
			SettingsTab.BindToggleToSetting(this._enableHideoutPreload, this.gclass1085_0.EnableHideoutPreload, null);
			SettingsTab.BindToggleToSetting(this._enableStreamerMode, this.gclass1085_0.StreamerModeEnabled, null);
			SettingsTab.BindToggleToSetting(this._enableBlockInvites, this.gclass1085_0.BlockGroupInvites, null);
			SettingsTab.BindToggleToSetting(this._malfunctionVisability, this.gclass1085_0.MalfunctionVisability, null);
			SettingsTab.BindToggleToSetting(this._traderIntermediateScreen, this.gclass1085_0.TradingIntermediateScreen, null);
		}

		// Token: 0x0600F9B7 RID: 63927 RVA: 0x005F5160 File Offset: 0x005F3360
		public void method_0(InfoClass profileInfo)
		{
			GameSettingsTab.Class3213 @class = new GameSettingsTab.Class3213();
			@class.gameSettingsTab_0 = this;
			EMemberCategory selectedMemberCategory = profileInfo.SelectedMemberCategory;
			EMemberCategory memberCategory = profileInfo.MemberCategory;
			@class.availableIconsData = new List<ChatSpecialIconSettings.IconsData>();
			foreach (ChatSpecialIconSettings.IconsData iconsData in this._iconsSettings.IconsSettings)
			{
				if (memberCategory.Is(iconsData.Category) && this._iconsSettings.Priority.Contains(iconsData.Category))
				{
					@class.availableIconsData.Add(iconsData);
				}
			}
			int value = 0;
			for (int j = 0; j < @class.availableIconsData.Count; j++)
			{
				if (@class.availableIconsData[j].Category == selectedMemberCategory)
				{
					value = j;
					IL_BA:
					this.UI.SubscribeEvent<int>(this._profileIcon.OnValueChanged, new Action<int>(@class.method_0));
					this.UI.AddDisposable<DropDownBox>(this._profileIcon);
					this._profileIcon.Show(new Func<IEnumerable<string>>(@class.method_1), null);
					this._profileIcon.UpdateValue(value, false, null, null);
					return;
				}
			}
			goto IL_BA;
		}

		// Token: 0x0600F9B8 RID: 63928 RVA: 0x005F5294 File Offset: 0x005F3494
		public void method_1()
		{
			GameSettingsTab.Class3214 @class = new GameSettingsTab.Class3214();
			@class.languages = LocaleManagerClass.LocaleManagerClass.AvailableLanguages;
			this._interfaceLanguage.Show(new Func<IEnumerable<string>>(@class.method_0), null);
			int num = @class.languages.Keys.IndexOf(this.gclass1085_0.Language);
			if (num >= 0)
			{
				this._interfaceLanguage.UpdateValue(num, false, null, null);
				return;
			}
			this._interfaceLanguage.SetLabelText(this.gclass1085_0.Language);
		}

		// Token: 0x0600F9B9 RID: 63929 RVA: 0x005F5330 File Offset: 0x005F3530
		public Task method_2()
		{
			GameSettingsTab.Struct1181 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gameSettingsTab_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GameSettingsTab.Struct1181>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F9BA RID: 63930 RVA: 0x005F5374 File Offset: 0x005F3574
		public void method_3()
		{
			if (!this._nicknameInput.HasError && this.profile_0 != null && !(this.profile_0.Nickname == this.string_4))
			{
				this.iSession.ChangeNickname(this.profile_0.Id, this.string_4, new Callback<GClass786>(this.method_11));
				return;
			}
		}

		// Token: 0x0600F9BB RID: 63931 RVA: 0x005F53DC File Offset: 0x005F35DC
		public void method_4()
		{
			GameSettingsTab.Class3215 @class = new GameSettingsTab.Class3215();
			@class.gameSettingsTab_0 = this;
			@class.uiContext = ItemUiContext.Instance;
			string description = "Ui/Settings/ClearAllWishlistMessage1".Localized(null) + "\n<color=red>" + "Ui/Settings/ClearAllWishlistMessage2".Localized(null) + "</color>";
			@class.uiContext.ShowMessageWindow(description, new Action(@class.method_0), new Action(GameSettingsTab.Class3211.class3211_0.method_4), null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x0600F9BC RID: 63932 RVA: 0x005F546C File Offset: 0x005F366C
		public override Task TakeSettingsFrom(SharedGameSettingsClass settingsManager)
		{
			GameSettingsTab.Struct1182 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gameSettingsTab_0 = this;
			@struct.settingsManager = settingsManager;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GameSettingsTab.Struct1182>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F9BD RID: 63933 RVA: 0x002208BB File Offset: 0x0021EABB
		public override void Close()
		{
			GClass1076 gclass = this.gclass1076_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass1076_0 = null;
			base.Close();
		}

		// Token: 0x0600F9BE RID: 63934 RVA: 0x005F54B8 File Offset: 0x005F36B8
		public void method_5(bool hideStreamerName)
		{
			if (this.gclass1076_0.IsStreamerModeActive && hideStreamerName)
			{
				this._nicknameInput.HideSymbolCountLabel(true);
				this._nicknameInput.SetTextWithoutNotify("STREAMER");
			}
			else
			{
				this._nicknameInput.HideSymbolCountLabel(false);
				this._nicknameInput.SetTextWithoutNotify(this.string_4);
			}
			this.method_6();
		}

		// Token: 0x0600F9BF RID: 63935 RVA: 0x005F5518 File Offset: 0x005F3718
		public void method_6()
		{
			this._changeNicknameButton.Interactable = (!this._nicknameInput.HasError.Value && !this.gclass1076_0.IsStreamerModeActive && this.profile_0 != null && this.string_4 != this.profile_0.Nickname);
		}

		// Token: 0x0600F9C0 RID: 63936 RVA: 0x005F5570 File Offset: 0x005F3770
		public void method_7(long date)
		{
			if (EFTDateTimeClass.NowUnix > (double)date)
			{
				return;
			}
			this.nullable_0 = new DateTime?(EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)date));
			this._nicknameInput.ShowMessage(string.Format("NicknameCanBeChangedAfter".Localized(null), this.nullable_0.Value.ToString("d/MM/yyyy H:mm:ss")), true, ENicknameError.NicknameChangeTimeout);
			this._nicknameBlocker.SetActive(true);
		}

		// Token: 0x0600F9C2 RID: 63938 RVA: 0x002208E3 File Offset: 0x0021EAE3
		[CompilerGenerated]
		public void method_8(string x)
		{
			this.string_4 = x;
			this.method_6();
		}

		// Token: 0x0600F9C3 RID: 63939 RVA: 0x002208F2 File Offset: 0x0021EAF2
		[CompilerGenerated]
		public void method_9(string x)
		{
			this.method_5(false);
		}

		// Token: 0x0600F9C4 RID: 63940 RVA: 0x002208FB File Offset: 0x0021EAFB
		[CompilerGenerated]
		public void method_10(string x)
		{
			this.string_4 = x;
			this.method_5(true);
		}

		// Token: 0x0600F9C5 RID: 63941 RVA: 0x005F55DC File Offset: 0x005F37DC
		[CompilerGenerated]
		public void method_11(Result<GClass786> changeNicknameResult)
		{
			this._nicknameInput.DeSelect();
			if (string.IsNullOrEmpty(changeNicknameResult.Error))
			{
				this.profile_0.Info.NicknameChangeDate = (long)changeNicknameResult.Value.NicknameChangeDate;
				this.method_7(this.profile_0.Info.NicknameChangeDate);
				UnityEngine.Debug.Log("Nickname changed to " + this.string_4);
				return;
			}
			if (EBackendErrorCode.NicknameChangeTimeout.EqualsToInt(changeNicknameResult.ErrorCode))
			{
				this.method_7(this.profile_0.Info.NicknameChangeDate);
				return;
			}
			this._nicknameInput.ShowErrorFromCode(changeNicknameResult.ErrorCode);
		}

		// Token: 0x0400BF4C RID: 48972
		private const string string_1 = "Not available in raid";

		// Token: 0x0400BF4D RID: 48973
		private const string string_2 = "NicknameCanBeChangedAfter";

		// Token: 0x0400BF4E RID: 48974
		private const string string_3 = "Not available in alpha";

		// Token: 0x0400BF4F RID: 48975
		private const int int_0 = 50;

		// Token: 0x0400BF50 RID: 48976
		private const int int_1 = 75;

		// Token: 0x0400BF51 RID: 48977
		private const float float_0 = 0.2f;

		// Token: 0x0400BF52 RID: 48978
		private const float float_1 = 1f;

		// Token: 0x0400BF53 RID: 48979
		[SerializeField]
		private DropDownBox _interfaceLanguage;

		// Token: 0x0400BF54 RID: 48980
		[SerializeField]
		private DropDownBox _interfaceEnvironmentType;

		// Token: 0x0400BF55 RID: 48981
		[SerializeField]
		private DropDownBox _profileIcon;

		// Token: 0x0400BF56 RID: 48982
		[SerializeField]
		private DropDownBox _quickSlotsDropdown;

		// Token: 0x0400BF57 RID: 48983
		[SerializeField]
		private DropDownBox _staminaDropdown;

		// Token: 0x0400BF58 RID: 48984
		[SerializeField]
		private DropDownBox _healthDropdown;

		// Token: 0x0400BF59 RID: 48985
		[SerializeField]
		private DropDownBox _healthColorDropdown;

		// Token: 0x0400BF5A RID: 48986
		[SerializeField]
		private DropDownBox _highlightScopeDropdown;

		// Token: 0x0400BF5B RID: 48987
		[SerializeField]
		private DropDownBox _priorityWindowMode;

		// Token: 0x0400BF5C RID: 48988
		[SerializeField]
		private DropDownBox _notificationTypeDropdown;

		// Token: 0x0400BF5D RID: 48989
		[SerializeField]
		private DropDownBox _itemUseTypeDropdown;

		// Token: 0x0400BF5E RID: 48990
		[SerializeField]
		private DropDownBox _autoVaultingTypeDropdown;

		// Token: 0x0400BF5F RID: 48991
		[SerializeField]
		private DropDownBox _continuousHealDropdown;

		// Token: 0x0400BF60 RID: 48992
		[SerializeField]
		private DropDownBox _connectionTypeDropdown;

		// Token: 0x0400BF61 RID: 48993
		[SerializeField]
		private DropDownBox _wishlistNotificationsDropdown;

		// Token: 0x0400BF62 RID: 48994
		[SerializeField]
		private DropDownBox _autoAddToWishlistDropdown;

		// Token: 0x0400BF63 RID: 48995
		[SerializeField]
		private DropDownBox _questItemNotificationDropdown;

		// Token: 0x0400BF64 RID: 48996
		[SerializeField]
		private UpdatableToggle _subtitles;

		// Token: 0x0400BF65 RID: 48997
		[SerializeField]
		private UpdatableToggle _tutorialHints;

		// Token: 0x0400BF66 RID: 48998
		[SerializeField]
		private UpdatableToggle _dontAllowToAddMe;

		// Token: 0x0400BF67 RID: 48999
		[SerializeField]
		private UpdatableToggle _clearRAM;

		// Token: 0x0400BF68 RID: 49000
		[SerializeField]
		private UpdatableToggle _setAffinityToLogicalCores;

		// Token: 0x0400BF69 RID: 49001
		[SerializeField]
		private UpdatableToggle _enableHideoutPreload;

		// Token: 0x0400BF6A RID: 49002
		[SerializeField]
		private UpdatableToggle _enableStreamerMode;

		// Token: 0x0400BF6B RID: 49003
		[SerializeField]
		private UpdatableToggle _enableBlockInvites;

		// Token: 0x0400BF6C RID: 49004
		[SerializeField]
		private UpdatableToggle _malfunctionVisability;

		// Token: 0x0400BF6D RID: 49005
		[SerializeField]
		private UpdatableToggle _traderIntermediateScreen;

		// Token: 0x0400BF6E RID: 49006
		[SerializeField]
		private SelectSlider _aimingDeadzone;

		// Token: 0x0400BF6F RID: 49007
		[SerializeField]
		private NumberSlider _fov;

		// Token: 0x0400BF70 RID: 49008
		[SerializeField]
		private NumberSlider _headbobbing;

		// Token: 0x0400BF71 RID: 49009
		[SerializeField]
		private UpdatableToggle _blood;

		// Token: 0x0400BF72 RID: 49010
		[SerializeField]
		private UpdatableToggle _badLanguage;

		// Token: 0x0400BF73 RID: 49011
		[SerializeField]
		private DefaultUIButton _editInterfaceLayout;

		// Token: 0x0400BF74 RID: 49012
		[SerializeField]
		private ValidationInputField _nicknameInput;

		// Token: 0x0400BF75 RID: 49013
		[SerializeField]
		private DefaultUIButton _changeNicknameButton;

		// Token: 0x0400BF76 RID: 49014
		[SerializeField]
		private DefaultUiButtonNewStyle _clearWishlistButton;

		// Token: 0x0400BF77 RID: 49015
		[SerializeField]
		private GameObject _nicknameBlocker;

		// Token: 0x0400BF78 RID: 49016
		[SerializeField]
		private SettingsTab.ElementBlocker _streamerModeBlocker;

		// Token: 0x0400BF79 RID: 49017
		[SerializeField]
		private SettingsTab.ElementBlocker _subtitlesBlocker;

		// Token: 0x0400BF7A RID: 49018
		[SerializeField]
		private SettingsTab.ElementBlocker _tutorialHintsBlocker;

		// Token: 0x0400BF7B RID: 49019
		[SerializeField]
		private SettingsTab.ElementBlocker _bloodBlocker;

		// Token: 0x0400BF7C RID: 49020
		[SerializeField]
		private UiElementBlocker[] _inRaidBlockers;

		// Token: 0x0400BF7D RID: 49021
		[SerializeField]
		private ChatSpecialIconSettings _iconsSettings;

		// Token: 0x0400BF7E RID: 49022
		private DateTime? nullable_0;

		// Token: 0x0400BF7F RID: 49023
		private GClass1085 gclass1085_0;

		// Token: 0x0400BF80 RID: 49024
		private GClass1076 gclass1076_0;

		// Token: 0x0400BF81 RID: 49025
		private ISession iSession;

		// Token: 0x0400BF82 RID: 49026
		private Profile profile_0;

		// Token: 0x0400BF83 RID: 49027
		private string string_4;

		// Token: 0x020036AC RID: 13996
		[CompilerGenerated]
		[Serializable]
		public class Class3211
		{
			// Token: 0x06015202 RID: 86530 RVA: 0x0025D848 File Offset: 0x0025BA48
			public void method_0()
			{
				UnityEngine.Debug.Log("Let's edit interface layout");
			}

			// Token: 0x06015203 RID: 86531 RVA: 0x0025D854 File Offset: 0x0025BA54
			public EEnvironmentUIType method_1(GClass3676 item)
			{
				return item.EnvironmentUIType;
			}

			// Token: 0x06015204 RID: 86532 RVA: 0x0070C6F8 File Offset: 0x0070A8F8
			public string method_2(ChatSpecialIconSettings.IconsData data)
			{
				return string.Concat(new string[]
				{
					string.Format("<sprite index={0} color=white>", ChatSpecialIconSettings.GetAtlasIconId(data.Category)),
					"<color=",
					data.IconColor.GetRichTextColor(),
					">",
					data.Category.Localized(EStringCase.None),
					"</color>"
				});
			}

			// Token: 0x06015205 RID: 86533 RVA: 0x0025D85C File Offset: 0x0025BA5C
			public string method_3(KeyValuePair<string, string> x)
			{
				return x.Key.Localized(null);
			}

			// Token: 0x06015206 RID: 86534 RVA: 0x0025D86B File Offset: 0x0025BA6B
			public void method_4()
			{
			}

			// Token: 0x04011E15 RID: 73237
			public static readonly GameSettingsTab.Class3211 class3211_0 = new GameSettingsTab.Class3211();

			// Token: 0x04011E16 RID: 73238
			public static UnityAction unityAction_0;

			// Token: 0x04011E17 RID: 73239
			public static Func<GClass3676, EEnvironmentUIType> func_0;

			// Token: 0x04011E18 RID: 73240
			public static Func<ChatSpecialIconSettings.IconsData, string> func_1;

			// Token: 0x04011E19 RID: 73241
			public static Func<KeyValuePair<string, string>, string> func_2;

			// Token: 0x04011E1A RID: 73242
			public static Action action_0;
		}

		// Token: 0x020036AD RID: 13997
		[CompilerGenerated]
		public class Class3212
		{
			// Token: 0x06015208 RID: 86536 RVA: 0x0025D875 File Offset: 0x0025BA75
			public void method_0(bool x)
			{
				this.gameSettingsTab_0.method_6();
			}

			// Token: 0x06015209 RID: 86537 RVA: 0x0025D882 File Offset: 0x0025BA82
			public void method_1(bool x)
			{
				this.gameSettingsTab_0.method_5(true);
			}

			// Token: 0x0601520A RID: 86538 RVA: 0x0070C764 File Offset: 0x0070A964
			public void method_2(int index)
			{
				this.gameSettingsTab_0.gclass1085_0.Language.Value = this.languages.ElementAt(index).Key;
			}

			// Token: 0x0601520B RID: 86539 RVA: 0x0025D890 File Offset: 0x0025BA90
			public void method_3(string _)
			{
				this.gameSettingsTab_0.method_2().HandleExceptions();
			}

			// Token: 0x0601520C RID: 86540 RVA: 0x0025D8A2 File Offset: 0x0025BAA2
			public void method_4()
			{
				this.gameSettingsTab_0.SetLoadingStatus(false);
			}

			// Token: 0x0601520D RID: 86541 RVA: 0x0025D8B0 File Offset: 0x0025BAB0
			public void method_5(EEnvironmentUIType x)
			{
				this.method_6(x).HandleExceptions();
			}

			// Token: 0x0601520E RID: 86542 RVA: 0x0070C79C File Offset: 0x0070A99C
			public Task method_6(EEnvironmentUIType x)
			{
				GameSettingsTab.Class3212.Struct1180 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class3212_0 = this;
				@struct.x = x;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<GameSettingsTab.Class3212.Struct1180>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x04011E1B RID: 73243
			public GameSettingsTab gameSettingsTab_0;

			// Token: 0x04011E1C RID: 73244
			public IDictionary<string, string> languages;

			// Token: 0x02003AE0 RID: 15072
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1180 : IAsyncStateMachine
			{
				// Token: 0x06016207 RID: 90631 RVA: 0x0073C354 File Offset: 0x0073A554
				public void MoveNext()
				{
					int num = this.int_0;
					GameSettingsTab.Class3212 @class = this.class3212_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num != 0)
						{
							@class.gameSettingsTab_0._interfaceEnvironmentType.Interactable = false;
							if (!MonoBehaviourSingleton<EnvironmentUI>.Instantiated)
							{
								goto IL_8B;
							}
							taskAwaiter_ = MonoBehaviourSingleton<EnvironmentUI>.Instance.SetEnvironmentAsync(this.x).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, GameSettingsTab.Class3212.Struct1180>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter);
							this.int_0 = -1;
						}
						taskAwaiter_.GetResult();
						IL_8B:
						@class.gameSettingsTab_0._interfaceEnvironmentType.Interactable = true;
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x06016208 RID: 90632 RVA: 0x00269DFA File Offset: 0x00267FFA
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012CC1 RID: 76993
				public int int_0;

				// Token: 0x04012CC2 RID: 76994
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012CC3 RID: 76995
				public GameSettingsTab.Class3212 class3212_0;

				// Token: 0x04012CC4 RID: 76996
				public EEnvironmentUIType x;

				// Token: 0x04012CC5 RID: 76997
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}

		// Token: 0x020036AE RID: 13998
		[CompilerGenerated]
		public class Class3213
		{
			// Token: 0x06015210 RID: 86544 RVA: 0x0070C7E8 File Offset: 0x0070A9E8
			public void method_0(int index)
			{
				EMemberCategory category = this.availableIconsData[index].Category;
				this.gameSettingsTab_0.gclass1085_0.SelectedMemberCategory.SetValue(category);
			}

			// Token: 0x06015211 RID: 86545 RVA: 0x0025D8C6 File Offset: 0x0025BAC6
			public IEnumerable<string> method_1()
			{
				return this.availableIconsData.Select(new Func<ChatSpecialIconSettings.IconsData, string>(GameSettingsTab.Class3211.class3211_0.method_2)).ToArray<string>();
			}

			// Token: 0x04011E1D RID: 73245
			public List<ChatSpecialIconSettings.IconsData> availableIconsData;

			// Token: 0x04011E1E RID: 73246
			public GameSettingsTab gameSettingsTab_0;
		}

		// Token: 0x020036AF RID: 13999
		[CompilerGenerated]
		public class Class3214
		{
			// Token: 0x06015213 RID: 86547 RVA: 0x0025D8FF File Offset: 0x0025BAFF
			public IEnumerable<string> method_0()
			{
				return this.languages.Select(new Func<KeyValuePair<string, string>, string>(GameSettingsTab.Class3211.class3211_0.method_3)).ToArray<string>();
			}

			// Token: 0x04011E1F RID: 73247
			public IDictionary<string, string> languages;
		}

		// Token: 0x020036B0 RID: 14000
		[CompilerGenerated]
		public class Class3215
		{
			// Token: 0x06015215 RID: 86549 RVA: 0x0070C820 File Offset: 0x0070AA20
			public void method_0()
			{
				foreach (MongoID templateId in this.gameSettingsTab_0.profile_0.WishlistManager.UserItems.Keys.ToArray<MongoID>())
				{
					this.uiContext.RemoveFromWishList(templateId);
				}
			}

			// Token: 0x04011E20 RID: 73248
			public GameSettingsTab gameSettingsTab_0;

			// Token: 0x04011E21 RID: 73249
			public ItemUiContext uiContext;
		}
	}
}
