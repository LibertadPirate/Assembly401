using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000D94 RID: 3476
	public class CameraControllerFPS : MonoBehaviour
	{
		// Token: 0x06006AD1 RID: 27345 RVA: 0x0042EEC8 File Offset: 0x0042D0C8
		public void Awake()
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			this.float_0 = eulerAngles.y;
			this.float_1 = eulerAngles.x;
		}

		// Token: 0x06006AD2 RID: 27346 RVA: 0x0042EEFC File Offset: 0x0042D0FC
		public void LateUpdate()
		{
			Cursor.lockState = CursorLockMode.Locked;
			this.float_0 += Input.GetAxis("Mouse X") * this.rotationSensitivity;
			this.float_1 = this.method_0(this.float_1 - Input.GetAxis("Mouse Y") * this.rotationSensitivity, this.yMinLimit, this.yMaxLimit);
			base.transform.rotation = Quaternion.AngleAxis(this.float_0, Vector3.up) * Quaternion.AngleAxis(this.float_1, Vector3.right);
		}

		// Token: 0x06006AD3 RID: 27347 RVA: 0x001BF34B File Offset: 0x001BD54B
		public float method_0(float angle, float min, float max)
		{
			if (angle < -360f)
			{
				angle += 360f;
			}
			if (angle > 360f)
			{
				angle -= 360f;
			}
			return Mathf.Clamp(angle, min, max);
		}

		// Token: 0x04005DBB RID: 23995
		public float rotationSensitivity = 3f;

		// Token: 0x04005DBC RID: 23996
		public float yMinLimit = -89f;

		// Token: 0x04005DBD RID: 23997
		public float yMaxLimit = 89f;

		// Token: 0x04005DBE RID: 23998
		private float float_0;

		// Token: 0x04005DBF RID: 23999
		private float float_1;
	}
}
