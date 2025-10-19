using System;
using System.Collections.Generic;
using System.IO;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x02000C14 RID: 3092
public abstract class GClass1248
{
	// Token: 0x06005F88 RID: 24456 RVA: 0x001B7CA6 File Offset: 0x001B5EA6
	public static bool smethod_0(PerfectCullingVolumeBakeData volumeBakeData)
	{
		return true;
	}

	// Token: 0x06005F89 RID: 24457 RVA: 0x003FD6E4 File Offset: 0x003FB8E4
	public static List<VisibilitySetIndex> WriteBakeData(PerfectCullingVolumeBakeData volumeBakeData, string outputFile)
	{
		if (!GClass1248.smethod_0(volumeBakeData))
		{
			return null;
		}
		List<VisibilitySetIndex> list = new List<VisibilitySetIndex>();
		List<VisibilitySetIndex> result;
		try
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Create(outputFile)))
			{
				binaryWriter.Write(volumeBakeData.data.Length);
				foreach (PerfectCullingVolumeBakeData.VisibilitySet visibilitySet in volumeBakeData.data)
				{
					VisibilitySetIndex visibilitySetIndex;
					visibilitySetIndex.numDeltaValues = visibilitySet.numDeltaValues;
					visibilitySetIndex.offset = (int)binaryWriter.BaseStream.Position;
					if (visibilitySet.compressed != null)
					{
						if (visibilitySet.compressed.Length > 65535)
						{
							throw new InvalidOperationException("Data doesnt fits into max buffer size. Reduce number of groups.");
						}
						visibilitySetIndex.dataLength = (ushort)visibilitySet.compressed.Length;
					}
					else
					{
						visibilitySetIndex.dataLength = 0;
					}
					list.Add(visibilitySetIndex);
					if (visibilitySetIndex.numDeltaValues > 0)
					{
						binaryWriter.Write(visibilitySet.compressed);
					}
				}
				binaryWriter.Close();
			}
			return list;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			result = null;
		}
		return result;
	}
}
