using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x02000260 RID: 608
public class GClass448 : GClass445<GClass360, GClass357>
{
	// Token: 0x14000020 RID: 32
	// (add) Token: 0x06000FBC RID: 4028 RVA: 0x002A769C File Offset: 0x002A589C
	// (remove) Token: 0x06000FBD RID: 4029 RVA: 0x002A76D4 File Offset: 0x002A58D4
	public override event Action OnPositionsRecalculated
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

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06000FBE RID: 4030 RVA: 0x002A770C File Offset: 0x002A590C
	// (remove) Token: 0x06000FBF RID: 4031 RVA: 0x002A7744 File Offset: 0x002A5944
	public event Action OnRemoveFollower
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

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0018024D File Offset: 0x0017E44D
	public BotOwner Owner
	{
		get
		{
			return this.BotOwner_0;
		}
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x002A777C File Offset: 0x002A597C
	public GClass448(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.Vector3_0 = new Vector3(GClass856.Random(-14f, 14f), 0f, GClass856.Random(-14f, 14f));
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x002A77CC File Offset: 0x002A59CC
	public void StartAttackWithKnife(BotOwner hitter, Vector3 enemyPos)
	{
		BotOwner botOwner = null;
		foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in base.FollowersPositions())
		{
			BotOwner key = keyValuePair.Key;
			if (key.Id != hitter.Id && (key.Position - enemyPos).sqrMagnitude > 900f)
			{
				botOwner = key;
				break;
			}
		}
		if (botOwner != null)
		{
			botOwner.BotTalk.Say(EPhraseTrigger.CheckHim, false, null);
		}
		this.BotOwner_0.Gesture.TryGestus(EInteraction.OkGesture, false);
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x00180255 File Offset: 0x0017E455
	public void StartRunAway()
	{
		this.BotOwner_0.Gesture.TryGestus(EInteraction.ComeWithMeGesture, false);
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x002A7884 File Offset: 0x002A5A84
	public void StartHitPLayer(Player trg)
	{
		int id = trg.Id;
		if (this.Dictionary_2.ContainsKey(id))
		{
			this.Dictionary_2[id] = Time.time;
			return;
		}
		this.Dictionary_2.Add(id, Time.time);
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x00180269 File Offset: 0x0017E469
	public override Vector3 GetTargetToLook()
	{
		return this.BotOwner_0.Position;
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x002A78CC File Offset: 0x002A5ACC
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossStayAtPlaces, null);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossStayAtPlaces, pointChooser);
		this.FindPositionsForFollowers(true);
		base.SetFollowersPositions();
		this.method_3();
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x00180276 File Offset: 0x0017E476
	public override void BossLogicUpdate()
	{
		if (this.Float_7 < Time.time)
		{
			this.Float_7 = Time.time + 5f;
			this.method_7();
			this.method_5();
		}
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x002A790C File Offset: 0x002A5B0C
	public void FollowerUnderAttack(BotOwner attackedWarriod)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		bool flag = goalEnemy.HaveNightVision();
		this.BotOwner_0.Gesture.TryGestus(EInteraction.ThereGesture, false);
		float num = float.MaxValue;
		GClass359 gclass = null;
		foreach (GClass360 gclass2 in this.List_0)
		{
			if (gclass2 != null && gclass2.Bot.Id != attackedWarriod.Id)
			{
				float sqrMagnitude = (gclass2.Bot.Position - goalEnemy.CurrPosition).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					gclass = gclass2;
				}
			}
		}
		if (gclass == null)
		{
			return;
		}
		gclass.SetAttackWithDelay(1f);
		foreach (GClass360 gclass3 in this.List_0)
		{
			if (gclass3 != null && gclass3.Bot.Id != attackedWarriod.Id && gclass3.Bot.Id != gclass.Bot.Id)
			{
				float attackWithDelay = flag ? 0f : GClass856.Random(1f, 8f);
				gclass3.SetAttackWithDelay(attackWithDelay);
			}
		}
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x002A7A78 File Offset: 0x002A5C78
	public void TriggerPressedBy(BotOwner owner)
	{
		foreach (GClass360 gclass in this.List_0)
		{
			if (gclass.Bot.Id != owner.Id && gclass.IsCurShootAndRun())
			{
				gclass.SetAttackWithDelay(1f);
			}
		}
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x002A7AEC File Offset: 0x002A5CEC
	public void AllFollowersDoAttack()
	{
		this.BotOwner_0.Gesture.TryGestus(EInteraction.ThereGesture, false);
		foreach (GClass359 gclass in this.List_0)
		{
			float attackWithDelay = GClass856.Random(0.5f, 1f);
			gclass.SetAttackWithDelay(attackWithDelay);
		}
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x002A7B60 File Offset: 0x002A5D60
	public bool HaveFollower(Player arg1Player)
	{
		GClass448.Class175 @class = new GClass448.Class175();
		@class.arg1Player = arg1Player;
		return this.BossLogic.Followers.FirstOrDefault(new Func<BotOwner, bool>(@class.method_0)) != null;
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x001802A2 File Offset: 0x0017E4A2
	public bool ShallAttack(Player arg1Player)
	{
		return !arg1Player.IsAI;
	}

	// Token: 0x06000FCD RID: 4045 RVA: 0x002A7B9C File Offset: 0x002A5D9C
	public bool CanHit(Player trg)
	{
		int id = trg.Id;
		float num;
		return !this.Dictionary_2.TryGetValue(id, out num) || Time.time - num > 8f;
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x002A7BD0 File Offset: 0x002A5DD0
	public void FollowerTalkCheck()
	{
		BotOwner botOwner = this.method_6();
		if (botOwner != null)
		{
			botOwner.BotTalk.Say(EPhraseTrigger.CheckHim, false, null);
		}
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x001802AF File Offset: 0x0017E4AF
	public void ChangeToMeleeFromSUpport()
	{
		this.Float_9 = Time.time;
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x001802BC File Offset: 0x0017E4BC
	public bool CanChangeToMeleeFromSupport()
	{
		return Time.time - this.Float_9 > 15f;
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x001802D4 File Offset: 0x0017E4D4
	public override void SetLogicToFollower(GClass360 followerLogic)
	{
		followerLogic.SetBoss(this);
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x001802DD File Offset: 0x0017E4DD
	public override void SubRemoveFollower(BotOwner botOwner)
	{
		botOwner.HealthController.DiedEvent -= this.method_2;
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x001802F6 File Offset: 0x0017E4F6
	public override void SubAddFollower(BotOwner botOwner)
	{
		botOwner.HealthController.DiedEvent += this.method_2;
		botOwner.WeaponManager.Grenades.OnGrenadeThrowComplete += this.method_4;
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x002A7C04 File Offset: 0x002A5E04
	public override void FindPositionsForFollowers(bool anyway)
	{
		this.method_3();
		int count = this.BotOwner_0.Boss.Followers.Count;
		List<Vector3> list = new List<Vector3>(count);
		float num = 360f / (float)count;
		Vector3 a;
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			a = this.BotOwner_0.Memory.CurCustomCoverPoint.Position + this.Vector3_0;
		}
		else
		{
			a = this.BotOwner_0.Position + this.Vector3_0;
		}
		for (int i = 0; i < count; i++)
		{
			Vector3 a2 = GClass855.RotateOnAngUp(Vector3.right, num * (float)i);
			Vector3 item = a + a2 * 33f;
			list.Add(item);
		}
		Dictionary<BotOwner, Vector3> dictionary = GClass446.CalcOptimalPositions(list, this.BotOwner_0.Boss.Followers);
		if (dictionary != null)
		{
			foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in dictionary)
			{
				this.Dictionary_0[keyValuePair.Key] = keyValuePair.Value;
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x0018032B File Offset: 0x0017E52B
	public void method_2(EDamageType damageType)
	{
		this.AllFollowersDoAttack();
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00180333 File Offset: 0x0017E533
	public void method_3()
	{
		if (this.BotOwner_0.PatrollingData.CurPatrolPoint != null)
		{
			base.PointForBoss = new Vector3?(this.BotOwner_0.PatrollingData.CurPatrolPoint.Position + this.Vector3_0);
		}
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00180372 File Offset: 0x0017E572
	public void method_4(ThrowWeapItemClass obj)
	{
		this.BotOwner_0.Gesture.TryGestus(EInteraction.HoldGesture, false);
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x002A7D4C File Offset: 0x002A5F4C
	public void method_5()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return;
		}
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < 30f)
		{
			if (!this.Bool_1 && this.Float_8 < Time.time)
			{
				this.Float_8 = Time.time + 20f;
				this.FollowerTalkCheck();
			}
			this.Bool_1 = true;
			return;
		}
		this.Bool_1 = false;
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x002A7DC4 File Offset: 0x002A5FC4
	public BotOwner method_6()
	{
		GClass448.Class176 @class = new GClass448.Class176();
		if (this.BotOwner_0.Memory.GoalEnemy == null || !this.BotOwner_0.Memory.GoalEnemy.Person.HealthController.IsAlive)
		{
			return null;
		}
		@class.pos = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		List<BotOwner> list = this.BossLogic.Followers.Where(new Func<BotOwner, bool>(GClass448.Class174.class174_0.method_0)).OrderBy(new Func<BotOwner, float>(@class.method_0)).ToList<BotOwner>();
		if (list.Count > 1)
		{
			return list[1];
		}
		return null;
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x00180386 File Offset: 0x0017E586
	public void method_7()
	{
		this.method_8();
		this.FindPositionsForFollowers(false);
		base.SetFollowersPositions();
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x002A7E84 File Offset: 0x002A6084
	public void method_8()
	{
		CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			return;
		}
		if (curCustomCoverPoint != null && curCustomCoverPoint.PlaceId > 0)
		{
			foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in this.Dictionary_0)
			{
				BotOwner key = keyValuePair.Key;
				if (key.Memory.CurCustomCoverPoint != null && key.Memory.CurCustomCoverPoint.PlaceId != curCustomCoverPoint.PlaceId)
				{
					key.Memory.Spotted(false, null, null);
				}
			}
			return;
		}
	}

	// Token: 0x04000D0A RID: 3338
	[NonSerialized]
	public const float Float_0 = 14f;

	// Token: 0x04000D0B RID: 3339
	[NonSerialized]
	public const float Float_1 = 33f;

	// Token: 0x04000D0C RID: 3340
	[NonSerialized]
	public const float Float_2 = 30f;

	// Token: 0x04000D0D RID: 3341
	[NonSerialized]
	public const float Float_3 = 8f;

	// Token: 0x04000D0E RID: 3342
	[NonSerialized]
	public const float Float_4 = 8f;

	// Token: 0x04000D0F RID: 3343
	[NonSerialized]
	public const float Float_5 = 1f;

	// Token: 0x04000D10 RID: 3344
	[NonSerialized]
	public const float Float_6 = 15f;

	// Token: 0x04000D11 RID: 3345
	[NonSerialized]
	public float Float_7;

	// Token: 0x04000D12 RID: 3346
	[NonSerialized]
	public Dictionary<int, float> Dictionary_2 = new Dictionary<int, float>();

	// Token: 0x04000D13 RID: 3347
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000D14 RID: 3348
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000D15 RID: 3349
	[NonSerialized]
	public float Float_8;

	// Token: 0x04000D16 RID: 3350
	[NonSerialized]
	public float Float_9;

	// Token: 0x04000D17 RID: 3351
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04000D18 RID: 3352
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x02002261 RID: 8801
	[CompilerGenerated]
	[Serializable]
	public class Class174
	{
		// Token: 0x06010E2B RID: 69163 RVA: 0x0022FA1B File Offset: 0x0022DC1B
		public bool method_0(BotOwner x)
		{
			return x.HealthController.IsAlive;
		}

		// Token: 0x0400D08A RID: 53386
		public static readonly GClass448.Class174 class174_0 = new GClass448.Class174();

		// Token: 0x0400D08B RID: 53387
		public static Func<BotOwner, bool> func_0;
	}

	// Token: 0x02002262 RID: 8802
	[CompilerGenerated]
	public class Class175
	{
		// Token: 0x06010E2D RID: 69165 RVA: 0x0022FA30 File Offset: 0x0022DC30
		public bool method_0(BotOwner x)
		{
			return x.Id == this.arg1Player.Id;
		}

		// Token: 0x0400D08C RID: 53388
		public Player arg1Player;
	}

	// Token: 0x02002263 RID: 8803
	[CompilerGenerated]
	public class Class176
	{
		// Token: 0x06010E2F RID: 69167 RVA: 0x00644E64 File Offset: 0x00643064
		public float method_0(BotOwner x)
		{
			return (x.Position - this.pos).sqrMagnitude;
		}

		// Token: 0x0400D08D RID: 53389
		public Vector3 pos;
	}
}
