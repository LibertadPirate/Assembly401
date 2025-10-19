using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D27 RID: 7463
	[RequireComponent(typeof(Collider))]
	public class ColliderReporter : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x140003B5 RID: 949
		// (add) Token: 0x0600E494 RID: 58516 RVA: 0x005A62FC File Offset: 0x005A44FC
		// (remove) Token: 0x0600E495 RID: 58517 RVA: 0x005A6334 File Offset: 0x005A4534
		public event Action<ColliderReporter, Collider> OnTriggerEnterEvent
		{
			[CompilerGenerated]
			add
			{
				Action<ColliderReporter, Collider> action = this.action_0;
				Action<ColliderReporter, Collider> action2;
				do
				{
					action2 = action;
					Action<ColliderReporter, Collider> value2 = (Action<ColliderReporter, Collider>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ColliderReporter, Collider>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ColliderReporter, Collider> action = this.action_0;
				Action<ColliderReporter, Collider> action2;
				do
				{
					action2 = action;
					Action<ColliderReporter, Collider> value2 = (Action<ColliderReporter, Collider>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ColliderReporter, Collider>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003B6 RID: 950
		// (add) Token: 0x0600E496 RID: 58518 RVA: 0x005A636C File Offset: 0x005A456C
		// (remove) Token: 0x0600E497 RID: 58519 RVA: 0x005A63A4 File Offset: 0x005A45A4
		public event Action<ColliderReporter, Collider> OnTriggerExitEvent
		{
			[CompilerGenerated]
			add
			{
				Action<ColliderReporter, Collider> action = this.action_1;
				Action<ColliderReporter, Collider> action2;
				do
				{
					action2 = action;
					Action<ColliderReporter, Collider> value2 = (Action<ColliderReporter, Collider>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<ColliderReporter, Collider>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<ColliderReporter, Collider> action = this.action_1;
				Action<ColliderReporter, Collider> action2;
				do
				{
					action2 = action;
					Action<ColliderReporter, Collider> value2 = (Action<ColliderReporter, Collider>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<ColliderReporter, Collider>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002777 RID: 10103
		// (get) Token: 0x0600E498 RID: 58520 RVA: 0x0020FF04 File Offset: 0x0020E104
		public string Description { get; } = "ColliderReporter";

		// Token: 0x0600E499 RID: 58521 RVA: 0x0020FF0C File Offset: 0x0020E10C
		public void OnTriggerEnter(Collider col)
		{
			this.Entered = true;
			if (this.action_0 != null)
			{
				this.action_0(this, col);
			}
		}

		// Token: 0x0600E49A RID: 58522 RVA: 0x0020FF2A File Offset: 0x0020E12A
		public void OnTriggerExit(Collider col)
		{
			this.Entered = false;
			if (this.action_1 != null)
			{
				this.action_1(this, col);
			}
		}

		// Token: 0x0600E49B RID: 58523 RVA: 0x0020FF48 File Offset: 0x0020E148
		public void AddOwner(MonoBehaviour disablerCullingObject)
		{
			if (!this.Owners.Contains(disablerCullingObject))
			{
				this.Owners.Add(disablerCullingObject);
			}
		}

		// Token: 0x0600E49C RID: 58524 RVA: 0x0020FF64 File Offset: 0x0020E164
		public void RemoveOwner(MonoBehaviour disablerCullingObject)
		{
			this.Owners.Remove(disablerCullingObject);
		}

		// Token: 0x0600E49D RID: 58525 RVA: 0x005A63DC File Offset: 0x005A45DC
		[Conditional("UNITY_EDITOR")]
		public void method_0()
		{
			for (int i = this.Owners.Count - 1; i >= 0; i--)
			{
				if (this.Owners[i] == null)
				{
					this.Owners.RemoveAt(i);
				}
			}
		}

		// Token: 0x17002778 RID: 10104
		// (get) Token: 0x0600E49F RID: 58527 RVA: 0x0020FF92 File Offset: 0x0020E192
		// (set) Token: 0x0600E4A0 RID: 58528 RVA: 0x0020FF9A File Offset: 0x0020E19A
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

		// Token: 0x0400ACAD RID: 44205
		[CompilerGenerated]
		private Action<ColliderReporter, Collider> action_0;

		// Token: 0x0400ACAE RID: 44206
		[CompilerGenerated]
		private Action<ColliderReporter, Collider> action_1;

		// Token: 0x0400ACAF RID: 44207
		[NonSerialized]
		public List<MonoBehaviour> Owners = new List<MonoBehaviour>(2);

		// Token: 0x0400ACB0 RID: 44208
		[NonSerialized]
		public bool IsInverse;

		// Token: 0x0400ACB1 RID: 44209
		[NonSerialized]
		public bool Entered;

		// Token: 0x0400ACB2 RID: 44210
		[CompilerGenerated]
		private readonly string string_0;
	}
}
