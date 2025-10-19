using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using UnityEngine;

namespace EFT.UI.Settings
{
	// Token: 0x02001F9F RID: 8095
	public class SettingToggle : SettingControl
	{
		// Token: 0x170029C8 RID: 10696
		// (get) Token: 0x0600F997 RID: 63895 RVA: 0x0022079B File Offset: 0x0021E99B
		public override Component TargetComponent
		{
			get
			{
				return this.Toggle;
			}
		}

		// Token: 0x0600F998 RID: 63896 RVA: 0x005F40A4 File Offset: 0x005F22A4
		public void BindTo(GameSetting<bool> setting)
		{
			SettingToggle.Class3208 @class = new SettingToggle.Class3208();
			@class.setting = setting;
			base.InitSetting(@class.setting);
			this.Toggle.UpdateValue(@class.setting, false, null, null);
			this.Toggle.Bind(new Action<bool>(@class.method_0));
		}

		// Token: 0x0400BF27 RID: 48935
		[SerializeField]
		private UpdatableToggle Toggle;

		// Token: 0x020036A7 RID: 13991
		[CompilerGenerated]
		public class Class3208
		{
			// Token: 0x060151F4 RID: 86516 RVA: 0x0025D7CD File Offset: 0x0025B9CD
			public void method_0(bool value)
			{
				this.setting.Value = value;
			}

			// Token: 0x04011E04 RID: 73220
			public GameSetting<bool> setting;
		}
	}
}
