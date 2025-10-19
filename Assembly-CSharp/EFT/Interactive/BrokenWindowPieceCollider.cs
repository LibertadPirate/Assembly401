using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D23 RID: 7459
	public class BrokenWindowPieceCollider : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
	{
		// Token: 0x140003B4 RID: 948
		// (add) Token: 0x0600E464 RID: 58468 RVA: 0x005A49CC File Offset: 0x005A2BCC
		// (remove) Token: 0x0600E465 RID: 58469 RVA: 0x005A4A04 File Offset: 0x005A2C04
		public event Action<Vector3, Vector3> OnPlayerCollision
		{
			[CompilerGenerated]
			add
			{
				Action<Vector3, Vector3> action = this.action_0;
				Action<Vector3, Vector3> action2;
				do
				{
					action2 = action;
					Action<Vector3, Vector3> value2 = (Action<Vector3, Vector3>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Vector3, Vector3>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Vector3, Vector3> action = this.action_0;
				Action<Vector3, Vector3> action2;
				do
				{
					action2 = action;
					Action<Vector3, Vector3> value2 = (Action<Vector3, Vector3>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Vector3, Vector3>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002774 RID: 10100
		// (get) Token: 0x0600E466 RID: 58470 RVA: 0x0020FE12 File Offset: 0x0020E012
		public string Description
		{
			get
			{
				return "BrokenWindowPieceCollider";
			}
		}

		// Token: 0x0600E467 RID: 58471 RVA: 0x005A4A3C File Offset: 0x005A2C3C
		public void OnTriggerStay(Collider enteredCollider, Collider triggerCollider)
		{
			if (Time.time < this.float_0)
			{
				return;
			}
			if (Physics.CheckBox(this.Collider.bounds.center, this.Collider.bounds.extents, base.transform.rotation, LayerMaskClass.PlayerMask))
			{
				this.float_0 = Time.time + 0.2f;
				Action<Vector3, Vector3> action = this.action_0;
				if (action != null)
				{
					action(enteredCollider.transform.position, base.transform.position - enteredCollider.transform.position);
				}
				this.action_0 = null;
			}
		}

		// Token: 0x0600E468 RID: 58472 RVA: 0x0020FE19 File Offset: 0x0020E019
		public void OnTriggerEnter(Collider col)
		{
		}

		// Token: 0x0600E469 RID: 58473 RVA: 0x0020FE1B File Offset: 0x0020E01B
		public void OnTriggerExit(Collider col)
		{
		}

		// Token: 0x0600E46A RID: 58474 RVA: 0x0020FE1D File Offset: 0x0020E01D
		public void UnsubscibeAction()
		{
			this.action_0 = null;
		}

		// Token: 0x17002775 RID: 10101
		// (get) Token: 0x0600E46C RID: 58476 RVA: 0x0020FE2E File Offset: 0x0020E02E
		// (set) Token: 0x0600E46D RID: 58477 RVA: 0x0020FE36 File Offset: 0x0020E036
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400AC98 RID: 44184
		[CompilerGenerated]
		private Action<Vector3, Vector3> action_0;

		// Token: 0x0400AC99 RID: 44185
		public BoxCollider Collider;

		// Token: 0x0400AC9A RID: 44186
		private float float_0;
	}
}
