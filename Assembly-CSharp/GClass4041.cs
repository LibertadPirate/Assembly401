using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.Quests;

// Token: 0x02002171 RID: 8561
public class GClass4041 : ConditionProgressChecker
{
	// Token: 0x06010A42 RID: 68162 RVA: 0x0022D17E File Offset: 0x0022B37E
	public GClass4041(ConditionHealthEffect condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A43 RID: 68163 RVA: 0x0063699C File Offset: 0x00634B9C
	public override bool Test(object testValue)
	{
		HealthEffects healthEffects = testValue as HealthEffects;
		if (healthEffects == null)
		{
			return base.Test(testValue);
		}
		if (this.Condition.bodyPartsWithEffects != null && this.Condition.bodyPartsWithEffects.Length != 0)
		{
			bool flag = false;
			foreach (GClass3057 gclass in this.Condition.bodyPartsWithEffects)
			{
				foreach (EBodyPart key in gclass.bodyParts)
				{
					if (healthEffects.Effects.ContainsKey(key))
					{
						Dictionary<string, float> dictionary = healthEffects.Effects[key];
						foreach (string key2 in gclass.effects)
						{
							if (dictionary.ContainsKey(key2) && (this.Condition.time == null || this.Condition.time.Compare(dictionary[key2])))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		GClass4018 hydration = this.Condition.hydration;
		if (hydration != null && !hydration.Compare(healthEffects.Hydration))
		{
			return false;
		}
		GClass4018 energy = this.Condition.energy;
		return energy == null || energy.Compare(healthEffects.Energy);
	}

	// Token: 0x0400CC5F RID: 52319
	public new ConditionHealthEffect Condition;
}
