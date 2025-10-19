using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F45 RID: 8005
	public class StepSlider : MonoBehaviour, GInterface490<float>
	{
		// Token: 0x0600F6CE RID: 63182 RVA: 0x005EBD6C File Offset: 0x005E9F6C
		public void Awake()
		{
			this._slider.onValueChanged.AddListener(new UnityAction<float>(this.method_3));
			this._valueInput.onValueChanged.AddListener(new UnityAction<string>(this.method_4));
			this._valueInput.onEndEdit.AddListener(new UnityAction<string>(this.method_5));
		}

		// Token: 0x0600F6CF RID: 63183 RVA: 0x0021E544 File Offset: 0x0021C744
		public void Focus()
		{
			this._valueInput.ActivateInputField();
		}

		// Token: 0x0600F6D0 RID: 63184 RVA: 0x005EBDD0 File Offset: 0x005E9FD0
		public void Show(int minValue, int maxValue, int currentValue)
		{
			this.Reset();
			int num = 24;
			this.int_2 = StepSlider.smethod_0(maxValue / 24);
			if (maxValue / this.int_2 < 24)
			{
				num = StepSlider.smethod_0(maxValue / this.int_2);
			}
			bool flag;
			for (int i = (flag = (this.int_2 == 1)) ? 1 : 0; i < num; i++)
			{
				this.method_0(this.int_2 * i);
			}
			this.list_1.Add(StepSlider.smethod_0(maxValue));
			this._slider.minValue = 1f;
			this._slider.maxValue = (float)(flag ? num : (num + 1));
			this.int_0 = minValue;
			this.int_1 = maxValue;
			this.method_2(currentValue, (float)this.method_1(this.list_1, currentValue));
		}

		// Token: 0x0600F6D1 RID: 63185 RVA: 0x005EBEB4 File Offset: 0x005EA0B4
		public void method_0(int value)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._notchTemplate, this._notchContainer, false);
			gameObject.SetActive(true);
			this.list_0.Add(gameObject);
			this.list_1.Add(StepSlider.smethod_0(value));
		}

		// Token: 0x0600F6D2 RID: 63186 RVA: 0x0021E551 File Offset: 0x0021C751
		public static int smethod_0(decimal value)
		{
			if (value <= 0m)
			{
				value = 1m;
			}
			return (int)Math.Ceiling(value);
		}

		// Token: 0x0600F6D3 RID: 63187 RVA: 0x005EBF00 File Offset: 0x005EA100
		public int method_1(IList<int> list, int value)
		{
			StepSlider.Class3143 @class = new StepSlider.Class3143();
			@class.value = value;
			if (@class.value >= this.int_1)
			{
				return list.Count;
			}
			int item = list.Aggregate(new Func<int, int, int>(@class.method_0));
			return list.IndexOf(item);
		}

		// Token: 0x0600F6D4 RID: 63188 RVA: 0x005EBF4C File Offset: 0x005EA14C
		public void method_2(int realValue, float sliderValue)
		{
			if (sliderValue < this._slider.minValue)
			{
				sliderValue = this._slider.minValue;
			}
			if (sliderValue > this._slider.maxValue)
			{
				sliderValue = this._slider.maxValue;
			}
			if (Math.Abs(this._slider.value - sliderValue) > Mathf.Epsilon)
			{
				this.UpdateValue(sliderValue, true, null, null);
			}
			if (realValue < this.int_0)
			{
				realValue = this.int_0;
			}
			if (realValue > this.int_1)
			{
				realValue = this.int_1;
			}
			if (this.int_3 == realValue)
			{
				return;
			}
			this.int_3 = realValue;
			if (this._valueInput.text != this.int_3.ToString())
			{
				this._valueInput.text = this.int_3.ToString();
			}
		}

		// Token: 0x0600F6D5 RID: 63189 RVA: 0x0021E574 File Offset: 0x0021C774
		public void UpdateValue(float value, bool sendCallback = true, float? min = null, float? max = null)
		{
			this._slider.value = value;
		}

		// Token: 0x0600F6D6 RID: 63190 RVA: 0x0021E582 File Offset: 0x0021C782
		public void Bind(Action<float> valueChanged)
		{
		}

		// Token: 0x0600F6D7 RID: 63191 RVA: 0x0021E584 File Offset: 0x0021C784
		public float CurrentValue()
		{
			return (float)this.int_3;
		}

		// Token: 0x0600F6D8 RID: 63192 RVA: 0x005EC030 File Offset: 0x005EA230
		public void Reset()
		{
			foreach (GameObject obj in this.list_0)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			this.list_0.Clear();
			this.list_1.Clear();
		}

		// Token: 0x0600F6DA RID: 63194 RVA: 0x005EC098 File Offset: 0x005EA298
		[CompilerGenerated]
		public void method_3(float arg)
		{
			int num = this.list_1[(int)this._slider.value - 1];
			if (this.int_3 == num)
			{
				return;
			}
			this.method_2(num, arg);
		}

		// Token: 0x0600F6DB RID: 63195 RVA: 0x005EC0D4 File Offset: 0x005EA2D4
		[CompilerGenerated]
		public void method_4(string arg)
		{
			int num;
			if (!int.TryParse(arg, out num))
			{
				num = this.int_0;
			}
			if (this.int_3 == num)
			{
				return;
			}
			if (num < this.int_0)
			{
				num = this.int_0;
			}
			else if (num > this.int_1)
			{
				num = this.int_1;
			}
			this.method_2(num, (float)this.method_1(this.list_1, num));
			this._valueInput.text = num.ToString();
		}

		// Token: 0x0600F6DC RID: 63196 RVA: 0x005EC148 File Offset: 0x005EA348
		[CompilerGenerated]
		public void method_5(string value)
		{
			int num;
			if (!int.TryParse(value, out num))
			{
				this._valueInput.text = this.CurrentValue().ToString(CultureInfo.InvariantCulture);
				return;
			}
			if (num < this.int_0)
			{
				this._valueInput.text = this.int_0.ToString();
				return;
			}
			if (num > this.int_1)
			{
				this._valueInput.text = this.int_1.ToString();
			}
		}

		// Token: 0x0400BD30 RID: 48432
		[SerializeField]
		private Slider _slider;

		// Token: 0x0400BD31 RID: 48433
		[SerializeField]
		private CustomTextMeshProInputField _valueInput;

		// Token: 0x0400BD32 RID: 48434
		[SerializeField]
		private GameObject _notchTemplate;

		// Token: 0x0400BD33 RID: 48435
		[SerializeField]
		private RectTransform _notchContainer;

		// Token: 0x0400BD34 RID: 48436
		private readonly List<GameObject> list_0 = new List<GameObject>();

		// Token: 0x0400BD35 RID: 48437
		private readonly List<int> list_1 = new List<int>();

		// Token: 0x0400BD36 RID: 48438
		private int int_0;

		// Token: 0x0400BD37 RID: 48439
		private int int_1;

		// Token: 0x0400BD38 RID: 48440
		private int int_2;

		// Token: 0x0400BD39 RID: 48441
		private int int_3;

		// Token: 0x02003656 RID: 13910
		[CompilerGenerated]
		public class Class3143
		{
			// Token: 0x060150FB RID: 86267 RVA: 0x0025CDDF File Offset: 0x0025AFDF
			public int method_0(int x, int y)
			{
				if (Math.Abs(x - this.value) >= Math.Abs(y - this.value))
				{
					return y;
				}
				return x;
			}

			// Token: 0x04011D00 RID: 72960
			public int value;
		}
	}
}
