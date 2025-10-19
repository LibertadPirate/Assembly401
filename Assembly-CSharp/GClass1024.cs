using System;
using System.Collections;
using System.Collections.Generic;
using MultiFlare;

// Token: 0x020009A8 RID: 2472
public class GClass1024 : IEnumerable<GClass1027>, IEnumerable
{
	// Token: 0x17000BCF RID: 3023
	public GClass1027 this[FlareType flareType]
	{
		get
		{
			return this.Dictionary_0[flareType];
		}
	}

	// Token: 0x17000BD0 RID: 3024
	// (get) Token: 0x0600510C RID: 20748 RVA: 0x001AE01E File Offset: 0x001AC21E
	public IReadOnlyList<GClass1027> DefaultBatches
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17000BD1 RID: 3025
	// (get) Token: 0x0600510D RID: 20749 RVA: 0x001AE026 File Offset: 0x001AC226
	public IReadOnlyList<GClass1027> InstantBatches
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x0600510E RID: 20750 RVA: 0x001AE02E File Offset: 0x001AC22E
	public void Register(FlareType flareType, GClass1027 batch)
	{
		this.Dictionary_0[flareType] = batch;
		if (batch.IsInstant)
		{
			this.List_1.Add(batch);
			return;
		}
		this.List_0.Add(batch);
	}

	// Token: 0x0600510F RID: 20751 RVA: 0x001AE05E File Offset: 0x001AC25E
	public IEnumerator<GClass1027> GetEnumerator()
	{
		GClass1024.Class715 @class = new GClass1024.Class715(0);
		@class.gclass1024_0 = this;
		return @class;
	}

	// Token: 0x06005110 RID: 20752 RVA: 0x001AE06D File Offset: 0x001AC26D
	public void Clear()
	{
		this.Dictionary_0.Clear();
		this.List_1.Clear();
		this.List_0.Clear();
	}

	// Token: 0x06005111 RID: 20753 RVA: 0x001AE090 File Offset: 0x001AC290
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x040047AD RID: 18349
	[NonSerialized]
	public Dictionary<FlareType, GClass1027> Dictionary_0 = new Dictionary<FlareType, GClass1027>();

	// Token: 0x040047AE RID: 18350
	[NonSerialized]
	public List<GClass1027> List_0 = new List<GClass1027>();

	// Token: 0x040047AF RID: 18351
	[NonSerialized]
	public List<GClass1027> List_1 = new List<GClass1027>();
}
