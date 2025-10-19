using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.Hideout;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200124E RID: 4686
public class GClass2317 : ISerializer<AreaTemplate>
{
	// Token: 0x0600939D RID: 37789 RVA: 0x004B8164 File Offset: 0x004B6364
	public AreaTemplate Deserialize()
	{
		AreaTemplate areaTemplate = ScriptableObject.CreateInstance<AreaTemplate>();
		areaTemplate.Id = this.Id;
		areaTemplate.Type = (EAreaType)this.Type;
		areaTemplate.NeedsFuel = this.NeedsFuel;
		areaTemplate.CraftGivesExp = this.CraftGivesExp;
		areaTemplate.Stages = this.Stages;
		areaTemplate.Enabled = this.Enabled;
		areaTemplate.DisplayLevel = this.DisplayLevel;
		areaTemplate.TakeFromSlotLocked = this.TakeFromSlotLocked;
		areaTemplate.ParentAreaId = this.ParentAreaId;
		Requirement[] array = this.Requirements ?? Array.Empty<Requirement>();
		areaTemplate.Requirements = new RelatedRequirements
		{
			Data = array.ToList<Requirement>()
		};
		Requirement[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Init(areaTemplate.Type, 0);
		}
		foreach (KeyValuePair<int, Stage> keyValuePair in this.Stages)
		{
			int i;
			Stage stage;
			keyValuePair.Deconstruct(out i, out stage);
			int sourceAreaLevel = i;
			Stage stage2 = stage;
			foreach (Requirement requirement in stage2.Requirements)
			{
				requirement.Init(areaTemplate.Type, sourceAreaLevel);
			}
			foreach (GClass2427 gclass in stage2.Improvements)
			{
				array2 = gclass.Requirements;
				for (i = 0; i < array2.Length; i++)
				{
					array2[i].Init(areaTemplate.Type, sourceAreaLevel);
				}
			}
		}
		return areaTemplate;
	}

	// Token: 0x0600939E RID: 37790 RVA: 0x004B832C File Offset: 0x004B652C
	public object Serialize(AreaTemplate template)
	{
		this.Id = template.Id;
		this.Type = (int)template.Type;
		this.NeedsFuel = template.NeedsFuel;
		this.CraftGivesExp = template.CraftGivesExp;
		this.Stages = template.Stages;
		this.Enabled = template.Enabled;
		this.DisplayLevel = template.DisplayLevel;
		this.TakeFromSlotLocked = template.TakeFromSlotLocked;
		this.Requirements = template.Requirements.Data.ToArray();
		this.ParentAreaId = template.ParentAreaId;
		return this;
	}

	// Token: 0x04007B4D RID: 31565
	[JsonProperty("_id")]
	public string Id;

	// Token: 0x04007B4E RID: 31566
	[JsonProperty("type")]
	public int Type;

	// Token: 0x04007B4F RID: 31567
	[JsonProperty("needsFuel")]
	public bool NeedsFuel;

	// Token: 0x04007B50 RID: 31568
	[JsonProperty("craftGivesExp")]
	public bool CraftGivesExp;

	// Token: 0x04007B51 RID: 31569
	[JsonProperty("takeFromSlotLocked")]
	public bool TakeFromSlotLocked;

	// Token: 0x04007B52 RID: 31570
	[JsonProperty("requirements")]
	public Requirement[] Requirements;

	// Token: 0x04007B53 RID: 31571
	[JsonProperty("stages")]
	public Dictionary<int, Stage> Stages = new Dictionary<int, Stage>();

	// Token: 0x04007B54 RID: 31572
	[JsonProperty("enabled")]
	public bool Enabled;

	// Token: 0x04007B55 RID: 31573
	[JsonProperty("displayLevel")]
	public bool DisplayLevel;

	// Token: 0x04007B56 RID: 31574
	[JsonProperty("parentArea")]
	public string ParentAreaId;
}
