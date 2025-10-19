using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Gestures
{
	// Token: 0x02002068 RID: 8296
	public class GesturesAudioSubItem : GestureBaseItem
	{
		// Token: 0x17002AA1 RID: 10913
		// (get) Token: 0x06010215 RID: 66069 RVA: 0x0022751B File Offset: 0x0022571B
		public override int ItemIndex
		{
			get
			{
				return (int)this.PhraseTrigger;
			}
		}

		// Token: 0x06010216 RID: 66070 RVA: 0x00615854 File Offset: 0x00613A54
		public void Show(Sprite defaultBackground, Sprite selectedBackground, Color defaultAudioColor, Color selectedAudioColor, GClass3937 binds)
		{
			this.color_0 = defaultAudioColor;
			this.color_1 = selectedAudioColor;
			this.sprite_0 = defaultBackground;
			this.sprite_1 = selectedBackground;
			this._bindObject.SetActive(false);
			this.UnderPointerChanged(false);
			if (this._situationalMarker != null)
			{
				this._situationalMarker.SetActive(this.IsSituational);
			}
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
			this._textField.text = this.PhraseTrigger.ToString().Localized(null);
			base.ShowInternal(this.ecommand_0, index, this._textField.text);
		}

		// Token: 0x06010217 RID: 66071 RVA: 0x00615940 File Offset: 0x00613B40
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

		// Token: 0x06010218 RID: 66072 RVA: 0x00227523 File Offset: 0x00225723
		public override void UnderPointerChanged(bool isUnderPointer)
		{
			this._background.sprite = (isUnderPointer ? this.sprite_1 : this.sprite_0);
			this._textField.color = (isUnderPointer ? this.color_1 : this.color_0);
		}

		// Token: 0x0601021A RID: 66074 RVA: 0x0022756C File Offset: 0x0022576C
		[CompilerGenerated]
		public bool method_0(KeyValuePair<ECommand, int> x)
		{
			return x.Value == this.ItemIndex;
		}

		// Token: 0x0400C643 RID: 50755
		public EPhraseTrigger PhraseTrigger = EPhraseTrigger.PhraseNone;

		// Token: 0x0400C644 RID: 50756
		public bool IsSituational;

		// Token: 0x0400C645 RID: 50757
		[SerializeField]
		private Image _background;

		// Token: 0x0400C646 RID: 50758
		[SerializeField]
		private GameObject _situationalMarker;

		// Token: 0x0400C647 RID: 50759
		[SerializeField]
		private CustomTextMeshProUGUI _textField;

		// Token: 0x0400C648 RID: 50760
		[SerializeField]
		[Space]
		private GameObject _bindObject;

		// Token: 0x0400C649 RID: 50761
		[SerializeField]
		private CustomTextMeshProUGUI _bindLabel;

		// Token: 0x0400C64A RID: 50762
		private Sprite sprite_0;

		// Token: 0x0400C64B RID: 50763
		private Sprite sprite_1;

		// Token: 0x0400C64C RID: 50764
		private Color color_0;

		// Token: 0x0400C64D RID: 50765
		private Color color_1;

		// Token: 0x0400C64E RID: 50766
		private ECommand ecommand_0;
	}
}
