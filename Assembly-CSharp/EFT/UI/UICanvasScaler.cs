using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F48 RID: 8008
	public class UICanvasScaler : UIElement
	{
		// Token: 0x0600F706 RID: 63238 RVA: 0x0021E840 File Offset: 0x0021CA40
		public void OnEnable()
		{
			base.ShowGameObject();
			this.action_0 = (Singleton<SharedGameSettingsClass>.Instantiated ? Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.DisplaySettings.Bind(new Action<GStruct293>(this.method_2)) : null);
		}

		// Token: 0x0600F707 RID: 63239 RVA: 0x0021E87D File Offset: 0x0021CA7D
		public void method_0()
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			this.method_1();
			GClass3825.Register(this._canvasScaler);
		}

		// Token: 0x0600F708 RID: 63240 RVA: 0x0021E89E File Offset: 0x0021CA9E
		public void method_1()
		{
			GClass3825.Unregister(this._canvasScaler);
		}

		// Token: 0x0600F709 RID: 63241 RVA: 0x0021E8AB File Offset: 0x0021CAAB
		public void OnDisable()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			this.Close();
		}

		// Token: 0x0600F70A RID: 63242 RVA: 0x0021E8CB File Offset: 0x0021CACB
		public override void Close()
		{
			this.method_1();
		}

		// Token: 0x0600F70C RID: 63244 RVA: 0x0021E8DB File Offset: 0x0021CADB
		[CompilerGenerated]
		public void method_2(GStruct293 x)
		{
			this.method_0();
		}

		// Token: 0x0400BD47 RID: 48455
		[SerializeField]
		private CanvasScaler _canvasScaler;

		// Token: 0x0400BD48 RID: 48456
		private Action action_0;
	}
}
