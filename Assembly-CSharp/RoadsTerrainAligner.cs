using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007B2 RID: 1970
public class RoadsTerrainAligner : MonoBehaviour
{
	// Token: 0x060041C5 RID: 16837 RVA: 0x003736D0 File Offset: 0x003718D0
	public void method_0()
	{
		Mesh sharedMesh = base.GetComponent<MeshFilter>().sharedMesh;
		this.list_0.Clear();
		Vector3[] vertices = sharedMesh.vertices;
		int[] triangles = sharedMesh.triangles;
		for (int i = 0; i < triangles.Length; i += 3)
		{
			RoadsTerrainAligner.Class575 @class = new RoadsTerrainAligner.Class575();
			Vector3 vector = base.transform.TransformPoint(vertices[triangles[i]]);
			Vector3 vector2 = base.transform.TransformPoint(vertices[triangles[i + 1]]);
			Vector3 vector3 = base.transform.TransformPoint(vertices[triangles[i + 2]]);
			int layerMask = 1 << LayerMask.NameToLayer("Terrain");
			Vector3 b = Vector3.up * this._raycastOffset;
			RaycastHit raycastHit;
			RaycastHit raycastHit2;
			RaycastHit raycastHit3;
			if (Physics.Raycast(vector + b, Vector3.down, out raycastHit, this._raycastDistance, layerMask) && Physics.Raycast(vector2 + b, Vector3.down, out raycastHit2, this._raycastDistance, layerMask) && Physics.Raycast(vector3 + b, Vector3.down, out raycastHit3, this._raycastDistance, layerMask))
			{
				if (this.terrainData_0 == null)
				{
					this.terrain_0 = raycastHit.collider.gameObject.GetComponent<Terrain>();
					if (this.terrain_0 != null)
					{
						this.terrainData_0 = this.terrain_0.terrainData;
					}
				}
				if (!(this.terrainData_0 == null) && !(this.terrain_0 == null))
				{
					@class.HitWorldPoints = new Vector3[]
					{
						new Vector3(raycastHit.point.x, vector.y - this._offsetFromMesh, raycastHit.point.z),
						new Vector3(raycastHit2.point.x, vector2.y - this._offsetFromMesh, raycastHit2.point.z),
						new Vector3(raycastHit3.point.x, vector3.y - this._offsetFromMesh, raycastHit3.point.z)
					};
					Color color = (i == 0) ? Color.red : Color.green;
					Vector3 b2 = new Vector3(0f, (float)i * 0f);
					Debug.DrawRay(@class.HitWorldPoints[0] + b2, Vector3.up * 2f, color, 10f);
					Debug.DrawRay(@class.HitWorldPoints[1] + b2, Vector3.up * 2f, color, 10f);
					Debug.DrawRay(@class.HitWorldPoints[2] + b2, Vector3.up * 2f, color, 10f);
					@class.ConvertToHeightmap(this.terrain_0.transform.position, this.terrainData_0.size, this.terrainData_0.heightmapResolution);
					this.list_0.Add(@class);
				}
			}
		}
		if (!(this.terrainData_0 == null) && !(this.terrain_0 == null))
		{
			this.method_1(this.list_0, this.terrainData_0, this.terrain_0);
			this.terrain_0.ApplyDelayedHeightmapModification();
			this.method_4();
			return;
		}
	}

	// Token: 0x060041C6 RID: 16838 RVA: 0x00373A20 File Offset: 0x00371C20
	public void method_1(List<RoadsTerrainAligner.Class575> triangles, TerrainData terrainData, Terrain terrain)
	{
		foreach (RoadsTerrainAligner.Class575 triangle in triangles)
		{
			this.method_2(triangle, terrainData, terrain);
		}
	}

	// Token: 0x060041C7 RID: 16839 RVA: 0x00373A74 File Offset: 0x00371C74
	public void method_2(RoadsTerrainAligner.Class575 triangle, TerrainData terrainData, Terrain terrain)
	{
		Vector3 vector = triangle.HeightmapPointsVariants[0][0];
		Vector3 vector2 = triangle.HeightmapPointsVariants[0][1];
		Vector3 vector3 = triangle.HeightmapPointsVariants[0][2];
		RoadsTerrainAligner.smethod_0(terrainData, vector, vector2, vector3);
		for (int i = 0; i < triangle.HeightmapPointsVariants.Count; i++)
		{
			vector = triangle.HeightmapPointsVariants[i][0];
			vector2 = triangle.HeightmapPointsVariants[i][1];
			vector3 = triangle.HeightmapPointsVariants[i][2];
			int xBase = (int)vector.x;
			int yBase = (int)vector.z;
			float[,] array = new float[1, 2];
			array[0, 0] = vector.y;
			array[0, 1] = vector.y;
			terrainData.SetHeightsDelayLOD(xBase, yBase, array);
			int xBase2 = (int)vector2.x;
			int yBase2 = (int)vector2.z;
			float[,] array2 = new float[1, 2];
			array2[0, 0] = vector2.y;
			array2[0, 1] = vector2.y;
			terrainData.SetHeightsDelayLOD(xBase2, yBase2, array2);
			int xBase3 = (int)vector3.x;
			int yBase3 = (int)vector3.z;
			float[,] array3 = new float[1, 2];
			array3[0, 0] = vector3.y;
			array3[0, 1] = vector3.y;
			terrainData.SetHeightsDelayLOD(xBase3, yBase3, array3);
		}
	}

	// Token: 0x060041C8 RID: 16840 RVA: 0x00373BC0 File Offset: 0x00371DC0
	public static void smethod_0(TerrainData terrainData, Vector3 t0, Vector3 t1, Vector3 t2)
	{
		int xBase = (int)t0.x;
		int yBase = (int)t0.z;
		float[,] array = new float[1, 2];
		array[0, 0] = t0.y;
		array[0, 1] = t0.y;
		terrainData.SetHeightsDelayLOD(xBase, yBase, array);
		int xBase2 = (int)t1.x;
		int yBase2 = (int)t1.z;
		float[,] array2 = new float[1, 2];
		array2[0, 0] = t1.y;
		array2[0, 1] = t1.y;
		terrainData.SetHeightsDelayLOD(xBase2, yBase2, array2);
		int xBase3 = (int)t2.x;
		int yBase3 = (int)t2.z;
		float[,] array3 = new float[1, 2];
		array3[0, 0] = t2.y;
		array3[0, 1] = t2.y;
		terrainData.SetHeightsDelayLOD(xBase3, yBase3, array3);
		float num = t2.z - t0.z;
		int num2 = 0;
		while ((float)num2 < num)
		{
			bool flag;
			int num3 = (flag = ((float)num2 > t1.z - t0.z || Math.Abs(t1.z - t0.z) < Mathf.Epsilon)) ? ((int)(t2.z - t1.z)) : ((int)(t1.z - t0.z));
			float d = (float)num2 / num;
			float d2 = ((float)num2 - (flag ? (t1.z - t0.z) : 0f)) / (float)num3;
			Vector3 vector = t0 + (t2 - t0) * d;
			Vector3 vector2 = flag ? (t1 + (t2 - t1) * d2) : (t0 + (t1 - t0) * d2);
			if (vector.x > vector2.x)
			{
				Vector3 vector3 = vector;
				vector = vector2;
				vector2 = vector3;
			}
			float num4 = vector2.y - vector.y;
			float num5 = vector2.x - vector.x;
			for (int i = (int)vector.x; i <= (int)vector2.x; i++)
			{
				float num6 = vector.y + ((float)i - vector.x) * num4 / num5;
				int xBase4 = i;
				int yBase4 = (int)t0.z + num2;
				float[,] array4 = new float[1, 2];
				array4[0, 0] = num6;
				array4[0, 1] = num6;
				terrainData.SetHeightsDelayLOD(xBase4, yBase4, array4);
			}
			num2++;
		}
	}

	// Token: 0x060041C9 RID: 16841 RVA: 0x001A355C File Offset: 0x001A175C
	public void method_3()
	{
		this.method_0();
	}

	// Token: 0x060041CA RID: 16842 RVA: 0x00373DF0 File Offset: 0x00371FF0
	public void method_4()
	{
		if (!(this.terrainData_0 == null) && !(this.terrain_0 == null))
		{
			float[,] heights = this.terrainData_0.GetHeights(0, 0, this.terrainData_0.heightmapResolution, this.terrainData_0.heightmapResolution);
			Color[] array = new Color[this.terrainData_0.heightmapResolution * this.terrainData_0.heightmapResolution];
			float num = 40f;
			for (int i = 0; i < this.terrainData_0.heightmapResolution; i++)
			{
				for (int j = 0; j < this.terrainData_0.heightmapResolution; j++)
				{
					array[j + this.terrainData_0.heightmapResolution * i] = new Color(heights[i, j] * num, heights[i, j] * num, heights[i, j] * num);
				}
			}
			if (this.Heightmap == null)
			{
				this.Heightmap = new Texture2D(this.terrainData_0.heightmapResolution, this.terrainData_0.heightmapResolution);
				this.Heightmap.name = "RoadsTerrainHeightMap";
			}
			this.Heightmap.SetPixels(array);
			this.Heightmap.Apply();
			return;
		}
	}

	// Token: 0x04003545 RID: 13637
	public Texture2D Heightmap;

	// Token: 0x04003546 RID: 13638
	[SerializeField]
	private float _offsetFromMesh = 0.02f;

	// Token: 0x04003547 RID: 13639
	[SerializeField]
	private float _raycastOffset = 10f;

	// Token: 0x04003548 RID: 13640
	[SerializeField]
	private float _raycastDistance = 500f;

	// Token: 0x04003549 RID: 13641
	private Terrain terrain_0;

	// Token: 0x0400354A RID: 13642
	private TerrainData terrainData_0;

	// Token: 0x0400354B RID: 13643
	private List<RoadsTerrainAligner.Class575> list_0 = new List<RoadsTerrainAligner.Class575>();

	// Token: 0x020024F2 RID: 9458
	public class Class575
	{
		// Token: 0x060115D5 RID: 71125 RVA: 0x0065C968 File Offset: 0x0065AB68
		public void ConvertToHeightmap(Vector3 terrainPosition, Vector3 terrainSize, int heightmapResolution)
		{
			Vector3[] array = new Vector3[3];
			Vector3[] array2 = new Vector3[3];
			Vector3[] array3 = new Vector3[3];
			Vector3[] array4 = new Vector3[3];
			for (int i = 0; i < 3; i++)
			{
				Vector3 vector = this.HitWorldPoints[i] - terrainPosition;
				vector.x /= terrainSize.x;
				vector.y /= terrainSize.y;
				vector.z /= terrainSize.z;
				vector.x *= (float)heightmapResolution;
				vector.z *= (float)heightmapResolution;
				float x = vector.x;
				float z = vector.z;
				vector.x = (float)Mathf.CeilToInt(x);
				vector.z = (float)Mathf.CeilToInt(z);
				array[i] = vector;
				vector.x = (float)Mathf.FloorToInt(x);
				vector.z = (float)Mathf.FloorToInt(z);
				array2[i] = vector;
				vector.x = (float)Mathf.FloorToInt(x);
				vector.z = (float)Mathf.CeilToInt(z);
				array3[i] = vector;
				vector.x = (float)Mathf.CeilToInt(x);
				vector.z = (float)Mathf.FloorToInt(z);
				array4[i] = vector;
			}
			this.HeightmapPointsVariants.Clear();
			this.HeightmapPointsVariants.Add(array);
			this.HeightmapPointsVariants.Add(array2);
			this.HeightmapPointsVariants.Add(array3);
			this.HeightmapPointsVariants.Add(array4);
			this.method_0();
		}

		// Token: 0x060115D6 RID: 71126 RVA: 0x0065CAFC File Offset: 0x0065ACFC
		public void method_0()
		{
			if (this.HeightmapPointsVariants[0][0].z > this.HeightmapPointsVariants[0][1].z)
			{
				for (int i = 0; i < this.HeightmapPointsVariants.Count; i++)
				{
					this.method_1(ref this.HeightmapPointsVariants[i][0], ref this.HeightmapPointsVariants[i][1]);
				}
				this.method_1(ref this.HitWorldPoints[0], ref this.HitWorldPoints[1]);
			}
			if (this.HeightmapPointsVariants[0][0].z > this.HeightmapPointsVariants[0][2].z)
			{
				for (int j = 0; j < this.HeightmapPointsVariants.Count; j++)
				{
					this.method_1(ref this.HeightmapPointsVariants[j][0], ref this.HeightmapPointsVariants[j][2]);
				}
				this.method_1(ref this.HitWorldPoints[0], ref this.HitWorldPoints[2]);
			}
			if (this.HeightmapPointsVariants[0][1].z > this.HeightmapPointsVariants[0][2].z)
			{
				for (int k = 0; k < this.HeightmapPointsVariants.Count; k++)
				{
					this.method_1(ref this.HeightmapPointsVariants[k][1], ref this.HeightmapPointsVariants[k][2]);
				}
				this.method_1(ref this.HitWorldPoints[1], ref this.HitWorldPoints[2]);
			}
		}

		// Token: 0x060115D7 RID: 71127 RVA: 0x0065CCB4 File Offset: 0x0065AEB4
		public void method_1(ref Vector3 lhs, ref Vector3 rhs)
		{
			Vector3 vector = lhs;
			lhs = rhs;
			rhs = vector;
		}

		// Token: 0x060115D8 RID: 71128 RVA: 0x0065CCDC File Offset: 0x0065AEDC
		public override string ToString()
		{
			string str = "World points ";
			string str2 = "Heightmap points ";
			for (int i = 0; i < 3; i++)
			{
				str = str + " " + this.HitWorldPoints[i].ToString("0.0000");
			}
			return str + "\n" + str2;
		}

		// Token: 0x0400DA67 RID: 55911
		public Vector3[] HitWorldPoints = new Vector3[3];

		// Token: 0x0400DA68 RID: 55912
		public List<Vector3[]> HeightmapPointsVariants = new List<Vector3[]>();
	}
}
