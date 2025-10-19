using System;
using System.Collections;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace MultiFlare
{
	// Token: 0x020009BA RID: 2490
	[HelpURL("https://eodproject.atlassian.net/wiki/spaces/FRONT/pages/1254981646/Unity.#Flare")]
	public class FlareSceneSettings : MonoBehaviour
	{
		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06005174 RID: 20852 RVA: 0x001AE6F4 File Offset: 0x001AC8F4
		public FlareSettings Settings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x001AE6FC File Offset: 0x001AC8FC
		public void Awake()
		{
			GClass1023.Instance.SetupRenderer(this._settings);
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x001AE70E File Offset: 0x001AC90E
		public IEnumerator Start()
		{
			FlareSceneSettings.Class720 @class = new FlareSceneSettings.Class720(0);
			@class.flareSceneSettings_0 = this;
			return @class;
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x003CB578 File Offset: 0x003C9778
		public void OnDestroy()
		{
			GClass3687 opticCameraManager = CameraClass.Instance.OpticCameraManager;
			if (opticCameraManager != null)
			{
				opticCameraManager.OnOpticEnabled -= FlareSceneSettings.smethod_0;
				opticCameraManager.OnOpticDisabled -= FlareSceneSettings.smethod_1;
			}
			if (Singleton<GameWorld>.Instance)
			{
				Player mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
				if (mainPlayer)
				{
					mainPlayer.OnBlindnessProtectionChanged -= this.method_0;
				}
			}
			GClass1023.Instance.DisposeRenderer();
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x001AE71D File Offset: 0x001AC91D
		public void Update()
		{
			if (CameraClass.Exist && CameraClass.Instance.NightVision)
			{
				this._settings.IsNvEnabled = CameraClass.Instance.NightVision.On;
				return;
			}
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x001AE752 File Offset: 0x001AC952
		public void method_0(float blindnessProtection)
		{
			if (blindnessProtection.IsZero())
			{
				this.gclass1031_0.Disable();
				return;
			}
			this.gclass1031_0.Enable(blindnessProtection);
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x003CB5F4 File Offset: 0x003C97F4
		public static void smethod_0()
		{
			GClass1026 camera = new GClass1026(CameraClass.Instance.OpticCameraManager.Camera);
			GClass1023.Instance.AddCamera(camera);
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x001AE774 File Offset: 0x001AC974
		public static void smethod_1()
		{
			GClass1023.Instance.RemoveCamera(CameraClass.Instance.OpticCameraManager.Camera);
		}

		// Token: 0x040047F8 RID: 18424
		private GClass1031 gclass1031_0;

		// Token: 0x040047F9 RID: 18425
		[SerializeField]
		private FlareSettings _settings;
	}
}
