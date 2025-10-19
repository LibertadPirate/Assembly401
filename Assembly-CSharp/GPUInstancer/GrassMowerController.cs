using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C3B RID: 3131
	public class GrassMowerController : MonoBehaviour
	{
		// Token: 0x060060EC RID: 24812 RVA: 0x001B8B09 File Offset: 0x001B6D09
		public void Awake()
		{
			this.rigidbody_0 = base.GetComponent<Rigidbody>();
		}

		// Token: 0x060060ED RID: 24813 RVA: 0x001B8B17 File Offset: 0x001B6D17
		public void FixedUpdate()
		{
			this.method_0();
			this.method_1();
		}

		// Token: 0x060060EE RID: 24814 RVA: 0x001B8B25 File Offset: 0x001B6D25
		public void method_0()
		{
			this.float_1 = Input.GetAxis("Horizontal");
			this.float_0 = Input.GetAxis("Jump");
		}

		// Token: 0x060060EF RID: 24815 RVA: 0x00404568 File Offset: 0x00402768
		public void method_1()
		{
			this.rigidbody_0.AddRelativeTorque(Vector3.up * this.float_1 * this.engineTorque * Time.deltaTime);
			this.rigidbody_0.AddRelativeForce(Vector3.forward * this.float_0 * this.enginePower * Time.deltaTime);
		}

		// Token: 0x0400558C RID: 21900
		public float engineTorque = 3500f;

		// Token: 0x0400558D RID: 21901
		public float enginePower = 4000f;

		// Token: 0x0400558E RID: 21902
		private Rigidbody rigidbody_0;

		// Token: 0x0400558F RID: 21903
		private float float_0;

		// Token: 0x04005590 RID: 21904
		private float float_1;
	}
}
