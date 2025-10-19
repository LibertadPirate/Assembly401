using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000251 RID: 593
public class GClass432 : ABossLogic
{
	// Token: 0x06000EB9 RID: 3769 RVA: 0x0017F91E File Offset: 0x0017DB1E
	public GClass432(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x002A3028 File Offset: 0x002A1228
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossCoverScouts, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossCoverScouts, pointChooser);
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0017F92F File Offset: 0x0017DB2F
	public override void Activate()
	{
		this.BotOwner_0.Boss.OnFollowerStatusChange += this.method_0;
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x002A3060 File Offset: 0x002A1260
	public override void BossLogicUpdate()
	{
		if (!this.BotOwner_0.Memory.IsPeace && this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + 1f;
			if (this.BotOwner_0.Memory.LastEnemy != null || this.BotOwner_0.Memory.GoalEnemy != null || this.BotOwner_0.Settings.FileSettings.Boss.COVER_TO_SEND)
			{
				float num = Time.time - this.BotOwner_0.BotsGroup.EnemyLastSeenTimeSence;
				bool flag = num < this.BotOwner_0.Settings.FileSettings.Boss.TIME_AFTER_LOSE_DELTA && this.BotOwner_0.BotsGroup.EnemyLastSeenTimeSence > 1f;
				bool flag2 = num > this.BotOwner_0.Settings.FileSettings.Boss.TIME_AFTER_LOSE;
				bool flag3 = num > this.BotOwner_0.Settings.FileSettings.Boss.TIME_AFTER_LOSE + 7f;
				if (flag2 || flag3)
				{
					bool flag4 = this.method_1();
					bool flag5 = (flag2 && flag4 && flag) || (flag3 && flag);
					if (this.Bool_0)
					{
						if ((this.BotOwner_0.BotsGroup.EnemyLastSeenPositionSence - this.BotOwner_0.Position).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Boss.MAX_DIST_DECIDER_TO_SEND_SQRT && flag5)
						{
							this.method_2();
							this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Boss.DELTA_SEARCH_TIME;
							this.Bool_0 = false;
							return;
						}
					}
					else
					{
						this.Bool_0 = (this.Float_0 < Time.time);
					}
				}
			}
		}
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x002A3230 File Offset: 0x002A1430
	public void method_0(BotOwner arg1, FollowerStatusChange status)
	{
		if (status == FollowerStatusChange.Remove)
		{
			this.Int_1++;
			if (this.Int_1 >= 2)
			{
				for (int i = 0; i < this.BossLogic.Followers.Count; i++)
				{
					this.BossLogic.Followers[i].Memory.Spotted(false, null, null);
				}
			}
		}
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x002A32A4 File Offset: 0x002A14A4
	public bool method_1()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			int count = this.BossLogic.Followers.Count;
			for (int i = 0; i < count; i++)
			{
				if (!this.BossLogic.Followers[i].Memory.IsInCover)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x002A3304 File Offset: 0x002A1504
	public void method_2()
	{
		if (this.BossLogic.Followers.Count >= this.BotOwner_0.Settings.FileSettings.Boss.PERSONS_SEND)
		{
			this.Int_0 = this.BotOwner_0.Settings.FileSettings.Boss.PERSONS_SEND;
			List<Vector3> list = this.method_5(this.BotOwner_0.Settings.FileSettings.Boss.PERSONS_SEND);
			int num = Mathf.Min(this.BotOwner_0.Settings.FileSettings.Boss.PERSONS_SEND, list.Count);
			if (num != 0)
			{
				bool flag = this.BossLogic.Followers.Any(new Func<BotOwner, bool>(GClass432.Class165.class165_0.method_0)) || this.BotOwner_0.WeaponManager.Grenades.HaveGrenade;
				IEnumerable<BotOwner> enumerable = this.BossLogic.Followers.RandomElement(num);
				int num2 = 0;
				bool flag2 = false;
				using (IEnumerator<BotOwner> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						BotOwner botOwner = enumerator.Current;
						if (flag2)
						{
							break;
						}
						if (GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Boss.CHANCE_TO_SEND_GRENADE_100) && this.BotOwner_0.Memory.LastEnemy != null && flag && this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.LastEnemy.Person.ProfileId), true, null))
						{
							flag2 = true;
						}
						if (!flag2)
						{
							Vector3 vector = list[num2];
							if (this.BotOwner_0.BotsGroup.IsInSmoke(vector))
							{
								break;
							}
							this.BotOwner_0.BotRequestController.TryActivateGoToPointRequest(vector, new Action(this.method_3), new Action(this.method_6));
						}
						num2++;
					}
					return;
				}
			}
			Debug.LogError("wrong count places for check");
		}
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0017F94D File Offset: 0x0017DB4D
	public void method_3()
	{
		this.Int_0--;
		this.method_4();
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x002A3524 File Offset: 0x002A1724
	public void method_4()
	{
		if (this.Int_0 <= 0 && this.BotOwner_0.Memory.GoalEnemy == null && this.BotOwner_0.Memory.LastEnemy != null)
		{
			Vector3 currPosition = this.BotOwner_0.Memory.LastEnemy.CurrPosition;
			GClass601 gclass;
			this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequest(currPosition, null, out gclass);
		}
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x002A3594 File Offset: 0x002A1794
	public List<Vector3> method_5(int needElements)
	{
		int num = needElements;
		List<Vector3> list = new List<Vector3>();
		BotSettingsClass[] array = this.BotOwner_0.BotsGroup.Enemies.Values.OrderByDescending(new Func<BotSettingsClass, float>(GClass432.Class165.class165_0.method_1)).ToArray<BotSettingsClass>();
		int num2 = Mathf.Min(array.Length, needElements);
		for (int i = 0; i < num2; i++)
		{
			BotSettingsClass botSettingsClass = array[i];
			if (botSettingsClass.EnemyLastSeenTimeSense > 0f)
			{
				list.Add(botSettingsClass.EnemyLastPosition);
			}
		}
		if (list.Count >= needElements)
		{
			return list;
		}
		needElements -= list.Count;
		PlaceForCheck[] array2 = this.BotOwner_0.BotsGroup.PlacesForCheck.Where(new Func<PlaceForCheck, bool>(GClass432.Class165.class165_0.method_2)).OrderByDescending(new Func<PlaceForCheck, float>(GClass432.Class165.class165_0.method_3)).ToArray<PlaceForCheck>();
		int num3 = Mathf.Min(needElements, array2.Length);
		for (int j = 0; j < num3; j++)
		{
			list.Add(array2[j].Position);
		}
		if (list.Count < num && list.Count != 0)
		{
			needElements -= list.Count;
			for (int k = 0; k < needElements; k++)
			{
				list.Add(list[0]);
			}
			return list;
		}
		return list;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0017F963 File Offset: 0x0017DB63
	public override void Dispose()
	{
		if (this.BotOwner_0.Boss != null)
		{
			this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_0;
		}
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0017F98E File Offset: 0x0017DB8E
	public void method_6()
	{
		this.Int_0--;
		this.method_4();
	}

	// Token: 0x04000C83 RID: 3203
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000C84 RID: 3204
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000C85 RID: 3205
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x04000C86 RID: 3206
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000C87 RID: 3207
	[NonSerialized]
	public int Int_1;

	// Token: 0x02002258 RID: 8792
	[CompilerGenerated]
	[Serializable]
	public class Class165
	{
		// Token: 0x06010E10 RID: 69136 RVA: 0x0022F881 File Offset: 0x0022DA81
		public bool method_0(BotOwner x)
		{
			return x.WeaponManager.Grenades.HaveGrenade;
		}

		// Token: 0x06010E11 RID: 69137 RVA: 0x0022F893 File Offset: 0x0022DA93
		public float method_1(BotSettingsClass x)
		{
			return x.EnemyLastSeenTimeSense;
		}

		// Token: 0x06010E12 RID: 69138 RVA: 0x0022F89B File Offset: 0x0022DA9B
		public bool method_2(PlaceForCheck x)
		{
			return x.Reacheble;
		}

		// Token: 0x06010E13 RID: 69139 RVA: 0x0022F8A3 File Offset: 0x0022DAA3
		public float method_3(PlaceForCheck x)
		{
			return x.CreatedTime;
		}

		// Token: 0x0400D075 RID: 53365
		public static readonly GClass432.Class165 class165_0 = new GClass432.Class165();

		// Token: 0x0400D076 RID: 53366
		public static Func<BotOwner, bool> func_0;

		// Token: 0x0400D077 RID: 53367
		public static Func<BotSettingsClass, float> func_1;

		// Token: 0x0400D078 RID: 53368
		public static Func<PlaceForCheck, bool> func_2;

		// Token: 0x0400D079 RID: 53369
		public static Func<PlaceForCheck, float> func_3;
	}
}
