using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020005A8 RID: 1448
public class GClass702
{
	// Token: 0x06002F7A RID: 12154 RVA: 0x00330368 File Offset: 0x0032E568
	public GClass702()
	{
		ISyncAble[] source = LocationScene.GetAllObjects<ISyncAble>(true).ToArray<ISyncAble>();
		foreach (IGrouping<ulong, ISyncAble> source2 in source.GroupBy(new Func<ISyncAble, ulong>(GClass702.Class357.class357_0.method_0)))
		{
			if (source2.Count<ISyncAble>() > 1)
			{
				Debug.LogError("[Ask technical art department support to resolve id conflicts] " + string.Join("\n", source2.Select(new Func<ISyncAble, string>(GClass702.Class357.class357_0.method_1))));
			}
		}
		this.Dictionary_0 = source.ToDictionary(new Func<ISyncAble, ulong>(GClass702.Class357.class357_0.method_2), new Func<ISyncAble, ISyncAble>(GClass702.Class357.class357_0.method_3));
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x00330474 File Offset: 0x0032E674
	public void Serialize(GInterface131 writerStream)
	{
		writerStream.Write(this.Dictionary_0.Count);
		foreach (KeyValuePair<ulong, ISyncAble> keyValuePair in this.Dictionary_0)
		{
			ulong num;
			ISyncAble syncAble;
			keyValuePair.Deconstruct(out num, out syncAble);
			ulong value = num;
			ISyncAble syncAble2 = syncAble;
			writerStream.Write(value);
			syncAble2.Serialize(writerStream);
		}
	}

	// Token: 0x06002F7C RID: 12156 RVA: 0x003304F0 File Offset: 0x0032E6F0
	public void Deserialize(IDataReader readerStream)
	{
		int num = readerStream.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			ulong key = readerStream.ReadUInt64();
			this.Dictionary_0[key].Deserialize(readerStream);
		}
	}

	// Token: 0x04002547 RID: 9543
	[NonSerialized]
	public Dictionary<ulong, ISyncAble> Dictionary_0;

	// Token: 0x0200238F RID: 9103
	[CompilerGenerated]
	[Serializable]
	public class Class357
	{
		// Token: 0x06011133 RID: 69939 RVA: 0x0023180D File Offset: 0x0022FA0D
		public ulong method_0(ISyncAble so)
		{
			return so.GetSceneId();
		}

		// Token: 0x06011134 RID: 69940 RVA: 0x00231815 File Offset: 0x0022FA15
		public string method_1(ISyncAble gr)
		{
			return string.Format("{0} - {1}", gr.transform.GetFullPath(false), gr.GetSceneId());
		}

		// Token: 0x06011135 RID: 69941 RVA: 0x00231838 File Offset: 0x0022FA38
		public ulong method_2(ISyncAble target)
		{
			return target.GetSceneId();
		}

		// Token: 0x06011136 RID: 69942 RVA: 0x00231840 File Offset: 0x0022FA40
		public ISyncAble method_3(ISyncAble target)
		{
			return target;
		}

		// Token: 0x0400D483 RID: 54403
		public static readonly GClass702.Class357 class357_0 = new GClass702.Class357();

		// Token: 0x0400D484 RID: 54404
		public static Func<ISyncAble, ulong> func_0;

		// Token: 0x0400D485 RID: 54405
		public static Func<ISyncAble, string> func_1;

		// Token: 0x0400D486 RID: 54406
		public static Func<ISyncAble, ulong> func_2;

		// Token: 0x0400D487 RID: 54407
		public static Func<ISyncAble, ISyncAble> func_3;
	}
}
