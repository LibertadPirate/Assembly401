using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F13 RID: 7955
	public class SwitchableParamsButton : Button
	{
		// Token: 0x0600F4E2 RID: 62690 RVA: 0x0021CD6C File Offset: 0x0021AF6C
		public void AddSubscription(Action callback)
		{
			this.AddSubscription(callback, false);
		}

		// Token: 0x0600F4E3 RID: 62691 RVA: 0x005E6064 File Offset: 0x005E4264
		public void AddSubscription(Action callback, bool isOn)
		{
			SwitchableParamsButton.Class3119 @class = new SwitchableParamsButton.Class3119();
			@class.switchableParamsButton_0 = this;
			@class.callback = callback;
			this.bool_0 = isOn;
			base.onClick.AddListener(new UnityAction(@class.method_0));
			base.onClick.AddListener(new UnityAction(@class.method_1));
			this.method_0(isOn);
		}

		// Token: 0x0600F4E4 RID: 62692 RVA: 0x005E60C4 File Offset: 0x005E42C4
		public void method_0(bool isOn)
		{
			this.bool_0 = isOn;
			if (this._image != null)
			{
				this._image.sprite = (isOn ? this._onSprite : this._offSprite);
			}
			if (this._label == null)
			{
				return;
			}
			string text = isOn ? this._onText.Localized(null) : this._offText.Localized(null);
			if (this._toUpper)
			{
				text = text.ToUpper();
			}
			this._label.text = text;
		}

		// Token: 0x0400BBB2 RID: 48050
		[SerializeField]
		private Image _image;

		// Token: 0x0400BBB3 RID: 48051
		[SerializeField]
		private Sprite _onSprite;

		// Token: 0x0400BBB4 RID: 48052
		[SerializeField]
		private Sprite _offSprite;

		// Token: 0x0400BBB5 RID: 48053
		[SerializeField]
		private CustomTextMeshProUGUI _label;

		// Token: 0x0400BBB6 RID: 48054
		[SerializeField]
		private string _onText;

		// Token: 0x0400BBB7 RID: 48055
		[SerializeField]
		private string _offText;

		// Token: 0x0400BBB8 RID: 48056
		[SerializeField]
		private bool _toUpper;

		// Token: 0x0400BBB9 RID: 48057
		private bool bool_0;

		// Token: 0x0200361B RID: 13851
		[CompilerGenerated]
		public class Class3119
		{
			// Token: 0x06015068 RID: 86120 RVA: 0x0025C80B File Offset: 0x0025AA0B
			public void method_0()
			{
				this.switchableParamsButton_0.method_0(!this.switchableParamsButton_0.bool_0);
			}

			// Token: 0x06015069 RID: 86121 RVA: 0x0025C826 File Offset: 0x0025AA26
			public void method_1()
			{
				this.callback();
			}

			// Token: 0x04011C36 RID: 72758
			public SwitchableParamsButton switchableParamsButton_0;

			// Token: 0x04011C37 RID: 72759
			public Action callback;
		}
	}
}
