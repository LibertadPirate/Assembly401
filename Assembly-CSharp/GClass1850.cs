using System;
using EFT;

// Token: 0x02000FC5 RID: 4037
public class GClass1850 : SkillBonusAbstractClass
{
	// Token: 0x1700128A RID: 4746
	// (get) Token: 0x06007D51 RID: 32081 RVA: 0x001CBAB4 File Offset: 0x001C9CB4
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.TextBonus;
		}
	}

	// Token: 0x1700128B RID: 4747
	// (get) Token: 0x06007D52 RID: 32082 RVA: 0x001CBAB8 File Offset: 0x001C9CB8
	public override string ValueFormat
	{
		get
		{
			if (this.Func_0 != null)
			{
				return this.Func_0();
			}
			if (base.Value != 0.0)
			{
				return "{0}";
			}
			return "";
		}
	}

	// Token: 0x1700128C RID: 4748
	// (get) Token: 0x06007D53 RID: 32083 RVA: 0x001CBAEA File Offset: 0x001C9CEA
	public override string LocalizationKey
	{
		get
		{
			return string.Format("hideout_{0}", base.Id);
		}
	}

	// Token: 0x06007D54 RID: 32084 RVA: 0x001CBB01 File Offset: 0x001C9D01
	public GClass1850(ProfileBonusesClass descriptor, Func<string> valueFormatGetter = null) : base(descriptor)
	{
		this.Func_0 = valueFormatGetter;
	}

	// Token: 0x06007D55 RID: 32085 RVA: 0x001CBB11 File Offset: 0x001C9D11
	public override double CalculateValue(double input)
	{
		return 0.0;
	}

	// Token: 0x06007D56 RID: 32086 RVA: 0x001CBB1C File Offset: 0x001C9D1C
	public override SkillBonusAbstractClass Clone()
	{
		return new GClass1850(this.ToDescriptor(), this.Func_0);
	}

	// Token: 0x06007D57 RID: 32087 RVA: 0x001CBB2F File Offset: 0x001C9D2F
	public override void Add(SkillBonusAbstractClass bonus)
	{
		base.Value = bonus.Value;
	}

	// Token: 0x1700128D RID: 4749
	// (get) Token: 0x06007D58 RID: 32088 RVA: 0x0046CCF4 File Offset: 0x0046AEF4
	public EBonusType UniqueType
	{
		get
		{
			int num = this.LocalizationKey.Localized(null).GetHashCode();
			if (num >= 0)
			{
				num += GClass866<EBonusType>.Count;
			}
			return (EBonusType)num;
		}
	}

	// Token: 0x04006A84 RID: 27268
	[NonSerialized]
	public Func<string> Func_0;
}
