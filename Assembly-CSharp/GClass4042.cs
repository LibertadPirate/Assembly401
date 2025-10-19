using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Quests;

// Token: 0x02002172 RID: 8562
public class GClass4042 : ConditionProgressChecker
{
	// Token: 0x06010A44 RID: 68164 RVA: 0x0022D18E File Offset: 0x0022B38E
	public GClass4042(ConditionHit condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A45 RID: 68165 RVA: 0x00636AF8 File Offset: 0x00634CF8
	public override bool Test(object testValue)
	{
		GClass4042.Class3595 @class = new GClass4042.Class3595();
		@class.test = (testValue as GClass4015);
		if (@class.test == null)
		{
			return base.Test(testValue);
		}
		if (this.Condition.target != @class.test.TargetSide)
		{
			return false;
		}
		if (this.Condition.weapon != null && this.Condition.weapon.Length != 0 && !this.Condition.weapon.Contains(@class.test.Weapon))
		{
			return false;
		}
		if (this.Condition.weaponCategories != null && this.Condition.weaponCategories.Length != 0)
		{
			GInterface447 instance = Singleton<GInterface447>.Instance;
			bool flag = false;
			foreach (string parentId in this.Condition.weaponCategories)
			{
				if (instance.IsChildOf(@class.test.Weapon, parentId))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (this.Condition.weaponModsInclusive != null && this.Condition.weaponModsInclusive.Length != 0 && !this.Condition.weaponModsInclusive.Any(new Func<string[], bool>(@class.method_0)))
		{
			return false;
		}
		if (this.Condition.weaponModsExclusive != null && this.Condition.weaponModsExclusive.Length != 0 && this.Condition.weaponModsExclusive.Any(new Func<string[], bool>(@class.method_2)))
		{
			return false;
		}
		if (this.Condition.enemyEquipmentInclusive != null && this.Condition.enemyEquipmentInclusive.Length != 0 && !this.Condition.enemyEquipmentInclusive.Any(new Func<string[], bool>(@class.method_4)))
		{
			return false;
		}
		if (this.Condition.enemyEquipmentExclusive != null && this.Condition.enemyEquipmentExclusive.Length != 0 && this.Condition.enemyEquipmentExclusive.Any(new Func<string[], bool>(@class.method_6)))
		{
			return false;
		}
		if (this.Condition.enemyHealthEffects != null && this.Condition.enemyHealthEffects.Length != 0)
		{
			bool flag2 = false;
			foreach (GClass3057 gclass in this.Condition.enemyHealthEffects)
			{
				foreach (EBodyPart key in gclass.bodyParts)
				{
					if (@class.test.EnemyHealthEffects.Effects.ContainsKey(key))
					{
						Dictionary<string, float> dictionary = @class.test.EnemyHealthEffects.Effects[key];
						foreach (string key2 in gclass.effects)
						{
							if (dictionary.ContainsKey(key2))
							{
								flag2 = true;
								break;
							}
						}
					}
					if (flag2)
					{
						break;
					}
				}
			}
			if (!flag2)
			{
				return false;
			}
		}
		if (this.Condition.bodyPart != null && this.Condition.bodyPart.Length != 0 && !this.Condition.bodyPart.Contains(@class.test.BodyPart))
		{
			return false;
		}
		if (this.Condition.distance != null && this.Condition.distance.value > 0 && !this.Condition.distance.Compare(@class.test.Distance))
		{
			return false;
		}
		if (this.Condition.savageRole != null && this.Condition.savageRole.Length != 0 && !this.Condition.savageRole.Contains(@class.test.ScavRole))
		{
			return false;
		}
		if (this.Condition.daytime == null)
		{
			return base.Test(@class.test.Value);
		}
		int from = this.Condition.daytime.from;
		int to = this.Condition.daytime.to;
		if (from > 0 && to > 0)
		{
			if (from != to)
			{
				TimeSpan now = TimeSpan.FromHours((double)@class.test.CurrentHour);
				TimeSpan start = TimeSpan.FromHours((double)from);
				TimeSpan end = TimeSpan.FromHours((double)to);
				return this.method_0(now, start, end) && base.Test(@class.test.Value);
			}
		}
		return base.Test(@class.test.Value);
	}

	// Token: 0x06010A46 RID: 68166 RVA: 0x0022D19E File Offset: 0x0022B39E
	public bool method_0(TimeSpan now, TimeSpan start, TimeSpan end)
	{
		if (start < end)
		{
			return start <= now && now <= end;
		}
		return !(end < now) || !(now < start);
	}

	// Token: 0x0400CC60 RID: 52320
	public new ConditionHit Condition;

	// Token: 0x020038BC RID: 14524
	[CompilerGenerated]
	public class Class3595
	{
		// Token: 0x06015914 RID: 88340 RVA: 0x0071B578 File Offset: 0x00719778
		public bool method_0(string[] list)
		{
			Func<string, bool> predicate;
			if ((predicate = this.func_0) == null)
			{
				predicate = (this.func_0 = new Func<string, bool>(this.method_1));
			}
			return list.All(predicate);
		}

		// Token: 0x06015915 RID: 88341 RVA: 0x00262E3B File Offset: 0x0026103B
		public bool method_1(string mod)
		{
			return this.test.WeaponMods.Contains(mod);
		}

		// Token: 0x06015916 RID: 88342 RVA: 0x0071B5AC File Offset: 0x007197AC
		public bool method_2(string[] list)
		{
			Func<string, bool> predicate;
			if ((predicate = this.func_1) == null)
			{
				predicate = (this.func_1 = new Func<string, bool>(this.method_3));
			}
			return list.All(predicate);
		}

		// Token: 0x06015917 RID: 88343 RVA: 0x00262E4E File Offset: 0x0026104E
		public bool method_3(string mod)
		{
			return this.test.WeaponMods.Contains(mod);
		}

		// Token: 0x06015918 RID: 88344 RVA: 0x0071B5E0 File Offset: 0x007197E0
		public bool method_4(string[] list)
		{
			Func<string, bool> predicate;
			if ((predicate = this.func_2) == null)
			{
				predicate = (this.func_2 = new Func<string, bool>(this.method_5));
			}
			return list.All(predicate);
		}

		// Token: 0x06015919 RID: 88345 RVA: 0x00262E61 File Offset: 0x00261061
		public bool method_5(string item)
		{
			return this.test.TargetEquipment.Contains(item);
		}

		// Token: 0x0601591A RID: 88346 RVA: 0x0071B614 File Offset: 0x00719814
		public bool method_6(string[] list)
		{
			Func<string, bool> predicate;
			if ((predicate = this.func_3) == null)
			{
				predicate = (this.func_3 = new Func<string, bool>(this.method_7));
			}
			return list.All(predicate);
		}

		// Token: 0x0601591B RID: 88347 RVA: 0x00262E74 File Offset: 0x00261074
		public bool method_7(string item)
		{
			return this.test.TargetEquipment.Contains(item);
		}

		// Token: 0x0401251F RID: 75039
		public GClass4015 test;

		// Token: 0x04012520 RID: 75040
		public Func<string, bool> func_0;

		// Token: 0x04012521 RID: 75041
		public Func<string, bool> func_1;

		// Token: 0x04012522 RID: 75042
		public Func<string, bool> func_2;

		// Token: 0x04012523 RID: 75043
		public Func<string, bool> func_3;
	}
}
