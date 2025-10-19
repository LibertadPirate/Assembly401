using System;
using EFT;
using UnityEngine;

// Token: 0x020011DB RID: 4571
public class GClass2248 : SkillClass
{
	// Token: 0x06008F83 RID: 36739 RVA: 0x001D826A File Offset: 0x001D646A
	public GClass2248(SkillManager skillManager, ESkillId id, ESkillClass skillClass, SkillManager.SkillActionClass[] actions, SkillManager.SkillBuffAbstractClass[] buffs) : base(skillManager, id, skillClass, actions, buffs)
	{
	}

	// Token: 0x06008F84 RID: 36740 RVA: 0x001D8279 File Offset: 0x001D6479
	public override void OnTrigger(SkillManager.SkillActionClass skillAction, float val)
	{
		Debug.Log("Skill " + this.Id.ToString() + " can not be progressed locally.");
	}
}
