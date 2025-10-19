using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB6 RID: 3510
	[Serializable]
	public class Constraints
	{
		// Token: 0x06006BCE RID: 27598 RVA: 0x001BFFC8 File Offset: 0x001BE1C8
		public bool IsValid()
		{
			return this.transform != null;
		}

		// Token: 0x06006BCF RID: 27599 RVA: 0x001BFFD6 File Offset: 0x001BE1D6
		public void Initiate(Transform transform)
		{
			this.transform = transform;
			this.position = transform.position;
			this.rotation = transform.eulerAngles;
		}

		// Token: 0x06006BD0 RID: 27600 RVA: 0x00433814 File Offset: 0x00431A14
		public void Update()
		{
			if (!this.IsValid())
			{
				return;
			}
			this.transform.position += this.positionOffset;
			if (this.positionWeight > 0f)
			{
				this.transform.position = Vector3.Lerp(this.transform.position, this.position, this.positionWeight);
			}
			this.transform.rotation = Quaternion.Euler(this.rotationOffset) * this.transform.rotation;
			if (this.rotationWeight > 0f)
			{
				this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.Euler(this.rotation), this.rotationWeight);
			}
		}

		// Token: 0x04005E98 RID: 24216
		public Transform transform;

		// Token: 0x04005E99 RID: 24217
		public Vector3 positionOffset;

		// Token: 0x04005E9A RID: 24218
		public Vector3 position;

		// Token: 0x04005E9B RID: 24219
		[Range(0f, 1f)]
		public float positionWeight;

		// Token: 0x04005E9C RID: 24220
		public Vector3 rotationOffset;

		// Token: 0x04005E9D RID: 24221
		public Vector3 rotation;

		// Token: 0x04005E9E RID: 24222
		[Range(0f, 1f)]
		public float rotationWeight;
	}
}
