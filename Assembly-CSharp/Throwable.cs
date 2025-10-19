using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200061C RID: 1564
public abstract class Throwable : MonoBehaviour
{
	// Token: 0x140000A1 RID: 161
	// (add) Token: 0x06003443 RID: 13379 RVA: 0x0033EA5C File Offset: 0x0033CC5C
	// (remove) Token: 0x06003444 RID: 13380 RVA: 0x0033EA94 File Offset: 0x0033CC94
	public event Action<Throwable> DestroyEvent
	{
		[CompilerGenerated]
		add
		{
			Action<Throwable> action = this.action_0;
			Action<Throwable> action2;
			do
			{
				action2 = action;
				Action<Throwable> value2 = (Action<Throwable>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Throwable>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Throwable> action = this.action_0;
			Action<Throwable> action2;
			do
			{
				action2 = action;
				Action<Throwable> value2 = (Action<Throwable>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Throwable>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000A2 RID: 162
	// (add) Token: 0x06003445 RID: 13381 RVA: 0x0033EACC File Offset: 0x0033CCCC
	// (remove) Token: 0x06003446 RID: 13382 RVA: 0x0033EB04 File Offset: 0x0033CD04
	public event Action<Throwable> VelocityBelowThreshold
	{
		[CompilerGenerated]
		add
		{
			Action<Throwable> action = this.action_1;
			Action<Throwable> action2;
			do
			{
				action2 = action;
				Action<Throwable> value2 = (Action<Throwable>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Throwable>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Throwable> action = this.action_1;
			Action<Throwable> action2;
			do
			{
				action2 = action;
				Action<Throwable> value2 = (Action<Throwable>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Throwable>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700086D RID: 2157
	// (get) Token: 0x06003447 RID: 13383 RVA: 0x0019979D File Offset: 0x0019799D
	// (set) Token: 0x06003448 RID: 13384 RVA: 0x001997A5 File Offset: 0x001979A5
	public byte CollisionNumber
	{
		get
		{
			return this.byte_0;
		}
		set
		{
			if (value > this.byte_0)
			{
				this.byte_0 = value;
				if (Time.time > this.IgnoreCollisionTrackingTimer)
				{
					this.OnCollisionHandler();
				}
			}
		}
	}

	// Token: 0x1700086E RID: 2158
	// (get) Token: 0x06003449 RID: 13385
	public abstract int Id { get; }

	// Token: 0x1700086F RID: 2159
	// (get) Token: 0x0600344A RID: 13386
	public abstract bool HasNetData { get; }

	// Token: 0x0600344B RID: 13387 RVA: 0x001997CA File Offset: 0x001979CA
	public virtual void Init(ThrowableSettings throwableSettings)
	{
		this.throwableSettings_0 = throwableSettings;
	}

	// Token: 0x0600344C RID: 13388 RVA: 0x001997D3 File Offset: 0x001979D3
	public virtual void OnCollisionHandler()
	{
		this.IgnoreCollisionTrackingTimer = Time.time + 0.5f;
	}

	// Token: 0x0600344D RID: 13389 RVA: 0x001997E6 File Offset: 0x001979E6
	public virtual void OnDestroy()
	{
		this.bool_1 = true;
		Action<Throwable> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600344E RID: 13390 RVA: 0x0033EB3C File Offset: 0x0033CD3C
	public void FixedUpdate()
	{
		if (this.float_1 > 0f)
		{
			this.Velocity = ((this.Rigidbody == null) ? Vector3.zero : this.Rigidbody.velocity);
		}
		if (this.Velocity.sqrMagnitude <= this.throwableSettings_0.VelocityTreshold && this.bool_0)
		{
			this.int_0++;
			if (this.int_0 >= 180)
			{
				this.bool_0 = false;
				Action<Throwable> action = this.action_1;
				if (action != null)
				{
					action(this);
				}
			}
		}
		else
		{
			this.int_0 = 0;
		}
		this.float_1 += Time.fixedDeltaTime;
	}

	// Token: 0x0600344F RID: 13391 RVA: 0x0033EBF0 File Offset: 0x0033CDF0
	public virtual GrenadeDataPacketStruct GetNetPacket()
	{
		GrenadeDataPacketStruct result = new GrenadeDataPacketStruct
		{
			Id = this.Id,
			Position = base.transform.position,
			Rotation = base.transform.rotation,
			CollisionNumber = this.CollisionNumber
		};
		if (this.Rigidbody != null && !this.bool_1)
		{
			result.Velocity = this.Rigidbody.velocity;
			result.AngularVelocity = this.Rigidbody.angularVelocity;
		}
		else
		{
			result.Done = true;
		}
		return result;
	}

	// Token: 0x06003450 RID: 13392 RVA: 0x0033EC8C File Offset: 0x0033CE8C
	public virtual void ApplyNetPacket(GrenadeDataPacketStruct packet)
	{
		if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
		}
		this.CollisionNumber = packet.CollisionNumber;
		this.coroutine_0 = base.StartCoroutine(this.method_0(packet));
		if (packet.Done)
		{
			this.OnDoneFromNet();
		}
	}

	// Token: 0x06003451 RID: 13393 RVA: 0x00199800 File Offset: 0x00197A00
	public void SetKinematic(bool isKinematic)
	{
		this.Rigidbody.isKinematic = isKinematic;
	}

	// Token: 0x06003452 RID: 13394 RVA: 0x0019980E File Offset: 0x00197A0E
	public IEnumerator method_0(GrenadeDataPacketStruct packet)
	{
		while (!packet.Done && (packet.Position - base.transform.position).sqrMagnitude > 1E-06f)
		{
			yield return new WaitForFixedUpdate();
			Vector3 position = Vector3.Lerp(base.transform.position, packet.Position, 0.2f);
			Quaternion rotation = Quaternion.Lerp(base.transform.rotation, packet.Rotation, 0.2f);
			base.transform.SetPositionAndRotation(position, rotation);
			if (this.CollisionNumber == packet.CollisionNumber)
			{
				if (this.Rigidbody != null)
				{
					this.Rigidbody.velocity = Vector3.Lerp(this.Rigidbody.velocity, packet.Velocity, 0.2f);
					this.Rigidbody.angularVelocity = Vector3.Lerp(this.Rigidbody.angularVelocity, packet.AngularVelocity, 0.2f);
				}
			}
			else
			{
				this.method_1(packet);
			}
		}
		if (packet.Done)
		{
			base.transform.SetPositionAndRotation(packet.Position, packet.Rotation);
			this.method_1(packet);
		}
		yield break;
	}

	// Token: 0x06003453 RID: 13395 RVA: 0x00199824 File Offset: 0x00197A24
	public void method_1(GrenadeDataPacketStruct packet)
	{
		if (this.Rigidbody != null)
		{
			this.Rigidbody.velocity = packet.Velocity;
			this.Rigidbody.angularVelocity = packet.AngularVelocity;
		}
	}

	// Token: 0x06003454 RID: 13396 RVA: 0x00199856 File Offset: 0x00197A56
	public virtual void OnDoneFromNet()
	{
	}

	// Token: 0x06003455 RID: 13397 RVA: 0x00199858 File Offset: 0x00197A58
	public Throwable()
	{
	}

	// Token: 0x04002880 RID: 10368
	private const float float_0 = 0.5f;

	// Token: 0x04002881 RID: 10369
	[CompilerGenerated]
	private Action<Throwable> action_0;

	// Token: 0x04002882 RID: 10370
	[CompilerGenerated]
	private Action<Throwable> action_1;

	// Token: 0x04002883 RID: 10371
	protected Rigidbody Rigidbody;

	// Token: 0x04002884 RID: 10372
	protected Vector3 Velocity;

	// Token: 0x04002885 RID: 10373
	protected float IgnoreCollisionTrackingTimer;

	// Token: 0x04002886 RID: 10374
	private int int_0;

	// Token: 0x04002887 RID: 10375
	private const int int_1 = 180;

	// Token: 0x04002888 RID: 10376
	private bool bool_0 = true;

	// Token: 0x04002889 RID: 10377
	private bool bool_1;

	// Token: 0x0400288A RID: 10378
	private ThrowableSettings throwableSettings_0;

	// Token: 0x0400288B RID: 10379
	private float float_1;

	// Token: 0x0400288C RID: 10380
	private byte byte_0;

	// Token: 0x0400288D RID: 10381
	private Coroutine coroutine_0;

	// Token: 0x0400288E RID: 10382
	private const float float_2 = 0.2f;
}
