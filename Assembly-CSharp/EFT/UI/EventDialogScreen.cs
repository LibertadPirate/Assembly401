using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Audio.ConfiguredAudioPlayer;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D61 RID: 7521
	public class EventDialogScreen : BaseDialogScreen<EventDialogScreen.GClass3863, EventDialogScreen>
	{
		// Token: 0x170027C6 RID: 10182
		// (get) Token: 0x0600E65B RID: 58971 RVA: 0x002114E0 File Offset: 0x0020F6E0
		public override bool CanHandleInput
		{
			get
			{
				return !this._dialogWindow.IsTypingText && base.CanHandleInput;
			}
		}

		// Token: 0x0600E65C RID: 58972 RVA: 0x005AC1D8 File Offset: 0x005AA3D8
		public override void Show(EventDialogScreen.GClass3863 controller)
		{
			this.profile_0 = controller.Profile;
			this.mongoID_0 = controller.DialogId;
			this.iSession = controller.Session;
			this.dialogController = controller.DialogController;
			this.gclass3669_0 = new GClass3669(this.dialogController, this.iSession);
			this.UI.SubscribeEvent(this._quitButton.onClick, new UnityAction(this.method_9));
			this.UI.SubscribeEvent(this._mapButton.onClick, new UnityAction(this.method_4));
			this.UI.AddDisposable<EventDialogWindow>(this._dialogWindow);
			this.UI.AddDisposable<DialogImagePanel>(this._dialogImage);
			this.UI.AddDisposable<TextGameStatsPanel>(this._statsPanel);
			this.UI.AddDisposable<GClass3669>(this.gclass3669_0);
			this.method_7();
			this.method_5();
			this.ShowGameObject(false);
		}

		// Token: 0x0600E65D RID: 58973 RVA: 0x002114F7 File Offset: 0x0020F6F7
		public void method_4()
		{
			if (this._mapPanel.gameObject.activeSelf)
			{
				this._mapPanel.Close();
				return;
			}
			this._mapPanel.Show(this.dialogController);
		}

		// Token: 0x0600E65E RID: 58974 RVA: 0x005AC2CC File Offset: 0x005AA4CC
		public void method_5()
		{
			this.dialogController.OnActionFinished += this.method_8;
			this.gclass3669_0.OnSkipTypeWriter += this._dialogWindow.SkipTypeWriter;
			this.gclass3669_0.OnStartTypeWriter += this._dialogWindow.OnStartTypeWriter;
			this.dialogController.OnDialogChanged += this.method_6;
			this.UI.AddDisposable(new Action(this.method_10));
			this.UI.AddDisposable(new Action(this.method_11));
			this.UI.AddDisposable(new Action(this.method_12));
			this.UI.AddDisposable(new Action(this.method_13));
			Profile.TraderInfo traderInfo = this.profile_0.TradersInfo["6864e812f9fe664cb8b8e152"];
			this._dialogWindow.Show(this.dialogController, traderInfo, this.gclass3669_0);
			this._dialogImage.Show(this.iSession, this.gclass3669_0);
			this._statsPanel.Show(this.dialogController);
			this.dialogController.StartDialog("6864e812f9fe664cb8b8e152", new MongoID?(this.mongoID_0), this.gclass3669_0);
		}

		// Token: 0x0600E65F RID: 58975 RVA: 0x005AC41C File Offset: 0x005AA61C
		public void method_6(GClass3620 dialog)
		{
			MongoID? mongoID = (dialog != null) ? new MongoID?(dialog.Id) : null;
			MongoID b = this.mongoID_0;
			bool flag = mongoID != null && (mongoID == null || mongoID.GetValueOrDefault() == b);
			this._statsPanel.gameObject.SetActive(!flag);
			this._mapButton.gameObject.SetActive(!flag);
			this._quitButton.gameObject.SetActive(!flag);
			this._dialogWindow.SetHistoryButtonVisible(!flag);
		}

		// Token: 0x0600E660 RID: 58976 RVA: 0x005AC4BC File Offset: 0x005AA6BC
		public void method_7()
		{
			GInterface61 ginterface = this.ginterface61_0;
			if (ginterface != null)
			{
				ginterface.Release(false, null);
			}
			BetterAudio betterAudio;
			if (MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
			{
				this.ginterface61_0 = new GClass1046(this.gclass3669_0, this.dialogController, this._audioClipData);
				this.ginterface61_0.Initialize();
				return;
			}
			UnityEngine.Debug.LogWarning("betterAudio not exist, can't initialize sound");
		}

		// Token: 0x0600E661 RID: 58977 RVA: 0x00211528 File Offset: 0x0020F728
		public void method_8(GClass3629 action)
		{
			if (action.Type == GClass3629.EActionType.QuitAction)
			{
				this.method_9();
			}
		}

		// Token: 0x0600E662 RID: 58978 RVA: 0x00211539 File Offset: 0x0020F739
		public void method_9()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600E663 RID: 58979 RVA: 0x00211546 File Offset: 0x0020F746
		public override void Close()
		{
			this._mapPanel.Close();
			GInterface61 ginterface = this.ginterface61_0;
			if (ginterface != null)
			{
				ginterface.Release(true, null);
			}
			this.ginterface61_0 = null;
			base.Close();
		}

		// Token: 0x0600E665 RID: 58981 RVA: 0x0021157B File Offset: 0x0020F77B
		[CompilerGenerated]
		public void method_10()
		{
			this.dialogController.OnActionFinished -= this.method_8;
		}

		// Token: 0x0600E666 RID: 58982 RVA: 0x00211594 File Offset: 0x0020F794
		[CompilerGenerated]
		public void method_11()
		{
			this.gclass3669_0.OnSkipTypeWriter -= this._dialogWindow.SkipTypeWriter;
		}

		// Token: 0x0600E667 RID: 58983 RVA: 0x002115B2 File Offset: 0x0020F7B2
		[CompilerGenerated]
		public void method_12()
		{
			this.gclass3669_0.OnStartTypeWriter -= this._dialogWindow.OnStartTypeWriter;
		}

		// Token: 0x0600E668 RID: 58984 RVA: 0x002115D0 File Offset: 0x0020F7D0
		[CompilerGenerated]
		public void method_13()
		{
			this.dialogController.OnDialogChanged -= this.method_6;
		}

		// Token: 0x0400AE57 RID: 44631
		[SerializeField]
		private EventDialogWindow _dialogWindow;

		// Token: 0x0400AE58 RID: 44632
		[SerializeField]
		private DialogImagePanel _dialogImage;

		// Token: 0x0400AE59 RID: 44633
		[SerializeField]
		private TextGameStatsPanel _statsPanel;

		// Token: 0x0400AE5A RID: 44634
		[SerializeField]
		private Button _mapButton;

		// Token: 0x0400AE5B RID: 44635
		[SerializeField]
		private Button _quitButton;

		// Token: 0x0400AE5C RID: 44636
		[SerializeField]
		private TextGameMapPanel _mapPanel;

		// Token: 0x0400AE5D RID: 44637
		[SerializeField]
		private AudioClipDataConfigurator _audioClipData;

		// Token: 0x0400AE5E RID: 44638
		private Profile profile_0;

		// Token: 0x0400AE5F RID: 44639
		private ISession iSession;

		// Token: 0x0400AE60 RID: 44640
		private MongoID mongoID_0;

		// Token: 0x0400AE61 RID: 44641
		private GClass3669 gclass3669_0;

		// Token: 0x0400AE62 RID: 44642
		private GInterface61 ginterface61_0;

		// Token: 0x020033BA RID: 13242
		public class GClass3863 : CurrentScreenSingletonClass.GClass3861<EventDialogScreen.GClass3863, EventDialogScreen>
		{
			// Token: 0x06014936 RID: 84278 RVA: 0x0025766A File Offset: 0x0025586A
			public GClass3863(Profile profile, ISession session, GClass3617 dialogController, MongoID dialogId)
			{
				this.Profile = profile;
				this.Session = session;
				this.DialogController = (GClass3619)dialogController;
				this.DialogId = dialogId;
			}

			// Token: 0x1700338A RID: 13194
			// (get) Token: 0x06014937 RID: 84279 RVA: 0x00257694 File Offset: 0x00255894
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.EventDialog;
				}
			}

			// Token: 0x1700338B RID: 13195
			// (get) Token: 0x06014938 RID: 84280 RVA: 0x00257698 File Offset: 0x00255898
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014939 RID: 84281 RVA: 0x006F3270 File Offset: 0x006F1470
			public override void CloseAction(bool moveForward)
			{
				EventDialogScreen.GClass3863.Struct996 @struct;
				@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
				@struct.gclass3863_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncVoidMethodBuilder_0.Start<EventDialogScreen.GClass3863.Struct996>(ref @struct);
			}

			// Token: 0x0601493A RID: 84282 RVA: 0x0025769B File Offset: 0x0025589B
			[CompilerGenerated]
			[DebuggerHidden]
			public void method_11(bool moveForward)
			{
				base.CloseAction(moveForward);
			}

			// Token: 0x040113E4 RID: 70628
			public readonly Profile Profile;

			// Token: 0x040113E5 RID: 70629
			public readonly MongoID DialogId;

			// Token: 0x040113E6 RID: 70630
			public readonly ISession Session;

			// Token: 0x040113E7 RID: 70631
			public readonly GClass3619 DialogController;
		}
	}
}
