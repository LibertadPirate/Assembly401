using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using UnityEngine;

namespace EFT.UI.Settings
{
	// Token: 0x02001F9D RID: 8093
	public class SettingFloatSlider : SettingControl
	{
		// Token: 0x170029C6 RID: 10694
		// (get) Token: 0x0600F98F RID: 63887 RVA: 0x0022077B File Offset: 0x0021E97B
		public override Component TargetComponent
		{
			get
			{
				return this.Slider;
			}
		}

		// Token: 0x0600F990 RID: 63888 RVA: 0x005F3EB4 File Offset: 0x005F20B4
		public void BindTo(GameSetting<int> setting, int minValue, int maxValue)
		{
			SettingFloatSlider.Class3205 @class = new SettingFloatSlider.Class3205();
			@class.setting = setting;
			base.InitSetting(@class.setting);
			this.Slider.Show((float)minValue, (float)maxValue, "0");
			this.Slider.UpdateValue((float)@class.setting, true, new float?((float)minValue), new float?((float)maxValue));
			this.Slider.Bind(new Action<float>(@class.method_0));
			this._children.Add(this.Slider);
		}

		// Token: 0x0600F991 RID: 63889 RVA: 0x005F3F3C File Offset: 0x005F213C
		public void BindTo(GameSetting<float> setting, float minValue, float maxValue, string format)
		{
			SettingFloatSlider.Class3206 @class = new SettingFloatSlider.Class3206();
			@class.setting = setting;
			base.InitSetting(@class.setting);
			this.Slider.Show(minValue, maxValue, format);
			this.Slider.UpdateValue(@class.setting, true, new float?(minValue), new float?(maxValue));
			this.Slider.Bind(new Action<float>(@class.method_0));
			this._children.Add(this.Slider);
		}

		// Token: 0x0400BF25 RID: 48933
		[SerializeField]
		private NumberSlider Slider;

		// Token: 0x020036A4 RID: 13988
		[CompilerGenerated]
		public class Class3205
		{
			// Token: 0x060151EE RID: 86510 RVA: 0x0025D78A File Offset: 0x0025B98A
			public void method_0(float value)
			{
				this.setting.Value = (int)value;
			}

			// Token: 0x04011E01 RID: 73217
			public GameSetting<int> setting;
		}

		// Token: 0x020036A5 RID: 13989
		[CompilerGenerated]
		public class Class3206
		{
			// Token: 0x060151F0 RID: 86512 RVA: 0x0025D7A1 File Offset: 0x0025B9A1
			public void method_0(float value)
			{
				this.setting.Value = value;
			}

			// Token: 0x04011E02 RID: 73218
			public GameSetting<float> setting;
		}
	}
}
