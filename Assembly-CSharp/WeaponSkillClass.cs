using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020011DE RID: 4574
public class WeaponSkillClass : SkillClass
{
	// Token: 0x06008F85 RID: 36741 RVA: 0x001D82A0 File Offset: 0x001D64A0
	public bool IsAssignableFrom(Type t)
	{
		return t.IsAssignableFrom(this.WeaponBaseType);
	}

	// Token: 0x06008F86 RID: 36742 RVA: 0x004AA594 File Offset: 0x004A8794
	public WeaponSkillClass(SkillManager skillManager, ESkillId id, Type weaponType, float[] factors)
	{
		ESkillClass skillClass = ESkillClass.Combat;
		SkillManager.SkillActionClass[] array = new SkillManager.SkillActionClass[3];
		array[0] = skillManager.WeaponReloadAction.Where(new Func<Item, bool>(weaponType.IsInstanceOfType)).Factor(factors[0], false);
		SkillManager.SkillActionClass[] array2 = array;
		array2[1] = skillManager.WeaponShotAction.Where(new Func<Item, bool>(weaponType.IsInstanceOfType)).Factor(factors[1], false);
		SkillManager.SkillActionClass[] array3 = array2;
		array3[2] = skillManager.WeaponChamberAction.Where(new Func<Item, bool>(weaponType.IsInstanceOfType)).Factor(factors[3], false);
		base..ctor(skillManager, id, skillClass, array3, skillManager.GetWeaponBuffs(weaponType));
	}

	// Token: 0x040078B2 RID: 30898
	public Type WeaponBaseType;
}
