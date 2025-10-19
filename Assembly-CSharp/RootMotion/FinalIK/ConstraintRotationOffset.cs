using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB5 RID: 3509
	[Serializable]
	public class ConstraintRotationOffset : Constraint
	{
		// Token: 0x06006BCA RID: 27594 RVA: 0x0043375C File Offset: 0x0043195C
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
				this.DefaultLocalRotation = this.transform.localRotation;
				this.LastLocalRotation = this.transform.localRotation;
				this.Initiated = true;
			}
			if (this.Boolean_0)
			{
				this.DefaultLocalRotation = this.transform.localRotation;
			}
			this.transform.localRotation = this.DefaultLocalRotation;
			this.transform.rotation = Quaternion.Slerp(this.transform.rotation, this.offset, this.weight);
			this.LastLocalRotation = this.transform.localRotation;
		}

		// Token: 0x06006BCB RID: 27595 RVA: 0x001BFF99 File Offset: 0x001BE199
		public ConstraintRotationOffset()
		{
		}

		// Token: 0x06006BCC RID: 27596 RVA: 0x001BFFA1 File Offset: 0x001BE1A1
		public ConstraintRotationOffset(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06006BCD RID: 27597 RVA: 0x001BFFB0 File Offset: 0x001BE1B0
		public bool Boolean_0
		{
			get
			{
				return this.transform.localRotation != this.LastLocalRotation;
			}
		}

		// Token: 0x04005E92 RID: 24210
		public Quaternion offset;

		// Token: 0x04005E93 RID: 24211
		[NonSerialized]
		public Quaternion DefaultRotation;

		// Token: 0x04005E94 RID: 24212
		[NonSerialized]
		public Quaternion DefaultLocalRotation;

		// Token: 0x04005E95 RID: 24213
		[NonSerialized]
		public Quaternion LastLocalRotation;

		// Token: 0x04005E96 RID: 24214
		[NonSerialized]
		public Quaternion DefaultTargetLocalRotation;

		// Token: 0x04005E97 RID: 24215
		[NonSerialized]
		public bool Initiated;
	}
}
