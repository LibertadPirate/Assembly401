using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C20 RID: 3104
	[CreateAssetMenu(fileName = "New grid data", menuName = "Perfect Culling/Adaptive grid data", order = 1)]
	[PreferBinarySerialization]
	[Serializable]
	public class PerfectCullingAdaptiveGridData : ScriptableObject
	{
		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06005FCB RID: 24523 RVA: 0x001B7FC3 File Offset: 0x001B61C3
		public int NumCells
		{
			get
			{
				return this.CellData.Count;
			}
		}

		// Token: 0x06005FCC RID: 24524 RVA: 0x003FE274 File Offset: 0x003FC474
		public void ReadFromFile(string filePath, CancellationToken token, IProgress<float> progress = null)
		{
			using (FileStream fileStream = File.OpenRead(filePath))
			{
				using (BinaryReader binaryReader = new BinaryReader(fileStream))
				{
					int num = binaryReader.ReadInt32();
					this.GroupMapping = new List<GuidReference>();
					for (int i = 0; i < num; i++)
					{
						int count = binaryReader.ReadInt32();
						byte[] guidBytes = binaryReader.ReadBytes(count);
						this.GroupMapping.Add(new GuidReference(guidBytes));
					}
					int num2 = binaryReader.ReadInt32();
					this.CellData = new List<CullingCellData>();
					for (int j = 0; j < num2; j++)
					{
						CullingCellData cullingCellData = new CullingCellData();
						cullingCellData.Read(binaryReader);
						this.CellData.Add(cullingCellData);
						if (j % 10000 == 0 && progress != null)
						{
							progress.Report((float)j / (float)num2);
						}
						if (token.IsCancellationRequested)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x06005FCD RID: 24525 RVA: 0x003FE36C File Offset: 0x003FC56C
		public int GetGroupIndex(GuidReference groupGuid)
		{
			for (int i = 0; i < this.GroupMapping.Count; i++)
			{
				if (this.GroupMapping[i] == groupGuid)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0400545F RID: 21599
		[SerializeField]
		public List<CullingCellData> CellData;

		// Token: 0x04005460 RID: 21600
		[SerializeField]
		public List<GuidReference> GroupMapping;

		// Token: 0x04005461 RID: 21601
		public const int INVALID_GROUP_INDEX = -1;
	}
}
