using System;
using System.Collections;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E78 RID: 7800
	public class ProfileLoadingScreen : EftScreen<ProfileLoadingScreen.GClass3884, ProfileLoadingScreen>
	{
		// Token: 0x0600F0BA RID: 61626 RVA: 0x002197DB File Offset: 0x002179DB
		public override void Show(ProfileLoadingScreen.GClass3884 controller)
		{
			this.Show(true);
		}

		// Token: 0x0600F0BB RID: 61627 RVA: 0x002197E4 File Offset: 0x002179E4
		public void Show(bool loading)
		{
			this.method_3(false);
			this.ShowGameObject(true);
			this._loadingPanel.gameObject.SetActive(loading);
			this._errorPanel.gameObject.SetActive(!loading);
		}

		// Token: 0x0600F0BC RID: 61628 RVA: 0x00219819 File Offset: 0x00217A19
		public void method_3(bool isLiving)
		{
			this._statusField.text = (isLiving ? "Leaving the game..." : "Profile data loading...").Localized(null);
		}

		// Token: 0x0600F0BD RID: 61629 RVA: 0x0021983B File Offset: 0x00217A3B
		public static IEnumerator smethod_0(Action autoHideAction)
		{
			ProfileLoadingScreen.Class2997 @class = new ProfileLoadingScreen.Class2997(0);
			@class.autoHideAction = autoHideAction;
			return @class;
		}

		// Token: 0x0600F0BE RID: 61630 RVA: 0x0021984A File Offset: 0x00217A4A
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0400B789 RID: 46985
		private const string string_0 = "Profile data loading...";

		// Token: 0x0400B78A RID: 46986
		private const string string_1 = "Leaving the game...";

		// Token: 0x0400B78B RID: 46987
		[SerializeField]
		private RectTransform _loadingPanel;

		// Token: 0x0400B78C RID: 46988
		[SerializeField]
		private RectTransform _errorPanel;

		// Token: 0x0400B78D RID: 46989
		[SerializeField]
		private CustomTextMeshProUGUI _statusField;

		// Token: 0x02003566 RID: 13670
		public class GClass3884 : CurrentScreenSingletonClass.GClass3861<ProfileLoadingScreen.GClass3884, ProfileLoadingScreen>
		{
			// Token: 0x1700344A RID: 13386
			// (get) Token: 0x06014E8B RID: 85643 RVA: 0x0025B0A2 File Offset: 0x002592A2
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.ProfileLoading;
				}
			}

			// Token: 0x1700344B RID: 13387
			// (get) Token: 0x06014E8C RID: 85644 RVA: 0x0025B0A5 File Offset: 0x002592A5
			public override bool MainEnvironment
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700344C RID: 13388
			// (get) Token: 0x06014E8D RID: 85645 RVA: 0x0025B0A8 File Offset: 0x002592A8
			public override EShadingStateSwitcher ShadingType
			{
				get
				{
					return EShadingStateSwitcher.Default;
				}
			}

			// Token: 0x1700344D RID: 13389
			// (get) Token: 0x06014E8E RID: 85646 RVA: 0x0025B0AB File Offset: 0x002592AB
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700344E RID: 13390
			// (get) Token: 0x06014E8F RID: 85647 RVA: 0x0025B0AE File Offset: 0x002592AE
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700344F RID: 13391
			// (get) Token: 0x06014E90 RID: 85648 RVA: 0x0025B0B1 File Offset: 0x002592B1
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003450 RID: 13392
			// (get) Token: 0x06014E91 RID: 85649 RVA: 0x0025B0B4 File Offset: 0x002592B4
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003451 RID: 13393
			// (get) Token: 0x06014E92 RID: 85650 RVA: 0x0025B0B7 File Offset: 0x002592B7
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x06014E93 RID: 85651 RVA: 0x0025B0BA File Offset: 0x002592BA
			public void SetLivingStatus(bool isLiving)
			{
				this.Gparam_0.method_3(isLiving);
			}
		}
	}
}
