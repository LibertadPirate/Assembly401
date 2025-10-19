using System;
using Comfort.Common;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000FB6 RID: 4022
public class GClass1816 : GClass1815
{
	// Token: 0x17001276 RID: 4726
	// (get) Token: 0x06007D28 RID: 32040 RVA: 0x001CB944 File Offset: 0x001C9B44
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.StashSize;
		}
	}

	// Token: 0x17001277 RID: 4727
	// (get) Token: 0x06007D29 RID: 32041 RVA: 0x0046CC24 File Offset: 0x0046AE24
	public override string ValueFormat
	{
		get
		{
			return this.StashItemClass.Grid.GridWidth.ToString() + "x" + this.StashItemClass.Grid.GridHeight.ToString();
		}
	}

	// Token: 0x17001278 RID: 4728
	// (get) Token: 0x06007D2A RID: 32042 RVA: 0x0046CC6C File Offset: 0x0046AE6C
	[JsonIgnore]
	public StashItemClass StashItemClass
	{
		get
		{
			StashItemClass result;
			if ((result = this.StashItemClass_1) == null)
			{
				result = (this.StashItemClass_1 = (Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), this.TemplateId, null) as StashItemClass));
			}
			return result;
		}
	}

	// Token: 0x06007D2B RID: 32043 RVA: 0x001CB947 File Offset: 0x001C9B47
	public GClass1816(ProfileBonusesClass descriptor) : base(descriptor)
	{
		this.TemplateId = descriptor.TemplateId.Value;
	}

	// Token: 0x06007D2C RID: 32044 RVA: 0x001CB961 File Offset: 0x001C9B61
	public override void Add(SkillBonusAbstractClass bonus)
	{
		this.TemplateId = ((GClass1816)bonus).TemplateId;
		base.Add(bonus);
	}

	// Token: 0x06007D2D RID: 32045 RVA: 0x001CB97B File Offset: 0x001C9B7B
	public override ProfileBonusesClass ToDescriptor()
	{
		ProfileBonusesClass profileBonusesClass = base.ToDescriptor();
		profileBonusesClass.TemplateId = new MongoID?(this.TemplateId);
		return profileBonusesClass;
	}

	// Token: 0x04006A81 RID: 27265
	[JsonProperty("templateId")]
	public MongoID TemplateId;

	// Token: 0x04006A82 RID: 27266
	[JsonIgnore]
	[NonSerialized]
	public StashItemClass StashItemClass_1;
}
