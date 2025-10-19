using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB3 RID: 3507
	[Serializable]
	public class ConstraintPositionOffset : Constraint
	{
		// Token: 0x06006BC3 RID: 27587 RVA: 0x004336A4 File Offset: 0x004318A4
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
			if (!this.Initiated)
			{
				this.DefaultLocalPosition = this.transform.localPosition;
				this.LastLocalPosition = this.transform.localPosition;
				this.Initiated = true;
			}
			if (this.Boolean_0)
			{
				this.DefaultLocalPosition = this.transform.localPosition;
			}
			this.transform.localPosition = this.DefaultLocalPosition;
			this.transform.position += this.offset * this.weight;
			this.LastLocalPosition = this.transform.localPosition;
		}

		// Token: 0x06006BC4 RID: 27588 RVA: 0x001BFF13 File Offset: 0x001BE113
		public ConstraintPositionOffset()
		{
		}

		// Token: 0x06006BC5 RID: 27589 RVA: 0x001BFF1B File Offset: 0x001BE11B
		public ConstraintPositionOffset(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06006BC6 RID: 27590 RVA: 0x001BFF2A File Offset: 0x001BE12A
		public bool Boolean_0
		{
			get
			{
				return this.transform.localPosition != this.LastLocalPosition;
			}
		}

		// Token: 0x04005E8D RID: 24205
		public Vector3 offset;

		// Token: 0x04005E8E RID: 24206
		[NonSerialized]
		public Vector3 DefaultLocalPosition;

		// Token: 0x04005E8F RID: 24207
		[NonSerialized]
		public Vector3 LastLocalPosition;

		// Token: 0x04005E90 RID: 24208
		[NonSerialized]
		public bool Initiated;
	}
}
