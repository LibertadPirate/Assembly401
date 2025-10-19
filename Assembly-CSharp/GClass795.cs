using System;
using System.IO;
using JBooth.MicroSplat;
using UnityEngine;

// Token: 0x02000676 RID: 1654
public class GClass795
{
	// Token: 0x06003718 RID: 14104 RVA: 0x00348004 File Offset: 0x00346204
	public int GetTextureMix(Vector3 worldPos, Vector3 terrainWorldPosition)
	{
		int num = (int)((worldPos.x - terrainWorldPosition.x) / this.size.x * (float)this.alphamapWidth);
		int num2 = (int)((worldPos.z - terrainWorldPosition.z) / this.size.z * (float)this.alphamapHeight);
		if (num < 0 || num >= this.alphamapWidth || num2 < 0 || num2 >= this.alphamapHeight)
		{
			throw new IndexOutOfRangeException(string.Format("Try to access invalid indexes ({0}, {1}, when array size is ({2}, {3}))", new object[]
			{
				num,
				num2,
				this.alphamapWidth,
				this.alphamapHeight
			}));
		}
		return (int)this.data[num, num2];
	}

	// Token: 0x06003719 RID: 14105 RVA: 0x003480C4 File Offset: 0x003462C4
	public static GClass795 LoadFromAsset(TextAsset asset)
	{
		BinaryReader reader = new BinaryReader(new MemoryStream(asset.bytes));
		GClass795 gclass = new GClass795();
		gclass.Deserialize(reader);
		return gclass;
	}

	// Token: 0x0600371A RID: 14106 RVA: 0x003480F0 File Offset: 0x003462F0
	public static void CreateTextureMixDataAsset(string path, MicroSplatTerrain terrain)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter writer = new BinaryWriter(memoryStream);
		GClass795.smethod_0(terrain).Serialize(writer);
		using (FileStream fileStream = File.Open(path, FileMode.Create))
		{
			memoryStream.WriteTo(fileStream);
			fileStream.Flush();
		}
	}

	// Token: 0x0600371B RID: 14107 RVA: 0x00348148 File Offset: 0x00346348
	public static GClass795 smethod_0(MicroSplatTerrain terrain)
	{
		TerrainData terrainData = terrain.terrain.terrainData;
		int num = terrainData.alphamapWidth;
		int num2 = terrainData.alphamapHeight;
		byte[,] array = new byte[num, num2];
		float[] array2 = new float[10];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				float[,,] alphamaps = terrainData.GetAlphamaps(i, j, 1, 1);
				int num3 = alphamaps.GetUpperBound(2) + 1;
				if (num3 > array2.Length)
				{
					array2 = new float[num3];
				}
				for (int k = 0; k < num3; k++)
				{
					array2[k] = alphamaps[0, 0, k];
				}
				float num4 = 0f;
				int num5 = 0;
				for (int l = 0; l < num3; l++)
				{
					if (array2[l] > num4)
					{
						num5 = l;
						num4 = array2[l];
					}
				}
				array[i, j] = (byte)num5;
			}
		}
		return new GClass795
		{
			data = array,
			size = terrainData.size,
			alphamapWidth = terrainData.alphamapWidth,
			alphamapHeight = terrainData.alphamapHeight
		};
	}

	// Token: 0x0600371C RID: 14108 RVA: 0x00348264 File Offset: 0x00346464
	public static int smethod_1(Vector3 worldPos, TerrainData terrainData, Vector3 terrainWorldPosition, ref float[] result)
	{
		int x = (int)((worldPos.x - terrainWorldPosition.x) / terrainData.size.x * (float)terrainData.alphamapWidth);
		int y = (int)((worldPos.z - terrainWorldPosition.z) / terrainData.size.z * (float)terrainData.alphamapHeight);
		float[,,] alphamaps = terrainData.GetAlphamaps(x, y, 1, 1);
		int num = alphamaps.GetUpperBound(2) + 1;
		if (num > result.Length)
		{
			Debug.LogError("Array for detecting texture layer is too small");
			Array.Resize<float>(ref result, num);
		}
		for (int i = 0; i < num; i++)
		{
			result[i] = alphamaps[0, 0, i];
		}
		return num;
	}

	// Token: 0x0600371D RID: 14109 RVA: 0x00348304 File Offset: 0x00346504
	public static int GetMainTexture(Vector3 worldPos, TerrainData terrainData, Vector3 terrainWorldPosition)
	{
		int num = GClass795.smethod_1(worldPos, terrainData, terrainWorldPosition, ref GClass795.Float_0);
		float num2 = 0f;
		int result = 0;
		for (int i = 0; i < num; i++)
		{
			if (GClass795.Float_0[i] > num2)
			{
				result = i;
				num2 = GClass795.Float_0[i];
			}
		}
		return result;
	}

	// Token: 0x0600371E RID: 14110 RVA: 0x00348348 File Offset: 0x00346548
	public void Serialize(BinaryWriter writer)
	{
		writer.Write(this.alphamapWidth);
		writer.Write(this.alphamapHeight);
		writer.Write(this.size.x);
		writer.Write(this.size.y);
		writer.Write(this.size.z);
		for (int i = 0; i < this.alphamapWidth; i++)
		{
			for (int j = 0; j < this.alphamapHeight; j++)
			{
				writer.Write(this.data[i, j]);
			}
		}
	}

	// Token: 0x0600371F RID: 14111 RVA: 0x003483D8 File Offset: 0x003465D8
	public void Deserialize(BinaryReader reader)
	{
		this.alphamapWidth = reader.ReadInt32();
		this.alphamapHeight = reader.ReadInt32();
		float x = reader.ReadSingle();
		float y = reader.ReadSingle();
		float z = reader.ReadSingle();
		this.size = new Vector3(x, y, z);
		this.data = new byte[this.alphamapWidth, this.alphamapHeight];
		for (int i = 0; i < this.alphamapWidth; i++)
		{
			for (int j = 0; j < this.alphamapHeight; j++)
			{
				this.data[i, j] = reader.ReadByte();
			}
		}
	}

	// Token: 0x04002BC9 RID: 11209
	public byte[,] data;

	// Token: 0x04002BCA RID: 11210
	public Vector3 size;

	// Token: 0x04002BCB RID: 11211
	public int alphamapWidth;

	// Token: 0x04002BCC RID: 11212
	public int alphamapHeight;

	// Token: 0x04002BCD RID: 11213
	[NonSerialized]
	public static float[] Float_0 = new float[20];
}
