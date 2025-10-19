using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BB4 RID: 2996
	public abstract class PerfectCullingBakeData : ScriptableObject
	{
		// Token: 0x06005D6D RID: 23917 RVA: 0x001B687C File Offset: 0x001B4A7C
		public virtual ushort[] GetRawData(int index)
		{
			return null;
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x001B687F File Offset: 0x001B4A7F
		public virtual void SetRawData(int index, GClass1210 indices)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005D6F RID: 23919 RVA: 0x001B6886 File Offset: 0x001B4A86
		public virtual void SetRawData(int index, ushort[] indices)
		{
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x001B6888 File Offset: 0x001B4A88
		public unsafe virtual void SetRawDataMT(int index, int* buffer, int count)
		{
		}

		// Token: 0x06005D71 RID: 23921 RVA: 0x001B688A File Offset: 0x001B4A8A
		public virtual void SampleAtIndex(int index, List<ushort> indices)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005D72 RID: 23922 RVA: 0x001B6891 File Offset: 0x001B4A91
		public virtual void PrepareForBake(PerfectCullingBakingBehaviour bakingBehaviour)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005D73 RID: 23923 RVA: 0x001B6898 File Offset: 0x001B4A98
		public virtual void CompleteBake()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005D74 RID: 23924 RVA: 0x001B689F File Offset: 0x001B4A9F
		public virtual void DrawInspectorGUI()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005D75 RID: 23925 RVA: 0x001B68A6 File Offset: 0x001B4AA6
		public PerfectCullingBakeData()
		{
		}

		// Token: 0x040052EA RID: 21226
		[SerializeField]
		public int bakeDataVersion = 1;

		// Token: 0x040052EB RID: 21227
		[SerializeField]
		public bool bakeCompleted;

		// Token: 0x040052EC RID: 21228
		[SerializeField]
		public int bakeHash;

		// Token: 0x040052ED RID: 21229
		[SerializeField]
		public string strBakeDate;

		// Token: 0x040052EE RID: 21230
		[SerializeField]
		public long bakeDurationMilliseconds;
	}
}
