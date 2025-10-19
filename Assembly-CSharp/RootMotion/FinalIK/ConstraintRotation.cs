using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB4 RID: 3508
	[Serializable]
	public class ConstraintRotation : Constraint
	{
		// Token: 0x06006BC7 RID: 27591 RVA: 0x001BFF42 File Offset: 0x001BE142
		public override void UpdateConstraint()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.isValid)
			{
				return;
			}
			this.transform.rotation = Quaternion.Slerp(this.transform.rotation, this.rotation, this.weight);
		}

		// Token: 0x06006BC8 RID: 27592 RVA: 0x001BFF82 File Offset: 0x001BE182
		public ConstraintRotation()
		{
		}

		// Token: 0x06006BC9 RID: 27593 RVA: 0x001BFF8A File Offset: 0x001BE18A
		public ConstraintRotation(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x04005E91 RID: 24209
		public Quaternion rotation;
	}
}
