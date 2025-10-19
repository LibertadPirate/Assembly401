using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AbsolutDecals;
using UnityEngine;

// Token: 0x020009C7 RID: 2503
public class DecalMeshClass
{
	// Token: 0x17000BF2 RID: 3058
	// (get) Token: 0x06005201 RID: 20993 RVA: 0x001AEB71 File Offset: 0x001ACD71
	// (set) Token: 0x06005202 RID: 20994 RVA: 0x001AEB79 File Offset: 0x001ACD79
	public bool IsFromStatic { get; set; }

	// Token: 0x17000BF3 RID: 3059
	// (get) Token: 0x06005203 RID: 20995 RVA: 0x001AEB82 File Offset: 0x001ACD82
	// (set) Token: 0x06005204 RID: 20996 RVA: 0x001AEB8A File Offset: 0x001ACD8A
	public Vector3[] Vertices
	{
		get
		{
			return this._vertices;
		}
		set
		{
			if (value != null)
			{
				this.VertexCount = value.Length;
			}
			this._vertices = value;
		}
	}

	// Token: 0x06005205 RID: 20997 RVA: 0x003D19F0 File Offset: 0x003CFBF0
	public DecalMeshClass(Vector3[] vertices, int[] triangles, Vector3[] normals, Vector2[] uv, Vector3[] worldVertices = null, Vector3[] worldNormals = null)
	{
		this.Vertices = vertices;
		this.Triangles = triangles;
		this.Normals = normals;
		this.UV = uv;
		this.VertexCount = vertices.Length;
		if (worldVertices != null)
		{
			this.IsFromStatic = true;
			this.WorldVertices = worldVertices;
			this.WorldNormals = worldNormals;
		}
	}

	// Token: 0x06005206 RID: 20998 RVA: 0x003D1A44 File Offset: 0x003CFC44
	public DecalMeshClass(Mesh mesh, bool isFromStatic = false, Transform objectTransform = null)
	{
		if (mesh == null)
		{
			return;
		}
		this.Vertices = mesh.vertices;
		this.Triangles = mesh.triangles;
		this.Normals = mesh.normals;
		this.UV = mesh.uv;
		this.VertexCount = this.Vertices.Length;
		this.IsFromStatic = isFromStatic;
		if (isFromStatic && objectTransform != null)
		{
			this.WorldVertices = new Vector3[this.VertexCount];
			this.WorldNormals = new Vector3[this.VertexCount];
			Matrix4x4 transpose = objectTransform.worldToLocalMatrix.inverse.transpose;
			for (int i = 0; i < this.VertexCount; i++)
			{
				this.WorldVertices[i] = objectTransform.TransformPoint(this.Vertices[i]);
				this.WorldNormals[i] = transpose.MultiplyVector(this.Normals[i]);
			}
		}
	}

	// Token: 0x17000BF4 RID: 3060
	// (get) Token: 0x06005207 RID: 20999 RVA: 0x001AEB9F File Offset: 0x001ACD9F
	// (set) Token: 0x06005208 RID: 21000 RVA: 0x001AEBA7 File Offset: 0x001ACDA7
	public int VertexCount { get; set; }

	// Token: 0x06005209 RID: 21001 RVA: 0x003D1B40 File Offset: 0x003CFD40
	public static DecalMeshClass operator +(DecalMeshClass lhs, DecalMeshClass rhs)
	{
		if (lhs == null && rhs == null)
		{
			return null;
		}
		if (lhs == null)
		{
			return rhs;
		}
		if (rhs == null)
		{
			return lhs;
		}
		int num = lhs.VertexCount + rhs.VertexCount;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector2[] array3 = new Vector2[num];
		int[] array4 = new int[lhs.Triangles.Length + rhs.Triangles.Length];
		for (int i = 0; i < num; i++)
		{
			if (i < lhs.VertexCount)
			{
				array[i] = lhs.Vertices[i];
				array2[i] = lhs.Normals[i];
				array3[i] = lhs.UV[i];
			}
			else
			{
				int num2 = i - lhs.VertexCount;
				array[i] = rhs.Vertices[num2];
				array2[i] = rhs.Normals[num2];
				array3[i] = rhs.UV[num2];
			}
		}
		for (int j = 0; j < array4.Length; j++)
		{
			if (j < lhs.Triangles.Length)
			{
				array4[j] = lhs.Triangles[j];
			}
			else
			{
				array4[j] = rhs.Triangles[j - lhs.Triangles.Length] + lhs.VertexCount;
			}
		}
		DecalMeshClass decalMeshClass = new DecalMeshClass(array, array4, array2, array3, null, null);
		if (rhs.Bones != null)
		{
			decalMeshClass.BindPoses = rhs.BindPoses;
			decalMeshClass.Bones = rhs.Bones;
		}
		else if (lhs.Bones != null)
		{
			decalMeshClass.BindPoses = lhs.BindPoses;
			decalMeshClass.Bones = lhs.Bones;
		}
		int num3 = 0;
		int num4 = 0;
		if (lhs.BoneWeights != null)
		{
			num3 = lhs.BoneWeights.Length;
		}
		if (rhs.BoneWeights != null)
		{
			num4 = rhs.BoneWeights.Length;
		}
		BoneWeight[] array5 = new BoneWeight[num3 + num4];
		for (int k = 0; k < array5.Length; k++)
		{
			if (k < num3)
			{
				array5[k] = lhs.BoneWeights[k];
			}
			else
			{
				array5[k] = rhs.BoneWeights[k - num3];
			}
		}
		decalMeshClass.BoneWeights = array5;
		return decalMeshClass;
	}

	// Token: 0x0600520A RID: 21002 RVA: 0x003D1D74 File Offset: 0x003CFF74
	public static Mesh operator +(Mesh lhs, DecalMeshClass rhs)
	{
		if (lhs == null && rhs == null)
		{
			return null;
		}
		if (lhs == null)
		{
			return rhs.ToMesh();
		}
		if (rhs == null)
		{
			return lhs;
		}
		int num = lhs.vertexCount + rhs.VertexCount;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector2[] array3 = new Vector2[num];
		int[] array4 = new int[lhs.triangles.Length + rhs.Triangles.Length];
		Vector3[] vertices = lhs.vertices;
		Vector2[] uv = lhs.uv;
		Vector3[] normals = lhs.normals;
		int[] triangles = lhs.triangles;
		int vertexCount = lhs.vertexCount;
		int num2 = triangles.Length;
		for (int i = 0; i < num; i++)
		{
			if (i < vertexCount)
			{
				array[i] = vertices[i];
				array2[i] = normals[i];
				array3[i] = uv[i];
			}
			else
			{
				int num3 = i - vertexCount;
				array[i] = rhs.Vertices[num3];
				array2[i] = rhs.Normals[num3];
				array3[i] = rhs.UV[num3];
			}
		}
		for (int j = 0; j < array4.Length; j++)
		{
			if (j < triangles.Length)
			{
				array4[j] = triangles[j];
			}
			else
			{
				array4[j] = rhs.Triangles[j - num2] + vertexCount;
			}
		}
		Mesh mesh = new Mesh
		{
			vertices = array,
			triangles = array4,
			normals = array2,
			uv = array3,
			name = "TemporaryMesh operator+"
		};
		mesh.MarkDynamic();
		if (rhs.IsSkinned)
		{
			if (lhs.bindposes == null)
			{
				mesh.bindposes = rhs.BindPoses;
			}
			else
			{
				mesh.bindposes = lhs.bindposes;
			}
			BoneWeight[] array5 = new BoneWeight[lhs.boneWeights.Length + rhs.BoneWeights.Length];
			int num4 = lhs.boneWeights.Length;
			for (int k = 0; k < array5.Length; k++)
			{
				if (k < num4)
				{
					array5[k] = lhs.boneWeights[k];
				}
				else
				{
					array5[k] = rhs.BoneWeights[k - num4];
				}
			}
			mesh.boneWeights = array5;
		}
		return mesh;
	}

	// Token: 0x0600520B RID: 21003 RVA: 0x003D1FBC File Offset: 0x003D01BC
	public static DecalMeshClass MakeMesh(List<Vector3> verticesList, List<Vector3> projectorVertsList, Vector3 normal, DecalProjector.ProjectionDirections projectionDirection, Vector3 projectionDirectionVector, Vector2[] decalUv, float offset, bool isInProjectorSpace, List<BoneWeight> boneWeights = null, Transform relativeTransform = null)
	{
		Vector3[] array = new Vector3[verticesList.Count<Vector3>()];
		for (int i = 0; i < verticesList.Count; i++)
		{
			array[i] = verticesList[i];
		}
		Vector3 a = -projectionDirectionVector;
		Vector3 vector = array[0];
		Vector3 vector2 = projectorVertsList[0];
		Vector3[] array2 = new Vector3[array.Length - 1];
		List<GStruct80> list = new List<GStruct80>(array.Length);
		List<GStruct80> list2 = new List<GStruct80>(array.Length);
		array2[0] = (array[1] - vector).normalized;
		for (int j = 1; j < array.Length; j++)
		{
			if (Vector3.Dot(Vector3.Cross(array[j] - vector, array2[0]).normalized, normal) >= 0f)
			{
				list.Add(new GStruct80
				{
					Vertex = array[j],
					ProjectorSpaceVertex = projectorVertsList[j],
					Dot = Vector3.Dot((array[j] - vector).normalized, array2[0])
				});
			}
			else
			{
				list2.Add(new GStruct80
				{
					Vertex = array[j],
					ProjectorSpaceVertex = projectorVertsList[j],
					Dot = Vector3.Dot((array[j] - vector).normalized, array2[0])
				});
			}
		}
		list.Sort(new Comparison<GStruct80>(DecalMeshClass.Class722.class722_0.method_0));
		list2.Sort(new Comparison<GStruct80>(DecalMeshClass.Class722.class722_0.method_1));
		Vector3[] array3 = new Vector3[list.Count + list2.Count + 1];
		Vector3[] array4 = new Vector3[list.Count + list2.Count + 1];
		Vector2[] array5 = new Vector2[array.Length];
		Vector3[] array6 = new Vector3[array.Length];
		Vector3 b = Vector3.up * offset;
		Vector3 b2 = a * offset;
		array3[0] = vector + b2;
		array4[0] = vector2 + b;
		array5[0] = DecalMeshClass.GetUv(vector2, projectionDirection, decalUv);
		array6[0] = normal;
		for (int k = 0; k < list.Count + list2.Count; k++)
		{
			if (k < list.Count)
			{
				array3[k + 1] = list[k].Vertex + b2;
				array4[k + 1] = list[k].ProjectorSpaceVertex + b;
				array5[k + 1] = DecalMeshClass.GetUv(list[k].ProjectorSpaceVertex, projectionDirection, decalUv);
				array6[k + 1] = normal;
			}
			else
			{
				array3[k + 1] = list2[k - list.Count].Vertex + b2;
				array4[k + 1] = list2[k - list.Count].ProjectorSpaceVertex + b;
				array5[k + 1] = DecalMeshClass.GetUv(list2[k - list.Count].ProjectorSpaceVertex, projectionDirection, decalUv);
				array6[k + 1] = normal;
			}
		}
		int[] array7 = new int[(array.Length - 2) * 3];
		for (int l = 0; l < array.Length - 2; l++)
		{
			array7[l * 3] = 0;
			array7[l * 3 + 1] = l + 1;
			array7[l * 3 + 2] = l + 2;
		}
		array6[array.Length - 2] = normal;
		array6[array.Length - 1] = normal;
		DecalMeshClass decalMeshClass;
		if (relativeTransform != null)
		{
			for (int m = 0; m < array3.Length; m++)
			{
				array3[m] = relativeTransform.InverseTransformPoint(array3[m]);
			}
			decalMeshClass = new DecalMeshClass(array3, array7, array6, array5, null, null);
			decalMeshClass.BoneWeights = boneWeights.ToArray();
		}
		else if (!isInProjectorSpace)
		{
			decalMeshClass = new DecalMeshClass(array3, array7, array6, array5, null, null);
		}
		else
		{
			decalMeshClass = new DecalMeshClass(array4, array7, array6, array5, null, null);
		}
		return decalMeshClass;
	}

	// Token: 0x0600520C RID: 21004 RVA: 0x003D2440 File Offset: 0x003D0640
	public static Vector2 GetUv(Vector3 projectorLocalVertices, DecalProjector.ProjectionDirections direction, Vector2[] decalUv)
	{
		switch (direction)
		{
		case DecalProjector.ProjectionDirections.PositiveX:
			return new Vector2(-projectorLocalVertices.z, -projectorLocalVertices.y) + DecalMeshClass.Vector2_0;
		case DecalProjector.ProjectionDirections.NegativeX:
			return new Vector2(projectorLocalVertices.z, projectorLocalVertices.y) + DecalMeshClass.Vector2_0;
		case DecalProjector.ProjectionDirections.PositiveY:
			return new Vector2(-projectorLocalVertices.x, -projectorLocalVertices.z) + DecalMeshClass.Vector2_0;
		case DecalProjector.ProjectionDirections.NegativeY:
		{
			Vector2 b = new Vector2(projectorLocalVertices.x, projectorLocalVertices.z) + DecalMeshClass.Vector2_0;
			return Vector2.Scale(decalUv[2] - decalUv[0], b) + decalUv[0];
		}
		case DecalProjector.ProjectionDirections.PositiveZ:
			return new Vector2(-projectorLocalVertices.x, -projectorLocalVertices.y) + DecalMeshClass.Vector2_0;
		case DecalProjector.ProjectionDirections.NegativeZ:
			return new Vector2(projectorLocalVertices.x, projectorLocalVertices.y) + DecalMeshClass.Vector2_0;
		default:
			Debug.LogWarning("bad projection direction");
			return Vector2.zero;
		}
	}

	// Token: 0x0600520D RID: 21005 RVA: 0x003D2550 File Offset: 0x003D0750
	public static DecalMeshClass TerrainToMesh(TerrainData terrain, Transform terrainTransform, int terrainResolutionPow = 3)
	{
		Vector3 size = terrain.size;
		int num2;
		int num3;
		for (;;)
		{
			int num = (int)Mathf.Pow(2f, (float)terrainResolutionPow);
			num2 = terrain.heightmapResolution;
			num3 = terrain.heightmapResolution;
			size = new Vector3(size.x / (float)(num2 - 1) * (float)num, size.y, size.z / (float)(num3 - 1) * (float)num);
			Vector2 b = new Vector2(1f / (float)(num2 - 1), 1f / (float)(num3 - 1));
			float[,] heights = terrain.GetHeights(0, 0, num2, num3);
			num2 = (num2 - 1) / num + 1;
			num3 = (num3 - 1) / num + 1;
			terrainResolutionPow++;
			if (terrainResolutionPow >= 10)
			{
				break;
			}
			if (num2 * num3 < 65000)
			{
				goto IL_AD;
			}
		}
		Debug.LogWarning("Cant save terrain mesh");
		return null;
		IL_AD:
		Vector3[] array = new Vector3[num2 * num3];
		Vector3[] array2 = new Vector3[array.Length];
		Vector2[] array3 = new Vector2[num2 * num3];
		int[] array4 = new int[(num2 - 1) * (num3 - 1) * 6];
		Vector3[] array5 = new Vector3[num2 * num3];
		Vector3[] array6 = new Vector3[array5.Length];
		Matrix4x4 transpose = terrainTransform.worldToLocalMatrix.inverse.transpose;
		for (int i = 0; i < num3; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				int num;
				float[,] heights;
				array[i * num2 + j] = Vector3.Scale(size, new Vector3((float)i, heights[j * num, i * num], (float)j));
				array2[i * num2 + j] = terrainTransform.TransformPoint(array[i * num2 + j]);
				Vector2 b;
				array3[i * num2 + j] = Vector2.Scale(new Vector2((float)(j * num), (float)(i * num)), b);
				array5[i * num2 + j] = Vector3.up;
				array6[i * num2 + j] = transpose.MultiplyVector(Vector3.up);
			}
		}
		int num4 = 0;
		for (int k = 0; k < num3 - 1; k++)
		{
			for (int l = 0; l < num2 - 1; l++)
			{
				array4[num4++] = k * num2 + l;
				array4[num4++] = k * num2 + l + 1;
				array4[num4++] = (k + 1) * num2 + l;
				array4[num4++] = (k + 1) * num2 + l;
				array4[num4++] = k * num2 + l + 1;
				array4[num4++] = (k + 1) * num2 + l + 1;
			}
		}
		return new DecalMeshClass(array, array4, array5, array3, array2, array6);
	}

	// Token: 0x0600520E RID: 21006 RVA: 0x003D27E8 File Offset: 0x003D09E8
	public Mesh ToMesh()
	{
		Mesh mesh = new Mesh
		{
			vertices = this.Vertices,
			triangles = this.Triangles,
			normals = this.Normals,
			uv = this.UV,
			name = "TemporaryMesh ToMesh"
		};
		mesh.MarkDynamic();
		if (this.IsSkinned)
		{
			mesh.bindposes = this.BindPoses;
			mesh.boneWeights = this.BoneWeights;
		}
		return mesh;
	}

	// Token: 0x04004861 RID: 18529
	public Vector3[] _vertices;

	// Token: 0x04004862 RID: 18530
	public int[] Triangles;

	// Token: 0x04004863 RID: 18531
	public Vector3[] Normals;

	// Token: 0x04004864 RID: 18532
	public Vector2[] UV;

	// Token: 0x04004865 RID: 18533
	public bool IsSkinned;

	// Token: 0x04004866 RID: 18534
	public Matrix4x4[] BindPoses;

	// Token: 0x04004867 RID: 18535
	public BoneWeight[] BoneWeights;

	// Token: 0x04004868 RID: 18536
	[NonSerialized]
	public static Vector2 Vector2_0 = new Vector2(0.5f, 0.5f);

	// Token: 0x04004869 RID: 18537
	public Transform[] Bones;

	// Token: 0x0400486A RID: 18538
	public Transform DecalTransform;

	// Token: 0x0400486B RID: 18539
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400486C RID: 18540
	public Vector3[] WorldVertices;

	// Token: 0x0400486D RID: 18541
	public Vector3[] WorldNormals;

	// Token: 0x0400486E RID: 18542
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x02002619 RID: 9753
	[CompilerGenerated]
	[Serializable]
	public class Class722
	{
		// Token: 0x060118B1 RID: 71857 RVA: 0x002368A4 File Offset: 0x00234AA4
		public int method_0(GStruct80 x, GStruct80 y)
		{
			return x.Dot.CompareTo(y.Dot);
		}

		// Token: 0x060118B2 RID: 71858 RVA: 0x002368B8 File Offset: 0x00234AB8
		public int method_1(GStruct80 x, GStruct80 y)
		{
			return y.Dot.CompareTo(x.Dot);
		}

		// Token: 0x0400DF69 RID: 57193
		public static readonly DecalMeshClass.Class722 class722_0 = new DecalMeshClass.Class722();

		// Token: 0x0400DF6A RID: 57194
		public static Comparison<GStruct80> comparison_0;

		// Token: 0x0400DF6B RID: 57195
		public static Comparison<GStruct80> comparison_1;
	}
}
