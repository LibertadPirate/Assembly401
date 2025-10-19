using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F35 RID: 7989
	public class IntSlider : MonoBehaviour, GInterface490<int>
	{
		// Token: 0x1700294D RID: 10573
		// (get) Token: 0x0600F645 RID: 63045 RVA: 0x0021DEFD File Offset: 0x0021C0FD
		public int Int32_0
		{
			get
			{
				if (!this.bool_0)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x0600F646 RID: 63046 RVA: 0x005EAA58 File Offset: 0x005E8C58
		public void Awake()
		{
			IntSlider.Class3139 @class = new IntSlider.Class3139();
			@class.intSlider_0 = this;
			this._valueInput.characterValidation = TMP_InputField.CharacterValidation.Integer;
			this._slider.onValueChanged.AddListener(new UnityAction<float>(this.method_0));
			this._valueInput.onValueChanged.AddListener(new UnityAction<string>(this.method_1));
			this._valueInput.onEndEdit.AddListener(new UnityAction<string>(@class.method_0));
		}

		// Token: 0x0600F647 RID: 63047 RVA: 0x005EAAD4 File Offset: 0x005E8CD4
		public void method_0(float value)
		{
			this.UpdateValue((int)value, true, null, null);
		}

		// Token: 0x0600F648 RID: 63048 RVA: 0x005EAAFC File Offset: 0x005E8CFC
		public void method_1(string text)
		{
			int num;
			if (!int.TryParse(text, out num))
			{
				return;
			}
			num = num + this.int_1 - this.Int32_0;
			this.UpdateValue(num, true, null, null);
		}

		// Token: 0x0600F649 RID: 63049 RVA: 0x005EAB40 File Offset: 0x005E8D40
		public void method_2()
		{
			foreach (GameObject obj in this.list_0)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			this.list_0.Clear();
		}

		// Token: 0x0600F64A RID: 63050 RVA: 0x005EAB9C File Offset: 0x005E8D9C
		public void Show(int minSliderValue, int maxSliderValue, int minValue, int maxValue, int currentValue, bool allowZero = false)
		{
			this._slider.minValue = (float)minSliderValue;
			this._slider.maxValue = (float)maxSliderValue;
			this.int_1 = minValue;
			this.int_2 = maxValue;
			this.bool_0 = allowZero;
			this.method_2();
			for (int i = 0; i < maxSliderValue - minSliderValue; i++)
			{
				GameObject gameObject;
				if (this.int_1 - 1 <= i && i <= this.int_2)
				{
					gameObject = UnityEngine.Object.Instantiate<GameObject>(this._notchTemplate);
				}
				else
				{
					gameObject = UnityEngine.Object.Instantiate<GameObject>(this._notchNotAvailableTemplate);
				}
				gameObject.transform.SetParent(this._notchContainer, false);
				gameObject.SetActive(true);
				this.list_0.Add(gameObject);
			}
			this.UpdateValue(currentValue, true, null, null);
		}

		// Token: 0x0600F64B RID: 63051 RVA: 0x0021DF0A File Offset: 0x0021C10A
		public void Focus()
		{
			this._valueInput.ActivateInputField();
		}

		// Token: 0x0600F64C RID: 63052 RVA: 0x005EAC5C File Offset: 0x005E8E5C
		public void UpdateValue(int value, bool sendCallback = true, int? min = null, int? max = null)
		{
			if (value < this.int_1)
			{
				value = this.int_1;
			}
			if (value > this.int_2)
			{
				value = this.int_2;
			}
			string text = (value - this.int_1 + this.Int32_0).ToString();
			if (text != this._valueInput.text)
			{
				this._valueInput.text = text;
			}
			if (!Mathf.Approximately(this._slider.value, (float)value))
			{
				this._slider.value = (float)value;
			}
			this.int_0 = value;
		}

		// Token: 0x0600F64D RID: 63053 RVA: 0x0021DF17 File Offset: 0x0021C117
		public void Bind(Action<int> valueChanged)
		{
		}

		// Token: 0x0600F64E RID: 63054 RVA: 0x0021DF19 File Offset: 0x0021C119
		public int CurrentValue()
		{
			return this.int_0 - this.int_1 + this.Int32_0;
		}

		// Token: 0x0400BCEA RID: 48362
		[SerializeField]
		private Slider _slider;

		// Token: 0x0400BCEB RID: 48363
		[SerializeField]
		private CustomTextMeshProInputField _valueInput;

		// Token: 0x0400BCEC RID: 48364
		[SerializeField]
		private GameObject _notchTemplate;

		// Token: 0x0400BCED RID: 48365
		[SerializeField]
		private GameObject _notchNotAvailableTemplate;

		// Token: 0x0400BCEE RID: 48366
		[SerializeField]
		private RectTransform _notchContainer;

		// Token: 0x0400BCEF RID: 48367
		private readonly List<GameObject> list_0 = new List<GameObject>();

		// Token: 0x0400BCF0 RID: 48368
		private int int_0;

		// Token: 0x0400BCF1 RID: 48369
		private int int_1;

		// Token: 0x0400BCF2 RID: 48370
		private int int_2;

		// Token: 0x0400BCF3 RID: 48371
		private bool bool_0;

		// Token: 0x0200364C RID: 13900
		[CompilerGenerated]
		public class Class3139
		{
			// Token: 0x060150ED RID: 86253 RVA: 0x00709788 File Offset: 0x00707988
			public void method_0(string value)
			{
				if (!int.TryParse(value, out this.outValue))
				{
					this.intSlider_0._valueInput.text = this.intSlider_0.int_0.ToString();
					return;
				}
				if ((float)this.outValue < this.intSlider_0._slider.minValue)
				{
					this.intSlider_0._valueInput.text = this.intSlider_0._slider.minValue.ToString(CultureInfo.InvariantCulture);
					return;
				}
				if ((float)this.outValue > this.intSlider_0._slider.maxValue)
				{
					this.intSlider_0._valueInput.text = this.intSlider_0._slider.maxValue.ToString(CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x04011CE0 RID: 72928
			public int outValue;

			// Token: 0x04011CE1 RID: 72929
			public IntSlider intSlider_0;
		}
	}
}
