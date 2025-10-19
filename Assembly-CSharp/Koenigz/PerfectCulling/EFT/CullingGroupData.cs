using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C18 RID: 3096
	[PreferBinarySerialization]
	[Serializable]
	public class CullingGroupData : IBinarySerializable
	{
		// Token: 0x06005F91 RID: 24465 RVA: 0x001B7CDD File Offset: 0x001B5EDD
		public void Read(BinaryReader reader)
		{
			this.RuntimeCullingGroupIdx = reader.ReadUInt16();
			this.Indices = reader.ReadUInt16Array();
		}

		// Token: 0x06005F92 RID: 24466 RVA: 0x001B7CF7 File Offset: 0x001B5EF7
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.RuntimeCullingGroupIdx);
			writer.Write(this.Indices);
		}

		// Token: 0x04005444 RID: 21572
		public ushort[] Indices;

		// Token: 0x04005445 RID: 21573
		public ushort RuntimeCullingGroupIdx;

		// Token: 0x04005446 RID: 21574
		public HashSet<ushort> BuildTimeIndices;
	}
}
