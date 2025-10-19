using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FB4 RID: 8116
	public class SessionResultStatistics : EftScreen<SessionResultStatistics.GClass3911, SessionResultStatistics>
	{
		// Token: 0x0600FA69 RID: 64105 RVA: 0x00221161 File Offset: 0x0021F361
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_4));
		}

		// Token: 0x0600FA6A RID: 64106 RVA: 0x0022119B File Offset: 0x0021F39B
		public override void Show(SessionResultStatistics.GClass3911 controller)
		{
			this.Show(controller.Profile, controller.Location);
		}

		// Token: 0x0600FA6B RID: 64107 RVA: 0x005F91C8 File Offset: 0x005F73C8
		public void Show(Profile profile, LocationSettingsClass.Location location)
		{
			this.ShowGameObject(false);
			this._nextButton.Interactable = true;
			this._backButton.Interactable = true;
			int num;
			this._locationName.text = (TransitControllerAbstractClass.IsTransit(profile.Id, out num) ? "SessionResult/General".Localized(null) : location.LocalizedName);
			this._statsSpawn.method_0(profile, profile.EftStats.SessionCounters, StatisticsSpawn.EStatisticsType.Session);
		}

		// Token: 0x0600FA6C RID: 64108 RVA: 0x002211AF File Offset: 0x0021F3AF
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
			this.ScreenController.CloseScreen();
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600FA6D RID: 64109 RVA: 0x002211DA File Offset: 0x0021F3DA
		public override void Close()
		{
			this._statsSpawn.Close();
			base.Close();
		}

		// Token: 0x0600FA6F RID: 64111 RVA: 0x002211F5 File Offset: 0x0021F3F5
		[CompilerGenerated]
		public void method_3()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FA70 RID: 64112 RVA: 0x00221202 File Offset: 0x0021F402
		[CompilerGenerated]
		public void method_4()
		{
			this._nextButton.Interactable = false;
			this._backButton.Interactable = false;
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0400C053 RID: 49235
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C054 RID: 49236
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C055 RID: 49237
		[SerializeField]
		private StatisticsSpawn _statsSpawn;

		// Token: 0x0400C056 RID: 49238
		[SerializeField]
		private CustomTextMeshProUGUI _locationName;

		// Token: 0x020036E2 RID: 14050
		public class GClass3911 : GClass3900<SessionResultStatistics.GClass3911, SessionResultStatistics>
		{
			// Token: 0x170034B1 RID: 13489
			// (get) Token: 0x060152F0 RID: 86768 RVA: 0x0025E2D6 File Offset: 0x0025C4D6
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.SessionStatistics;
				}
			}

			// Token: 0x170034B2 RID: 13490
			// (get) Token: 0x060152F1 RID: 86769 RVA: 0x0025E2DA File Offset: 0x0025C4DA
			public override bool MainEnvironment
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170034B3 RID: 13491
			// (get) Token: 0x060152F2 RID: 86770 RVA: 0x0025E2DD File Offset: 0x0025C4DD
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034B4 RID: 13492
			// (get) Token: 0x060152F3 RID: 86771 RVA: 0x0025E2E0 File Offset: 0x0025C4E0
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034B5 RID: 13493
			// (get) Token: 0x060152F4 RID: 86772 RVA: 0x0025E2E3 File Offset: 0x0025C4E3
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060152F5 RID: 86773 RVA: 0x0025E2E6 File Offset: 0x0025C4E6
			public GClass3911(Profile profile, LocationSettingsClass.Location location)
			{
				this.Profile = profile;
				this.Location = location;
			}

			// Token: 0x04011EC7 RID: 73415
			public readonly Profile Profile;

			// Token: 0x04011EC8 RID: 73416
			public readonly LocationSettingsClass.Location Location;
		}

		// Token: 0x020036E3 RID: 14051
		public class GClass3857
		{
			// Token: 0x04011EC9 RID: 73417
			public readonly List<ProfileStats.GClass787> StatItems = new List<ProfileStats.GClass787>();

			// Token: 0x04011ECA RID: 73418
			public string Caption;

			// Token: 0x04011ECB RID: 73419
			public Sprite Icon;

			// Token: 0x04011ECC RID: 73420
			public StatisticsSpawn.EStatGroupLayoutType LayoutType;
		}
	}
}
