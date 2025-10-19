using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000FA3 RID: 4003
public abstract class SkillBonusAbstractClass
{
	// Token: 0x1700124D RID: 4685
	// (get) Token: 0x06007CCE RID: 31950 RVA: 0x001CB51D File Offset: 0x001C971D
	// (set) Token: 0x06007CCF RID: 31951 RVA: 0x001CB525 File Offset: 0x001C9725
	public MongoID Id { get; set; }

	// Token: 0x1700124E RID: 4686
	// (get) Token: 0x06007CD0 RID: 31952 RVA: 0x001CB52E File Offset: 0x001C972E
	// (set) Token: 0x06007CD1 RID: 31953 RVA: 0x001CB536 File Offset: 0x001C9736
	public double Value { get; set; }

	// Token: 0x1700124F RID: 4687
	// (get) Token: 0x06007CD2 RID: 31954
	public abstract EBonusType BonusType { get; }

	// Token: 0x17001250 RID: 4688
	// (get) Token: 0x06007CD3 RID: 31955 RVA: 0x001CB53F File Offset: 0x001C973F
	public virtual string ValueFormat
	{
		get
		{
			if (this.ResultValue <= 0.0)
			{
				return "{0}";
			}
			return "+{0}";
		}
	}

	// Token: 0x17001251 RID: 4689
	// (get) Token: 0x06007CD4 RID: 31956 RVA: 0x001CB55D File Offset: 0x001C975D
	public virtual Enum TargetType
	{
		get
		{
			return this.BonusType;
		}
	}

	// Token: 0x17001252 RID: 4690
	// (get) Token: 0x06007CD5 RID: 31957 RVA: 0x001CB56A File Offset: 0x001C976A
	public virtual double ResultValue
	{
		get
		{
			return this.Value;
		}
	}

	// Token: 0x06007CD6 RID: 31958
	public abstract double CalculateValue(double input);

	// Token: 0x17001253 RID: 4691
	// (get) Token: 0x06007CD7 RID: 31959 RVA: 0x001CB572 File Offset: 0x001C9772
	public virtual string LocalizationKey
	{
		get
		{
			return string.Format("hideout_{0}", this.BonusType);
		}
	}

	// Token: 0x17001254 RID: 4692
	// (get) Token: 0x06007CD8 RID: 31960 RVA: 0x001CB589 File Offset: 0x001C9789
	public virtual bool IsPositive
	{
		get
		{
			return this.Value >= 0.0;
		}
	}

	// Token: 0x06007CD9 RID: 31961 RVA: 0x0046C680 File Offset: 0x0046A880
	public SkillBonusAbstractClass(ProfileBonusesClass descriptor)
	{
		if (descriptor.BonusType != this.BonusType)
		{
			throw new Exception(string.Format("Wrong bonus type: {0}, {1} expected.", descriptor.BonusType, this.BonusType));
		}
		this.Id = descriptor.Id;
		this.Value = descriptor.Value;
		this.IsVisible = descriptor.IsVisible;
		this.Passive = descriptor.Passive;
		this.Production = descriptor.Production;
		this.Icon = descriptor.Icon;
	}

	// Token: 0x06007CDA RID: 31962 RVA: 0x001CB59F File Offset: 0x001C979F
	public override string ToString()
	{
		return string.Format("[Bonus type: {0}, value: {1}]", this.TargetType, this.ResultValue);
	}

	// Token: 0x06007CDB RID: 31963 RVA: 0x001CB5BC File Offset: 0x001C97BC
	public virtual void Add(SkillBonusAbstractClass bonus)
	{
		this.Value += bonus.Value;
	}

	// Token: 0x06007CDC RID: 31964 RVA: 0x0046C710 File Offset: 0x0046A910
	public virtual ProfileBonusesClass ToDescriptor()
	{
		return new ProfileBonusesClass
		{
			BonusType = this.BonusType,
			Id = this.Id,
			Value = this.Value,
			IsVisible = this.IsVisible,
			Passive = this.Passive,
			Production = this.Production,
			Icon = this.Icon
		};
	}

	// Token: 0x06007CDD RID: 31965 RVA: 0x001CB5D1 File Offset: 0x001C97D1
	public virtual SkillBonusAbstractClass Clone()
	{
		return this.ToDescriptor().ToBonus();
	}

	// Token: 0x04006A74 RID: 27252
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x04006A75 RID: 27253
	[CompilerGenerated]
	[NonSerialized]
	public double Double_0;

	// Token: 0x04006A76 RID: 27254
	public readonly bool IsVisible;

	// Token: 0x04006A77 RID: 27255
	public readonly bool Passive;

	// Token: 0x04006A78 RID: 27256
	public readonly bool Production;

	// Token: 0x04006A79 RID: 27257
	public readonly string Icon;
}
