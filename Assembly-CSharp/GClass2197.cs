using System;
using System.Collections.Generic;
using EFT;

// Token: 0x0200118E RID: 4494
public class GClass2197 : Dictionary<EBodyModelPart, MongoID>
{
	// Token: 0x06008DAD RID: 36269 RVA: 0x001D7046 File Offset: 0x001D5246
	public GClass2197()
	{
	}

	// Token: 0x06008DAE RID: 36270 RVA: 0x001D704E File Offset: 0x001D524E
	public GClass2197(Dictionary<EBodyModelPart, MongoID> original) : base(original)
	{
	}

	// Token: 0x06008DAF RID: 36271 RVA: 0x004A2F10 File Offset: 0x004A1110
	public GClass2197 GetPartsWithVisual()
	{
		GClass2197 gclass = new GClass2197();
		foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in this)
		{
			if (keyValuePair.Key != EBodyModelPart.DogTag && keyValuePair.Key != EBodyModelPart.Voice)
			{
				gclass.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}
		return gclass;
	}
}
