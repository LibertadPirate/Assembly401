using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB1 RID: 3505
	[Serializable]
	public abstract class Constraint
	{
		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06006BBD RID: 27581 RVA: 0x001BFEA6 File Offset: 0x001BE0A6
		public bool isValid
		{
			get
			{
				return this.transform != null;
			}
		}

		// Token: 0x06006BBE RID: 27582
		public abstract void UpdateConstraint();

		// Token: 0x06006BBF RID: 27583 RVA: 0x001BFEB4 File Offset: 0x001BE0B4
		public Constraint()
		{
		}

		// Token: 0x04005E8A RID: 24202
		public Transform transform;

		// Token: 0x04005E8B RID: 24203
		public float weight;
	}
}
