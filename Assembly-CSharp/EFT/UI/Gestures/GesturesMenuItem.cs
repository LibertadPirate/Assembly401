using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures
{
	// Token: 0x02002070 RID: 8304
	public class GesturesMenuItem : GestureBaseItem
	{
		// Token: 0x17002AB1 RID: 10929
		// (set) Token: 0x06010278 RID: 66168 RVA: 0x00227A33 File Offset: 0x00225C33
		public Sprite Icon
		{
			set
			{
				this._iconImage.sprite = value;
			}
		}

		// Token: 0x17002AB2 RID: 10930
		// (get) Token: 0x06010279 RID: 66169 RVA: 0x00227A41 File Offset: 0x00225C41
		public override int ItemIndex
		{
			get
			{
				return (int)this.Gesture;
			}
		}

		// Token: 0x0601027A RID: 66170 RVA: 0x00616CF0 File Offset: 0x00614EF0
		public void Show(Sprite defaultSubColor, Sprite selectedSubColor, GClass3937 binds)
		{
			this.sprite_0 = defaultSubColor;
			this.sprite_1 = selectedSubColor;
			this.UnderPointerChanged(false);
			ECommand ecommand2;
			int index;
			if (!binds.ContainsValue(this.ItemIndex))
			{
				KeyValuePair<ECommand, int> keyValuePair = new KeyValuePair<ECommand, int>(ECommand.None, 0);
				ECommand ecommand;
				int num;
				keyValuePair.Deconstruct(out ecommand, out num);
				ecommand2 = ecommand;
				index = num;
			}
			else
			{
				KeyValuePair<ECommand, int> keyValuePair = binds.FirstOrDefault(new Func<KeyValuePair<ECommand, int>, bool>(this.method_0));
				ECommand ecommand;
				int num;
				keyValuePair.Deconstruct(out ecommand, out num);
				ecommand2 = ecommand;
				index = num;
			}
			this.ecommand_0 = ecommand2;
			this._commandLabel.text = this.Gesture.ToString().Localized(null);
			base.ShowInternal(this.ecommand_0, index, this._commandLabel.text);
		}

		// Token: 0x0601027B RID: 66171 RVA: 0x00616DA0 File Offset: 0x00614FA0
		public override void BindUpdatedHandler(GesturesMenu.GStruct450 bind)
		{
			if (bind.Index > 0 && bind.Index == this.ItemIndex)
			{
				this.ecommand_0 = bind.Command;
			}
			else if (bind.Command == this.ecommand_0)
			{
				this.ecommand_0 = ECommand.None;
			}
			this._bindLabel.text = this.ecommand_0.ToString();
			this._bindObject.SetActive(this.ecommand_0 > ECommand.None);
		}

		// Token: 0x0601027C RID: 66172 RVA: 0x00227A49 File Offset: 0x00225C49
		public override void UnderPointerChanged(bool isUnderPointer)
		{
			this._backgroundImage.sprite = (isUnderPointer ? this.sprite_1 : this.sprite_0);
		}

		// Token: 0x0601027E RID: 66174 RVA: 0x00227A6F File Offset: 0x00225C6F
		[CompilerGenerated]
		public bool method_0(KeyValuePair<ECommand, int> x)
		{
			return x.Value == this.ItemIndex;
		}

		// Token: 0x0400C68F RID: 50831
		public EInteraction Gesture;

		// Token: 0x0400C690 RID: 50832
		[SerializeField]
		private Image _iconImage;

		// Token: 0x0400C691 RID: 50833
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C692 RID: 50834
		[SerializeField]
		[Space]
		private GameObject _bindObject;

		// Token: 0x0400C693 RID: 50835
		[SerializeField]
		private CustomTextMeshProUGUI _bindLabel;

		// Token: 0x0400C694 RID: 50836
		[SerializeField]
		private CustomTextMeshProUGUI _commandLabel;

		// Token: 0x0400C695 RID: 50837
		private Sprite sprite_0;

		// Token: 0x0400C696 RID: 50838
		private Sprite sprite_1;

		// Token: 0x0400C697 RID: 50839
		private ECommand ecommand_0;
	}
}
