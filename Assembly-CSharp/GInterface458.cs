using System;
using System.Collections.Generic;

// Token: 0x02001C00 RID: 7168
public interface GInterface458
{
	// Token: 0x0600D967 RID: 55655
	IEnumerable<string> GetTriggers();

	// Token: 0x17002556 RID: 9558
	// (get) Token: 0x0600D968 RID: 55656
	bool IsClientAuthority { get; }

	// Token: 0x0600D969 RID: 55657
	bool TryRename(string oldTriggerId, string newTriggerId);
}
