using System;
using UnityEngine;

// Token: 0x02000D25 RID: 3365
public abstract class GClass1376
{
	// Token: 0x060068B4 RID: 26804 RVA: 0x004289D0 File Offset: 0x00426BD0
	public static void Serialize(this ISerializer stream, ref Vector2 value, GClass1375 settings)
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
