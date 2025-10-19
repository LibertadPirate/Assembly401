using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB2 RID: 3506
	[Serializable]
	public class ConstraintPosition : Constraint
	{
		// Token: 0x06006BC0 RID: 27584 RVA: 0x001BFEBC File Offset: 0x001BE0BC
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
			this.transform.position = Vector3.Lerp(this.transform.position, this.position, this.weight);
		}

		// Token: 0x06006BC1 RID: 27585 RVA: 0x001BFEFC File Offset: 0x001BE0FC
		public ConstraintPosition()
		{
		}

		// Token: 0x06006BC2 RID: 27586 RVA: 0x001BFF04 File Offset: 0x001BE104
		public ConstraintPosition(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x04005E8C RID: 24204
		public Vector3 position;
	}
}
