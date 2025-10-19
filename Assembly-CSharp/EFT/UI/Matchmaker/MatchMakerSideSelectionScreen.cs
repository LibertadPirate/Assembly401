using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using DG.Tweening;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Health;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FFE RID: 8190
	public class MatchMakerSideSelectionScreen : MatchmakerEftScreen<MatchMakerSideSelectionScreen.GClass3919, MatchMakerSideSelectionScreen>
	{
		// Token: 0x17002A3B RID: 10811
		// (get) Token: 0x0600FD9D RID: 64925 RVA: 0x00223960 File Offset: 0x00221B60
		public static Color32 Color32_0
		{
			get
			{
				return new Color32(byte.MaxValue, 210, 169, byte.MaxValue);
			}
		}

		// Token: 0x17002A3C RID: 10812
		// (get) Token: 0x0600FD9E RID: 64926 RVA: 0x0022397B File Offset: 0x00221B7B
		public double Double_0
		{
			get
			{
				return this.profile_1.Info.SavageLockTime - (double)EFTDateTimeClass.UtcNowUnixInt;
			}
		}

		// Token: 0x17002A3D RID: 10813
		// (get) Token: 0x0600FD9F RID: 64927 RVA: 0x00602C00 File Offset: 0x00600E00
		public bool Boolean_0
		{
			get
			{
				string text;
				double num;
				return this.Double_0 < 0.0 && !this.bool_3 && !this.MatchmakerPlayersController.HasLockedScav(out text, out num);
			}
		}

		// Token: 0x17002A3E RID: 10814
		// (get) Token: 0x0600FDA0 RID: 64928 RVA: 0x00223994 File Offset: 0x00221B94
		public double Double_1
		{
			get
			{
				return this.MatchmakerPlayersController.GroupPlayers.Select(new Func<GroupPlayerViewModelClass, double>(MatchMakerSideSelectionScreen.Class3325.class3325_0.method_0)).Max();
			}
		}

		// Token: 0x0600FDA1 RID: 64929 RVA: 0x00602C3C File Offset: 0x00600E3C
		public void Awake()
		{
			this.canvasGroup_0 = this._healthPanel.GetOrAddComponent<CanvasGroup>();
			this._pmcButton.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_13));
			this._savagesButton.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_14));
			this._randomButton.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_15));
			this._savagesBigButton.onClick.AddListener(new UnityAction(this.method_16));
			this._pmcBigButton.onClick.AddListener(new UnityAction(this.method_17));
			EventTrigger orAddComponent = this._pmcBigButton.GetOrAddComponent<EventTrigger>();
			EventTrigger orAddComponent2 = this._pmcButton.GetOrAddComponent<EventTrigger>();
			EventTrigger.Entry entry = new EventTrigger.Entry
			{
				eventID = EventTriggerType.PointerEnter
			};
			EventTrigger.Entry entry2 = new EventTrigger.Entry
			{
				eventID = EventTriggerType.PointerExit
			};
			entry.callback.AddListener(new UnityAction<BaseEventData>(this.method_6));
			entry2.callback.AddListener(new UnityAction<BaseEventData>(this.method_7));
			orAddComponent.triggers.Add(entry);
			orAddComponent.triggers.Add(entry2);
			orAddComponent2.triggers.Add(entry);
			orAddComponent2.triggers.Add(entry2);
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_18));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_19));
		}

		// Token: 0x0600FDA2 RID: 64930 RVA: 0x002239CA File Offset: 0x00221BCA
		public override void Show(MatchMakerSideSelectionScreen.GClass3919 controller)
		{
			base.Show(controller);
			this.Show(controller.Session, controller.RaidSettings, controller.HealthController, controller.InventoryController);
		}

		// Token: 0x0600FDA3 RID: 64931 RVA: 0x00602DBC File Offset: 0x00600FBC
		public void Show(ISession session, RaidSettings raidSettings, IHealthController healthController, InventoryController inventoryController)
		{
			this.profile_0 = session.Profile;
			this.profile_1 = session.ProfileOfPet;
			this.esideType_0 = raidSettings.Side;
			this.ihealthController_0 = healthController;
			this.inventoryController_0 = inventoryController;
			this.ShowGameObject(false);
			switch (raidSettings.Side)
			{
			case ESideType.Pmc:
				this._pmcButton.Boolean_0 = true;
				break;
			case ESideType.Savage:
				this._savagesButton.Boolean_0 = this.Boolean_0;
				if (!this.Boolean_0)
				{
					this._pmcButton.Boolean_0 = true;
				}
				break;
			case ESideType.Random:
				this._randomButton.Boolean_0 = true;
				break;
			default:
				throw new ArgumentOutOfRangeException("side", raidSettings.Side, null);
			}
			this._healthPanel.SetParametersVisibility(false);
			this.method_8(false, true);
			this._randomButton.gameObject.SetActive(false);
			this._randomIcon.gameObject.SetActive(false);
			this.method_7(null);
			this.method_11();
			this.method_12(this.esideType_0);
			this._pmcModelView.Show(this.profile_0, null, new Action(MatchMakerSideSelectionScreen.Class3325.class3325_0.method_1), 0.3f, null, true).HandleExceptions();
			this.UI.AddDisposable<PlayerModelView>(this._pmcModelView);
			this._savageModelView.Show(this.profile_1, null, new Action(MatchMakerSideSelectionScreen.Class3325.class3325_0.method_2), 5f, null, true).HandleExceptions();
			this.UI.AddDisposable<PlayerModelView>(this._savageModelView);
			this._healthPanel.Show(this.ihealthController_0, this.inventoryController_0.Inventory, this.profile_0.Skills, null);
			this.UI.AddDisposable<InventoryScreenHealthPanel>(this._healthPanel);
			this.profile_0.Info.OnBanChanged += this.method_5;
			this.method_5(EBanType.Online);
			this.UI.AddDisposable(new Action(this.method_20));
		}

		// Token: 0x0600FDA4 RID: 64932 RVA: 0x00602FE8 File Offset: 0x006011E8
		public void method_5(EBanType banType = EBanType.Online)
		{
			if (banType != EBanType.Online)
			{
				return;
			}
			VOIPBanDataClass ban = this.profile_0.Info.GetBan(EBanType.Online);
			this.bool_3 = (ban != null);
		}

		// Token: 0x0600FDA5 RID: 64933 RVA: 0x002239F1 File Offset: 0x00221BF1
		public void method_6(BaseEventData eventData = null)
		{
			this.method_8(this.esideType_0 == ESideType.Pmc && this.bool_1, false);
		}

		// Token: 0x0600FDA6 RID: 64934 RVA: 0x00223A0B File Offset: 0x00221C0B
		public void method_7(BaseEventData eventData = null)
		{
			this.method_8(false, false);
		}

		// Token: 0x0600FDA7 RID: 64935 RVA: 0x00603018 File Offset: 0x00601218
		public void Update()
		{
			if (this.esideType_0 == ESideType.Pmc)
			{
				float normalized = this.ihealthController_0.GetBodyPartHealth(EBodyPart.Common, true).Normalized;
				IEnumerable<IEffect> source = this.ihealthController_0.GetAllActiveEffects(EBodyPart.Common).Where(new Func<IEffect, bool>(MatchMakerSideSelectionScreen.Class3325.class3325_0.method_3));
				bool flag = normalized <= 0.5f || source.Any<IEffect>();
				bool flag2 = (double)normalized <= 0.9 && !flag;
				this.bool_1 = (flag || flag2);
				this.method_9(this._lowHealthWarning, flag && !this.bool_2 && this._pmcModelView.LoadingComplete, false);
				this.method_9(this._notFullHealthWarning, flag2 && !this.bool_2 && this._pmcModelView.LoadingComplete, false);
			}
			else
			{
				this.method_9(this._lowHealthWarning, false, false);
				this.method_9(this._notFullHealthWarning, false, false);
			}
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			DateTime t = this.dateTime_0.AddSeconds(0.25);
			if (!(utcNow < t) && !(utcNow == this.dateTime_0))
			{
				this.dateTime_0 = utcNow;
				this.method_11();
				return;
			}
		}

		// Token: 0x0600FDA8 RID: 64936 RVA: 0x00223A15 File Offset: 0x00221C15
		public void method_8(bool visibility, bool instantly = false)
		{
			this.bool_2 = visibility;
			this.method_9(this.canvasGroup_0, visibility, instantly);
		}

		// Token: 0x0600FDA9 RID: 64937 RVA: 0x00603154 File Offset: 0x00601354
		public void method_9(CanvasGroup warning, bool visibility, bool instantly = false)
		{
			float num = visibility ? 1f : 0f;
			float alpha = warning.alpha;
			if (num.Equals(alpha))
			{
				return;
			}
			warning.DOKill(false);
			if (!instantly)
			{
				warning.DOFade(num, 0.3f);
				return;
			}
			warning.alpha = num;
		}

		// Token: 0x0600FDAA RID: 64938 RVA: 0x006031A4 File Offset: 0x006013A4
		public MatchMakerSideSelectionScreen.EScavLockReason method_10()
		{
			MatchMakerSideSelectionScreen.EScavLockReason result = MatchMakerSideSelectionScreen.EScavLockReason.None;
			string text;
			double num;
			if (this.bool_3)
			{
				result = MatchMakerSideSelectionScreen.EScavLockReason.OnlineBan;
			}
			else if (this.MatchmakerPlayersController.GroupPlayers.Count > 4)
			{
				result = MatchMakerSideSelectionScreen.EScavLockReason.GroupTooBig;
			}
			else if (this.MatchmakerPlayersController.HasLockedScav(out text, out num))
			{
				result = ((this.MatchmakerPlayersController.GroupPlayers.Count == 1) ? MatchMakerSideSelectionScreen.EScavLockReason.ScavNotReadySolo : MatchMakerSideSelectionScreen.EScavLockReason.ScavNotReadyGroup);
			}
			return result;
		}

		// Token: 0x0600FDAB RID: 64939 RVA: 0x00603200 File Offset: 0x00601400
		public void method_11()
		{
			bool boolean_ = this.Boolean_0;
			this._savageBlocker.alpha = (boolean_ ? 1f : 0.3f);
			this._savageBlocker.interactable = boolean_;
			if (!this.Boolean_0)
			{
				MatchMakerSideSelectionScreen.EScavLockReason escavLockReason = this.method_10();
				int num;
				int num2;
				int num3;
				TimeSpan.FromSeconds(this.Double_1).Deconstruct(out num, out num2, out num3);
				int num4 = num;
				int num5 = num2;
				int num6 = num3;
				string text = string.Empty;
				if (escavLockReason != MatchMakerSideSelectionScreen.EScavLockReason.ScavNotReadyGroup)
				{
					if (escavLockReason - MatchMakerSideSelectionScreen.EScavLockReason.OnlineBan <= 1)
					{
						text = escavLockReason.LocalizedEnum(null);
					}
					else
					{
						text = string.Format("{0:D2}:{1:D2}:{2:D2}", num4, num5, num6);
					}
				}
				else
				{
					text = escavLockReason.LocalizedEnum(null) + string.Format("\r\n{0:D2}:{1:D2}:{2:D2}", num4, num5, num6);
				}
				this._savageBlockMessage.SetMonospaceText(text, true);
				this._savageBlockMessage.SetMonospaceText(this.bool_3 ? "Exhibition/BlockedMessage".Localized(null) : text, true);
			}
			this._savageBlockMessage.gameObject.SetActive(!boolean_);
			this._savagesButton.SpawnedObject.interactable = boolean_;
			this._hairLight.color = (boolean_ ? MatchMakerSideSelectionScreen.Color32_0 : new Color32(byte.MaxValue, 0, 0, byte.MaxValue));
			this._mainLight.intensity = (float)(boolean_ ? 8 : 1);
			this._downLight.intensity = (float)(boolean_ ? 8 : 1);
			this._savagesBigButton.gameObject.SetActive(boolean_);
			if (!boolean_ && this._savagesButton.Boolean_0)
			{
				this._savagesButton.Boolean_0 = false;
				this._pmcButton.Boolean_0 = true;
				return;
			}
		}

		// Token: 0x0600FDAC RID: 64940 RVA: 0x006033B8 File Offset: 0x006015B8
		public void method_12(ESideType side)
		{
			this.esideType_0 = side;
			switch (side)
			{
			case ESideType.Pmc:
				this._sideDescriptionText.text = ((this.profile_0.Info.Side == EPlayerSide.Bear) ? "BEAR Matchmaker".Localized(null) : "USEC Matchmaker".Localized(null));
				break;
			case ESideType.Savage:
				this._sideDescriptionText.text = "Savage matchmaker".Localized(null);
				break;
			case ESideType.Random:
				break;
			default:
				throw new ArgumentOutOfRangeException("side", side, null);
			}
			this.method_6(null);
		}

		// Token: 0x0600FDAD RID: 64941 RVA: 0x00223A2C File Offset: 0x00221C2C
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

		// Token: 0x0600FDAE RID: 64942 RVA: 0x00223A57 File Offset: 0x00221C57
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600FDAF RID: 64943 RVA: 0x00223A5C File Offset: 0x00221C5C
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600FDB0 RID: 64944 RVA: 0x00223A5F File Offset: 0x00221C5F
		public override void Close()
		{
			this.method_8(false, true);
			this.method_9(this._notFullHealthWarning, false, true);
			this.method_9(this._lowHealthWarning, false, true);
			base.Close();
		}

		// Token: 0x0600FDB2 RID: 64946 RVA: 0x00223A93 File Offset: 0x00221C93
		[CompilerGenerated]
		public void method_13(bool arg)
		{
			if (arg)
			{
				this.method_12(ESideType.Pmc);
			}
		}

		// Token: 0x0600FDB3 RID: 64947 RVA: 0x00223A9F File Offset: 0x00221C9F
		[CompilerGenerated]
		public void method_14(bool arg)
		{
			if (arg)
			{
				this.method_12(ESideType.Savage);
			}
		}

		// Token: 0x0600FDB4 RID: 64948 RVA: 0x00223AAB File Offset: 0x00221CAB
		[CompilerGenerated]
		public void method_15(bool arg)
		{
			if (arg)
			{
				this.method_12(ESideType.Random);
			}
		}

		// Token: 0x0600FDB5 RID: 64949 RVA: 0x00223AB7 File Offset: 0x00221CB7
		[CompilerGenerated]
		public void method_16()
		{
			this._savagesButton.SpawnedObject.Boolean_0 = true;
			this.method_12(ESideType.Savage);
		}

		// Token: 0x0600FDB6 RID: 64950 RVA: 0x00223AD1 File Offset: 0x00221CD1
		[CompilerGenerated]
		public void method_17()
		{
			this._pmcButton.SpawnedObject.Boolean_0 = true;
			this.method_12(ESideType.Pmc);
		}

		// Token: 0x0600FDB7 RID: 64951 RVA: 0x00223AEB File Offset: 0x00221CEB
		[CompilerGenerated]
		public void method_18()
		{
			this.ScreenController.UpdateSideSelection(this.esideType_0);
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FDB8 RID: 64952 RVA: 0x00223B09 File Offset: 0x00221D09
		[CompilerGenerated]
		public void method_19()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FDB9 RID: 64953 RVA: 0x00223B16 File Offset: 0x00221D16
		[CompilerGenerated]
		public void method_20()
		{
			this.profile_0.Info.OnBanChanged -= this.method_5;
		}

		// Token: 0x0400C2C9 RID: 49865
		private const float float_0 = 0.25f;

		// Token: 0x0400C2CA RID: 49866
		private const float float_1 = 0.3f;

		// Token: 0x0400C2CB RID: 49867
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C2CC RID: 49868
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C2CD RID: 49869
		[SerializeField]
		private TMP_Text _savageBlockMessage;

		// Token: 0x0400C2CE RID: 49870
		[SerializeField]
		private TextMeshProUGUI _sideDescriptionText;

		// Token: 0x0400C2CF RID: 49871
		[SerializeField]
		private CanvasGroup _savageBlocker;

		// Token: 0x0400C2D0 RID: 49872
		[SerializeField]
		private CanvasGroup _lowHealthWarning;

		// Token: 0x0400C2D1 RID: 49873
		[SerializeField]
		private CanvasGroup _notFullHealthWarning;

		// Token: 0x0400C2D2 RID: 49874
		[SerializeField]
		private UIAnimatedToggleSpawner _randomButton;

		// Token: 0x0400C2D3 RID: 49875
		[SerializeField]
		private UIAnimatedToggleSpawner _savagesButton;

		// Token: 0x0400C2D4 RID: 49876
		[SerializeField]
		private UIAnimatedToggleSpawner _pmcButton;

		// Token: 0x0400C2D5 RID: 49877
		[SerializeField]
		private Button _savagesBigButton;

		// Token: 0x0400C2D6 RID: 49878
		[SerializeField]
		private Button _pmcBigButton;

		// Token: 0x0400C2D7 RID: 49879
		[SerializeField]
		private PlayerModelView _pmcModelView;

		// Token: 0x0400C2D8 RID: 49880
		[SerializeField]
		private PlayerModelView _savageModelView;

		// Token: 0x0400C2D9 RID: 49881
		[SerializeField]
		private InventoryScreenHealthPanel _healthPanel;

		// Token: 0x0400C2DA RID: 49882
		[SerializeField]
		private Image _randomIcon;

		// Token: 0x0400C2DB RID: 49883
		[SerializeField]
		private Light _mainLight;

		// Token: 0x0400C2DC RID: 49884
		[SerializeField]
		private Light _hairLight;

		// Token: 0x0400C2DD RID: 49885
		[SerializeField]
		private Light _downLight;

		// Token: 0x0400C2DE RID: 49886
		private DateTime dateTime_0;

		// Token: 0x0400C2DF RID: 49887
		private Profile profile_0;

		// Token: 0x0400C2E0 RID: 49888
		private Profile profile_1;

		// Token: 0x0400C2E1 RID: 49889
		private ESideType esideType_0;

		// Token: 0x0400C2E2 RID: 49890
		private IHealthController ihealthController_0;

		// Token: 0x0400C2E3 RID: 49891
		private InventoryController inventoryController_0;

		// Token: 0x0400C2E4 RID: 49892
		private bool bool_1;

		// Token: 0x0400C2E5 RID: 49893
		private bool bool_2;

		// Token: 0x0400C2E6 RID: 49894
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400C2E7 RID: 49895
		private bool bool_3;

		// Token: 0x02003751 RID: 14161
		public enum EScavLockReason
		{
			// Token: 0x04012029 RID: 73769
			None,
			// Token: 0x0401202A RID: 73770
			ScavNotReadySolo,
			// Token: 0x0401202B RID: 73771
			ScavNotReadyGroup,
			// Token: 0x0401202C RID: 73772
			OnlineBan,
			// Token: 0x0401202D RID: 73773
			GroupTooBig
		}

		// Token: 0x02003752 RID: 14162
		public class GClass3919 : GClass3912<MatchMakerSideSelectionScreen.GClass3919, MatchMakerSideSelectionScreen>
		{
			// Token: 0x170034E9 RID: 13545
			// (get) Token: 0x0601546D RID: 87149 RVA: 0x0025F450 File Offset: 0x0025D650
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.SelectRaidSide;
				}
			}

			// Token: 0x170034EA RID: 13546
			// (get) Token: 0x0601546E RID: 87150 RVA: 0x0025F454 File Offset: 0x0025D654
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0601546F RID: 87151 RVA: 0x0025F457 File Offset: 0x0025D657
			public GClass3919(ISession session, ref RaidSettings raidSettings, IHealthController healthController, InventoryController inventoryController, MatchmakerPlayerControllerClass matchmakerController) : base(matchmakerController, session.SessionMode)
			{
				this.Session = session;
				this.RaidSettings = raidSettings;
				this.HealthController = healthController;
				this.InventoryController = inventoryController;
			}

			// Token: 0x06015470 RID: 87152 RVA: 0x0025F485 File Offset: 0x0025D685
			public void UpdateSideSelection(ESideType side)
			{
				this.RaidSettings.Side = side;
			}

			// Token: 0x0401202E RID: 73774
			public readonly ISession Session;

			// Token: 0x0401202F RID: 73775
			public readonly RaidSettings RaidSettings;

			// Token: 0x04012030 RID: 73776
			public readonly IHealthController HealthController;

			// Token: 0x04012031 RID: 73777
			public readonly InventoryController InventoryController;
		}

		// Token: 0x02003753 RID: 14163
		[CompilerGenerated]
		[Serializable]
		public class Class3325
		{
			// Token: 0x06015473 RID: 87155 RVA: 0x0025F4A7 File Offset: 0x0025D6A7
			public double method_0(GroupPlayerViewModelClass player)
			{
				return player.Info.SavageLockTime - (double)EFTDateTimeClass.UtcNowUnixInt;
			}

			// Token: 0x06015474 RID: 87156 RVA: 0x0025F4BB File Offset: 0x0025D6BB
			public void method_1()
			{
			}

			// Token: 0x06015475 RID: 87157 RVA: 0x0025F4BD File Offset: 0x0025D6BD
			public void method_2()
			{
			}

			// Token: 0x06015476 RID: 87158 RVA: 0x0025F4BF File Offset: 0x0025D6BF
			public bool method_3(IEffect effect)
			{
				return !(effect is GInterface334) && !(effect is GInterface336);
			}

			// Token: 0x04012032 RID: 73778
			public static readonly MatchMakerSideSelectionScreen.Class3325 class3325_0 = new MatchMakerSideSelectionScreen.Class3325();

			// Token: 0x04012033 RID: 73779
			public static Func<GroupPlayerViewModelClass, double> func_0;

			// Token: 0x04012034 RID: 73780
			public static Action action_0;

			// Token: 0x04012035 RID: 73781
			public static Action action_1;

			// Token: 0x04012036 RID: 73782
			public static Func<IEffect, bool> func_1;
		}
	}
}
