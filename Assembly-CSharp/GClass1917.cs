using System;
using System.Collections.Generic;
using EFT;

// Token: 0x0200103D RID: 4157
[GAttribute29]
public class GClass1917
{
	// Token: 0x04006C67 RID: 27751
	public byte Malfunction;

	// Token: 0x04006C68 RID: 27752
	public float LastShotOverheat;

	// Token: 0x04006C69 RID: 27753
	public float LastShotTime;

	// Token: 0x04006C6A RID: 27754
	public bool SlideOnOverheatReached;

	// Token: 0x04006C6B RID: 27755
	public List<MongoID> PlayersWhoKnowAboutMalfunction;

	// Token: 0x04006C6C RID: 27756
	public List<MongoID> PlayersWhoKnowMalfType;

	// Token: 0x04006C6D RID: 27757
	public Dictionary<MongoID, byte> PlayersReducedMalfChances;

	// Token: 0x04006C6E RID: 27758
	public MongoID? AmmoToFireTemplateId;

	// Token: 0x04006C6F RID: 27759
	public MongoID? AmmoWillBeLoadedToChamberTemplateId;

	// Token: 0x04006C70 RID: 27760
	public MongoID? AmmoMalfunctionedTemplateId;
}
