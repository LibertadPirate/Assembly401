using System;
using JetBrains.Annotations;
using MultiFlare;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200135E RID: 4958
	public class IkLight : MonoBehaviour
	{
		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x06009EB2 RID: 40626 RVA: 0x001E1742 File Offset: 0x001DF942
		public CameraClass CameraClass
		{
			get
			{
				return CameraClass.Instance;
			}
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x06009EB3 RID: 40627 RVA: 0x001E1749 File Offset: 0x001DF949
		public GClass3687 GClass3687_0
		{
			get
			{
				return this.CameraClass.OpticCameraManager;
			}
		}

		// Token: 0x06009EB4 RID: 40628 RVA: 0x001E1756 File Offset: 0x001DF956
		public void OnValidate()
		{
			if (Application.isPlaying)
			{
				return;
			}
			if (this.Light != null)
			{
				this.Light.color = Color.red;
			}
		}

		// Token: 0x06009EB5 RID: 40629 RVA: 0x001E177E File Offset: 0x001DF97E
		public void Awake()
		{
			if (this.Light != null)
			{
				this.Light.color = Color.red;
				this.float_0 = this.Light.intensity;
			}
		}

		// Token: 0x06009EB6 RID: 40630 RVA: 0x001E17AF File Offset: 0x001DF9AF
		public void OnEnable()
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_0));
		}

		// Token: 0x06009EB7 RID: 40631 RVA: 0x001E17D1 File Offset: 0x001DF9D1
		public void OnDisable()
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_0));
		}

		// Token: 0x06009EB8 RID: 40632 RVA: 0x004DDC40 File Offset: 0x004DBE40
		public void method_0(Camera cam)
		{
			if (cam == null)
			{
				return;
			}
			bool flag = cam == this.CameraClass.Camera;
			bool flag2 = cam == this.GClass3687_0.Camera;
			if (!flag && !flag2)
			{
				return;
			}
			bool on = this.CameraClass.NightVision.On;
			bool flag3 = this.GClass3687_0.NightVision.On || this.CameraClass.NightVision.On;
			bool flag4 = flag ? on : flag3;
			if (this.Light != null)
			{
				this.Light.intensity = (flag4 ? this.float_0 : 0f);
			}
			if (this.FlareLight != null && !flag4)
			{
				this.FlareLight.SetAlpha(-1f);
			}
		}

		// Token: 0x040080E3 RID: 32995
		[SerializeField]
		[CanBeNull]
		public Light Light;

		// Token: 0x040080E4 RID: 32996
		[SerializeField]
		[CanBeNull]
		public FlareLight FlareLight;

		// Token: 0x040080E5 RID: 32997
		private float float_0;
	}
}
