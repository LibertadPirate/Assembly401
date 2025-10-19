using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C17 RID: 3095
	[Serializable]
	public class CullingCellData : ISpatialItem, IBinarySerializable
	{
		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06005F8C RID: 24460 RVA: 0x001B7CB9 File Offset: 0x001B5EB9
		public Bounds SpatialItemBounds
		{
			get
			{
				return this.CellBounds.AABB;
			}
		}

		// Token: 0x06005F8D RID: 24461 RVA: 0x001B7CC6 File Offset: 0x001B5EC6
		public Vector3 ClosestPointOriented(Vector3 p, out bool isPointInside)
		{
			return this.CellBounds.ClosestPointOriented(p, out isPointInside);
		}

		// Token: 0x06005F8E RID: 24462 RVA: 0x003FD804 File Offset: 0x003FBA04
		public void Read(BinaryReader reader)
		{
			this.CellBounds.Read(reader);
			this.CullingData = new List<CullingGroupData>();
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				CullingGroupData cullingGroupData = new CullingGroupData();
				cullingGroupData.Read(reader);
				this.CullingData.Add(cullingGroupData);
			}
		}

		// Token: 0x06005F8F RID: 24463 RVA: 0x003FD854 File Offset: 0x003FBA54
		public void Write(BinaryWriter writer)
		{
			this.CellBounds.Write(writer);
			int num = (this.CullingData == null) ? 0 : this.CullingData.Count;
			writer.Write(num);
			for (int i = 0; i < num; i++)
			{
				this.CullingData[i].Write(writer);
			}
		}

		// Token: 0x0400543D RID: 21565
		public OrientedBounds CellBounds;

		// Token: 0x0400543E RID: 21566
		public List<CullingGroupData> CullingData;

		// Token: 0x0400543F RID: 21567
		public List<Vector3> IndividualSampleProbes;

		// Token: 0x04005440 RID: 21568
		public bool UserModified;

		// Token: 0x04005441 RID: 21569
		public bool Ignored;

		// Token: 0x04005442 RID: 21570
		public List<int> Connections;

		// Token: 0x04005443 RID: 21571
		[NonSerialized]
		public int RuntimeCellId;
	}
}
