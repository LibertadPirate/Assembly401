using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000BCB RID: 3019
public class GClass1226
{
	// Token: 0x06005E0D RID: 24077 RVA: 0x003F70AC File Offset: 0x003F52AC
	public static List<Mesh> Split(Mesh mesh, Matrix4x4 transformMatrix)
	{
		List<Mesh> list = new List<Mesh>();
		GClass1226.Class828 @class = GClass1226.smethod_1(mesh, transformMatrix);
		Debug.Log("Split hash=" + @class.ComputeHash().ToString());
		@class.tris.Sort(new Comparison<GClass1226.Class829>(GClass1226.Class831.class831_0.method_0));
		foreach (GClass1226.Class828 class2 in GClass1226.smethod_0(@class.tris, 64000))
		{
			class2.tris.Sort(new Comparison<GClass1226.Class829>(GClass1226.Class831.class831_0.method_1));
			foreach (GClass1226.Class828 class3 in GClass1226.smethod_0(class2.tris, 8000))
			{
				list.Add(class3.CreateMesh());
			}
		}
		return list;
	}

	// Token: 0x06005E0E RID: 24078 RVA: 0x003F71E0 File Offset: 0x003F53E0
	public static List<GClass1226.Class828> smethod_0(List<GClass1226.Class829> triangles, int splitCount)
	{
		GClass1226.Struct233 @struct;
		@struct.meshes = new List<GClass1226.Class828>();
		@struct.cIndex = 0;
		@struct.spV = new Dictionary<ValueTuple<Vector3, Color>, int>(GClass1226.Class830_0);
		@struct.splitMeshData = new GClass1226.Class828();
		foreach (GClass1226.Class829 @class in triangles)
		{
			GClass1226.smethod_3(@class.posA, @class.colA, ref @struct);
			GClass1226.smethod_3(@class.posB, @class.colA, ref @struct);
			GClass1226.smethod_3(@class.posC, @class.colA, ref @struct);
			if (@struct.splitMeshData.verts.Count >= splitCount)
			{
				GClass1226.smethod_2(ref @struct);
			}
		}
		GClass1226.smethod_2(ref @struct);
		return @struct.meshes;
	}

	// Token: 0x06005E0F RID: 24079 RVA: 0x003F72BC File Offset: 0x003F54BC
	public static GClass1226.Class828 smethod_1(Mesh mesh, Matrix4x4 transformMat)
	{
		GClass1226.Class828 @class = new GClass1226.Class828();
		Vector3[] vertices = mesh.vertices;
		int[] indices = mesh.GetIndices(0);
		Color[] colors = mesh.colors;
		bool flag = false;
		int num = indices.Length;
		for (int i = 0; i < num; i += 3)
		{
			Vector3 vector = flag ? transformMat.MultiplyPoint3x4(vertices[indices[i]]) : vertices[indices[i]];
			Vector3 vector2 = flag ? transformMat.MultiplyPoint3x4(vertices[indices[i + 1]]) : vertices[indices[i + 1]];
			Vector3 vector3 = flag ? transformMat.MultiplyPoint3x4(vertices[indices[i + 2]]) : vertices[indices[i + 2]];
			@class.tris.Add(new GClass1226.Class829
			{
				posA = vector,
				posB = vector2,
				posC = vector3,
				colA = colors[indices[i]],
				center = (vector + vector2 + vector3) / 3f
			});
		}
		@class.indices = indices.ToList<int>();
		@class.verts = vertices.ToList<Vector3>();
		@class.colors = colors.ToList<Color>();
		return @class;
	}

	// Token: 0x06005E12 RID: 24082 RVA: 0x003F73F4 File Offset: 0x003F55F4
	[CompilerGenerated]
	public static void smethod_2(ref GClass1226.Struct233 struct233_0)
	{
		int count = struct233_0.splitMeshData.indices.Count;
		for (int i = 0; i < count; i += 3)
		{
			Vector3 vector = struct233_0.splitMeshData.verts[struct233_0.splitMeshData.indices[i]];
			Vector3 vector2 = struct233_0.splitMeshData.verts[struct233_0.splitMeshData.indices[i + 1]];
			Vector3 vector3 = struct233_0.splitMeshData.verts[struct233_0.splitMeshData.indices[i + 2]];
			struct233_0.splitMeshData.tris.Add(new GClass1226.Class829
			{
				posA = vector,
				posB = vector2,
				posC = vector3,
				colA = struct233_0.splitMeshData.colors[struct233_0.splitMeshData.indices[i]],
				center = (vector + vector2 + vector3) / 3f
			});
		}
		struct233_0.meshes.Add(struct233_0.splitMeshData);
		struct233_0.splitMeshData = new GClass1226.Class828();
		struct233_0.spV.Clear();
		struct233_0.cIndex = 0;
	}

	// Token: 0x06005E13 RID: 24083 RVA: 0x003F7530 File Offset: 0x003F5730
	[CompilerGenerated]
	public static void smethod_3(Vector3 pos, Color col, ref GClass1226.Struct233 struct233_0)
	{
		int item;
		if (struct233_0.spV.TryGetValue(new ValueTuple<Vector3, Color>(pos, col), out item))
		{
			struct233_0.splitMeshData.indices.Add(item);
			return;
		}
		struct233_0.spV.Add(new ValueTuple<Vector3, Color>(pos, col), struct233_0.cIndex);
		struct233_0.splitMeshData.verts.Add(pos);
		struct233_0.splitMeshData.indices.Add(struct233_0.cIndex);
		struct233_0.splitMeshData.colors.Add(col);
		int cIndex = struct233_0.cIndex + 1;
		struct233_0.cIndex = cIndex;
	}

	// Token: 0x04005352 RID: 21330
	[NonSerialized]
	public const int Int_0 = 8000;

	// Token: 0x04005353 RID: 21331
	[NonSerialized]
	public static GClass1226.Class830 Class830_0 = new GClass1226.Class830();

	// Token: 0x020026E4 RID: 9956
	public class Class828
	{
		// Token: 0x06011ADD RID: 72413 RVA: 0x00237F2B File Offset: 0x0023612B
		public Mesh CreateMesh()
		{
			Mesh mesh = new Mesh();
			mesh.indexFormat = IndexFormat.UInt32;
			mesh.SetVertices(this.verts);
			mesh.SetTriangles(this.indices, 0);
			mesh.SetColors(this.colors);
			return mesh;
		}

		// Token: 0x06011ADE RID: 72414 RVA: 0x0066DA98 File Offset: 0x0066BC98
		public Hash128 ComputeHash()
		{
			Hash128 hash = Hash128.Compute("xxx");
			Debug.Log(hash);
			hash.Append<Vector3>(this.verts);
			Debug.Log(hash);
			hash.Append<int>(this.indices);
			Debug.Log(hash);
			hash.Append<Color>(this.colors);
			Debug.Log(hash);
			return hash;
		}

		// Token: 0x0400E27E RID: 57982
		public List<int> indices = new List<int>();

		// Token: 0x0400E27F RID: 57983
		public List<Vector3> verts = new List<Vector3>();

		// Token: 0x0400E280 RID: 57984
		public List<Color> colors = new List<Color>();

		// Token: 0x0400E281 RID: 57985
		public List<GClass1226.Class829> tris = new List<GClass1226.Class829>();
	}

	// Token: 0x020026E5 RID: 9957
	public class Class829
	{
		// Token: 0x0400E282 RID: 57986
		public Vector3 posA;

		// Token: 0x0400E283 RID: 57987
		public Vector3 posB;

		// Token: 0x0400E284 RID: 57988
		public Vector3 posC;

		// Token: 0x0400E285 RID: 57989
		public Color colA;

		// Token: 0x0400E286 RID: 57990
		public Vector3 center;
	}

	// Token: 0x020026E6 RID: 9958
	public class Class830 : IEqualityComparer<ValueTuple<Vector3, Color>>
	{
		// Token: 0x06011AE1 RID: 72417 RVA: 0x00237F9A File Offset: 0x0023619A
		public bool Equals(ValueTuple<Vector3, Color> x, ValueTuple<Vector3, Color> y)
		{
			return x.Item1 == y.Item1 && x.Item2 == y.Item2;
		}

		// Token: 0x06011AE2 RID: 72418 RVA: 0x00237FC2 File Offset: 0x002361C2
		public int GetHashCode(ValueTuple<Vector3, Color> obj)
		{
			return obj.Item1.GetHashCode() ^ obj.Item2.GetHashCode();
		}
	}

	// Token: 0x020026E7 RID: 9959
	[CompilerGenerated]
	[Serializable]
	public class Class831
	{
		// Token: 0x06011AE6 RID: 72422 RVA: 0x00238005 File Offset: 0x00236205
		public int method_0(GClass1226.Class829 a, GClass1226.Class829 b)
		{
			return a.center.x.CompareTo(b.center.x);
		}

		// Token: 0x06011AE7 RID: 72423 RVA: 0x00238022 File Offset: 0x00236222
		public int method_1(GClass1226.Class829 a, GClass1226.Class829 b)
		{
			return a.center.z.CompareTo(b.center.z);
		}

		// Token: 0x0400E287 RID: 57991
		public static readonly GClass1226.Class831 class831_0 = new GClass1226.Class831();

		// Token: 0x0400E288 RID: 57992
		public static Comparison<GClass1226.Class829> comparison_0;

		// Token: 0x0400E289 RID: 57993
		public static Comparison<GClass1226.Class829> comparison_1;
	}

	// Token: 0x020026E8 RID: 9960
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct233
	{
		// Token: 0x0400E28A RID: 57994
		public GClass1226.Class828 splitMeshData;

		// Token: 0x0400E28B RID: 57995
		public List<GClass1226.Class828> meshes;

		// Token: 0x0400E28C RID: 57996
		public Dictionary<ValueTuple<Vector3, Color>, int> spV;

		// Token: 0x0400E28D RID: 57997
		public int cIndex;
	}
}
