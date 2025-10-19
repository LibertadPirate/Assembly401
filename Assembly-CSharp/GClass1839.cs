using System;

// Token: 0x02000FA7 RID: 4007
public abstract class GClass1839 : SkillBonusAbstractClass
{
	// Token: 0x17001258 RID: 4696
	// (get) Token: 0x06007CE9 RID: 31977 RVA: 0x001CB69B File Offset: 0x001C989B
	public override string ValueFormat
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06007CEA RID: 31978 RVA: 0x001CB6A2 File Offset: 0x001C98A2
	public GClass1839(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}

	// Token: 0x06007CEB RID: 31979 RVA: 0x001CB6AB File Offset: 0x001C98AB
	public override double CalculateValue(double input)
	{
		return (double)((this.ResultValue > 0.0) ? 1 : 0);
	}
}
