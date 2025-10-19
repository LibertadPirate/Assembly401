using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DA6 RID: 3494
	public abstract class CharacterAnimationBase : MonoBehaviour
	{
		// Token: 0x06006B63 RID: 27491 RVA: 0x001BFACF File Offset: 0x001BDCCF
		public virtual Vector3 GetPivotPoint()
		{
			return base.transform.position;
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06006B64 RID: 27492 RVA: 0x001BFADC File Offset: 0x001BDCDC
		public virtual bool animationGrounded
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06006B65 RID: 27493 RVA: 0x00431864 File Offset: 0x0042FA64
		public float GetAngleFromForward(Vector3 worldDirection)
		{
			Vector3 vector = base.transform.InverseTransformDirection(worldDirection);
			return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		}

		// Token: 0x06006B66 RID: 27494 RVA: 0x00431898 File Offset: 0x0042FA98
		public virtual void Start()
		{
			if (base.transform.parent.GetComponent<CharacterBase>() == null)
			{
				Debug.LogWarning("Animation controllers should be parented to character controllers!", base.transform);
			}
			this.vector3_0 = base.transform.position;
			this.vector3_1 = base.transform.parent.InverseTransformPoint(base.transform.position);
			this.quaternion_1 = base.transform.rotation;
			this.quaternion_0 = Quaternion.Inverse(base.transform.parent.rotation) * base.transform.rotation;
		}

		// Token: 0x06006B67 RID: 27495 RVA: 0x0043193C File Offset: 0x0042FB3C
		public virtual void LateUpdate()
		{
			if (this.smoothFollow)
			{
				base.transform.position = Vector3.Lerp(this.vector3_0, base.transform.parent.TransformPoint(this.vector3_1), Time.deltaTime * this.smoothFollowSpeed);
				base.transform.rotation = Quaternion.Lerp(this.quaternion_1, base.transform.parent.rotation * this.quaternion_0, Time.deltaTime * this.smoothFollowSpeed);
			}
			this.vector3_0 = base.transform.position;
			this.quaternion_1 = base.transform.rotation;
		}

		// Token: 0x06006B68 RID: 27496 RVA: 0x001BFADF File Offset: 0x001BDCDF
		public CharacterAnimationBase()
		{
		}

		// Token: 0x04005E17 RID: 24087
		public bool smoothFollow = true;

		// Token: 0x04005E18 RID: 24088
		public float smoothFollowSpeed = 20f;

		// Token: 0x04005E19 RID: 24089
		private Vector3 vector3_0;

		// Token: 0x04005E1A RID: 24090
		private Vector3 vector3_1;

		// Token: 0x04005E1B RID: 24091
		private Quaternion quaternion_0;

		// Token: 0x04005E1C RID: 24092
		private Quaternion quaternion_1;
	}
}
