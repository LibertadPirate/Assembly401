using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Gestures
{
	// Token: 0x0200206A RID: 8298
	public class GesturesBindItem : GestureBaseItem
	{
		// Token: 0x17002AA2 RID: 10914
		// (get) Token: 0x06010225 RID: 66085 RVA: 0x002275FC File Offset: 0x002257FC
		// (set) Token: 0x06010226 RID: 66086 RVA: 0x00227604 File Offset: 0x00225804
		public ECommand Command { get; set; }

		// Token: 0x17002AA3 RID: 10915
		// (get) Token: 0x06010227 RID: 66087 RVA: 0x0022760D File Offset: 0x0022580D
		public bool Boolean_0
		{
			get
			{
				return this.ItemIndex >= 8 || this.ItemIndex == 0;
			}
		}

		// Token: 0x17002AA4 RID: 10916
		// (get) Token: 0x06010228 RID: 66088 RVA: 0x00227623 File Offset: 0x00225823
		public Color Color_0
		{
			get
			{
				if (!this.Boolean_0)
				{
					return this.colorMap_0["gestureDefault"];
				}
				return this.colorMap_0["audioDefault"];
			}
		}

		// Token: 0x17002AA5 RID: 10917
		// (get) Token: 0x06010229 RID: 66089 RVA: 0x0022764E File Offset: 0x0022584E
		public Color Color_1
		{
			get
			{
				if (!this.Boolean_0)
				{
					return this.colorMap_0["gestureSelected"];
				}
				return this.colorMap_0["audioSelected"];
			}
		}

		// Token: 0x17002AA6 RID: 10918
		// (get) Token: 0x0601022A RID: 66090 RVA: 0x00227679 File Offset: 0x00225879
		public Color Color_2
		{
			get
			{
				if (!this.Boolean_0)
				{
					return this.colorMap_0["textGestureDefault"];
				}
				return this.colorMap_0["textAudioDefault"];
			}
		}

		// Token: 0x17002AA7 RID: 10919
		// (get) Token: 0x0601022B RID: 66091 RVA: 0x002276A4 File Offset: 0x002258A4
		public Color Color_3
		{
			get
			{
				if (!this.Boolean_0)
				{
					return this.colorMap_0["textGestureSelected"];
				}
				return this.colorMap_0["textAudioSelected"];
			}
		}

		// Token: 0x17002AA8 RID: 10920
		// (get) Token: 0x0601022C RID: 66092 RVA: 0x002276CF File Offset: 0x002258CF
		public override int ItemIndex
		{
			get
			{
				return this.int_0;
			}
		}

		// Token: 0x17002AA9 RID: 10921
		// (set) Token: 0x0601022D RID: 66093 RVA: 0x002276D7 File Offset: 0x002258D7
		public bool Boolean_1
		{
			set
			{
				this._canvasGroup.SetUnlockStatus(value, true);
			}
		}

		// Token: 0x0601022E RID: 66094 RVA: 0x002276E6 File Offset: 0x002258E6
		public void Awake()
		{
			this._bindButton.onClick.AddListener(new UnityAction(this.method_1));
		}

		// Token: 0x0601022F RID: 66095 RVA: 0x00615A30 File Offset: 0x00613C30
		public void Init(ColorMap colorMap, ECommand command, HashSet<EPhraseTrigger> availablePhrases, GesturesQuickPanel gesturesQuickPanel)
		{
			this.hashSet_0 = availablePhrases;
			this.Command = command;
			this.colorMap_0 = colorMap;
			this._bindLabel.text = command.ToString();
			this.gesturesQuickPanel_0 = gesturesQuickPanel;
			this._background.color = this.Color_0;
			this._commandLabel.color = this.Color_2;
		}

		// Token: 0x06010230 RID: 66096 RVA: 0x00227704 File Offset: 0x00225904
		public void Show(int index, string caption)
		{
			this.int_0 = index;
			this.string_0 = caption;
			base.ShowInternal(this.Command, this.int_0, this.string_0);
		}

		// Token: 0x06010231 RID: 66097 RVA: 0x00615A94 File Offset: 0x00613C94
		public override void BindUpdatedHandler(GesturesMenu.GStruct450 bind)
		{
			if (bind.Command == this.Command)
			{
				this.method_0(bind.Index, bind.Caption);
			}
			else if (bind.Index.Equals(this.int_0))
			{
				this.method_0(0, string.Empty);
			}
			this._background.color = this.Color_0;
			this._commandLabel.color = this.Color_2;
		}

		// Token: 0x06010232 RID: 66098 RVA: 0x00615B08 File Offset: 0x00613D08
		public void method_0(int index, string caption)
		{
			this.int_0 = index;
			this.string_0 = caption;
			if (string.IsNullOrEmpty(this.string_0))
			{
				this._commandLabel.text = string.Empty;
				this.Boolean_1 = false;
				return;
			}
			this._commandLabel.text = this.string_0.Localized(null);
			if (!this.Boolean_0)
			{
				this.Boolean_1 = true;
				return;
			}
			EPhraseTrigger itemIndex = (EPhraseTrigger)this.ItemIndex;
			this.Boolean_1 = (this.gesturesQuickPanel_0 == null || (this.gesturesQuickPanel_0.IsPhraseAvailable(itemIndex) && (this.hashSet_0.Contains(itemIndex) || itemIndex == EPhraseTrigger.MumblePhrase)));
		}

		// Token: 0x06010233 RID: 66099 RVA: 0x0022772C File Offset: 0x0022592C
		public override void UnderPointerChanged(bool isUnderPointer)
		{
			this._background.color = (isUnderPointer ? this.Color_1 : this.Color_0);
			this._commandLabel.color = (isUnderPointer ? this.Color_3 : this.Color_2);
		}

		// Token: 0x06010235 RID: 66101 RVA: 0x00615BB4 File Offset: 0x00613DB4
		[CompilerGenerated]
		public void method_1()
		{
			this.OnPointerClicked.Invoke(new GestureBaseItem.GStruct449
			{
				ItemIndex = this.ItemIndex
			});
		}

		// Token: 0x0400C654 RID: 50772
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C655 RID: 50773
		[SerializeField]
		private Button _bindButton;

		// Token: 0x0400C656 RID: 50774
		[SerializeField]
		private Image _background;

		// Token: 0x0400C657 RID: 50775
		[SerializeField]
		private CustomTextMeshProUGUI _commandLabel;

		// Token: 0x0400C658 RID: 50776
		[SerializeField]
		private CustomTextMeshProUGUI _bindLabel;

		// Token: 0x0400C659 RID: 50777
		private HashSet<EPhraseTrigger> hashSet_0;

		// Token: 0x0400C65A RID: 50778
		private ColorMap colorMap_0;

		// Token: 0x0400C65B RID: 50779
		private string string_0;

		// Token: 0x0400C65C RID: 50780
		private int int_0;

		// Token: 0x0400C65D RID: 50781
		private GesturesQuickPanel gesturesQuickPanel_0;

		// Token: 0x0400C65E RID: 50782
		[CompilerGenerated]
		private ECommand ecommand_0;
	}
}
