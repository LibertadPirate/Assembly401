using System;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x02000D34 RID: 3380
public class FlatItemsDataClass
{
	// Token: 0x17000EC4 RID: 3780
	// (get) Token: 0x060068C7 RID: 26823 RVA: 0x00428B98 File Offset: 0x00426D98
	// (set) Token: 0x060068C8 RID: 26824 RVA: 0x00428BC4 File Offset: 0x00426DC4
	[UsedImplicitly]
	[JsonProperty("parentId", NullValueHandling = NullValueHandling.Ignore)]
	public string String_0
	{
		get
		{
			MongoID? mongoID = this.parentId;
			if (mongoID == null)
			{
				return null;
			}
			return mongoID.GetValueOrDefault();
		}
		set
		{
			this.parentId = ((value == "hideout") ? (this.parentId = null) : (this.parentId = new MongoID?(new MongoID(value))));
		}
	}

	// Token: 0x060068C9 RID: 26825 RVA: 0x00428C0C File Offset: 0x00426E0C
	public FlatItemsDataClass Clone(MongoID id, MongoID parent, string slot)
	{
		return new FlatItemsDataClass
		{
			_id = id,
			_tpl = this._tpl,
			parentId = new MongoID?(parent),
			slotId = slot,
			location = this.location,
			upd = this.upd
		};
	}

	// Token: 0x04005BE2 RID: 23522
	public MongoID _id;

	// Token: 0x04005BE3 RID: 23523
	public MongoID _tpl;

	// Token: 0x04005BE4 RID: 23524
	[JsonIgnore]
	public MongoID? parentId;

	// Token: 0x04005BE5 RID: 23525
	[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
	public string slotId;

	// Token: 0x04005BE6 RID: 23526
	[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
	public GClass846 location;

	// Token: 0x04005BE7 RID: 23527
	[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
	public GClass846 upd;
}
