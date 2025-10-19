using System;
using UnityEngine;

namespace UI.BattleUI.Gestures
{
	// Token: 0x020009E0 RID: 2528
	public class BaseTransformSolver : MonoBehaviour
	{
		// Token: 0x060052AC RID: 21164 RVA: 0x001AF1D5 File Offset: 0x001AD3D5
		public virtual void SetChild(Transform child)
		{
			if (child.parent != base.transform)
			{
				child.SetParent(base.transform);
			}
		}

		// Token: 0x060052AD RID: 21165 RVA: 0x001AF1F6 File Offset: 0x001AD3F6
		public virtual void CleanUp()
		{
		}
	}
}
