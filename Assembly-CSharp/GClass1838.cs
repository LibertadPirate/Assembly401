using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000FC3 RID: 4035
public class GClass1838 : GClass1833
{
	// Token: 0x17001286 RID: 4742
	// (get) Token: 0x06007D47 RID: 32071 RVA: 0x001CBA31 File Offset: 0x001C9C31
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.AdditionalSlots;
		}
	}

	// Token: 0x17001287 RID: 4743
	// (get) Token: 0x06007D48 RID: 32072 RVA: 0x001CBA35 File Offset: 0x001C9C35
	public int NumberOfSlots
	{
		get
		{
			return (int)base.Value;
		}
	}

	// Token: 0x06007D49 RID: 32073 RVA: 0x001CBA3E File Offset: 0x001C9C3E
	public GClass1838(ProfileBonusesClass descriptor) : base(descriptor)
	{
		this.Filters = (descriptor.Filters ?? new List<MongoID>());
	}

	// Token: 0x06007D4A RID: 32074 RVA: 0x001CBA5C File Offset: 0x001C9C5C
	public void Add(BackendConfigSettingsClass.GClass1754.GClass1756 eliteSlots)
	{
		base.Value += (double)eliteSlots.Slots;
	}

	// Token: 0x06007D4B RID: 32075 RVA: 0x0046CCB4 File Offset: 0x0046AEB4
	public override void Add(SkillBonusAbstractClass bonus)
	{
		base.Add(bonus);
		IEnumerable<MongoID> collection = ((GClass1838)bonus).Filters.Where(new Func<MongoID, bool>(this.method_0));
		this.Filters.AddRange(collection);
	}

	// Token: 0x06007D4C RID: 32076 RVA: 0x001CBA72 File Offset: 0x001C9C72
	public override ProfileBonusesClass ToDescriptor()
	{
		ProfileBonusesClass profileBonusesClass = base.ToDescriptor();
		profileBonusesClass.Filters = this.Filters.ToList<MongoID>();
		return profileBonusesClass;
	}

	// Token: 0x06007D4D RID: 32077 RVA: 0x001CBA8B File Offset: 0x001C9C8B
	[CompilerGenerated]
	public bool method_0(MongoID filter)
	{
		return !this.Filters.Contains(filter);
	}

	// Token: 0x04006A83 RID: 27267
	[JsonProperty("filter")]
	public List<MongoID> Filters;
}
