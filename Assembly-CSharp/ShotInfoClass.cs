using System;
using EFT;
using EFT.Ballistics;

// Token: 0x02001126 RID: 4390
public class ShotInfoClass
{
	// Token: 0x040071DF RID: 29151
	public bool Penetrated;

	// Token: 0x040071E0 RID: 29152
	public MongoID? HitArmorID;

	// Token: 0x040071E1 RID: 29153
	public EPointOfView PoV;

	// Token: 0x040071E2 RID: 29154
	public MaterialType Material;

	// Token: 0x040071E3 RID: 29155
	public bool Silent;
}
