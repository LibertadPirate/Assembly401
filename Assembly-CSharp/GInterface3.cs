using System;

// Token: 0x02000130 RID: 304
public interface GInterface3 : IPositionPoint
{
	// Token: 0x0600082B RID: 2091
	bool IsSameMeaning(GInterface3 p1, float sDist, out GInterface3 worst);
}
