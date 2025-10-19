using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

// Token: 0x020011A2 RID: 4514
[GAttribute29]
public class GClass2219
{
	// Token: 0x06008E29 RID: 36393 RVA: 0x001D75E0 File Offset: 0x001D57E0
	public GClass2219()
	{
	}

	// Token: 0x06008E2A RID: 36394 RVA: 0x004A40F4 File Offset: 0x004A22F4
	public GClass2219(SessionCountersClass countersCollection)
	{
		foreach (KeyValuePair<SessionCountersClass.SessionCounterIdentifierValueClass, long> keyValuePair in countersCollection.Counters)
		{
			SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass;
			long num;
			keyValuePair.Deconstruct(out sessionCounterIdentifierValueClass, out num);
			GClass2263<string> gclass = sessionCounterIdentifierValueClass;
			long value = num;
			List<string> key = gclass.Set.ToList<string>();
			GClass2218 item = new GClass2218
			{
				Key = key,
				Value = value
			};
			this.Items.Add(item);
		}
	}

	// Token: 0x040075E0 RID: 30176
	[JsonProperty("Items", NullValueHandling = NullValueHandling.Ignore)]
	public List<GClass2218> Items = new List<GClass2218>();
}
