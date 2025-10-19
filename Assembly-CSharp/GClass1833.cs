using System;

// Token: 0x02000FA6 RID: 4006
public abstract class GClass1833 : SkillBonusAbstractClass
{
	// Token: 0x06007CE7 RID: 31975 RVA: 0x001CB688 File Offset: 0x001C9888
	public GClass1833(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}

	// Token: 0x06007CE8 RID: 31976 RVA: 0x001CB691 File Offset: 0x001C9891
	public override double CalculateValue(double input)
	{
		return input + this.ResultValue;
	}
}
