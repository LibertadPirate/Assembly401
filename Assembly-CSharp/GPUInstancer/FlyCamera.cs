using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C37 RID: 3127
	public class FlyCamera : MonoBehaviour
	{
		// Token: 0x060060D8 RID: 24792 RVA: 0x00403E18 File Offset: 0x00402018
		public void Start()
		{
			this.vector3_0 = Vector3.zero;
			this.vector3_1 = base.transform.rotation.eulerAngles;
		}

		// Token: 0x060060D9 RID: 24793 RVA: 0x00403E4C File Offset: 0x0040204C
		public void Update()
		{
			if (Input.GetMouseButton(1))
			{
				this.vector3_1.x = this.vector3_1.x - Input.GetAxis("Mouse Y") * this.rotationSpeed;
				this.vector3_1.y = this.vector3_1.y + Input.GetAxis("Mouse X") * this.rotationSpeed;
				base.transform.eulerAngles = this.vector3_1;
			}
			this.method_0();
			base.transform.Translate(this.vector3_0);
		}

		// Token: 0x060060DA RID: 24794 RVA: 0x00403ECC File Offset: 0x004020CC
		public void method_0()
		{
			this.vector3_0.x = 0f;
			this.vector3_0.y = 0f;
			this.vector3_0.z = 0f;
			if (Input.GetKey(KeyCode.W))
			{
				this.vector3_0.z = this.vector3_0.z + 1f;
			}
			if (Input.GetKey(KeyCode.S))
			{
				this.vector3_0.z = this.vector3_0.z - 1f;
			}
			if (Input.GetKey(KeyCode.A))
			{
				this.vector3_0.x = this.vector3_0.x - 1f;
			}
			if (Input.GetKey(KeyCode.D))
			{
				this.vector3_0.x = this.vector3_0.x + 1f;
			}
			if (Input.GetKey(KeyCode.Q))
			{
				this.vector3_0.y = this.vector3_0.y - 1f;
			}
			if (Input.GetKey(KeyCode.E))
			{
				this.vector3_0.y = this.vector3_0.y + 1f;
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				this.vector3_0 *= Time.deltaTime * this.shiftSpeed;
				return;
			}
			this.vector3_0 *= Time.deltaTime * this.mainSpeed;
		}

		// Token: 0x0400556B RID: 21867
		public float mainSpeed = 10f;

		// Token: 0x0400556C RID: 21868
		public float shiftSpeed = 30f;

		// Token: 0x0400556D RID: 21869
		public float rotationSpeed = 5f;

		// Token: 0x0400556E RID: 21870
		private Vector3 vector3_0;

		// Token: 0x0400556F RID: 21871
		private Vector3 vector3_1;
	}
}
