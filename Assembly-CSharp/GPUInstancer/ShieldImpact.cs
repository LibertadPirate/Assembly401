using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C3C RID: 3132
	public class ShieldImpact : MonoBehaviour
	{
		// Token: 0x060060F1 RID: 24817 RVA: 0x001B8B65 File Offset: 0x001B6D65
		public void Awake()
		{
			this.material_0 = base.transform.Find("ImpactShield").GetComponent<MeshRenderer>().material;
		}

		// Token: 0x060060F2 RID: 24818 RVA: 0x004045D8 File Offset: 0x004027D8
		public void Update()
		{
			if (this.float_0 > 0f)
			{
				this.float_0 -= Time.deltaTime * 1000f;
				if (this.float_0 < 0f)
				{
					this.float_0 = 0f;
				}
				this.material_0.SetFloat(ShieldImpact.int_0, this.float_0);
			}
		}

		// Token: 0x060060F3 RID: 24819 RVA: 0x00404638 File Offset: 0x00402838
		public void OnCollisionEnter(Collision collision)
		{
			foreach (ContactPoint contactPoint in collision.contacts)
			{
				this.material_0.SetVector(ShieldImpact.int_1, base.transform.InverseTransformPoint(contactPoint.point));
				this.float_0 = 500f;
				this.material_0.SetFloat(ShieldImpact.int_0, this.float_0);
			}
		}

		// Token: 0x04005591 RID: 21905
		private float float_0;

		// Token: 0x04005592 RID: 21906
		private Material material_0;

		// Token: 0x04005593 RID: 21907
		private static readonly int int_0 = Shader.PropertyToID("_ImpactTime");

		// Token: 0x04005594 RID: 21908
		private static readonly int int_1 = Shader.PropertyToID("_ImpactPosition");
	}
}
