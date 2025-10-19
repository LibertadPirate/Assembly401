using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200055B RID: 1371
[DisallowMultipleComponent]
public class RigidbodySpawner : MonoBehaviour
{
	// Token: 0x17000796 RID: 1942
	// (get) Token: 0x06002C7D RID: 11389 RVA: 0x00194457 File Offset: 0x00192657
	public Rigidbody Rigidbody
	{
		get
		{
			return this.rigidbody_0;
		}
	}

	// Token: 0x1400006E RID: 110
	// (add) Token: 0x06002C7E RID: 11390 RVA: 0x00327338 File Offset: 0x00325538
	// (remove) Token: 0x06002C7F RID: 11391 RVA: 0x00327370 File Offset: 0x00325570
	public event Action<RigidbodySpawner, Rigidbody> SpawnEvent
	{
		[CompilerGenerated]
		add
		{
			Action<RigidbodySpawner, Rigidbody> action = this.action_0;
			Action<RigidbodySpawner, Rigidbody> action2;
			do
			{
				action2 = action;
				Action<RigidbodySpawner, Rigidbody> value2 = (Action<RigidbodySpawner, Rigidbody>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<RigidbodySpawner, Rigidbody>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RigidbodySpawner, Rigidbody> action = this.action_0;
			Action<RigidbodySpawner, Rigidbody> action2;
			do
			{
				action2 = action;
				Action<RigidbodySpawner, Rigidbody> value2 = (Action<RigidbodySpawner, Rigidbody>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<RigidbodySpawner, Rigidbody>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400006F RID: 111
	// (add) Token: 0x06002C80 RID: 11392 RVA: 0x003273A8 File Offset: 0x003255A8
	// (remove) Token: 0x06002C81 RID: 11393 RVA: 0x003273E0 File Offset: 0x003255E0
	public event Action<RigidbodySpawner> RemoveEvent
	{
		[CompilerGenerated]
		add
		{
			Action<RigidbodySpawner> action = this.action_1;
			Action<RigidbodySpawner> action2;
			do
			{
				action2 = action;
				Action<RigidbodySpawner> value2 = (Action<RigidbodySpawner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<RigidbodySpawner>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RigidbodySpawner> action = this.action_1;
			Action<RigidbodySpawner> action2;
			do
			{
				action2 = action;
				Action<RigidbodySpawner> value2 = (Action<RigidbodySpawner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<RigidbodySpawner>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x00327418 File Offset: 0x00325618
	public Rigidbody Create()
	{
		if (this.rigidbody_0 == null)
		{
			this.rigidbody_0 = base.gameObject.AddComponent<Rigidbody>();
			this.rigidbody_0.mass = this.mass;
			this.rigidbody_0.drag = this.drag;
			this.rigidbody_0.angularDrag = this.angularDrag;
			this.rigidbody_0.useGravity = this.useGravity;
			this.rigidbody_0.isKinematic = this.isKinematic;
			this.rigidbody_0.interpolation = this.interpolation;
			this.rigidbody_0.collisionDetectionMode = this.collisionDetectionMode;
			this.rigidbody_0.constraints = this.constraints;
		}
		if (this.action_0 != null)
		{
			this.action_0(this, this.rigidbody_0);
		}
		return this.rigidbody_0;
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x0019445F File Offset: 0x0019265F
	public void Remove()
	{
		if (this.rigidbody_0 != null)
		{
			UnityEngine.Object.Destroy(this.rigidbody_0);
			this.rigidbody_0 = null;
			if (this.action_1 != null)
			{
				this.action_1(this);
			}
		}
	}

	// Token: 0x04002399 RID: 9113
	public float mass;

	// Token: 0x0400239A RID: 9114
	public float drag;

	// Token: 0x0400239B RID: 9115
	public float angularDrag;

	// Token: 0x0400239C RID: 9116
	public bool useGravity;

	// Token: 0x0400239D RID: 9117
	public bool isKinematic;

	// Token: 0x0400239E RID: 9118
	public RigidbodyInterpolation interpolation;

	// Token: 0x0400239F RID: 9119
	public CollisionDetectionMode collisionDetectionMode;

	// Token: 0x040023A0 RID: 9120
	[GAttribute10(typeof(RigidbodyConstraints))]
	public RigidbodyConstraints constraints;

	// Token: 0x040023A1 RID: 9121
	private Rigidbody rigidbody_0;

	// Token: 0x040023A2 RID: 9122
	[CompilerGenerated]
	private Action<RigidbodySpawner, Rigidbody> action_0;

	// Token: 0x040023A3 RID: 9123
	[CompilerGenerated]
	private Action<RigidbodySpawner> action_1;
}
