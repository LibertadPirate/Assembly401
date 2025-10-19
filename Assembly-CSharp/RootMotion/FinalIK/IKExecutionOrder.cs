using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DC5 RID: 3525
	public class IKExecutionOrder : MonoBehaviour
	{
		// Token: 0x06006C6E RID: 27758 RVA: 0x00436218 File Offset: 0x00434418
		public void Start()
		{
			for (int i = 0; i < this.IKComponents.Length; i++)
			{
				this.IKComponents[i].enabled = false;
			}
		}

		// Token: 0x06006C6F RID: 27759 RVA: 0x00436248 File Offset: 0x00434448
		public void LateUpdate()
		{
			for (int i = 0; i < this.IKComponents.Length; i++)
			{
				this.IKComponents[i].GetIKSolver().Update();
			}
		}

		// Token: 0x04005F07 RID: 24327
		public IK[] IKComponents;
	}
}
