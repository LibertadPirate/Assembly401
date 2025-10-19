using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C32 RID: 3122
	public class SpaceshipMobileController : MonoBehaviour
	{
		// Token: 0x060060AB RID: 24747 RVA: 0x00402FFC File Offset: 0x004011FC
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

		// Token: 0x060060AC RID: 24748 RVA: 0x001B883B File Offset: 0x001B6A3B
		public void FixedUpdate()
		{
			this.method_0();
			this.method_1();
			this.method_2();
		}

		// Token: 0x060060AD RID: 24749 RVA: 0x001B884F File Offset: 0x001B6A4F
		public void method_0()
		{
			this.float_3 = this.spaceShipJoystick.inputDirection.x;
			this.float_2 = this.spaceShipJoystick.inputDirection.z;
		}

		// Token: 0x060060AE RID: 24750 RVA: 0x001B887D File Offset: 0x001B6A7D
		public void SetRollInput(float rollInput)
		{
			this.float_0 = rollInput;
		}

		// Token: 0x060060AF RID: 24751 RVA: 0x001B8886 File Offset: 0x001B6A86
		public void SetThrustInput(bool isThrusting)
		{
			this.float_1 = (isThrusting ? 1f : 0f);
		}

		// Token: 0x060060B0 RID: 24752 RVA: 0x004030AC File Offset: 0x004012AC
		public void method_1()
		{
			this.rigidbody_0.AddRelativeTorque(Vector3.up * this.float_3 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeTorque(Vector3.right * this.float_2 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeTorque(Vector3.forward * this.float_0 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeForce(Vector3.forward * this.float_1 * this.enginePower * Time.deltaTime);
		}

		// Token: 0x060060B1 RID: 24753 RVA: 0x0040317C File Offset: 0x0040137C
		public void method_2()
		{
			this.emissionModule_0.rateOverTime = this.float_4 * this.float_1;
			this.emissionModule_1.rateOverTime = Mathf.Lerp(0.5f * this.float_5, this.float_5, this.float_1);
			if (this.light_0)
			{
				this.light_0.intensity = Mathf.Clamp01(0.5f + this.float_1);
			}
		}

		// Token: 0x04005541 RID: 21825
		public float engineTorque = 1500f;

		// Token: 0x04005542 RID: 21826
		public float enginePower = 4500f;

		// Token: 0x04005543 RID: 21827
		public SpaceshipMobileJoystick spaceShipJoystick;

		// Token: 0x04005544 RID: 21828
		private Rigidbody rigidbody_0;

		// Token: 0x04005545 RID: 21829
		private float float_0;

		// Token: 0x04005546 RID: 21830
		private float float_1;

		// Token: 0x04005547 RID: 21831
		private float float_2;

		// Token: 0x04005548 RID: 21832
		private float float_3;

		// Token: 0x04005549 RID: 21833
		private ParticleSystem.EmissionModule emissionModule_0;

		// Token: 0x0400554A RID: 21834
		private ParticleSystem.EmissionModule emissionModule_1;

		// Token: 0x0400554B RID: 21835
		private Light light_0;

		// Token: 0x0400554C RID: 21836
		private float float_4;

		// Token: 0x0400554D RID: 21837
		private float float_5;
	}
}
