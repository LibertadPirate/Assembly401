using System;
using System.Collections.Generic;

// Token: 0x02001683 RID: 5763
public abstract class GClass2729 : GInterface308
{
	// Token: 0x17001D08 RID: 7432
	// (get) Token: 0x0600B6B5 RID: 46773 RVA: 0x001F04BE File Offset: 0x001EE6BE
	public Dictionary<EInteraction, GClass2738> EncapsulatedStates
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x0600B6B6 RID: 46774 RVA: 0x001F04C6 File Offset: 0x001EE6C6
	public GClass2729()
	{
		this.InitializeStates();
	}

	// Token: 0x0600B6B7 RID: 46775
	public abstract GStruct327 HandleInteraction(EInteraction interaction);

	// Token: 0x0600B6B8 RID: 46776
	public abstract void InitializeStates();

	// Token: 0x0600B6B9 RID: 46777 RVA: 0x001F04D4 File Offset: 0x001EE6D4
	public bool HasInteraction(EInteraction interaction)
	{
		return this.Dictionary_0.ContainsKey(interaction);
	}

	// Token: 0x040092B1 RID: 37553
	[NonSerialized]
	public Dictionary<EInteraction, GClass2738> Dictionary_0;
}
