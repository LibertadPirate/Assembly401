using System;
using System.Collections.Generic;
using AbsolutDecals;
using UnityEngine;

// Token: 0x020009C6 RID: 2502
public class GClass1036
{
	// Token: 0x060051F6 RID: 20982 RVA: 0x003D0348 File Offset: 0x003CE548
	public static DecalMeshClass GetDecalMesh(DecalProjector projector, List<SkinnedMeshRenderer> skinnedRenderers, List<BoneWeight[]> skinnedMeshBoneWeights, List<Transform> skinnedTransforms, Transform relativeTransrorm, List<Mesh> skinnedMeshes, Vector2[] decalUv, float offset)
	{
		if (!Application.isPlaying)
		{
			return null;
		}
		Transform transform = projector.Transform;
		Vector3 vector = Vector3.one * 0.5f;
		Vector3[] array = new Vector3[]
		{
			new Vector3(-vector.x, -vector.y, -vector.z),
			new Vector3(-vector.x, -vector.y, vector.z),
			new Vector3(-vector.x, vector.y, -vector.z),
			new Vector3(-vector.x, vector.y, vector.z),
			new Vector3(vector.x, -vector.y, -vector.z),
			new Vector3(vector.x, -vector.y, vector.z),
			new Vector3(vector.x, vector.y, -vector.z),
			new Vector3(vector.x, vector.y, vector.z)
		};
		Vector3[] array2 = new Vector3[]
		{
			transform.TransformPoint(array[0]),
			transform.TransformPoint(array[1]),
			transform.TransformPoint(array[2]),
			transform.TransformPoint(array[3]),
			transform.TransformPoint(array[4]),
			transform.TransformPoint(array[5]),
			transform.TransformPoint(array[6]),
			transform.TransformPoint(array[7])
		};
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Vector3 vector3 = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Ray[] projectorPlanesRaysLocal = new Ray[]
		{
			new Ray(array[0], GClass1033.CrossWithNormalization(array[0], array[1], array[0], array[2])),
			new Ray(array[4], GClass1033.CrossWithNormalization(array[4], array[6], array[4], array[5])),
			new Ray(array[1], GClass1033.CrossWithNormalization(array[1], array[4], array[1], array[5])),
			new Ray(array[2], GClass1033.CrossWithNormalization(array[2], array[3], array[2], array[6])),
			new Ray(array[5], GClass1033.CrossWithNormalization(array[5], array[1], array[5], array[7])),
			new Ray(array[4], GClass1033.CrossWithNormalization(array[4], array[2], array[4], array[0]))
		};
		GStruct81[] projectorEdgesSegmentsLocal = new GStruct81[]
		{
			new GStruct81(array[0], array[2]),
			new GStruct81(array[1], array[3]),
			new GStruct81(array[5], array[7]),
			new GStruct81(array[4], array[6]),
			new GStruct81(array[7], array[3]),
			new GStruct81(array[6], array[2]),
			new GStruct81(array[7], array[6]),
			new GStruct81(array[3], array[2]),
			new GStruct81(array[5], array[1]),
			new GStruct81(array[4], array[0]),
			new GStruct81(array[5], array[4]),
			new GStruct81(array[1], array[0])
		};
		foreach (Vector3 rhs in array2)
		{
			vector2 = Vector3.Max(vector2, rhs);
			vector3 = Vector3.Min(vector3, rhs);
		}
		Vector3 vector4 = vector2 - vector3;
		vector4 = new Vector3(Mathf.Abs(vector4.x), Mathf.Abs(vector4.y), Mathf.Abs(vector4.z));
		Bounds bounds = new Bounds(transform.position, vector4);
		for (int j = 0; j < skinnedRenderers.Count; j++)
		{
			if (skinnedRenderers[j].bounds.Intersects(bounds))
			{
				Mesh mesh = new Mesh
				{
					name = "SkinnedMeshCutter GetDecalMesh"
				};
				skinnedRenderers[j].BakeMesh(mesh);
				bool flag;
				relativeTransrorm = MonoBehaviourSingleton<AbsolutDecals.DecalSystem>.Instance.GetRelativeTransform(skinnedRenderers[j], out flag);
				if (!flag)
				{
					return null;
				}
				DecalMeshClass decalMeshClass = GClass1036.smethod_0(skinnedTransforms[j], projectorPlanesRaysLocal, new DecalMeshClass(mesh, false, null), projectorEdgesSegmentsLocal, projector, decalUv, skinnedRenderers[j], skinnedMeshBoneWeights[j], relativeTransrorm, vector2, vector3, offset);
				if (decalMeshClass != null)
				{
					decalMeshClass.IsSkinned = true;
					decalMeshClass.DecalTransform = relativeTransrorm;
					return decalMeshClass;
				}
			}
		}
		return null;
	}

	// Token: 0x060051F7 RID: 20983 RVA: 0x003D090C File Offset: 0x003CEB0C
	public static DecalMeshClass smethod_0(Transform intersectedObjectTransform, Ray[] projectorPlanesRaysLocal, DecalMeshClass mesh, GStruct81[] projectorEdgesSegmentsLocal, DecalProjector projector, Vector2[] decalUv, SkinnedMeshRenderer skinnedMesh, BoneWeight[] skinnedMeshBoneWeight, Transform relativeTransform, Vector3 projectorMax, Vector3 projectorMin, float offset)
	{
		Vector3[] vertices = mesh.Vertices;
		int[] triangles = mesh.Triangles;
		DecalMeshClass decalMeshClass = null;
		Vector3 projectionDirectionVector = projector.ProjectionDirectionVector;
		Vector3 normalized = intersectedObjectTransform.InverseTransformDirection(projectionDirectionVector).normalized;
		projectorMin = intersectedObjectTransform.InverseTransformPoint(projectorMin);
		projectorMax = intersectedObjectTransform.InverseTransformPoint(projectorMax);
		Vector3 lhs = projectorMin;
		projectorMin = Vector3.Min(projectorMax, projectorMin);
		projectorMax = Vector3.Max(lhs, projectorMax);
		Matrix4x4 matrix4x = projector.transform.worldToLocalMatrix * intersectedObjectTransform.localToWorldMatrix;
		Matrix4x4 localToWorldMatrix = intersectedObjectTransform.localToWorldMatrix;
		int num = triangles.Length;
		for (int i = 0; i < num; i += 3)
		{
			Vector3 vector = GClass1033.CrossWithNormalization(vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i]], vertices[triangles[i + 2]]);
			if (vector.x * normalized.x + vector.y * normalized.y + vector.z * normalized.z <= -0.01f && GClass1036.smethod_4(vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]], projectorMin, projectorMax))
			{
				Vector3[] array = new Vector3[]
				{
					matrix4x.MultiplyPoint(vertices[triangles[i]]),
					matrix4x.MultiplyPoint(vertices[triangles[i + 1]]),
					matrix4x.MultiplyPoint(vertices[triangles[i + 2]])
				};
				if (GClass1036.smethod_5(array[0], array[1], array[2]))
				{
					Vector3[] array2 = new Vector3[]
					{
						localToWorldMatrix.MultiplyPoint(vertices[triangles[i]]),
						localToWorldMatrix.MultiplyPoint(vertices[triangles[i + 1]]),
						localToWorldMatrix.MultiplyPoint(vertices[triangles[i + 2]])
					};
					Vector3[] array3 = new Vector3[]
					{
						relativeTransform.InverseTransformPoint(array2[0]),
						relativeTransform.InverseTransformPoint(array2[1]),
						relativeTransform.InverseTransformPoint(array2[2])
					};
					Vector3 vector2 = GClass1033.CrossWithNormalization(array3[0], array3[1], array3[0], array3[2]);
					Vector3[] normals = new Vector3[]
					{
						vector2,
						vector2,
						vector2
					};
					int[] triangleIndices = new int[]
					{
						triangles[i],
						triangles[i + 1],
						triangles[i + 2]
					};
					DecalMeshClass decalMeshClass2 = GClass1036.smethod_1(array, array2, triangleIndices, normals, decalUv, projector, projectionDirectionVector, offset, skinnedMeshBoneWeight, relativeTransform);
					if (decalMeshClass2 != null)
					{
						decalMeshClass += decalMeshClass2;
					}
					else
					{
						Vector3[] triangleEdges = new Vector3[]
						{
							array[0] - array[1],
							array[1] - array[2],
							array[2] - array[0]
						};
						if (GClass1036.smethod_3(array, triangleEdges))
						{
							DecalMeshClass rhs = GClass1036.smethod_2(array, array2, projectorPlanesRaysLocal, projectorEdgesSegmentsLocal, projector, projectionDirectionVector, decalUv, offset, triangleIndices, skinnedMesh, skinnedMeshBoneWeight, relativeTransform);
							decalMeshClass += rhs;
						}
					}
				}
			}
		}
		if (decalMeshClass == null)
		{
			return null;
		}
		decalMeshClass.Bones = skinnedMesh.bones;
		decalMeshClass.BindPoses = new Matrix4x4[skinnedMesh.sharedMesh.bindposes.Length];
		int num2 = 0;
		for (int j = 0; j < decalMeshClass.Bones.Length; j++)
		{
			Transform transform = decalMeshClass.Bones[j];
			decalMeshClass.BindPoses[num2] = transform.worldToLocalMatrix * relativeTransform.localToWorldMatrix;
			num2++;
		}
		decalMeshClass.ToMesh().RecalculateBounds();
		return decalMeshClass;
	}

	// Token: 0x060051F8 RID: 20984 RVA: 0x003D0D08 File Offset: 0x003CEF08
	public static DecalMeshClass smethod_1(Vector3[] triangleProjectorSpace, Vector3[] triangleWorldSpace, int[] triangleIndices, Vector3[] normals, Vector2[] decalUv, DecalProjector projector, Vector3 projectionDirectionVector, float offset, BoneWeight[] skinnedMeshBoneWeight, Transform relativeTransform)
	{
		if (Mathf.Abs(triangleProjectorSpace[0].x) <= 0.5f && Mathf.Abs(triangleProjectorSpace[0].y) <= 0.5f && Mathf.Abs(triangleProjectorSpace[0].z) <= 0.5f && Mathf.Abs(triangleProjectorSpace[1].x) <= 0.5f && Mathf.Abs(triangleProjectorSpace[1].y) <= 0.5f && Mathf.Abs(triangleProjectorSpace[1].z) <= 0.5f && Mathf.Abs(triangleProjectorSpace[2].x) <= 0.5f && Mathf.Abs(triangleProjectorSpace[2].y) <= 0.5f && Mathf.Abs(triangleProjectorSpace[2].z) <= 0.5f)
		{
			Vector3 a = -projectionDirectionVector;
			Vector3[] vertices = new Vector3[]
			{
				relativeTransform.InverseTransformPoint(triangleWorldSpace[0] + a * offset),
				relativeTransform.InverseTransformPoint(triangleWorldSpace[1] + a * offset),
				relativeTransform.InverseTransformPoint(triangleWorldSpace[2] + a * offset)
			};
			int[] triangles = new int[]
			{
				0,
				1,
				2
			};
			Vector2[] uv = new Vector2[]
			{
				DecalMeshClass.GetUv(triangleProjectorSpace[0], projector.ProjectionDirection, decalUv),
				DecalMeshClass.GetUv(triangleProjectorSpace[1], projector.ProjectionDirection, decalUv),
				DecalMeshClass.GetUv(triangleProjectorSpace[2], projector.ProjectionDirection, decalUv)
			};
			return new DecalMeshClass(vertices, triangles, normals, uv, null, null)
			{
				BoneWeights = new BoneWeight[]
				{
					skinnedMeshBoneWeight[triangleIndices[0]],
					skinnedMeshBoneWeight[triangleIndices[1]],
					skinnedMeshBoneWeight[triangleIndices[2]]
				}
			};
		}
		return null;
	}

	// Token: 0x060051F9 RID: 20985 RVA: 0x003D0F38 File Offset: 0x003CF138
	public static DecalMeshClass smethod_2(Vector3[] triangleProjectorSpace, Vector3[] triangleWorldSpace, Ray[] projectorPlanesRays, GStruct81[] projectorEdgesSegmentsLocal, DecalProjector projector, Vector3 projectionDirectionVector, Vector2[] decalUv, float offset, int[] triangleIndices, SkinnedMeshRenderer skinnedMeshRenderer, BoneWeight[] skinnedMeshBoneWeight, Transform relativeTransform)
	{
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<BoneWeight> list3 = new List<BoneWeight>();
		for (int i = 0; i < 3; i++)
		{
			if (Mathf.Abs(triangleProjectorSpace[i].x) <= 0.5f && Mathf.Abs(triangleProjectorSpace[i].y) <= 0.5f && Mathf.Abs(triangleProjectorSpace[i].z) <= 0.5f)
			{
				list.Add(projector.Transform.TransformPoint(triangleProjectorSpace[i]));
				list2.Add(triangleProjectorSpace[i]);
				list3.Add(skinnedMeshBoneWeight[triangleIndices[i]]);
			}
		}
		Vector3 normal = GClass1033.CrossWithNormalization(triangleWorldSpace[1], triangleWorldSpace[0], triangleWorldSpace[2], triangleWorldSpace[0]);
		GStruct81[] array = new GStruct81[]
		{
			new GStruct81(triangleProjectorSpace[1], triangleProjectorSpace[0]),
			new GStruct81(triangleProjectorSpace[2], triangleProjectorSpace[1]),
			new GStruct81(triangleProjectorSpace[0], triangleProjectorSpace[2])
		};
		float dot;
		float dot2;
		float dot3;
		Vector3 v;
		Vector3 v2;
		float invDenom;
		GClass1036.smethod_6(triangleProjectorSpace, out dot, out dot2, out dot3, out v, out v2, out invDenom);
		for (int j = 0; j < 6; j++)
		{
			for (int k = 0; k < 3; k++)
			{
				Vector3 direction = projectorPlanesRays[j].direction;
				Vector3 rhs = projectorPlanesRays[j].origin - array[k].StartPoint;
				float num = Vector3.Dot(direction, rhs);
				Vector3 vector = array[k].EndPoint - array[k].StartPoint;
				float num2 = Vector3.Dot(direction, vector);
				if (Math.Abs(num2) >= Mathf.Epsilon && Math.Abs(num) >= Mathf.Epsilon)
				{
					Vector3 vector2 = array[k].StartPoint + vector * num / num2;
					if (Vector3.Dot(array[k].StartPoint - vector2, array[k].EndPoint - vector2) < 0f && Mathf.Abs(vector2.x) <= 0.50001f && Mathf.Abs(vector2.y) <= 0.50001f && Mathf.Abs(vector2.z) <= 0.50001f)
					{
						list.Add(projector.Transform.TransformPoint(vector2));
						list2.Add(vector2);
						GClass1036.smethod_7(vector2, triangleProjectorSpace, projector.Transform, dot, dot2, dot3, v, v2, invDenom, list, list2, skinnedMeshRenderer, triangleIndices, list3, skinnedMeshBoneWeight, false);
					}
				}
			}
		}
		Vector3 lhs = GClass1033.CrossWithNormalization(triangleProjectorSpace[0], triangleProjectorSpace[1], triangleProjectorSpace[0], triangleProjectorSpace[2]);
		for (int l = 0; l < 12; l++)
		{
			Vector3 rhs2 = triangleProjectorSpace[0] - projectorEdgesSegmentsLocal[l].StartPoint;
			float num3 = Vector3.Dot(lhs, rhs2);
			Vector3 vector3 = projectorEdgesSegmentsLocal[l].EndPoint - projectorEdgesSegmentsLocal[l].StartPoint;
			float num4 = Vector3.Dot(lhs, vector3);
			if (Math.Abs(num4) >= Mathf.Epsilon && Math.Abs(num3) >= Mathf.Epsilon)
			{
				Vector3 vector4 = projectorEdgesSegmentsLocal[l].StartPoint + vector3 * num3 / num4;
				if (Vector3.Dot(projectorEdgesSegmentsLocal[l].StartPoint - vector4, projectorEdgesSegmentsLocal[l].EndPoint - vector4) < 0f)
				{
					GClass1036.smethod_7(vector4, triangleProjectorSpace, projector.Transform, dot, dot2, dot3, v, v2, invDenom, list, list2, skinnedMeshRenderer, triangleIndices, list3, skinnedMeshBoneWeight, true);
				}
			}
		}
		if (list.Count != list2.Count)
		{
			Debug.Log(list.Count.ToString() + " __ " + list2.Count.ToString());
		}
		if (list.Count <= 2)
		{
			return null;
		}
		return DecalMeshClass.MakeMesh(list, list2, normal, projector.ProjectionDirection, projector.ProjectionDirectionVector, decalUv, offset, false, list3, relativeTransform);
	}

	// Token: 0x060051FA RID: 20986 RVA: 0x003D1390 File Offset: 0x003CF590
	public static bool smethod_3(Vector3[] currentTriangleProjectorSpace, Vector3[] triangleEdges)
	{
		float[] array = new float[27];
		array[0] = triangleEdges[0].z;
		array[2] = -triangleEdges[0].x;
		array[3] = triangleEdges[1].z;
		array[5] = -triangleEdges[1].x;
		array[6] = triangleEdges[2].z;
		array[8] = -triangleEdges[2].x;
		array[10] = -triangleEdges[0].z;
		array[11] = triangleEdges[0].y;
		array[13] = -triangleEdges[1].z;
		array[14] = triangleEdges[1].y;
		array[16] = -triangleEdges[2].z;
		array[17] = triangleEdges[2].y;
		array[18] = -triangleEdges[0].y;
		array[19] = triangleEdges[0].x;
		array[21] = -triangleEdges[0].y;
		array[22] = triangleEdges[0].x;
		array[24] = -triangleEdges[2].y;
		array[25] = triangleEdges[2].x;
		float[] array2 = array;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				float[] array3 = new float[]
				{
					array2[j * 3 + 9 * i] * currentTriangleProjectorSpace[0].x + array2[j * 3 + 9 * i + 1] * currentTriangleProjectorSpace[0].y + array2[j * 3 + 9 * i + 2] * currentTriangleProjectorSpace[0].z,
					array2[j * 3 + 9 * i] * currentTriangleProjectorSpace[1].x + array2[j * 3 + 9 * i + 1] * currentTriangleProjectorSpace[1].y + array2[j * 3 + 9 * i + 2] * currentTriangleProjectorSpace[1].z,
					array2[j * 3 + 9 * i] * currentTriangleProjectorSpace[2].x + array2[j * 3 + 9 * i + 1] * currentTriangleProjectorSpace[2].y + array2[j * 3 + 9 * i + 2] * currentTriangleProjectorSpace[2].z
				};
				float num = (array3[0] < array3[1]) ? array3[0] : array3[1];
				num = ((num < array3[2]) ? num : array3[2]);
				float num2 = (array3[0] > array3[1]) ? array3[0] : array3[1];
				num2 = ((num2 > array3[2]) ? num2 : array3[2]);
				float num3 = 0.5f * Mathf.Abs(array2[j * 3 + 9 * i]) + 0.5f * Mathf.Abs(array2[j * 3 + 9 * i + 1]) + 0.5f * Mathf.Abs(array2[j * 3 + 9 * i + 2]);
				if (num > num3 || num2 < -num3)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060051FB RID: 20987 RVA: 0x003D1678 File Offset: 0x003CF878
	public static bool smethod_4(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 min, Vector3 max)
	{
		return (v1.x <= max.x || v2.x <= max.x || v3.x <= max.x) && (v1.x >= min.x || v2.x >= min.x || v3.x >= min.x) && (v1.y <= max.y || v2.y <= max.y || v3.y <= max.y) && (v1.y >= min.y || v2.y >= min.y || v3.y >= min.y) && (v1.z <= max.z || v2.z <= max.z || v3.z <= max.z) && (v1.z >= min.z || v2.z >= min.z || v3.z >= min.z);
	}

	// Token: 0x060051FC RID: 20988 RVA: 0x003D1798 File Offset: 0x003CF998
	public static bool smethod_5(Vector3 v1, Vector3 v2, Vector3 v3)
	{
		return (v1.x <= 0.5f || v2.x <= 0.5f || v3.x <= 0.5f) && (v1.x >= -0.5f || v2.x >= -0.5f || v3.x >= -0.5f) && (v1.y <= 0.5f || v2.y <= 0.5f || v3.y <= 0.5f) && (v1.y >= -0.5f || v2.y >= -0.5f || v3.y >= -0.5f) && (v1.z <= 0.5f || v2.z <= 0.5f || v3.z <= 0.5f) && (v1.z >= -0.5f || v2.z >= -0.5f || v3.z >= -0.5f);
	}

	// Token: 0x060051FD RID: 20989 RVA: 0x003D189C File Offset: 0x003CFA9C
	public static void smethod_6(Vector3[] triangleProjSpace, out float dot00, out float dot01, out float dot11, out Vector3 v0, out Vector3 v1, out float invDenom)
	{
		v0 = triangleProjSpace[1] - triangleProjSpace[0];
		v1 = triangleProjSpace[2] - triangleProjSpace[0];
		dot00 = Vector3.Dot(v0, v0);
		dot01 = Vector3.Dot(v0, v1);
		dot11 = Vector3.Dot(v1, v1);
		invDenom = 1f / (dot00 * dot11 - dot01 * dot01);
	}

	// Token: 0x060051FE RID: 20990 RVA: 0x003D1930 File Offset: 0x003CFB30
	public static void smethod_7(Vector3 point, Vector3[] triangleProjSpace, Transform proj, float dot00, float dot01, float dot11, Vector3 v0, Vector3 v1, float invDenom, List<Vector3> vertices, List<Vector3> projectorSpaceVerts, SkinnedMeshRenderer skm, int[] triangleIndices, List<BoneWeight> boneWeights, BoneWeight[] skinnedMeshBoneWeight, bool addToVerts)
	{
		Vector3 lhs = point - triangleProjSpace[0];
		float num = Vector3.Dot(lhs, v0);
		float num2 = Vector3.Dot(lhs, v1);
		float num3 = (dot11 * num - dot01 * num2) * invDenom;
		if (num3 < 0f && addToVerts)
		{
			return;
		}
		float num4 = (dot00 * num2 - dot01 * num) * invDenom;
		if (num4 < 0f && addToVerts)
		{
			return;
		}
		float num5 = 1f - num3 - num4;
		if ((num5 < 0f || num5 + num3 > 1f) && addToVerts)
		{
			return;
		}
		if (skm != null)
		{
			boneWeights.Add(GClass1036.smethod_8(triangleIndices, skinnedMeshBoneWeight, num5, num4, num4));
		}
		if (addToVerts)
		{
			vertices.Add(proj.TransformPoint(point));
			projectorSpaceVerts.Add(point);
		}
	}

	// Token: 0x060051FF RID: 20991 RVA: 0x001AEB3C File Offset: 0x001ACD3C
	public static BoneWeight smethod_8(int[] triangleIndices, BoneWeight[] skinnedMeshBoneWeight, float u, float w, float v)
	{
		if (u > w && u > v)
		{
			return skinnedMeshBoneWeight[triangleIndices[0]];
		}
		if (w > v)
		{
			return skinnedMeshBoneWeight[triangleIndices[1]];
		}
		return skinnedMeshBoneWeight[triangleIndices[2]];
	}
}
