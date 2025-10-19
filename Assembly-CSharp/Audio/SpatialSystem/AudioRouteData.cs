using System;
using System.IO;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A8B RID: 2699
	[Serializable]
	public struct AudioRouteData : IBinarySerializable
	{
		// Token: 0x060056B9 RID: 22201 RVA: 0x001B21D8 File Offset: 0x001B03D8
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.PortalDataLength);
			writer.Write(this.HeuristicCost);
			writer.Write(this.StartIndex);
			writer.Write(this.NodeStartIndex);
		}

		// Token: 0x060056BA RID: 22202 RVA: 0x001B220A File Offset: 0x001B040A
		public void Read(BinaryReader reader)
		{
			this.PortalDataLength = reader.ReadInt16();
			this.HeuristicCost = reader.ReadSingle();
			this.StartIndex = reader.ReadUInt16();
			this.NodeStartIndex = reader.ReadUInt16();
		}

		// Token: 0x04004C4E RID: 19534
		public short PortalDataLength;

		// Token: 0x04004C4F RID: 19535
		public float HeuristicCost;

		// Token: 0x04004C50 RID: 19536
		public ushort StartIndex;

		// Token: 0x04004C51 RID: 19537
		public ushort NodeStartIndex;
	}
}
