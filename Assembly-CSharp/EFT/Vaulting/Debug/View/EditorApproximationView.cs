using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;
using UnityEngine;

namespace EFT.Vaulting.Debug.View
{
	// Token: 0x0200160B RID: 5643
	public class EditorApproximationView : MonoBehaviour
	{
		// Token: 0x140002B5 RID: 693
		// (add) Token: 0x0600B296 RID: 45718 RVA: 0x0051995C File Offset: 0x00517B5C
		// (remove) Token: 0x0600B297 RID: 45719 RVA: 0x00519994 File Offset: 0x00517B94
		public event Action OnNeedUpdatePointsEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600B298 RID: 45720 RVA: 0x005199CC File Offset: 0x00517BCC
		public void ShowApproximatedLine(List<VaultingPoint> points)
		{
			for (int i = 1; i < points.Count; i++)
			{
				Debug.DrawLine(points[i - 1].WorldPoint, points[i].WorldPoint, Color.red);
			}
		}

		// Token: 0x0600B299 RID: 45721 RVA: 0x001EE6ED File Offset: 0x001EC8ED
		public void Update()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400900A RID: 36874
		[CompilerGenerated]
		private Action action_0;
	}
}
