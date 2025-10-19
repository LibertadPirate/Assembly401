using System;
using System.Collections.Generic;

// Token: 0x020004DA RID: 1242
public class GClass633
{
	// Token: 0x0600296D RID: 10605 RVA: 0x0031C72C File Offset: 0x0031A92C
	public void BoneHit(string bone, EBodyPart bodyType)
	{
		if (this.bonesHits.ContainsKey(bone))
		{
			Dictionary<string, int> dictionary = this.bonesHits;
			int num = dictionary[bone];
			dictionary[bone] = num + 1;
		}
		else
		{
			this.bonesHits.Add(bone, 1);
		}
		string text = bodyType.ToString();
		if (this.partsHits.ContainsKey(text))
		{
			Dictionary<string, int> dictionary2 = this.partsHits;
			string key = text;
			int num = dictionary2[key];
			dictionary2[key] = num + 1;
			return;
		}
		this.partsHits.Add(text, 1);
	}

	// Token: 0x040020ED RID: 8429
	public float distance;

	// Token: 0x040020EE RID: 8430
	public int shoots;

	// Token: 0x040020EF RID: 8431
	public int hits;

	// Token: 0x040020F0 RID: 8432
	public float damage;

	// Token: 0x040020F1 RID: 8433
	public float armorDamage;

	// Token: 0x040020F2 RID: 8434
	public Dictionary<string, int> bonesHits = new Dictionary<string, int>();

	// Token: 0x040020F3 RID: 8435
	public Dictionary<string, int> partsHits = new Dictionary<string, int>();
}
