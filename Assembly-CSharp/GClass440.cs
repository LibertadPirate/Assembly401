using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000255 RID: 597
public class GClass440 : ABossLogic
{
	// Token: 0x14000018 RID: 24
	// (add) Token: 0x06000F00 RID: 3840 RVA: 0x002A4158 File Offset: 0x002A2358
	// (remove) Token: 0x06000F01 RID: 3841 RVA: 0x002A4190 File Offset: 0x002A2390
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

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0017FBE4 File Offset: 0x0017DDE4
	// (set) Token: 0x06000F03 RID: 3843 RVA: 0x0017FBEC File Offset: 0x0017DDEC
	public bool EnoughtHaveGoodCovers { get; set; }

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0017FBF5 File Offset: 0x0017DDF5
	public Vector3? PointForBoss
	{
		get
		{
			return new Vector3?(this.BotOwner_0.Position);
		}
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x002A41C8 File Offset: 0x002A23C8
	public GClass440([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.EnoughtHaveGoodCovers = true;
		owner.Boss.OnFollowerStatusChange += this.method_8;
		owner.Memory.OnGoalEnemyChanged += this.method_7;
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x0017FC07 File Offset: 0x0017DE07
	public bool CanStartUseStimulator()
	{
		return Time.time > this.Float_7;
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x002A4240 File Offset: 0x002A2440
	public void method_0(GClass413 obj)
	{
		if (Time.time - this.Float_6 < 60f)
		{
			return;
		}
		if (GClass856.IsTrue100(160f))
		{
			MedsItemClass medsItemClass = this.method_6();
			if (medsItemClass != null)
			{
				this.BotOwner_0.ItemDropper.SetItemToDropNext(medsItemClass);
				this.BotOwner_0.ItemDropper.TryDoDrop();
			}
		}
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x0017FC16 File Offset: 0x0017DE16
	public void SomebodyUseStimulator()
	{
		this.Float_7 = Time.time + 10f;
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x002A4298 File Offset: 0x002A2498
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.groupMoving, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.groupMoving, pointChooser);
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x002A42D0 File Offset: 0x002A24D0
	public override void Activate()
	{
		this.Float_6 = Time.time;
		this.BotOwner_0.PeacefulActions.OnStartPeacefulMove += this.method_0;
		if (this.BotOwner_0.Brain.BaseBrain == null)
		{
			this.BotOwner_0.Brain.OnSetStrategy += this.method_1;
			return;
		}
		this.method_2();
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0017FC29 File Offset: 0x0017DE29
	public void method_1(BaseBrain obj)
	{
		this.BotOwner_0.Brain.OnSetStrategy -= this.method_1;
		this.method_2();
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x0017FC4D File Offset: 0x0017DE4D
	public void method_2()
	{
		this.BossKnightBrainClass = (this.BotOwner_0.Brain.BaseBrain as BossKnightBrainClass);
		if (this.BossKnightBrainClass == null)
		{
			Debug.LogError("Sanitar boss can't implement sanitar strategy");
		}
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x0017FC7C File Offset: 0x0017DE7C
	public override void BossLogicUpdate()
	{
		if (this.Float_5 < Time.time)
		{
			this.Float_5 = Time.time + 1f;
			this.method_12();
		}
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x0017FCA2 File Offset: 0x0017DEA2
	public void WannHeal(BotOwner healTarget)
	{
		this.BotOwner_0.HealAnotherTarget.HealAsk(healTarget);
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x002A433C File Offset: 0x002A253C
	public void SetFightPosition(bool isGood, BotOwner bot)
	{
		if (isGood && !this.EnoughtHaveGoodCovers && this.Float_8 < Time.time)
		{
			this.Float_8 = Time.time + 3f;
			foreach (KeyValuePair<int, bool> keyValuePair in this.method_4(this.Dictionary_0))
			{
				if (keyValuePair.Key != bot.Id)
				{
					this.method_5(keyValuePair.Key);
				}
			}
		}
		this.Dictionary_0[bot.Id] = isGood;
		this.EnoughtHaveGoodCovers = this.method_3();
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x002A43F4 File Offset: 0x002A25F4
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

	// Token: 0x06000F11 RID: 3857 RVA: 0x002A45CC File Offset: 0x002A27CC
	public bool method_3()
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

	// Token: 0x06000F12 RID: 3858 RVA: 0x002A4640 File Offset: 0x002A2840
	public Dictionary<int, bool> method_4(Dictionary<int, bool> shooterPosGood)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (KeyValuePair<int, bool> keyValuePair in shooterPosGood)
		{
			dictionary.Add(keyValuePair.Key, keyValuePair.Value);
		}
		return dictionary;
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x002A46A4 File Offset: 0x002A28A4
	public void method_5(int shootPosKey)
	{
		GClass440.Class166 @class = new GClass440.Class166();
		@class.shootPosKey = shootPosKey;
		if (this.BossLogic.Id == @class.shootPosKey)
		{
			BossKnightBrainClass bossKnightBrainClass = this.BossKnightBrainClass;
			if (bossKnightBrainClass == null)
			{
				return;
			}
			bossKnightBrainClass.ForceRecalcShootPos();
			return;
		}
		else
		{
			GClass333 gclass = this.List_1.FirstOrDefault(new Func<GClass333, bool>(@class.method_0));
			if (gclass == null)
			{
				return;
			}
			gclass.ForceRecalcShootPos();
			return;
		}
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x002A4704 File Offset: 0x002A2904
	public MedsItemClass method_6()
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] secureSlots = BotMedecine.secureSlots;
		this.List_0.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<MedsItemClass>(secureSlots, this.List_0, null, null);
		foreach (MedsItemClass medsItemClass in this.List_0)
		{
			if (medsItemClass is MedKitItemClass && medsItemClass.TemplateId == "590c678286f77426c9660122")
			{
				return medsItemClass;
			}
		}
		return null;
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x0017FCB5 File Offset: 0x0017DEB5
	public void method_7(BotOwner obj)
	{
		this.method_10(true);
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x0017FCBE File Offset: 0x0017DEBE
	public void method_8(BotOwner botFollower, FollowerStatusChange status)
	{
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x002A47A8 File Offset: 0x002A29A8
	[CanBeNull]
	public Dictionary<BotOwner, Vector3> method_9(List<Vector3> positions, List<BotOwner> bots)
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

	// Token: 0x06000F18 RID: 3864 RVA: 0x0017FCC0 File Offset: 0x0017DEC0
	public void method_10(bool anyway)
	{
		this.method_11(anyway);
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x002A4864 File Offset: 0x002A2A64
	public void method_11(bool anyway)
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
		Dictionary<BotOwner, Vector3> dictionary = this.method_9(list, this.BotOwner_0.Boss.Followers);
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

	// Token: 0x06000F1A RID: 3866 RVA: 0x0017FCC9 File Offset: 0x0017DEC9
	public void method_12()
	{
		this.method_10(false);
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x002A4A60 File Offset: 0x002A2C60
	public override void Dispose()
	{
		this.OnThrowRequest = null;
		if (this.BotOwner_0.Brain != null)
		{
			this.BotOwner_0.Brain.OnSetStrategy -= this.method_1;
		}
		if (this.BotOwner_0.Boss != null)
		{
			this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_8;
		}
		if (this.BotOwner_0.PeacefulActions != null)
		{
			this.BotOwner_0.PeacefulActions.OnStartPeacefulMove -= this.method_0;
		}
		if (this.BotOwner_0.Memory != null)
		{
			this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_7;
		}
	}

	// Token: 0x04000CA6 RID: 3238
	[NonSerialized]
	public const float Float_0 = 160f;

	// Token: 0x04000CA7 RID: 3239
	[NonSerialized]
	public const float Float_1 = 15f;

	// Token: 0x04000CA8 RID: 3240
	[NonSerialized]
	public const string String_0 = "590c678286f77426c9660122";

	// Token: 0x04000CA9 RID: 3241
	[NonSerialized]
	public const float Float_2 = 100f;

	// Token: 0x04000CAA RID: 3242
	[NonSerialized]
	public const float Float_3 = 60f;

	// Token: 0x04000CAB RID: 3243
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x04000CAC RID: 3244
	public Dictionary<BotOwner, Vector3> FollowersPositions = new Dictionary<BotOwner, Vector3>();

	// Token: 0x04000CAD RID: 3245
	public Action OnThrowRequest;

	// Token: 0x04000CAE RID: 3246
	[NonSerialized]
	public List<MedsItemClass> List_0 = new List<MedsItemClass>();

	// Token: 0x04000CAF RID: 3247
	[NonSerialized]
	public List<GClass333> List_1 = new List<GClass333>();

	// Token: 0x04000CB0 RID: 3248
	[NonSerialized]
	public BossKnightBrainClass BossKnightBrainClass;

	// Token: 0x04000CB1 RID: 3249
	[NonSerialized]
	public float Float_5;

	// Token: 0x04000CB2 RID: 3250
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000CB3 RID: 3251
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04000CB4 RID: 3252
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04000CB5 RID: 3253
	[NonSerialized]
	public float Float_6;

	// Token: 0x04000CB6 RID: 3254
	[NonSerialized]
	public float Float_7;

	// Token: 0x04000CB7 RID: 3255
	[NonSerialized]
	public Dictionary<int, bool> Dictionary_0 = new Dictionary<int, bool>();

	// Token: 0x04000CB8 RID: 3256
	[NonSerialized]
	public float Float_8;

	// Token: 0x04000CB9 RID: 3257
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04000CBA RID: 3258
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002259 RID: 8793
	[CompilerGenerated]
	public class Class166
	{
		// Token: 0x06010E15 RID: 69141 RVA: 0x0022F8B3 File Offset: 0x0022DAB3
		public bool method_0(GClass333 x)
		{
			return x.Id == this.shootPosKey;
		}

		// Token: 0x0400D07A RID: 53370
		public int shootPosKey;
	}
}
