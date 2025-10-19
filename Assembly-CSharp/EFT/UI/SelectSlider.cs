using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F42 RID: 8002
	public class SelectSlider : UIElement, GInterface490<int>
	{
		// Token: 0x0600F6BB RID: 63163 RVA: 0x0021E3F3 File Offset: 0x0021C5F3
		public void Awake()
		{
			this._slider.onValueChanged.AddListener(new UnityAction<float>(this.method_3));
			this._slider.wholeNumbers = true;
		}

		// Token: 0x0600F6BC RID: 63164 RVA: 0x005EBB24 File Offset: 0x005E9D24
		public void Show(string[] values)
		{
			this.bool_0 = true;
			this.string_0 = values;
			this._slider.maxValue = (float)(this.string_0.Length - 1);
			this.method_2();
			for (int i = 0; i < this.string_0.Length - 1; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._notchTemplate, this._notchContainer, false);
				gameObject.SetActive(true);
				this.list_0.Add(gameObject);
			}
			this.bool_0 = false;
			base.ShowGameObject();
		}

		// Token: 0x0600F6BD RID: 63165 RVA: 0x005EBBA4 File Offset: 0x005E9DA4
		public void Show(Func<string[]> values)
		{
			this.func_0 = values;
			this.method_0();
			this.UI.Dispose();
			this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_0)));
			base.ShowGameObject();
		}

		// Token: 0x0600F6BE RID: 63166 RVA: 0x0021E41D File Offset: 0x0021C61D
		public void method_0()
		{
			this.Show(this.func_0());
			this.method_1(this.string_0[this.CurrentValue()]);
		}

		// Token: 0x0600F6BF RID: 63167 RVA: 0x005EBBF0 File Offset: 0x005E9DF0
		public void UpdateValue(int value, bool sendCallback = true, int? min = null, int? max = null)
		{
			if (this.string_0 != null && this.string_0.Length != 0)
			{
				value = ((min == null || max == null) ? Mathf.Clamp(value, 0, this.string_0.Length - 1) : Mathf.Clamp(value, min.Value, max.Value));
				this._slider.Set((float)value, sendCallback);
				this.method_1(this.string_0[value]);
				if (this.action_0 != null && sendCallback)
				{
					this.action_0(value);
				}
				return;
			}
		}

		// Token: 0x0600F6C0 RID: 63168 RVA: 0x0021E443 File Offset: 0x0021C643
		public void method_1(string text)
		{
			this._valueText.text = text;
			this._valueText.SetAllDirty();
		}

		// Token: 0x0600F6C1 RID: 63169 RVA: 0x0021E45C File Offset: 0x0021C65C
		public void Bind([CanBeNull] Action<int> valueChanged)
		{
			this.action_0 = valueChanged;
		}

		// Token: 0x0600F6C2 RID: 63170 RVA: 0x0021E465 File Offset: 0x0021C665
		public int CurrentValue()
		{
			return (int)this._slider.value;
		}

		// Token: 0x0600F6C3 RID: 63171 RVA: 0x005EBC84 File Offset: 0x005E9E84
		public void method_2()
		{
			foreach (GameObject obj in this.list_0)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			this.list_0.Clear();
		}

		// Token: 0x0600F6C5 RID: 63173 RVA: 0x005EBCE0 File Offset: 0x005E9EE0
		[CompilerGenerated]
		public void method_3(float val)
		{
			if (!this.bool_0)
			{
				this.UpdateValue((int)val, true, null, null);
			}
		}

		// Token: 0x0400BD22 RID: 48418
		[SerializeField]
		private Slider _slider;

		// Token: 0x0400BD23 RID: 48419
		[SerializeField]
		private TextMeshProUGUI _valueText;

		// Token: 0x0400BD24 RID: 48420
		[SerializeField]
		private GameObject _notchTemplate;

		// Token: 0x0400BD25 RID: 48421
		[SerializeField]
		private RectTransform _notchContainer;

		// Token: 0x0400BD26 RID: 48422
		private readonly List<GameObject> list_0 = new List<GameObject>();

		// Token: 0x0400BD27 RID: 48423
		private Action<int> action_0;

		// Token: 0x0400BD28 RID: 48424
		private Func<string[]> func_0;

		// Token: 0x0400BD29 RID: 48425
		private bool bool_0;

		// Token: 0x0400BD2A RID: 48426
		private string[] string_0;
	}
}
