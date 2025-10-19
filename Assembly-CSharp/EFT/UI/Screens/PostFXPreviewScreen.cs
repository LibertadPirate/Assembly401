using System;
using EFT.InputSystem;
using EFT.UI.Settings;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Screens
{
	// Token: 0x02001FC9 RID: 8137
	public class PostFXPreviewScreen : UIScreen
	{
		// Token: 0x0600FADF RID: 64223 RVA: 0x0022171B File Offset: 0x0021F91B
		public void Awake()
		{
			this._applyButton.OnClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x0600FAE0 RID: 64224 RVA: 0x005F9894 File Offset: 0x005F7A94
		public void Show(SettingsScreen.GClass3895 settingsController)
		{
			UIEventSystem.Instance.Enable();
			this.ginterface495_0 = settingsController;
			this._postFXTab.gameObject.SetActive(true);
			this._applyButton.gameObject.SetActive(true);
			this._postFXTab.Show(settingsController.TempSettings.PostFx, null);
			GradingPostFX postFX = CameraClass.Instance.PostFX;
			if (postFX != null)
			{
				this.gclass1073_0 = new GClass1073(postFX);
				this.gclass1073_0.BindTo(settingsController.TempSettings.PostFx, true);
			}
			this.ShowGameObject(false);
		}

		// Token: 0x0600FAE1 RID: 64225 RVA: 0x00221739 File Offset: 0x0021F939
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.method_3();
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FAE2 RID: 64226 RVA: 0x00221751 File Offset: 0x0021F951
		public void method_2()
		{
			this.method_3();
		}

		// Token: 0x0600FAE3 RID: 64227 RVA: 0x00221759 File Offset: 0x0021F959
		public void method_3()
		{
			UIEventSystem.Instance.Disable();
			this.ginterface495_0.RestoreScreen();
			this.Close();
		}

		// Token: 0x0600FAE4 RID: 64228 RVA: 0x00221776 File Offset: 0x0021F976
		public override void Close()
		{
			GClass1073 gclass = this.gclass1073_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass1073_0 = null;
			this._postFXTab.Close();
			base.Close();
		}

		// Token: 0x0400C0B9 RID: 49337
		[SerializeField]
		private PostFXSettingsTab _postFXTab;

		// Token: 0x0400C0BA RID: 49338
		[SerializeField]
		private DefaultUIButton _applyButton;

		// Token: 0x0400C0BB RID: 49339
		private GInterface495<EEftScreenType> ginterface495_0;

		// Token: 0x0400C0BC RID: 49340
		private GClass1073 gclass1073_0;
	}
}
