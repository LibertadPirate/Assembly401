using System;
using System.Collections.Generic;

// Token: 0x02000BAE RID: 2990
public interface GInterface114
{
	// Token: 0x17000D5C RID: 3420
	// (get) Token: 0x06005D54 RID: 23892
	int NumCells { get; }

	// Token: 0x17000D5D RID: 3421
	// (get) Token: 0x06005D55 RID: 23893
	List<ushort>[] RawCells { get; }

	// Token: 0x17000D5E RID: 3422
	// (get) Token: 0x06005D56 RID: 23894
	List<int>[] RawPixels { get; }

	// Token: 0x06005D57 RID: 23895
	void Dispose();

	// Token: 0x06005D58 RID: 23896
	void DisposeAt(int cellIndex);

	// Token: 0x06005D59 RID: 23897
	List<ushort> GetCellData(int index);

	// Token: 0x06005D5A RID: 23898
	List<int> GetPixelData(int index);

	// Token: 0x06005D5B RID: 23899
	GStruct109 GetSample(int cellIndex);

	// Token: 0x06005D5C RID: 23900
	void Remap(GDelegate38 remapDelegate);
}
