using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F85 RID: 8069
	[UsedImplicitly]
	public class TraderDialogWindow : UIElement
	{
		// Token: 0x0600F8B7 RID: 63671 RVA: 0x005F1430 File Offset: 0x005EF630
		public void Show(GClass3619 dialogController, Profile.TraderInfo traderInfo)
		{
			TraderDialogWindow.Class3176 @class = new TraderDialogWindow.Class3176();
			@class.dialogController = dialogController;
			@class.traderDialogWindow_0 = this;
			this.UI.Dispose();
			this.UI.AddDisposable<CompositeDisposableClass>(this._stateDisposable);
			this.UI.SubscribeEvent<bool>(this._historyButton.OnToggle, new Action<bool>(this.method_0));
			this._dialogController = @class.dialogController;
			BackendConfigSettingsClass.TraderSettings settings = traderInfo.Settings;
			if (this._traderName)
			{
				this._traderName.text = settings.Nickname.Localized(null);
			}
			if (this._linesIcon != null)
			{
				settings.GetAndAssignAvatar(this._linesIcon, base.CancellationToken);
			}
			@class.dialogController.OnDialogChanged += this.Redraw;
			@class.dialogController.OnBlockDialog += this.method_1;
			@class.dialogController.OnSetDialogActive += this.SetDialogActive;
			this.UI.AddDisposable(new Action(@class.method_0));
			this.Redraw(@class.dialogController.CurrentDialog);
		}

		// Token: 0x0600F8B8 RID: 63672 RVA: 0x0021FDF0 File Offset: 0x0021DFF0
		public void HideHistory()
		{
			this._historyButton.SetValueSilently(false);
			this._dialogHistoryView.Close();
		}

		// Token: 0x0600F8B9 RID: 63673 RVA: 0x0021FE09 File Offset: 0x0021E009
		public void method_0(bool isActive)
		{
			if (isActive)
			{
				this._dialogHistoryView.Show(this._dialogController.History);
				return;
			}
			this._dialogHistoryView.Close();
		}

		// Token: 0x0600F8BA RID: 63674 RVA: 0x0021FE30 File Offset: 0x0021E030
		public virtual void SetDialogActive(bool isActive)
		{
			if (isActive)
			{
				base.ShowGameObject();
				return;
			}
			base.HideGameObject();
		}

		// Token: 0x0600F8BB RID: 63675 RVA: 0x005F1558 File Offset: 0x005EF758
		public virtual void Redraw(GClass3620 dialog)
		{
			this._stateDisposable.Dispose();
			this._stateDisposable.AddDisposable(new Action(this.HideHistory));
			if (dialog == null)
			{
				this.SetDialogActive(false);
				return;
			}
			base.ShowGameObject();
			GClass3625 lastNpcLine = this._dialogController.LastNpcLine;
			string text;
			if (lastNpcLine != null)
			{
				if ((text = lastNpcLine.LineTextConstructor.GetDialogLine()) != null)
				{
					goto IL_58;
				}
			}
			text = string.Empty;
			IL_58:
			string sourceText = text;
			this._traderText.SetText(sourceText, true);
			GClass3625 gclass = dialog.Lines.FirstOrDefault<GClass3625>();
			if (gclass != null && gclass.DialogSide == EDialogSide.Player)
			{
				this.AssembleRows(dialog);
			}
		}

		// Token: 0x0600F8BC RID: 63676 RVA: 0x005F15EC File Offset: 0x005EF7EC
		public virtual void AssembleRows(GClass3620 dialog)
		{
			int num = 0;
			int count = this._rowsSpawned.Count;
			foreach (GClass3625 gclass in dialog.Lines)
			{
				if (gclass.DialogSide != EDialogSide.Npc)
				{
					TraderDialogWindowOptionRow traderDialogWindowOptionRow = (num < count) ? this._rowsSpawned[num] : this.AddLine();
					this._stateDisposable.AddDisposable<TraderDialogWindowOptionRow>(traderDialogWindowOptionRow);
					traderDialogWindowOptionRow.Show(gclass);
					num++;
				}
			}
			this._optionsCanvasGroup.interactable = true;
			this._optionsCanvasGroup.alpha = 1f;
			this._optionsCanvasGroup.blocksRaycasts = true;
		}

		// Token: 0x0600F8BD RID: 63677 RVA: 0x005F16A8 File Offset: 0x005EF8A8
		public TraderDialogWindowOptionRow AddLine()
		{
			TraderDialogWindowOptionRow traderDialogWindowOptionRow = UnityEngine.Object.Instantiate<TraderDialogWindowOptionRow>(this._dialogRow, this._linesContainer, false);
			this._rowsSpawned.Add(traderDialogWindowOptionRow);
			return traderDialogWindowOptionRow;
		}

		// Token: 0x0600F8BE RID: 63678 RVA: 0x0021FE42 File Offset: 0x0021E042
		public void method_1()
		{
			this._optionsCanvasGroup.interactable = false;
			this._optionsCanvasGroup.alpha = 0.5f;
			this._optionsCanvasGroup.blocksRaycasts = false;
		}

		// Token: 0x0400BE92 RID: 48786
		[SerializeField]
		private TraderDialogHistoryView _dialogHistoryView;

		// Token: 0x0400BE93 RID: 48787
		[SerializeField]
		protected ToggleButton _historyButton;

		// Token: 0x0400BE94 RID: 48788
		[SerializeField]
		private TraderDialogWindowOptionRow _dialogRow;

		// Token: 0x0400BE95 RID: 48789
		[SerializeField]
		protected TextMeshProUGUI _traderText;

		// Token: 0x0400BE96 RID: 48790
		[SerializeField]
		private TextMeshProUGUI _traderName;

		// Token: 0x0400BE97 RID: 48791
		[SerializeField]
		private Image _linesIcon;

		// Token: 0x0400BE98 RID: 48792
		[SerializeField]
		private RectTransform _linesContainer;

		// Token: 0x0400BE99 RID: 48793
		[SerializeField]
		protected CanvasGroup _optionsCanvasGroup;

		// Token: 0x0400BE9A RID: 48794
		protected GClass3619 _dialogController;

		// Token: 0x0400BE9B RID: 48795
		protected readonly CompositeDisposableClass _stateDisposable = new CompositeDisposableClass();

		// Token: 0x0400BE9C RID: 48796
		protected readonly List<TraderDialogWindowOptionRow> _rowsSpawned = new List<TraderDialogWindowOptionRow>();

		// Token: 0x02003685 RID: 13957
		[CompilerGenerated]
		public class Class3176
		{
			// Token: 0x06015192 RID: 86418 RVA: 0x0070B600 File Offset: 0x00709800
			public void method_0()
			{
				this.dialogController.OnDialogChanged -= this.traderDialogWindow_0.Redraw;
				this.dialogController.OnBlockDialog -= this.traderDialogWindow_0.method_1;
				this.dialogController.OnSetDialogActive -= this.traderDialogWindow_0.SetDialogActive;
			}

			// Token: 0x04011DAC RID: 73132
			public GClass3619 dialogController;

			// Token: 0x04011DAD RID: 73133
			public TraderDialogWindow traderDialogWindow_0;
		}
	}
}
