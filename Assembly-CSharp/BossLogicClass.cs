using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200025D RID: 605
public class BossLogicClass : ABossLogic, GInterface7
{
	// Token: 0x1400001D RID: 29
	// (add) Token: 0x06000F7A RID: 3962 RVA: 0x002A6AB4 File Offset: 0x002A4CB4
	// (remove) Token: 0x06000F7B RID: 3963 RVA: 0x002A6AEC File Offset: 0x002A4CEC
	public event Action OnPositionsRecalculated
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

	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0017FF72 File Offset: 0x0017E172
	// (set) Token: 0x06000F7D RID: 3965 RVA: 0x0017FF7A File Offset: 0x0017E17A
	public bool EnoughtHaveGoodCovers { get; set; }

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0017FF83 File Offset: 0x0017E183
	public Vector3? PointForBoss
	{
		get
		{
			return new Vector3?(this.BotOwner_0.Position);
		}
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x002A6B24 File Offset: 0x002A4D24
	public BossLogicClass([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.EnoughtHaveGoodCovers = true;
		owner.Boss.OnFollowerStatusChange += this.method_6;
		owner.Memory.OnGoalEnemyChanged += this.method_5;
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0017FF95 File Offset: 0x0017E195
	public bool CanStartUseStimulator()
	{
		return Time.time > this.Float_4;
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0017FFA4 File Offset: 0x0017E1A4
	public void SomebodyUseStimulator()
	{
		this.Float_4 = Time.time + 10f;
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x002A6B90 File Offset: 0x002A4D90
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossRoundProtect, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossRoundProtect, pointChooser);
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x0017FFB7 File Offset: 0x0017E1B7
	public override void Activate()
	{
		if (this.BotOwner_0.Brain.BaseBrain == null)
		{
			this.BotOwner_0.Brain.OnSetStrategy += this.method_0;
			return;
		}
		this.method_1();
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0017FFEE File Offset: 0x0017E1EE
	public void method_0(BaseBrain obj)
	{
		this.BotOwner_0.Brain.OnSetStrategy -= this.method_0;
		this.method_1();
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x00180012 File Offset: 0x0017E212
	public void method_1()
	{
		this.Gclass317_0 = (this.BotOwner_0.Brain.BaseBrain as GClass317);
		if (this.Gclass317_0 == null)
		{
			Debug.LogError("Sanitar boss can't implement sanitar strategy");
		}
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x00180041 File Offset: 0x0017E241
	public override void BossLogicUpdate()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 1f;
			this.method_10();
		}
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x00180067 File Offset: 0x0017E267
	public void WantAskHeal(BotOwner healTarget)
	{
		this.BotOwner_0.HealAnotherTarget.HealAsk(healTarget);
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x002A6BC8 File Offset: 0x002A4DC8
	public void SetFightPosition(bool isGood, BotOwner bot)
	{
		if (isGood && !this.EnoughtHaveGoodCovers && this.Float_5 < Time.time)
		{
			this.Float_5 = Time.time + 3f;
			foreach (KeyValuePair<int, bool> keyValuePair in this.method_3(this.Dictionary_0))
			{
				if (keyValuePair.Key != bot.Id)
				{
					this.method_4(keyValuePair.Key);
				}
			}
		}
		this.Dictionary_0[bot.Id] = isGood;
		this.EnoughtHaveGoodCovers = this.method_2();
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x002A6C80 File Offset: 0x002A4E80
	public override void OnDrawGizmosSelected()
	{
		foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in this.FollowersPositions)
		{
			Vector3 from = keyValuePair.Value + Vector3.up;
			Gizmos.color = Color.yellow;
			Gizmos.DrawRay(keyValuePair.Value, Vector3.up * 2f);
			Vector3 to = keyValuePair.Key.Position + Vector3.up;
			Gizmos.color = Color.green;
			Gizmos.DrawLine(from, to);
		}
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(this.Vector3_0, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.DrawWireCube(this.Vector3_1, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.color = Color.green;
		if (this.PointForBoss != null)
		{
			Gizmos.DrawWireCube(this.PointForBoss.Value, new Vector3(0.5f, 10f, 0.5f));
		}
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(this.Vector3_2 + Vector3.up * 2f, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.DrawWireCube(this.Vector3_2 + Vector3.up * 2.5f, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.DrawWireCube(this.Vector3_2 + Vector3.up * 3f, new Vector3(0.5f, 10f, 0.5f));
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x002A6E58 File Offset: 0x002A5058
	public bool method_2()
	{
		if (this.Dictionary_0.Count > 2)
		{
			int num = 0;
			foreach (KeyValuePair<int, bool> keyValuePair in this.Dictionary_0)
			{
				if (keyValuePair.Value)
				{
					num++;
				}
			}
			return num >= 2;
		}
		return true;
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x002A6ECC File Offset: 0x002A50CC
	public Dictionary<int, bool> method_3(Dictionary<int, bool> shooterPosGood)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (KeyValuePair<int, bool> keyValuePair in shooterPosGood)
		{
			dictionary.Add(keyValuePair.Key, keyValuePair.Value);
		}
		return dictionary;
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x002A6F30 File Offset: 0x002A5130
	public void method_4(int shootPosKey)
	{
		BossLogicClass.Class173 @class = new BossLogicClass.Class173();
		@class.shootPosKey = shootPosKey;
		if (this.BossLogic.Id == @class.shootPosKey)
		{
			GClass317 gclass317_ = this.Gclass317_0;
			if (gclass317_ == null)
			{
				return;
			}
			gclass317_.ForceRecalcShootPos();
			return;
		}
		else
		{
			GClass333 gclass = this.List_0.FirstOrDefault(new Func<GClass333, bool>(@class.method_0));
			if (gclass == null)
			{
				return;
			}
			gclass.ForceRecalcShootPos();
			return;
		}
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0018007A File Offset: 0x0017E27A
	public void method_5(BotOwner obj)
	{
		this.method_8(true);
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x002A6F90 File Offset: 0x002A5190
	public void method_6(BotOwner botFollower, FollowerStatusChange status)
	{
		GClass333 gclass = botFollower.Brain.BaseBrain as GClass333;
		if (status != FollowerStatusChange.Add)
		{
			if (status == FollowerStatusChange.Remove)
			{
				this.Dictionary_0.Remove(botFollower.Id);
				this.EnoughtHaveGoodCovers = this.method_2();
				if (gclass != null)
				{
					gclass.SetBossSanitar(this);
					this.List_0.Remove(gclass);
				}
				this.FollowersPositions.Remove(botFollower);
			}
		}
		else
		{
			if (!this.Dictionary_0.ContainsKey(botFollower.Id))
			{
				this.Dictionary_0.Add(botFollower.Id, true);
				this.EnoughtHaveGoodCovers = this.method_2();
			}
			if (!this.FollowersPositions.ContainsKey(botFollower))
			{
				if (gclass != null)
				{
					gclass.SetBossSanitar(this);
					this.List_0.Add(gclass);
				}
				this.FollowersPositions.Add(botFollower, Vector3.zero);
			}
		}
		this.method_9(true);
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x002A706C File Offset: 0x002A526C
	[CanBeNull]
	public Dictionary<BotOwner, Vector3> method_7(List<Vector3> positions, List<BotOwner> bots)
	{
		if (positions.Count != bots.Count)
		{
			return null;
		}
		int count = positions.Count;
		float num = float.MaxValue;
		Dictionary<BotOwner, Vector3> result = new Dictionary<BotOwner, Vector3>();
		for (int i = 0; i < count; i++)
		{
			Dictionary<BotOwner, Vector3> dictionary = new Dictionary<BotOwner, Vector3>();
			float num2 = 0f;
			for (int j = 0; j < count; j++)
			{
				BotOwner botOwner = bots[j];
				int num3 = i + j;
				if (num3 >= count)
				{
					num3 -= count;
				}
				Vector3 vector = positions[num3];
				float magnitude = (botOwner.Position - vector).magnitude;
				num2 += magnitude;
				dictionary.Add(botOwner, vector);
			}
			if (num2 < num)
			{
				result = dictionary;
				num = num2;
			}
		}
		return result;
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x00180083 File Offset: 0x0017E283
	public void method_8(bool anyway)
	{
		this.method_9(anyway);
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x002A7128 File Offset: 0x002A5328
	public void method_9(bool anyway)
	{
		Vector3 vector;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			vector = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		}
		else if (this.BotOwner_0.Memory.LastEnemy != null)
		{
			vector = this.BotOwner_0.Memory.LastEnemy.EnemyLastPositionReal;
		}
		else
		{
			vector = this.BotOwner_0.PatrollingData.CurTargetPoint;
		}
		if (!anyway && (vector - this.Vector3_2).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_DIST_CORE_SPOS_RECALC_SQRT)
		{
			return;
		}
		this.Vector3_2 = vector;
		if ((this.BotOwner_0.Position - this.Vector3_2).sqrMagnitude > 100f)
		{
			return;
		}
		if (this.FollowersPositions.Count == 0)
		{
			return;
		}
		Vector3 n = GClass855.NormalizeFastSelf(this.Vector3_2 - this.PointForBoss.Value);
		Vector3 a = GClass855.Rotate90(n, GClass855.SideTurn.left);
		Vector3 a2 = GClass855.Rotate90(n, GClass855.SideTurn.right);
		this.Vector3_0 = this.Vector3_2 + a * 15f;
		this.Vector3_1 = this.Vector3_2 + a2 * 15f;
		List<Vector3> list = new List<Vector3>();
		list.Add(this.Vector3_0);
		list.Add(this.Vector3_1);
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<BotOwner, Vector3> dictionary = this.method_7(list, this.BotOwner_0.Boss.Followers);
		if (dictionary != null)
		{
			foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in dictionary)
			{
				this.FollowersPositions[keyValuePair.Key] = keyValuePair.Value;
			}
			if (this.action_0 != null)
			{
				this.action_0();
			}
		}
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x0018008C File Offset: 0x0017E28C
	public void method_10()
	{
		this.method_8(false);
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x002A7324 File Offset: 0x002A5524
	public override void Dispose()
	{
		this.OnThrowRequest = null;
		if (this.BotOwner_0.Brain != null)
		{
			this.BotOwner_0.Brain.OnSetStrategy -= this.method_0;
		}
		if (this.BotOwner_0.Boss != null)
		{
			this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_6;
		}
		if (this.BotOwner_0.Memory != null)
		{
			this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_5;
		}
	}

	// Token: 0x04000CF3 RID: 3315
	[NonSerialized]
	public const float Float_0 = 15f;

	// Token: 0x04000CF4 RID: 3316
	[NonSerialized]
	public const float Float_1 = 100f;

	// Token: 0x04000CF5 RID: 3317
	[NonSerialized]
	public const float Float_2 = 10f;

	// Token: 0x04000CF6 RID: 3318
	public Dictionary<BotOwner, Vector3> FollowersPositions = new Dictionary<BotOwner, Vector3>();

	// Token: 0x04000CF7 RID: 3319
	public Action OnThrowRequest;

	// Token: 0x04000CF8 RID: 3320
	[NonSerialized]
	public List<GClass333> List_0 = new List<GClass333>();

	// Token: 0x04000CF9 RID: 3321
	[NonSerialized]
	public GClass317 Gclass317_0;

	// Token: 0x04000CFA RID: 3322
	[NonSerialized]
	public float Float_3;

	// Token: 0x04000CFB RID: 3323
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000CFC RID: 3324
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04000CFD RID: 3325
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04000CFE RID: 3326
	[NonSerialized]
	public float Float_4;

	// Token: 0x04000CFF RID: 3327
	[NonSerialized]
	public Dictionary<int, bool> Dictionary_0 = new Dictionary<int, bool>();

	// Token: 0x04000D00 RID: 3328
	[NonSerialized]
	public float Float_5;

	// Token: 0x04000D01 RID: 3329
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04000D02 RID: 3330
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002260 RID: 8800
	[CompilerGenerated]
	public class Class173
	{
		// Token: 0x06010E28 RID: 69160 RVA: 0x0022F9F7 File Offset: 0x0022DBF7
		public bool method_0(GClass333 x)
		{
			return x.Id == this.shootPosKey;
		}

		// Token: 0x0400D089 RID: 53385
		public int shootPosKey;
	}
}
