using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000263 RID: 611
public abstract class GClass445<T, U> : ABossLogic, IBossLogic where T : GClass356 where U : GClass356
{
	// Token: 0x14000022 RID: 34
	// (add) Token: 0x06000FE5 RID: 4069
	// (remove) Token: 0x06000FE6 RID: 4070
	public abstract event Action OnPositionsRecalculated;

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x001803A9 File Offset: 0x0017E5A9
	// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x001803B1 File Offset: 0x0017E5B1
	public bool EnoughtHaveGoodCovers { get; set; }

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x001803BA File Offset: 0x0017E5BA
	// (set) Token: 0x06000FEA RID: 4074 RVA: 0x001803C2 File Offset: 0x0017E5C2
	public Vector3? PointForBoss { get; set; }

	// Token: 0x06000FEB RID: 4075 RVA: 0x001803CB File Offset: 0x0017E5CB
	public GClass445(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.EnoughtHaveGoodCovers = true;
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x001803FD File Offset: 0x0017E5FD
	public override void Activate()
	{
		this.BotOwner_0.Boss.OnFollowerStatusChange += this.method_1;
		this.Dictionary_1.Add(this.BotOwner_0, true);
		this.method_0();
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x002A82D4 File Offset: 0x002A64D4
	public void SetHaveGoodCover(BotOwner id, bool noGoodCover)
	{
		this.Dictionary_1[id] = noGoodCover;
		int num = 0;
		foreach (KeyValuePair<BotOwner, bool> keyValuePair in this.Dictionary_1)
		{
			if (keyValuePair.Value)
			{
				num++;
			}
		}
		this.EnoughtHaveGoodCovers = ((float)num > (float)this.Dictionary_1.Count / 2f);
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x00180433 File Offset: 0x0017E633
	public Dictionary<BotOwner, Vector3> FollowersPositions()
	{
		return this.Dictionary_0;
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x002A835C File Offset: 0x002A655C
	public void SetFollowersPositions()
	{
		U u = this.BotOwner_0.Brain.BaseBrain as U;
		if (u != null && this.PointForBoss != null)
		{
			u.SetCorePosition(this.PointForBoss.Value);
		}
		foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in this.Dictionary_0)
		{
			T t = keyValuePair.Key.Brain.BaseBrain as T;
			if (t != null)
			{
				t.SetCorePosition(keyValuePair.Value);
			}
		}
	}

	// Token: 0x06000FF0 RID: 4080
	public abstract Vector3 GetTargetToLook();

	// Token: 0x06000FF1 RID: 4081
	public abstract void SetLogicToFollower(T followerLogic);

	// Token: 0x06000FF2 RID: 4082
	public abstract void FindPositionsForFollowers(bool b);

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0018043B File Offset: 0x0017E63B
	public virtual void SubAddFollower(BotOwner botOwner)
	{
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x0018043D File Offset: 0x0017E63D
	public virtual void SubRemoveFollower(BotOwner botOwner)
	{
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x002A8430 File Offset: 0x002A6630
	public void method_0()
	{
		foreach (BotOwner botOwner in this.BotOwner_0.Boss.Followers)
		{
			T t = botOwner.Brain as T;
			if (t != null)
			{
				this.SetLogicToFollower(t);
			}
		}
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x002A84A8 File Offset: 0x002A66A8
	public void method_1(BotOwner botFollower, FollowerStatusChange arg2)
	{
		T t = botFollower.Brain.BaseBrain as T;
		if (arg2 == FollowerStatusChange.Add)
		{
			if (!this.Dictionary_0.ContainsKey(botFollower))
			{
				this.Dictionary_1.Add(botFollower, true);
				if (t != null)
				{
					this.SetLogicToFollower(t);
					this.List_0.Add(t);
				}
				this.Dictionary_0.Add(botFollower, Vector3.zero);
				this.FindPositionsForFollowers(true);
				this.SetFollowersPositions();
				this.SubAddFollower(botFollower);
			}
		}
		else
		{
			if (t != null)
			{
				this.SetLogicToFollower(t);
				this.List_0.Remove(t);
			}
			this.Dictionary_0.Remove(botFollower);
			this.SetFollowersPositions();
			this.SubRemoveFollower(botFollower);
		}
		this.FindPositionsForFollowers(true);
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x0018043F File Offset: 0x0017E63F
	public override void Dispose()
	{
		if (this.BotOwner_0.Boss != null)
		{
			this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_1;
		}
	}

	// Token: 0x04000D26 RID: 3366
	[NonSerialized]
	public Dictionary<BotOwner, Vector3> Dictionary_0 = new Dictionary<BotOwner, Vector3>();

	// Token: 0x04000D27 RID: 3367
	[NonSerialized]
	public List<T> List_0 = new List<T>();

	// Token: 0x04000D28 RID: 3368
	[NonSerialized]
	public Dictionary<BotOwner, bool> Dictionary_1 = new Dictionary<BotOwner, bool>();

	// Token: 0x04000D29 RID: 3369
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000D2A RID: 3370
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_0;
}
