using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020005C5 RID: 1477
public class PhysicsTriggerHandler : MonoBehaviour, IPhysicsTrigger
{
	// Token: 0x1700081C RID: 2076
	// (get) Token: 0x06003058 RID: 12376 RVA: 0x00196B09 File Offset: 0x00194D09
	public string Description
	{
		get
		{
			return "PhysicsTriggerHandler";
		}
	}

	// Token: 0x14000098 RID: 152
	// (add) Token: 0x06003059 RID: 12377 RVA: 0x003332D0 File Offset: 0x003314D0
	// (remove) Token: 0x0600305A RID: 12378 RVA: 0x00333308 File Offset: 0x00331508
	public event Action<Collider> OnTriggerEnter
	{
		[CompilerGenerated]
		add
		{
			Action<Collider> action = this.action_0;
			Action<Collider> action2;
			do
			{
				action2 = action;
				Action<Collider> value2 = (Action<Collider>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Collider>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Collider> action = this.action_0;
			Action<Collider> action2;
			do
			{
				action2 = action;
				Action<Collider> value2 = (Action<Collider>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Collider>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000099 RID: 153
	// (add) Token: 0x0600305B RID: 12379 RVA: 0x00333340 File Offset: 0x00331540
	// (remove) Token: 0x0600305C RID: 12380 RVA: 0x00333378 File Offset: 0x00331578
	public event Action<Collider> OnTriggerExit
	{
		[CompilerGenerated]
		add
		{
			Action<Collider> action = this.action_1;
			Action<Collider> action2;
			do
			{
				action2 = action;
				Action<Collider> value2 = (Action<Collider>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Collider>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Collider> action = this.action_1;
			Action<Collider> action2;
			do
			{
				action2 = action;
				Action<Collider> value2 = (Action<Collider>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Collider>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600305D RID: 12381 RVA: 0x00196B10 File Offset: 0x00194D10
	public void Awake()
	{
		if (this.trigger == null)
		{
			this.trigger = base.GetComponent<Collider>();
		}
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x00196B2C File Offset: 0x00194D2C
	public void OnTriggerEnter(Collider col)
	{
		if (!base.enabled)
		{
			return;
		}
		Action<Collider> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(col);
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x00196B48 File Offset: 0x00194D48
	public void OnTriggerExit(Collider col)
	{
		if (!base.enabled)
		{
			return;
		}
		Action<Collider> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(col);
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x00196B64 File Offset: 0x00194D64
	public void OnDestroy()
	{
		this.action_0 = null;
		this.action_1 = null;
	}

	// Token: 0x1700081D RID: 2077
	// (get) Token: 0x06003062 RID: 12386 RVA: 0x00196B7C File Offset: 0x00194D7C
	// (set) Token: 0x06003063 RID: 12387 RVA: 0x00196B84 File Offset: 0x00194D84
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

	// Token: 0x04002627 RID: 9767
	[CompilerGenerated]
	private Action<Collider> action_0;

	// Token: 0x04002628 RID: 9768
	[CompilerGenerated]
	private Action<Collider> action_1;

	// Token: 0x04002629 RID: 9769
	public Collider trigger;
}
