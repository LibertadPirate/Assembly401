using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001BF9 RID: 7161
public interface GInterface457
{
	// Token: 0x1700254D RID: 9549
	// (get) Token: 0x0600D93F RID: 55615
	IEnumerable<string> InputTriggerIds { get; }

	// Token: 0x1700254E RID: 9550
	// (get) Token: 0x0600D940 RID: 55616
	IEnumerable<string> OutputTriggerIds { get; }

	// Token: 0x0600D941 RID: 55617
	bool TryRenameId(string oldId, string newId);

	// Token: 0x1700254F RID: 9551
	// (get) Token: 0x0600D942 RID: 55618
	bool IsClientAuthority { get; }

	// Token: 0x17002550 RID: 9552
	// (get) Token: 0x0600D943 RID: 55619
	GameObject GameObject { get; }
}
