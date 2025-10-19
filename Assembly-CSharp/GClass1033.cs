using System;
using System.Collections.Generic;
using AbsolutDecals;
using UnityEngine;

// Token: 0x020009C1 RID: 2497
public class GClass1033
{
	// Token: 0x060051E1 RID: 20961 RVA: 0x003CE500 File Offset: 0x003CC700
	public static Mesh RemoveFromMesh(Vector2 startEndVerticies, Vector2 startEndTrigs, Mesh mesh)
	{
		int num = (int)startEndVerticies.y - (int)startEndVerticies.x;
		int num2 = (int)startEndTrigs.y - (int)startEndTrigs.x;
		Vector3[] array = new Vector3[mesh.vertexCount - num];
		int[] array2 = new int[mesh.triangles.Length - num2];
		Vector3[] array3 = new Vector3[mesh.vertexCount - num];
		Vector2[] array4 = new Vector2[mesh.vertexCount - num];
		Vector3[] vertices = mesh.vertices;
		int[] triangles = mesh.triangles;
		Vector3[] normals = mesh.normals;
		Vector2[] uv = mesh.uv;
		int num3 = vertices.Length;
		int num4 = triangles.Length;
		int num5 = 0;
		while ((float)num5 < startEndVerticies.x)
		{
			array[num5] = vertices[num5];
			array3[num5] = normals[num5];
			array4[num5] = uv[num5];
			num5++;
		}
		for (int i = (int)startEndVerticies.y; i < num3; i++)
		{
			array[(int)startEndVerticies.x + i - (int)startEndVerticies.y] = vertices[i];
			array3[(int)startEndVerticies.x + i - (int)startEndVerticies.y] = normals[i];
			array4[(int)startEndVerticies.x + i - (int)startEndVerticies.y] = uv[i];
		}
		int num6 = 0;
		while ((float)num6 < startEndTrigs.x)
		{
			array2[num6] = triangles[num6];
			num6++;
		}
		for (int j = (int)startEndTrigs.y; j < num4; j++)
		{
			array2[(int)startEndTrigs.x + j - (int)startEndTrigs.y] = triangles[j] - num;
		}
		return new Mesh
		{
			vertices = array,
			triangles = array2,
			uv = array4,
			normals = array3,
			name = "DecalSystemUtils RemoveFromMesh"
		};
	}

	// Token: 0x060051E2 RID: 20962 RVA: 0x003CE6DC File Offset: 0x003CC8DC
	public static Vector3 CrossWithNormalization(Vector3 lhs1, Vector3 lhs2, Vector3 rhs1, Vector3 rhs2)
	{
		float num = lhs1.x - lhs2.x;
		float num2 = lhs1.y - lhs2.y;
		float num3 = lhs1.z - lhs2.z;
		float num4 = rhs1.x - rhs2.x;
		float num5 = rhs1.y - rhs2.y;
		float num6 = rhs1.z - rhs2.z;
		float num7 = num2 * num6 - num3 * num5;
		float num8 = num3 * num4 - num * num6;
		float num9 = num * num5 - num2 * num4;
		float num10 = 1f / Mathf.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
		return new Vector3(num7 * num10, num8 * num10, num9 * num10);
	}

	// Token: 0x060051E3 RID: 20963 RVA: 0x003CE790 File Offset: 0x003CC990
	public static Vector3 ScaledVectorToWorld(Transform localSpace, Vector3 normal)
	{
		return localSpace.worldToLocalMatrix.transpose.MultiplyVector(normal);
	}

	// Token: 0x060051E4 RID: 20964 RVA: 0x003CE7B4 File Offset: 0x003CC9B4
	public static List<Vector3> smethod_0(List<Vector3> vertices)
	{
		List<Vector3> list = new List<Vector3>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < vertices.Count - 1; i++)
		{
			for (int j = i + 1; j < vertices.Count; j++)
			{
				if ((vertices[i] - vertices[j]).sqrMagnitude < 0.0001f)
				{
					list2.Add(i);
				}
			}
		}
		if (list2.Count != 0 && vertices.Count >= 3)
		{
			for (int k = 0; k < vertices.Count; k++)
			{
				if (!list2.Contains(k))
				{
					list.Add(vertices[k]);
				}
			}
			return GClass1033.smethod_0(list);
		}
		return vertices;
	}

	// Token: 0x04004851 RID: 18513
	public static readonly Dictionary<DecalProjector.ProjectionDirections, Vector3> ProjcectionDirectionsDict = new Dictionary<DecalProjector.ProjectionDirections, Vector3>
	{
		{
			DecalProjector.ProjectionDirections.PositiveX,
			Vector3.right
		},
		{
			DecalProjector.ProjectionDirections.NegativeX,
			-Vector3.right
		},
		{
			DecalProjector.ProjectionDirections.PositiveY,
			Vector3.up
		},
		{
			DecalProjector.ProjectionDirections.NegativeY,
			-Vector3.up
		},
		{
			DecalProjector.ProjectionDirections.PositiveZ,
			Vector3.forward
		},
		{
			DecalProjector.ProjectionDirections.NegativeZ,
			-Vector3.forward
		}
	};

	// Token: 0x04004852 RID: 18514
	[NonSerialized]
	public const float Float_0 = 0.0001f;
}
