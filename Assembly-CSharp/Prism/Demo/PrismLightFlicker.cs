using System;
using UnityEngine;

namespace Prism.Demo
{
	// Token: 0x02000B9A RID: 2970
	[RequireComponent(typeof(Light))]
	public class PrismLightFlicker : MonoBehaviour
	{
		// Token: 0x06005D17 RID: 23831 RVA: 0x001B64B4 File Offset: 0x001B46B4
		public void Start()
		{
			this.light_0 = base.GetComponent<Light>();
			this.float_1 = this.light_0.intensity;
		}

		// Token: 0x06005D18 RID: 23832 RVA: 0x001B64D3 File Offset: 0x001B46D3
		public static float smethod_0(float start, float end, float t)
		{
			end -= start;
			return end * t * t * t + start;
		}

		// Token: 0x06005D19 RID: 23833 RVA: 0x003F520C File Offset: 0x003F340C
		public void Update()
		{
			this.light_0.intensity = PrismLightFlicker.smethod_0(this.light_0.intensity, this.float_2, this.float_3);
			this.float_3 += Time.deltaTime * this.flickerSpeed;
			this.float_3 = Mathf.Min(this.float_3, 1f);
			if (Time.time < this.float_0)
			{
				return;
			}
			float num = UnityEngine.Random.Range(0f, 1f);
			if (num > this.flickerChance)
			{
				num += this.offset;
				this.float_2 = this.float_1 * num;
				this.float_0 = Time.time + UnityEngine.Random.Range(this.minAliveTime, this.maxAliveTime);
				this.float_3 = 0f;
			}
		}

		// Token: 0x04005249 RID: 21065
		[Range(-2f, 2f)]
		public float offset = 0.3f;

		// Token: 0x0400524A RID: 21066
		[Range(0f, 1f)]
		public float flickerChance = 0.395f;

		// Token: 0x0400524B RID: 21067
		[Range(0f, 5f)]
		public float minAliveTime = 0.04f;

		// Token: 0x0400524C RID: 21068
		[Range(0f, 5f)]
		public float maxAliveTime = 0.52f;

		// Token: 0x0400524D RID: 21069
		[Range(0f, 5f)]
		public float flickerSpeed = 2f;

		// Token: 0x0400524E RID: 21070
		private float float_0;

		// Token: 0x0400524F RID: 21071
		private Light light_0;

		// Token: 0x04005250 RID: 21072
		private float float_1;

		// Token: 0x04005251 RID: 21073
		private float float_2;

		// Token: 0x04005252 RID: 21074
		private float float_3;
	}
}
