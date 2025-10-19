using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000257 RID: 599
public class GClass446 : GClass445<BossKojaniyBrainClass, GClass357>, GInterface6
{
	// Token: 0x06000F2B RID: 3883 RVA: 0x002A4B18 File Offset: 0x002A2D18
	[CanBeNull]
	public static Dictionary<BotOwner, Vector3> CalcOptimalPositions2(List<Vector3> positions, List<BotOwner> bots)
	{
		if (positions.Count != bots.Count)
		{
			return null;
		}
		Dictionary<BotOwner, Vector3> dictionary = new Dictionary<BotOwner, Vector3>();
		foreach (BotOwner botOwner in bots)
		{
			float num = float.MaxValue;
			Vector3 value = Vector3.zero;
			int num2 = -1;
			for (int i = 0; i < positions.Count; i++)
			{
				Vector3 vector = positions[i];
				float sqrMagnitude = (vector - botOwner.Position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					value = vector;
					num2 = i;
				}
			}
			if (num2 >= 0)
			{
				dictionary.Add(botOwner, value);
				positions.RemoveAt(num2);
			}
		}
		return dictionary;
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x002A4BE4 File Offset: 0x002A2DE4
	public static Dictionary<BotOwner, Vector3> CalcOptimalPositions(List<Vector3> positions, List<BotOwner> bots)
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
				if (botOwner.BotState == EBotState.Active)
				{
					float magnitude = (botOwner.Position - vector).magnitude;
					num2 += magnitude;
					dictionary.Add(botOwner, vector);
				}
			}
			if (num2 < num)
			{
				result = dictionary;
				num = num2;
			}
		}
		return result;
	}

	// Token: 0x1400001A RID: 26
	// (add) Token: 0x06000F2D RID: 3885 RVA: 0x002A4CAC File Offset: 0x002A2EAC
	// (remove) Token: 0x06000F2E RID: 3886 RVA: 0x002A4CE4 File Offset: 0x002A2EE4
	public event Action OnThrowRequest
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

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x06000F2F RID: 3887 RVA: 0x002A4D1C File Offset: 0x002A2F1C
	// (remove) Token: 0x06000F30 RID: 3888 RVA: 0x002A4D54 File Offset: 0x002A2F54
	public override event Action OnPositionsRecalculated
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

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0017FCD2 File Offset: 0x0017DED2
	// (set) Token: 0x06000F32 RID: 3890 RVA: 0x0017FCDA File Offset: 0x0017DEDA
	public Vector3 LootPosition { get; set; }

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06000F33 RID: 3891 RVA: 0x0017FCE3 File Offset: 0x0017DEE3
	// (set) Token: 0x06000F34 RID: 3892 RVA: 0x0017FCEB File Offset: 0x0017DEEB
	public bool ShallAttack { get; set; }

	// Token: 0x06000F35 RID: 3893 RVA: 0x002A4D8C File Offset: 0x002A2F8C
	public GClass446([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic) : base(owner, bossLogic)
	{
		owner.Memory.OnGoalEnemyChanged += this.method_4;
		this.BotOwner_0.Memory.OnBulletNear += this.method_3;
		float x = GClass856.Random(-10f, 10f);
		float z = GClass856.Random(-10f, 10f);
		this.Vector3_5 = new Vector3(x, 0f, z);
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x0017FCF4 File Offset: 0x0017DEF4
	public bool CanStartSuppress()
	{
		return Time.time - this.Float_7 > this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_START_NEXT_SUPPERS_SHOOTS_SEC;
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x0017FD1E File Offset: 0x0017DF1E
	public bool ISeeEnemy()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.IsVisible;
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x0017FD49 File Offset: 0x0017DF49
	public override Vector3 GetTargetToLook()
	{
		return this.Vector3_0;
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x0017FD51 File Offset: 0x0017DF51
	public void SetWannaFight()
	{
		if (this.ShallAttack)
		{
			return;
		}
		this.ShallAttack = true;
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x002A4E1C File Offset: 0x002A301C
	public bool IsRunning()
	{
		return this.BotOwner_0 == null || this.BotOwner_0.IsDead || (!this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Mover.Sprinting);
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x002A4E70 File Offset: 0x002A3070
	public override void SetPatrolMode()
	{
		foreach (LootItemPositionClass lootItemPositionClass in Singleton<GameWorld>.Instance.AllLoot)
		{
			if (lootItemPositionClass.Id.Contains("Lootable_kojaniy"))
			{
				this.LootPosition = lootItemPositionClass.Position;
				this.Vector3_0 = this.LootPosition;
				break;
			}
		}
		this.AiplaceInfo_0 = this.BotOwner_0.BotsController.CoversData.AIPlaceInfoHolder.Places.FirstOrDefault(new Func<AIPlaceInfo, bool>(GClass446.Class167.class167_0.method_0));
		if (this.AiplaceInfo_0 == null)
		{
			IEnumerable<AIPlaceInfo> allObjects = LocationScene.GetAllObjects<AIPlaceInfo>(false);
			this.AiplaceInfo_0 = allObjects.FirstOrDefault(new Func<AIPlaceInfo, bool>(GClass446.Class167.class167_0.method_1));
		}
		if (this.AiplaceInfo_0 == null)
		{
			return;
		}
		this.LootPosition = this.AiplaceInfo_0.transform.position;
		this.Vector3_0 = this.LootPosition;
		this.AiplaceInfo_0.OnPlayerEnter += this.method_2;
		this.Vector3_0 += new Vector3(0f, 3f, 0f);
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossStayAtPlaces, null);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossStayAtPlaces, pointChooser);
		foreach (PatrolWay patrolWay in this.BotOwner_0.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(GClass446.Class167.class167_0.method_2)))
		{
			foreach (PatrolPoint patrolPoint in patrolWay.Points)
			{
				this.List_1.Add(patrolPoint.Position);
			}
		}
		int count = this.List_1.Count;
		this.FindPositionsForFollowers(true);
		base.SetFollowersPositions();
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x0017FD63 File Offset: 0x0017DF63
	public bool TooManyEnemies()
	{
		return this.BotOwner_0.BotsGroup.CurrentEnemies.ActiveEnemies > this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_SAFE_ENEMIES;
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x0017FD96 File Offset: 0x0017DF96
	public override void Activate()
	{
		base.Activate();
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x0017FD9E File Offset: 0x0017DF9E
	public override void BossLogicUpdate()
	{
		if (this.Float_5 < Time.time)
		{
			this.Float_5 = Time.time + 5f;
			this.method_5();
			this.method_11();
			this.method_10();
		}
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x0017FDD0 File Offset: 0x0017DFD0
	public void SupressRequestTaken()
	{
		this.Float_7 = Time.time;
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x002A50D4 File Offset: 0x002A32D4
	public override void OnDrawGizmosSelected()
	{
		foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in this.Dictionary_0)
		{
			Vector3 from = keyValuePair.Value + Vector3.up;
			Gizmos.color = Color.yellow;
			Gizmos.DrawRay(keyValuePair.Value, Vector3.up * 2f);
			Vector3 to = keyValuePair.Key.Position + Vector3.up;
			Gizmos.color = Color.green;
			Gizmos.DrawLine(from, to);
		}
		Gizmos.color = Color.blue;
		Gizmos.DrawRay(this.Vector3_0, Vector3.up * 20f);
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(this.Vector3_2, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.DrawWireCube(this.Vector3_3, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.color = Color.green;
		if (base.PointForBoss != null)
		{
			Gizmos.DrawWireCube(base.PointForBoss.Value, new Vector3(0.5f, 10f, 0.5f));
		}
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(this.Vector3_4 + Vector3.up * 2f, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.DrawWireCube(this.Vector3_4 + Vector3.up * 2.5f, new Vector3(0.5f, 10f, 0.5f));
		Gizmos.DrawWireCube(this.Vector3_4 + Vector3.up * 3f, new Vector3(0.5f, 10f, 0.5f));
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x0017FDDD File Offset: 0x0017DFDD
	public override void SetLogicToFollower(BossKojaniyBrainClass followerLogic)
	{
		followerLogic.SetBossKojaniy(this);
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x002A52D0 File Offset: 0x002A34D0
	public override void FindPositionsForFollowers(bool anyway)
	{
		Vector3 vector;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			vector = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		}
		else
		{
			vector = this.LootPosition;
		}
		if (!anyway && (vector - this.Vector3_4).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_DIST_CORE_SPOS_RECALC_SQRT)
		{
			return;
		}
		this.Vector3_4 = vector;
		float num = float.MaxValue;
		Vector3? vector2 = null;
		foreach (Vector3 vector3 in this.List_1)
		{
			float sqrMagnitude = (vector3 - this.BotOwner_0.Position).sqrMagnitude;
			float sqrMagnitude2 = (vector3 - this.Vector3_4).sqrMagnitude;
			if (sqrMagnitude < num && (sqrMagnitude2 > 100f || vector2 == null))
			{
				num = sqrMagnitude;
				vector2 = new Vector3?(vector3);
			}
		}
		if (vector2 == null)
		{
			return;
		}
		base.PointForBoss = vector2 + this.Vector3_5;
		if (this.Dictionary_0.Count == 0)
		{
			return;
		}
		Vector3 n = GClass855.NormalizeFastSelf(this.Vector3_4 - base.PointForBoss.Value);
		Vector3 a = GClass855.Rotate90(n, GClass855.SideTurn.left);
		Vector3 a2 = GClass855.Rotate90(n, GClass855.SideTurn.right);
		this.Vector3_2 = this.Vector3_4 + a * 40f;
		this.Vector3_3 = this.Vector3_4 + a2 * 40f;
		int count = this.Dictionary_0.Count;
		int num2 = count / 2;
		int count2 = num2;
		int count3 = num2;
		if (num2 * 2 != count)
		{
			count3 = num2 + 1;
		}
		List<Vector3> posiblePositions = this.List_1.ToList<Vector3>();
		List<Vector3> list = this.method_9(count2, posiblePositions, this.Vector3_2, this.Vector3_4);
		List<Vector3> collection = this.method_9(count3, posiblePositions, this.Vector3_3, this.Vector3_4);
		list.AddRange(collection);
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<BotOwner, Vector3> dictionary = GClass446.CalcOptimalPositions(list, this.BotOwner_0.Boss.Followers);
		if (dictionary != null)
		{
			foreach (KeyValuePair<BotOwner, Vector3> keyValuePair in dictionary)
			{
				this.Dictionary_0[keyValuePair.Key] = keyValuePair.Value;
			}
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x002A55A4 File Offset: 0x002A37A4
	public void method_2(Player player)
	{
		if (player.AIData.IsAI)
		{
			return;
		}
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			using (Dictionary<IPlayer, EnemyInfo>.Enumerator enumerator = this.BotOwner_0.BotsGroup.Member(i).EnemiesController.EnemyInfos.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass446.Class168 @class = new GClass446.Class168();
					@class.gclass446_0 = this;
					@class.enemyInfo = enumerator.Current;
					if (@class.enemyInfo.Key.Id == player.Id)
					{
						this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 10f, new Action(@class.method_0));
						this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 15f, new Action(@class.method_0));
						return;
					}
				}
			}
		}
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x0017FDE6 File Offset: 0x0017DFE6
	public void method_3(BotOwner bot, IPlayer source)
	{
		this.SetWannaFight();
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x0017FDEE File Offset: 0x0017DFEE
	public void method_4(BotOwner obj)
	{
		this.method_8(true);
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x002A56B4 File Offset: 0x002A38B4
	public void method_5()
	{
		if (!this.ShallAttack)
		{
			int activeEnemies = this.BotOwner_0.BotsGroup.CurrentEnemies.ActiveEnemies;
			bool flag = false;
			float num = this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_MIN_DIST_TO_LOOT_SQRT;
			if (activeEnemies > 1)
			{
				num *= this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_MANY_ENEMIES_COEF;
			}
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				if (keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_DIST_TO_BE_ENEMY && (keyValuePair.Value.CurrPosition - this.LootPosition).sqrMagnitude < num)
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.SetWannaFight();
				return;
			}
			if (this.List_0.Count <= 0)
			{
				return;
			}
			bool flag2 = true;
			using (List<BossKojaniyBrainClass>.Enumerator enumerator2 = this.List_0.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (!enumerator2.Current.IAmReady)
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag2)
			{
				flag2 = false;
				foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair2 in this.BotOwner_0.EnemiesController.EnemyInfos)
				{
					if ((keyValuePair2.Value.CurrPosition - this.LootPosition).magnitude < this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_DIST_WHEN_READY)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					this.SetWannaFight();
					return;
				}
			}
			if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_DIST_ENEMY_TOO_CLOSE)
			{
				this.SetWannaFight();
				return;
			}
			using (List<BotOwner>.Enumerator enumerator3 = this.BotOwner_0.Boss.Followers.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					BotOwner botOwner = enumerator3.Current;
					if (botOwner.Memory.GoalEnemy != null && botOwner.Memory.GoalEnemy.Distance < botOwner.Settings.FileSettings.Boss.KOJANIY_DIST_ENEMY_TOO_CLOSE)
					{
						this.SetWannaFight();
						break;
					}
				}
				return;
			}
		}
		this.method_6();
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x002A5990 File Offset: 0x002A3B90
	public void method_6()
	{
		if (this.BotOwner_0.EnemiesController.EnemyInfos.Count == 0)
		{
			this.method_7();
			return;
		}
		float num = this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_DIST_TO_BE_ENEMY * 1.1f;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (keyValuePair.Value.Distance < num)
			{
				return;
			}
		}
		this.method_7();
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x0017FDF7 File Offset: 0x0017DFF7
	public void method_7()
	{
		this.ShallAttack = false;
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x0017FE00 File Offset: 0x0017E000
	public void method_8(bool anyway)
	{
		this.FindPositionsForFollowers(anyway);
		base.SetFollowersPositions();
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x002A5A40 File Offset: 0x002A3C40
	public List<Vector3> method_9(int count, List<Vector3> posiblePositions, Vector3 closestTo, Vector3 enemyPos)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < count; i++)
		{
			Vector3? vector = null;
			float num = float.MaxValue;
			foreach (Vector3 vector2 in posiblePositions)
			{
				if ((vector2 - enemyPos).sqrMagnitude > 100f)
				{
					float sqrMagnitude = (vector2 - closestTo).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						vector = new Vector3?(vector2);
					}
				}
			}
			if (vector == null)
			{
				vector = new Vector3?(posiblePositions.RandomElement<Vector3>());
			}
			list.Add(vector.Value);
			posiblePositions.Remove(vector.Value);
		}
		return list;
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x0017FE0F File Offset: 0x0017E00F
	public void method_10()
	{
		this.method_8(false);
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x002A5B20 File Offset: 0x002A3D20
	public void method_11()
	{
		if (this.Float_6 < Time.time)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && this.CanStartSuppress() && Time.time - goalEnemy.TimeLastSeen > this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_START_SUPPERS_SHOOTS_SEC)
			{
				this.Float_6 = Time.time + 30f;
				if (!this.TooManyEnemies() && this.action_0 != null)
				{
					this.action_0();
				}
			}
		}
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x002A5BAC File Offset: 0x002A3DAC
	public override void Dispose()
	{
		base.Dispose();
		this.action_0 = null;
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_4;
		this.BotOwner_0.Memory.OnBulletNear -= this.method_3;
		if (this.AiplaceInfo_0 != null)
		{
			this.AiplaceInfo_0.OnPlayerEnter -= this.method_2;
		}
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x002A5C24 File Offset: 0x002A3E24
	public bool IsNearLoot(EnemyInfo enemy)
	{
		return (enemy.CurrPosition - this.Vector3_0).sqrMagnitude < 225f;
	}

	// Token: 0x04000CBB RID: 3259
	[NonSerialized]
	public const float Float_0 = 40f;

	// Token: 0x04000CBC RID: 3260
	[NonSerialized]
	public const string String_0 = "Lootable_kojaniy";

	// Token: 0x04000CBD RID: 3261
	[NonSerialized]
	public const float Float_1 = 225f;

	// Token: 0x04000CBE RID: 3262
	[NonSerialized]
	public const float Float_2 = 100f;

	// Token: 0x04000CBF RID: 3263
	[NonSerialized]
	public const float Float_3 = 10f;

	// Token: 0x04000CC0 RID: 3264
	[NonSerialized]
	public const float Float_4 = 3f;

	// Token: 0x04000CC1 RID: 3265
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04000CC2 RID: 3266
	[NonSerialized]
	public List<Vector3> List_1 = new List<Vector3>();

	// Token: 0x04000CC3 RID: 3267
	[NonSerialized]
	public float Float_5;

	// Token: 0x04000CC4 RID: 3268
	[NonSerialized]
	public float Float_6;

	// Token: 0x04000CC5 RID: 3269
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000CC6 RID: 3270
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04000CC7 RID: 3271
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04000CC8 RID: 3272
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04000CC9 RID: 3273
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04000CCA RID: 3274
	[NonSerialized]
	public float Float_7 = -200f;

	// Token: 0x04000CCB RID: 3275
	[NonSerialized]
	public Vector3 Vector3_5;

	// Token: 0x04000CCC RID: 3276
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x04000CCD RID: 3277
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04000CCE RID: 3278
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_6;

	// Token: 0x04000CCF RID: 3279
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0200225A RID: 8794
	[CompilerGenerated]
	[Serializable]
	public class Class167
	{
		// Token: 0x06010E18 RID: 69144 RVA: 0x0022F8D7 File Offset: 0x0022DAD7
		public bool method_0(AIPlaceInfo x)
		{
			return x.InfoLogicAllEnemy is KojaniyTargetLoot;
		}

		// Token: 0x06010E19 RID: 69145 RVA: 0x0022F8E7 File Offset: 0x0022DAE7
		public bool method_1(AIPlaceInfo x)
		{
			return x.name == "Lootable_kojaniy";
		}

		// Token: 0x06010E1A RID: 69146 RVA: 0x0022F8F9 File Offset: 0x0022DAF9
		public bool method_2(PatrolWay x)
		{
			return x.PatrolType == PatrolType.boss;
		}

		// Token: 0x0400D07B RID: 53371
		public static readonly GClass446.Class167 class167_0 = new GClass446.Class167();

		// Token: 0x0400D07C RID: 53372
		public static Func<AIPlaceInfo, bool> func_0;

		// Token: 0x0400D07D RID: 53373
		public static Func<AIPlaceInfo, bool> func_1;

		// Token: 0x0400D07E RID: 53374
		public static Func<PatrolWay, bool> func_2;
	}

	// Token: 0x0200225B RID: 8795
	[CompilerGenerated]
	public class Class168
	{
		// Token: 0x06010E1C RID: 69148 RVA: 0x0022F90C File Offset: 0x0022DB0C
		public void method_0()
		{
			this.gclass446_0.BotOwner_0.BotsGroup.ReportAboutEnemy(this.enemyInfo.Key, EEnemyPartVisibleType.Visible, this.gclass446_0.BotOwner_0);
			this.enemyInfo.Value.SetVisible(true);
		}

		// Token: 0x0400D07F RID: 53375
		public KeyValuePair<IPlayer, EnemyInfo> enemyInfo;

		// Token: 0x0400D080 RID: 53376
		public GClass446 gclass446_0;
	}
}
