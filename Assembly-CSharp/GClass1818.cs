using System;
using EFT;

// Token: 0x02000FA8 RID: 4008
public abstract class GClass1818 : GClass1817
{
	// Token: 0x17001259 RID: 4697
	// (get) Token: 0x06007CEC RID: 31980
	public abstract string BaseValueFormat { get; }

	// Token: 0x1700125A RID: 4698
	// (get) Token: 0x06007CED RID: 31981 RVA: 0x0046C778 File Offset: 0x0046A978
	public override string ValueFormat
	{
		get
		{
			float num;
			float num2;
			float num3;
			HealthControllerClass.CalculateRegenBaseRatesPerSecond(out num, out num2, out num3);
			float num4;
			float num5;
			float num6;
			HealthControllerClass.CalculateRegenRatesPerSecond(out num4, out num5, out num6);
			float num7 = 0f;
			float num8 = 0f;
			switch (this.BonusType)
			{
			case EBonusType.EnergyRegeneration:
				num7 = num5;
				num8 = (float)this.CalculateValue((double)num2) - num2;
				break;
			case EBonusType.HydrationRegeneration:
				num7 = num6;
				num8 = (float)this.CalculateValue((double)num3) - num3;
				break;
			case EBonusType.HealthRegeneration:
				num7 = num4;
				num8 = (float)this.CalculateValue((double)num) - num;
				break;
			}
			num7 *= 3600f;
			num8 *= 3600f;
			return string.Format(string.Format(base.Value.Positive() ? "+{0}" : "{0}", this.BaseValueFormat.Localized(null)), num8.ToString("0"), num7.ToString("0"));
		}
	}

	// Token: 0x06007CEE RID: 31982 RVA: 0x001CB6C3 File Offset: 0x001C98C3
	public GClass1818(ProfileBonusesClass descriptor) : base(descriptor)
	{
	}
}
