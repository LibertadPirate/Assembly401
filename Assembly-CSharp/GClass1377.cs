using System;
using UnityEngine;

// Token: 0x02000D26 RID: 3366
public abstract class GClass1377
{
	// Token: 0x060068B5 RID: 26805 RVA: 0x00428A04 File Offset: 0x00426C04
	public static void Serialize(this ISerializer stream, ref Vector3 value, GClass1378 settings)
	{
		IDataReader dataReader = stream as IDataReader;
		if (dataReader != null)
		{
			settings.Read(dataReader, out value);
			return;
		}
		settings.Write((GInterface131)stream, value);
	}
}
