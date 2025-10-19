using System;
using EFT;
using UnityEngine;

// Token: 0x020006B3 RID: 1715
public struct GStruct53 : ISerializer<Vector3?>
{
	// Token: 0x060038AE RID: 14510 RVA: 0x0034E8B0 File Offset: 0x0034CAB0
	public Vector3? Deserialize()
	{
		return new Vector3?(default(GStruct52).Deserialize());
	}

	// Token: 0x060038AF RID: 14511 RVA: 0x0034E8D4 File Offset: 0x0034CAD4
	public object Serialize(Vector3? t)
	{
		if (t == null)
		{
			return null;
		}
		return default(GStruct52).Serialize(t.Value);
	}
}
