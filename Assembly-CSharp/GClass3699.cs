using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;

// Token: 0x02001CB4 RID: 7348
public class GClass3699 : ExfiltrationRequirement
{
	// Token: 0x0600E0A6 RID: 57510 RVA: 0x00597D54 File Offset: 0x00595F54
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		SkillClass skillClass = player.Skills.Skills.FirstOrDefault(new Func<SkillClass, bool>(this.method_0));
		return skillClass != null && skillClass.Level >= this.Count;
	}

	// Token: 0x0600E0A8 RID: 57512 RVA: 0x0020D7B6 File Offset: 0x0020B9B6
	[CompilerGenerated]
	public bool method_0(SkillClass x)
	{
		return x.Id.ToString() == this.Id;
	}
}
