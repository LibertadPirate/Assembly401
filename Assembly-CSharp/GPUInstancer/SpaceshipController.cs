using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C3E RID: 3134
	public class SpaceshipController : MonoBehaviour
	{
		// Token: 0x060060FA RID: 24826 RVA: 0x0040493C File Offset: 0x00402B3C
		public void Awake()
		{
			this.rigidbody_0 = base.GetComponent<Rigidbody>();
			this.emissionModule_0 = base.transform.GetChild(0).GetComponent<ParticleSystem>().emission;
			this.float_4 = this.emissionModule_0.rateOverTime.constant;
			this.emissionModule_1 = base.transform.GetChild(0).GetChild(0).GetComponent<ParticleSystem>().emission;
			this.float_5 = this.emissionModule_1.rateOverTime.constant;
			Transform transform = base.transform.Find("EngineGlowLight");
			if (transform)
			{
				this.light_0 = transform.GetComponent<Light>();
			}
		}

		// Token: 0x060060FB RID: 24827 RVA: 0x001B8BDE File Offset: 0x001B6DDE
		public void FixedUpdate()
		{
			this.method_0();
			this.method_1();
			this.method_2();
		}

		// Token: 0x060060FC RID: 24828 RVA: 0x004049EC File Offset: 0x00402BEC
		public void method_0()
		{
			this.float_3 = Input.GetAxis("Horizontal");
			this.float_1 = Input.GetAxis("Jump");
			this.float_2 = Input.GetAxis("Vertical");
			this.float_0 = (Input.GetKey(KeyCode.Q) ? 1f : (Input.GetKey(KeyCode.E) ? -1f : 0f));
		}

		// Token: 0x060060FD RID: 24829 RVA: 0x00404A54 File Offset: 0x00402C54
		public void method_1()
		{
			this.rigidbody_0.AddRelativeTorque(Vector3.up * this.float_3 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeTorque(Vector3.right * this.float_2 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeTorque(Vector3.forward * this.float_0 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeForce(Vector3.forward * this.float_1 * this.enginePower * Time.deltaTime);
		}

		// Token: 0x060060FE RID: 24830 RVA: 0x00404B24 File Offset: 0x00402D24
		public void method_2()
		{
			this.emissionModule_0.rateOverTime = this.float_4 * this.float_1;
			this.emissionModule_1.rateOverTime = Mathf.Lerp(0.5f * this.float_5, this.float_5, this.float_1);
			if (this.light_0)
			{
				this.light_0.intensity = Mathf.Clamp01(0.5f + this.float_1);
			}
		}

		// Token: 0x040055A4 RID: 21924
		public float engineTorque = 1500f;

		// Token: 0x040055A5 RID: 21925
		public float enginePower = 4500f;

		// Token: 0x040055A6 RID: 21926
		private Rigidbody rigidbody_0;

		// Token: 0x040055A7 RID: 21927
		private float float_0;

		// Token: 0x040055A8 RID: 21928
		private float float_1;

		// Token: 0x040055A9 RID: 21929
		private float float_2;

		// Token: 0x040055AA RID: 21930
		private float float_3;

		// Token: 0x040055AB RID: 21931
		private ParticleSystem.EmissionModule emissionModule_0;

		// Token: 0x040055AC RID: 21932
		private ParticleSystem.EmissionModule emissionModule_1;

		// Token: 0x040055AD RID: 21933
		private Light light_0;

		// Token: 0x040055AE RID: 21934
		private float float_4;

		// Token: 0x040055AF RID: 21935
		private float float_5;
	}
}
