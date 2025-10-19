using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using UnityEngine;

namespace EFT.UI.Settings
{
	// Token: 0x02001F9E RID: 8094
	public class SettingSelectSlider : SettingControl
	{
		// Token: 0x170029C7 RID: 10695
		// (get) Token: 0x0600F993 RID: 63891 RVA: 0x0022078B File Offset: 0x0021E98B
		public override Component TargetComponent
		{
			get
			{
				return this.Slider;
			}
		}

		// Token: 0x0600F994 RID: 63892 RVA: 0x005F3FBC File Offset: 0x005F21BC
		public void BindIndexTo<T>(GameSetting<int> setting, ReadOnlyCollection<T> variants, Func<T, string> stringConverter)
		{
			SettingSelectSlider.Class3207<T> @class = new SettingSelectSlider.Class3207<T>();
			@class.setting = setting;
			base.InitSetting(@class.setting);
			this.UI.AddDisposable<SelectSlider>(this.Slider);
			this.Slider.Show(new Func<string[]>(variants.Select(stringConverter).ToArray<string>));
			this.Slider.UpdateValue(Mathf.Clamp(@class.setting, 0, variants.Count), false, null, null);
			this.Slider.Bind(new Action<int>(@class.method_0));
		}

		// Token: 0x0600F995 RID: 63893 RVA: 0x005F4060 File Offset: 0x005F2260
		public static bool UpdateSliderValue<T>(SelectSlider slider, T value, ReadOnlyCollection<T> variants)
		{
			int num = Mathf.Clamp(variants.IndexOf(value), 0, variants.Count);
			slider.UpdateValue(num, false, null, null);
			return num >= 0;
		}

		// Token: 0x0400BF26 RID: 48934
		[SerializeField]
		private SelectSlider Slider;

		// Token: 0x020036A6 RID: 13990
		[CompilerGenerated]
		public class Class3207<T>
		{
			// Token: 0x060151F2 RID: 86514 RVA: 0x0025D7B7 File Offset: 0x0025B9B7
			public void method_0(int index)
			{
				this.setting.Value = index;
			}

			// Token: 0x04011E03 RID: 73219
			public GameSetting<int> setting;
		}
	}
}
