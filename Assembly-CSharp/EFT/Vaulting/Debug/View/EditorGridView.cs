using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;
using UnityEngine;

namespace EFT.Vaulting.Debug.View
{
	// Token: 0x0200160C RID: 5644
	public class EditorGridView : MonoBehaviour
	{
		// Token: 0x140002B6 RID: 694
		// (add) Token: 0x0600B29B RID: 45723 RVA: 0x00519A10 File Offset: 0x00517C10
		// (remove) Token: 0x0600B29C RID: 45724 RVA: 0x00519A48 File Offset: 0x00517C48
		public event Action OnUpdateTransform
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

		// Token: 0x140002B7 RID: 695
		// (add) Token: 0x0600B29D RID: 45725 RVA: 0x00519A80 File Offset: 0x00517C80
		// (remove) Token: 0x0600B29E RID: 45726 RVA: 0x00519AB8 File Offset: 0x00517CB8
		public event Action OnUpdateDrawGrid
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600B29F RID: 45727 RVA: 0x001EE707 File Offset: 0x001EC907
		public void OnDrawGizmos()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			Action action2 = this.action_1;
			if (action2 != null)
			{
				action2();
			}
			if (this._drawRootPoint)
			{
				this.method_0();
			}
			if (this._drawHitPoints)
			{
				this.method_1();
			}
		}

		// Token: 0x0600B2A0 RID: 45728 RVA: 0x001EE747 File Offset: 0x001EC947
		public void UpdateDataModel(GStruct316 dataModel)
		{
			this.gstruct316_0 = dataModel;
		}

		// Token: 0x0600B2A1 RID: 45729 RVA: 0x00519AF0 File Offset: 0x00517CF0
		public void method_0()
		{
			Gizmos.color = Color.blue;
			Vector3 rootGridPosition = this.gstruct316_0.RootGridPosition;
			rootGridPosition.y += 2f;
			Gizmos.DrawSphere(rootGridPosition, 0.2f);
		}

		// Token: 0x0600B2A2 RID: 45730 RVA: 0x00519B30 File Offset: 0x00517D30
		public void method_1()
		{
			foreach (VaultingPoint vaultingPoint in this.gstruct316_0.HitPointsXY)
			{
				this.method_2(vaultingPoint.WorldPoint, Color.red);
			}
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(this.gstruct316_0.MaxWeightPoint.WorldPoint, 0.05f);
			foreach (VaultingPoint vaultingPoint2 in this.gstruct316_0.HitPointsYZ)
			{
				this.method_2(vaultingPoint2.WorldPoint, Color.green);
			}
		}

		// Token: 0x0600B2A3 RID: 45731 RVA: 0x001EE750 File Offset: 0x001EC950
		public void method_2(Vector3 position, Color color)
		{
			Gizmos.color = color;
			Gizmos.DrawSphere(position, 0.01f);
		}

		// Token: 0x0400900B RID: 36875
		[SerializeField]
		private bool _drawRootPoint;

		// Token: 0x0400900C RID: 36876
		[SerializeField]
		private bool _drawHitPoints;

		// Token: 0x0400900D RID: 36877
		private GStruct316 gstruct316_0;

		// Token: 0x0400900E RID: 36878
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400900F RID: 36879
		[CompilerGenerated]
		private Action action_1;
	}
}
