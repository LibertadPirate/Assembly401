using System;
using System.Runtime.CompilerServices;
using EFT.Communications;

// Token: 0x020014FE RID: 5374
public class GClass2549 : NotificationAbstractClass
{
	// Token: 0x170019D5 RID: 6613
	// (get) Token: 0x0600AAE5 RID: 43749 RVA: 0x001E9C00 File Offset: 0x001E7E00
	public override string Description { get; }

	// Token: 0x170019D6 RID: 6614
	// (get) Token: 0x0600AAE6 RID: 43750 RVA: 0x001E9C08 File Offset: 0x001E7E08
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Default;
		}
	}

	// Token: 0x0600AAE7 RID: 43751 RVA: 0x004FE150 File Offset: 0x004FC350
	public GClass2549(AbstractSkillClass skill)
	{
		this.Duration = ENotificationDurationType.Default;
		this.Description = string.Format("SkillLevelUpMessage".Localized(null), skill.Id.ToString().Localized(null), skill.Level.ToString());
	}

	// Token: 0x040089B9 RID: 35257
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
