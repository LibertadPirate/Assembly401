using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020010F1 RID: 4337
public struct GStruct232
{
	// Token: 0x06008719 RID: 34585 RVA: 0x001D2099 File Offset: 0x001D0299
	public override string ToString()
	{
		return string.Format("HasData: {0}, Id: {1}, Fp: {2}", this.HasData, this.Id, (this.fp != null) ? this.fp.Length : 0);
	}

	// Token: 0x0600871A RID: 34586 RVA: 0x0048DF58 File Offset: 0x0048C158
	public static void Serialize(GStruct232 info, GInterface131 writer)
	{
		writer.Write(info.HasData);
		if (info.HasData)
		{
			writer.Write(info.Id);
			writer.Write((info.fp != null) ? info.fp.Length : 0);
			for (int i = 0; i < info.fp.Length; i++)
			{
				KeyValuePair<int, Vector3> keyValuePair = info.fp[i];
				writer.Write(keyValuePair.Key);
				writer.Write(keyValuePair.Value);
			}
		}
	}

	// Token: 0x0600871B RID: 34587 RVA: 0x0048DFD8 File Offset: 0x0048C1D8
	public static GStruct232 Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			int id = reader.ReadInt32();
			int num = reader.ReadInt32();
			KeyValuePair<int, Vector3>[] array = new KeyValuePair<int, Vector3>[num];
			for (int i = 0; i < num; i++)
			{
				int key = reader.ReadInt32();
				Vector3 value = reader.ReadVector3();
				array[i] = new KeyValuePair<int, Vector3>(key, value);
			}
			return new GStruct232
			{
				HasData = true,
				fp = array,
				Id = id
			};
		}
		return default(GStruct232);
	}

	// Token: 0x040070A3 RID: 28835
	public bool HasData;

	// Token: 0x040070A4 RID: 28836
	public int Id;

	// Token: 0x040070A5 RID: 28837
	public KeyValuePair<int, Vector3>[] fp;
}
