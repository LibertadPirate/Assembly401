using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

// Token: 0x020006C4 RID: 1732
public abstract class ComponentSystem<T, TS> : MonoBehaviour, GInterface32<T> where T : GInterface31 where TS : ComponentSystem<T, TS>
{
	// Token: 0x1700094B RID: 2379
	// (get) Token: 0x0600397B RID: 14715
	public abstract bool HasUpdate { get; }

	// Token: 0x1700094C RID: 2380
	// (get) Token: 0x0600397C RID: 14716
	public abstract bool HasLateUpdate { get; }

	// Token: 0x0600397D RID: 14717 RVA: 0x0019D6E3 File Offset: 0x0019B8E3
	public static void Register(GameObject globalDotNotDestroy)
	{
		Singleton<GInterface32<T>>.Create(globalDotNotDestroy.AddComponent<TS>());
	}

	// Token: 0x0600397E RID: 14718 RVA: 0x0019D6F5 File Offset: 0x0019B8F5
	public virtual void Awake()
	{
		this.Components = new List<T>(64);
	}

	// Token: 0x0600397F RID: 14719 RVA: 0x003508F0 File Offset: 0x0034EAF0
	public virtual void Update()
	{
		if (!this.HasUpdate)
		{
			return;
		}
		for (int i = 0; i < this.int_0; i++)
		{
			try
			{
				this.UpdateComponent(this.Components[i]);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x06003980 RID: 14720 RVA: 0x00350944 File Offset: 0x0034EB44
	public virtual void LateUpdate()
	{
		if (!this.HasLateUpdate)
		{
			return;
		}
		for (int i = 0; i < this.int_0; i++)
		{
			try
			{
				this.LateUpdateComponent(this.Components[i]);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x06003981 RID: 14721
	public abstract void UpdateComponent(T component);

	// Token: 0x06003982 RID: 14722
	public abstract void LateUpdateComponent(T component);

	// Token: 0x06003983 RID: 14723 RVA: 0x0019D704 File Offset: 0x0019B904
	public virtual void Register(T component)
	{
		this.Components.Add(component);
		this.int_0 = this.Components.Count;
	}

	// Token: 0x06003984 RID: 14724 RVA: 0x0019D723 File Offset: 0x0019B923
	public virtual void Unregister(T component)
	{
		this.Components.Remove(component);
		this.int_0 = this.Components.Count;
	}

	// Token: 0x06003985 RID: 14725 RVA: 0x0019D743 File Offset: 0x0019B943
	public ComponentSystem()
	{
	}

	// Token: 0x04002E15 RID: 11797
	protected List<T> Components;

	// Token: 0x04002E16 RID: 11798
	private int int_0;
}
