using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Dialogs;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D5F RID: 7519
	[UsedImplicitly]
	public class EventDialogWindow : TraderDialogWindow
	{
		// Token: 0x170027C5 RID: 10181
		// (get) Token: 0x0600E647 RID: 58951 RVA: 0x002113B7 File Offset: 0x0020F5B7
		// (set) Token: 0x0600E648 RID: 58952 RVA: 0x002113BF File Offset: 0x0020F5BF
		public bool IsTypingText { get; set; }

		// Token: 0x0600E649 RID: 58953 RVA: 0x002113C8 File Offset: 0x0020F5C8
		public void Show(GClass3619 dialogController, Profile.TraderInfo traderInfo, GClass3669 mediaController)
		{
			base.ShowGameObject();
			this.gclass3669_0 = mediaController;
			if (this._optionsCanvasGroup == null)
			{
				this._optionsCanvasGroup = base.GetComponent<CanvasGroup>();
			}
			this.mappedStatVariable_0 = GClass3743.MockLocationData;
			base.Show(dialogController, traderInfo);
		}

		// Token: 0x0600E64A RID: 58954 RVA: 0x00211404 File Offset: 0x0020F604
		public void SetHistoryButtonVisible(bool isVisible)
		{
			this._historyButton.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600E64B RID: 58955 RVA: 0x005ABE94 File Offset: 0x005AA094
		public override void SetDialogActive(bool isActive)
		{
			this.bool_0 = !isActive;
			if (!isActive)
			{
				this.method_5().HandleExceptions();
				return;
			}
			GClass3620 currentDialog = this._dialogController.CurrentDialog;
			bool flag;
			if (currentDialog == null)
			{
				flag = false;
			}
			else
			{
				GClass3625 gclass = currentDialog.Lines.FirstOrDefault<GClass3625>();
				EDialogSide? edialogSide = (gclass != null) ? new EDialogSide?(gclass.DialogSide) : null;
				flag = (edialogSide.GetValueOrDefault() == EDialogSide.Player & edialogSide != null);
			}
			if (flag)
			{
				this.method_6().HandleExceptions();
			}
		}

		// Token: 0x0600E64C RID: 58956 RVA: 0x00211417 File Offset: 0x0020F617
		public override void Redraw(GClass3620 dialog)
		{
			this.method_3();
			this.method_2(dialog).HandleExceptions();
		}

		// Token: 0x0600E64D RID: 58957 RVA: 0x005ABF10 File Offset: 0x005AA110
		public override void AssembleRows(GClass3620 dialog)
		{
			int num = 0;
			int count = this._rowsSpawned.Count;
			foreach (GClass3625 gclass in dialog.Lines)
			{
				if (gclass.DialogSide != EDialogSide.Npc)
				{
					TraderDialogWindowOptionRow traderDialogWindowOptionRow = (num < count) ? this._rowsSpawned[num] : base.AddLine();
					this._stateDisposable.AddDisposable<TraderDialogWindowOptionRow>(traderDialogWindowOptionRow);
					traderDialogWindowOptionRow.Show(gclass);
					num++;
				}
			}
			this._optionsCanvasGroup.interactable = false;
			this._optionsCanvasGroup.alpha = 0f;
			this._optionsCanvasGroup.blocksRaycasts = false;
		}

		// Token: 0x0600E64E RID: 58958 RVA: 0x005ABFCC File Offset: 0x005AA1CC
		public Task method_2(GClass3620 dialog)
		{
			EventDialogWindow.Struct993 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.eventDialogWindow_0 = this;
			@struct.dialog = dialog;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EventDialogWindow.Struct993>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E64F RID: 58959 RVA: 0x005AC018 File Offset: 0x005AA218
		public void method_3()
		{
			if (this._locationNameText == null)
			{
				return;
			}
			int variableValue = this._dialogController.GetVariableValue(this.mappedStatVariable_0.Id);
			string localizedVariableValue = this.mappedStatVariable_0.GetLocalizedVariableValue(variableValue);
			this._locationNameText.SetText(localizedVariableValue, true);
		}

		// Token: 0x0600E650 RID: 58960 RVA: 0x005AC068 File Offset: 0x005AA268
		public void OnStartTypeWriter(string text)
		{
			EventDialogWindow.Struct992 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.eventDialogWindow_0 = this;
			@struct.text = text;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<EventDialogWindow.Struct992>(ref @struct);
		}

		// Token: 0x0600E651 RID: 58961 RVA: 0x005AC0A8 File Offset: 0x005AA2A8
		public Task<bool> method_4(string text)
		{
			EventDialogWindow.Struct995 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.eventDialogWindow_0 = this;
			@struct.text = text;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EventDialogWindow.Struct995>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E652 RID: 58962 RVA: 0x005AC0F4 File Offset: 0x005AA2F4
		public Task<bool> method_5()
		{
			EventDialogWindow.Struct991 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.eventDialogWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EventDialogWindow.Struct991>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E653 RID: 58963 RVA: 0x005AC138 File Offset: 0x005AA338
		public Task<bool> method_6()
		{
			EventDialogWindow.Struct994 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.eventDialogWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EventDialogWindow.Struct994>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E654 RID: 58964 RVA: 0x0021142B File Offset: 0x0020F62B
		public void method_7()
		{
			if (this.tweener_0 != null && this.tweener_0.IsActive())
			{
				this.tweener_0.Kill(false);
			}
			this.tweener_0 = null;
		}

		// Token: 0x0600E655 RID: 58965 RVA: 0x00211455 File Offset: 0x0020F655
		public void SkipTypeWriter()
		{
			if (this._typeWriterComponent != null && this.IsTypingText)
			{
				this._typeWriterComponent.CompleteTyping();
			}
		}

		// Token: 0x0600E656 RID: 58966 RVA: 0x00211478 File Offset: 0x0020F678
		public override void Close()
		{
			this.method_7();
			this.IsTypingText = false;
			base.Close();
		}

		// Token: 0x0400AE4D RID: 44621
		[SerializeField]
		private float _optionsFadeTime = 0.25f;

		// Token: 0x0400AE4E RID: 44622
		[SerializeField]
		private TypeWriterComponent _typeWriterComponent;

		// Token: 0x0400AE4F RID: 44623
		[SerializeField]
		private TextMeshProUGUI _locationNameText;

		// Token: 0x0400AE50 RID: 44624
		private GClass3669 gclass3669_0;

		// Token: 0x0400AE51 RID: 44625
		private Tweener tweener_0;

		// Token: 0x0400AE52 RID: 44626
		private MappedStatVariable mappedStatVariable_0;

		// Token: 0x0400AE53 RID: 44627
		private bool bool_0;

		// Token: 0x0400AE54 RID: 44628
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x020033B1 RID: 13233
		[CompilerGenerated]
		public class Class2744
		{
			// Token: 0x06014920 RID: 84256 RVA: 0x00257568 File Offset: 0x00255768
			public void method_0()
			{
				this.tcs.TrySetResult(false);
			}

			// Token: 0x06014921 RID: 84257 RVA: 0x00257577 File Offset: 0x00255777
			public void method_1()
			{
				if (this.completed)
				{
					return;
				}
				this.completed = true;
				this.tcs.TrySetResult(true);
			}

			// Token: 0x040113B7 RID: 70583
			public TaskCompletionSource<bool> tcs;

			// Token: 0x040113B8 RID: 70584
			public bool completed;
		}

		// Token: 0x020033B2 RID: 13234
		[CompilerGenerated]
		public class Class2745
		{
			// Token: 0x06014923 RID: 84259 RVA: 0x0025759E File Offset: 0x0025579E
			public void method_0()
			{
				this.tcs.TrySetCanceled();
			}

			// Token: 0x06014924 RID: 84260 RVA: 0x002575AC File Offset: 0x002557AC
			public void method_1()
			{
				this.tcs.TrySetResult(true);
			}

			// Token: 0x06014925 RID: 84261 RVA: 0x002575BB File Offset: 0x002557BB
			public void method_2()
			{
				this.tcs.TrySetResult(false);
			}

			// Token: 0x040113B9 RID: 70585
			public TaskCompletionSource<bool> tcs;
		}

		// Token: 0x020033B3 RID: 13235
		[CompilerGenerated]
		public class Class2746
		{
			// Token: 0x06014927 RID: 84263 RVA: 0x002575D2 File Offset: 0x002557D2
			public void method_0()
			{
				this.tcs.TrySetCanceled();
			}

			// Token: 0x06014928 RID: 84264 RVA: 0x002575E0 File Offset: 0x002557E0
			public void method_1()
			{
				this.tcs.TrySetResult(true);
			}

			// Token: 0x06014929 RID: 84265 RVA: 0x002575EF File Offset: 0x002557EF
			public void method_2()
			{
				this.tcs.TrySetResult(false);
			}

			// Token: 0x040113BA RID: 70586
			public TaskCompletionSource<bool> tcs;
		}
	}
}
