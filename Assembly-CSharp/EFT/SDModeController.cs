using System;
using Comfort.Common;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012D9 RID: 4825
	public class SDModeController : MonoBehaviour
	{
		// Token: 0x06009BE3 RID: 39907 RVA: 0x001DF604 File Offset: 0x001DD804
		public void Awake()
		{
			if (GameGraphicsClass.SDModeLevel > 0)
			{
				SDModeController.smethod_0();
			}
		}

		// Token: 0x06009BE4 RID: 39908 RVA: 0x004D3640 File Offset: 0x004D1840
		public static void smethod_0()
		{
			SDModeController.int_0 = QualitySettings.globalTextureMipmapLimit;
			GameGraphicsClass.ApplySDModeOnRuntime = true;
			if (!Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.MipStreaming)
			{
				QualitySettings.globalTextureMipmapLimit = Mathf.Clamp(QualitySettings.globalTextureMipmapLimit + GameGraphicsClass.SDModeLevel, 0, 2);
			}
		}

		// Token: 0x06009BE5 RID: 39909 RVA: 0x001DF613 File Offset: 0x001DD813
		public static void RevertSDModeSettings()
		{
			if (GameGraphicsClass.ApplySDModeOnRuntime)
			{
				GameGraphicsClass.ApplySDModeOnRuntime = false;
				QualitySettings.globalTextureMipmapLimit = SDModeController.int_0;
			}
		}

		// Token: 0x04007E45 RID: 32325
		private static int int_0;
	}
}
