using System;
using UnityEngine;

namespace EFT.CameraControl
{
	// Token: 0x02001C83 RID: 7299
	public class CameraLodBiasController : MonoBehaviour
	{
		// Token: 0x0600DCAF RID: 56495 RVA: 0x00209F5D File Offset: 0x0020815D
		public void Awake()
		{
			this.float_0 = base.GetComponent<Camera>().fieldOfView;
		}

		// Token: 0x0600DCB0 RID: 56496 RVA: 0x00209F70 File Offset: 0x00208170
		public void SetMaxFov(float fov)
		{
			this.float_0 = fov;
		}

		// Token: 0x0600DCB1 RID: 56497 RVA: 0x00209F79 File Offset: 0x00208179
		public void SetBiasByFov(float fov)
		{
			this.LodBiasFactor = Mathf.Tan(0.017453292f * fov * 0.5f) / Mathf.Tan(0.017453292f * this.float_0 * 0.5f);
		}

		// Token: 0x0600DCB2 RID: 56498 RVA: 0x00209FAB File Offset: 0x002081AB
		public void OnPreCull()
		{
			this.float_1 = QualitySettings.lodBias;
			QualitySettings.lodBias = this.float_1 * this.LodBiasFactor;
		}

		// Token: 0x0600DCB3 RID: 56499 RVA: 0x00209FCA File Offset: 0x002081CA
		public void OnPostRender()
		{
			QualitySettings.lodBias = this.float_1;
		}

		// Token: 0x0400A835 RID: 43061
		[SerializeField]
		public float LodBiasFactor = 1f;

		// Token: 0x0400A836 RID: 43062
		private float float_0 = 75f;

		// Token: 0x0400A837 RID: 43063
		private float float_1 = 1f;
	}
}
