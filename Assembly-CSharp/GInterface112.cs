using System;
using System.Collections.Generic;

// Token: 0x02000BAC RID: 2988
public interface GInterface112
{
	// Token: 0x17000D5B RID: 3419
	// (get) Token: 0x06005D4A RID: 23882
	int Count { get; }

	// Token: 0x06005D4B RID: 23883
	void Clear();

	// Token: 0x06005D4C RID: 23884
	bool ContainsIndex(ushort index);

	// Token: 0x06005D4D RID: 23885
	int GetNumPixels(ushort index);

	// Token: 0x06005D4E RID: 23886
	ushort[] ToIndexArray();

	// Token: 0x06005D4F RID: 23887
	List<KeyValuePair<ushort, int>> ToSamplesArray();

	// Token: 0x06005D50 RID: 23888
	void UnionWith(GStruct109 result);
}
