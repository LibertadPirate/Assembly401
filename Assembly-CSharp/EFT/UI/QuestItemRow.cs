using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F25 RID: 7973
	public class QuestItemRow : MonoBehaviour
	{
		// Token: 0x0600F5AB RID: 62891 RVA: 0x005E9514 File Offset: 0x005E7714
		public void Show(QuestClass quest, Item item, bool isTargetLocation, Action onClick)
		{
			QuestItemRow.Class3129 @class = new QuestItemRow.Class3129();
			@class.onClick = onClick;
			this._label.text = "<b>" + quest.Template.Name + "</b> — " + item.LocalizedName();
			this._background.color = (isTargetLocation ? this._actualBackground : this._defaultBackground);
			this._button.OnClick.AddListener(new UnityAction(@class.method_0));
		}

		// Token: 0x0600F5AC RID: 62892 RVA: 0x005E9594 File Offset: 0x005E7794
		public Task FadeOut()
		{
			QuestItemRow.Struct1154 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.questItemRow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<QuestItemRow.Struct1154>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400BC9F RID: 48287
		[SerializeField]
		private TMP_Text _label;

		// Token: 0x0400BCA0 RID: 48288
		[SerializeField]
		private DefaultUIButton _button;

		// Token: 0x0400BCA1 RID: 48289
		[SerializeField]
		private Graphic _background;

		// Token: 0x0400BCA2 RID: 48290
		[SerializeField]
		private Color _defaultBackground;

		// Token: 0x0400BCA3 RID: 48291
		[SerializeField]
		private Color _actualBackground;

		// Token: 0x0400BCA4 RID: 48292
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x02003638 RID: 13880
		[CompilerGenerated]
		public class Class3129
		{
			// Token: 0x060150C1 RID: 86209 RVA: 0x0025CC01 File Offset: 0x0025AE01
			public void method_0()
			{
				Action action = this.onClick;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011C93 RID: 72851
			public Action onClick;
		}
	}
}
