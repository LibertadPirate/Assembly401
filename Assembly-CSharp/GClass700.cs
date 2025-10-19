using System;
using System.Text;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x020005A1 RID: 1441
public class GClass700
{
	// Token: 0x06002F57 RID: 12119 RVA: 0x001960A4 File Offset: 0x001942A4
	public GClass700(ISpawnPoint rnd, float sqrDist)
	{
		this.String_0 = rnd.Id;
		this.String_1 = rnd.Name;
		this.Vector3_0 = rnd.Position;
		this.Float_0 = sqrDist;
	}

	// Token: 0x06002F58 RID: 12120 RVA: 0x0032FBC8 File Offset: 0x0032DDC8
	public StringBuilder DebugInfo()
	{
		StringBuilder stringBuilder = new StringBuilder("_id:" + this.String_0);
		stringBuilder.Append("_name:" + this.String_1 + " ");
		stringBuilder.Append(string.Format("_pos:{0} ", this.Vector3_0));
		stringBuilder.Append(string.Format("_sqrDist:{0} ", this.Float_0));
		return stringBuilder;
	}

	// Token: 0x04002533 RID: 9523
	[NonSerialized]
	public string String_0;

	// Token: 0x04002534 RID: 9524
	[NonSerialized]
	public string String_1;

	// Token: 0x04002535 RID: 9525
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04002536 RID: 9526
	[NonSerialized]
	public float Float_0;
}
