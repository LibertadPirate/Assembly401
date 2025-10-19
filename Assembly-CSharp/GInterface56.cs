using System;
using UnityEngine;

// Token: 0x02000951 RID: 2385
public interface GInterface56
{
	// Token: 0x06004D7E RID: 19838
	void ResetComponentsToDefaults();

	// Token: 0x06004D7F RID: 19839
	void SortComponentsToTurnOff();

	// Token: 0x06004D80 RID: 19840
	void EditorSetComponentsToTurnOff(Component[] components);

	// Token: 0x06004D81 RID: 19841
	T[] GetComponentsInChildren<T>(bool includeInactive);

	// Token: 0x06004D82 RID: 19842
	Component[] GetComponentsInChildren(Type t, bool includeInactive);
}
