using System;

// Token: 0x02000FA5 RID: 4005
public abstract class GClass1817 : SkillBonusAbstractClass
{
	// Token: 0x17001255 RID: 4693
	// (get) Token: 0x06007CE0 RID: 31968 RVA: 0x001CB5F2 File Offset: 0x001C97F2
	public override string ValueFormat
	{
		get
		{
			return base.ValueFormat + "%";
		}
	}

	// Token: 0x17001256 RID: 4694
	// (get) Token: 0x06007CE1 RID: 31969 RVA: 0x001CB604 File Offset: 0x001C9804
	// (set) Token: 0x06007CE2 RID: 31970 RVA: 0x001CB60C File Offset: 0x001C980C
	public double BoostValue
	{
		get
		{
			return this.Double_1;
		}
		set
		{
			this.Double_1 = (this.IsPositive ? value : 0.0);
		}
	}

	// Token: 0x17001257 RID: 4695
	// (get) Token: 0x06007CE3 RID: 31971 RVA: 0x001CB628 File Offset: 0x001C9828
	public override double ResultValue
	{
		get
		{
			return base.Value + base.Value * this.BoostValue / 100.0;
		}
	}

	// Token: 0x06007CE4 RID: 31972 RVA: 0x001CB648 File Offset: 0x001C9848
	public GClass1817(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}

	// Token: 0x06007CE5 RID: 31973 RVA: 0x001CB651 File Offset: 0x001C9851
	public override double CalculateValue(double input)
	{
		return input * (1.0 + this.ResultValue / 100.0);
	}

	// Token: 0x06007CE6 RID: 31974 RVA: 0x001CB66F File Offset: 0x001C986F
	public override SkillBonusAbstractClass Clone()
	{
		GClass1817 gclass = base.Clone() as GClass1817;
		gclass.BoostValue = this.BoostValue;
		return gclass;
	}

	// Token: 0x04006A7A RID: 27258
	[NonSerialized]
	public double Double_1;
}
