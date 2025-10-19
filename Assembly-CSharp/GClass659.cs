using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x02000551 RID: 1361
public abstract class GClass659
{
	// Token: 0x06002C52 RID: 11346 RVA: 0x00326A58 File Offset: 0x00324C58
	public static ArmorResistanceStruct RealResistance(float durability, float templateDurability, int armorClass, float penetrationPower)
	{
		float num = durability / templateDurability * 100f;
		int resistance = Singleton<BackendConfigSettingsClass>.Instance.Armor.GetArmorClass(armorClass).Resistance;
		float num2 = (121f - 5000f / (45f + num * 2f)) * (float)resistance * 0.01f;
		return new ArmorResistanceStruct
		{
			RealResistance = num2,
			ArmorClassResistance = (float)resistance,
			CF = Mathf.Clamp(penetrationPower / (num2 + 12f), 0.6f, 1f)
		};
	}
}
