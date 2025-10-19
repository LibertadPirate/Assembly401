using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000571 RID: 1393
public class GClass673
{
	// Token: 0x06002CF0 RID: 11504 RVA: 0x0019495F File Offset: 0x00192B5F
	public GClass673(BotsClass list)
	{
		this.BotsClass = list;
		this.Gclass25_0 = new GClass25(10f, new Action(this.method_0), true);
	}

	// Token: 0x06002CF1 RID: 11505 RVA: 0x00194996 File Offset: 0x00192B96
	public void ManualUpdate()
	{
		this.Gclass25_0.Update();
	}

	// Token: 0x06002CF2 RID: 11506 RVA: 0x00328DDC File Offset: 0x00326FDC
	public void method_0()
	{
		this.Dictionary_0.Clear();
		foreach (BotOwner botOwner in this.BotsClass.BotOwners.Where(new Func<BotOwner, bool>(GClass673.Class340.class340_0.method_0)))
		{
			if (botOwner.Memory.HaveEnemy)
			{
				int id = botOwner.Memory.GoalEnemy.Person.Id;
				List<BotOwner> list;
				if (!this.Dictionary_0.TryGetValue(id, out list))
				{
					list = new List<BotOwner>();
					this.Dictionary_0.Add(id, list);
				}
				list.Add(botOwner);
			}
		}
		foreach (KeyValuePair<int, List<BotOwner>> keyValuePair in this.Dictionary_0)
		{
			List<BotOwner> value = keyValuePair.Value;
			value.Sort(new Comparison<BotOwner>(this.method_1));
			int num = Mathf.Min(8, value.Count);
			for (int i = 0; i < value.Count; i++)
			{
				bool canAttack = i < num;
				GClass324 gclass = value[i].Brain.BaseBrain as GClass324;
				if (gclass != null && gclass.CurrentZombieMode != GClass98.EZombieMode.Shooting)
				{
					gclass.SetCanAttack(canAttack);
				}
			}
		}
	}

	// Token: 0x06002CF3 RID: 11507 RVA: 0x00328F64 File Offset: 0x00327164
	public int method_1(BotOwner x, BotOwner y)
	{
		EnemyInfo goalEnemy = x.Memory.GoalEnemy;
		EnemyInfo goalEnemy2 = y.Memory.GoalEnemy;
		if (goalEnemy == null && goalEnemy2 == null)
		{
			return 1;
		}
		if (goalEnemy2 == null)
		{
			return -1;
		}
		if (goalEnemy == null)
		{
			return -1;
		}
		if (goalEnemy.Distance < goalEnemy2.Distance)
		{
			return -1;
		}
		if (goalEnemy.Distance > goalEnemy2.Distance)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0400240F RID: 9231
	[NonSerialized]
	public BotsClass BotsClass;

	// Token: 0x04002410 RID: 9232
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04002411 RID: 9233
	[NonSerialized]
	public const int Int_0 = 8;

	// Token: 0x04002412 RID: 9234
	[NonSerialized]
	public Dictionary<int, List<BotOwner>> Dictionary_0 = new Dictionary<int, List<BotOwner>>();

	// Token: 0x02002358 RID: 9048
	[CompilerGenerated]
	[Serializable]
	public class Class340
	{
		// Token: 0x06011083 RID: 69763 RVA: 0x002313FD File Offset: 0x0022F5FD
		public bool method_0(BotOwner x)
		{
			return x.Profile.Info.Settings.Role.IsInfected();
		}

		// Token: 0x0400D3FD RID: 54269
		public static readonly GClass673.Class340 class340_0 = new GClass673.Class340();

		// Token: 0x0400D3FE RID: 54270
		public static Func<BotOwner, bool> func_0;
	}
}
