using System;
using System.Collections.Generic;
using UnityEngine;

namespace Systems.Effects
{
	// Token: 0x0200099A RID: 2458
	public class TreePlaneLod : MonoBehaviour
	{
		// Token: 0x0600508B RID: 20619 RVA: 0x001AD992 File Offset: 0x001ABB92
		public void Awake()
		{
			TreePlaneLod.linkedList_0.AddLast(this);
		}

		// Token: 0x0600508C RID: 20620 RVA: 0x003C91C4 File Offset: 0x003C73C4
		public void Start()
		{
			if (TreePlaneLod.bool_0)
			{
				return;
			}
			TreePlaneLod.bool_0 = true;
			int count = TreePlaneLod.linkedList_0.Count;
			TreePlaneLod.treePlaneLod_0 = new TreePlaneLod[count];
			int num = 0;
			foreach (TreePlaneLod treePlaneLod in TreePlaneLod.linkedList_0)
			{
				TreePlaneLod.treePlaneLod_0[num] = treePlaneLod;
				treePlaneLod.int_1 = num++;
			}
			int num2 = count << 2;
			TreePlaneLod.vector3_0 = new Vector3[num2];
			TreePlaneLod.vector3_1 = new Vector3[num2];
			TreePlaneLod.vector4_0 = new Vector4[num2];
			TreePlaneLod.vector2_0 = new Vector2[num2];
			TreePlaneLod.vector2_1 = new Vector2[num2];
			TreePlaneLod.int_0 = new int[count * 6];
			int i = 0;
			int num3 = 0;
			while (i < count)
			{
				int num4 = i << 2;
				TreePlaneLod.int_0[num3++] = num4;
				TreePlaneLod.int_0[num3++] = num4 + 1;
				TreePlaneLod.int_0[num3++] = num4 + 2;
				TreePlaneLod.int_0[num3++] = num4 + 2;
				TreePlaneLod.int_0[num3++] = num4 + 3;
				TreePlaneLod.int_0[num3++] = num4;
				i++;
			}
			int j = 0;
			int num5 = 0;
			while (j < count)
			{
				TreePlaneLod treePlaneLod2 = TreePlaneLod.treePlaneLod_0[j];
				int num6 = num5++;
				int num7 = num5++;
				int num8 = num5++;
				int num9 = num5++;
				TreePlaneLod.vector2_0[num6] = new Vector2(0f, 0f);
				TreePlaneLod.vector2_0[num7] = new Vector2(0f, 1f);
				TreePlaneLod.vector2_0[num8] = new Vector2(1f, 1f);
				TreePlaneLod.vector2_0[num9] = new Vector2(1f, 0f);
				float y = treePlaneLod2.GetComponent<Renderer>().isVisible ? 0f : 1f;
				TreePlaneLod.vector2_1[num6] = new Vector2(-treePlaneLod2.Width, y);
				TreePlaneLod.vector2_1[num7] = new Vector2(-treePlaneLod2.Width, y);
				TreePlaneLod.vector2_1[num8] = new Vector2(treePlaneLod2.Width, y);
				TreePlaneLod.vector2_1[num9] = new Vector2(treePlaneLod2.Width, y);
				Vector3 position = treePlaneLod2.transform.position;
				Vector3 vector = new Vector3(position.x, position.y + treePlaneLod2.Height, position.z);
				TreePlaneLod.vector3_0[num6] = position;
				TreePlaneLod.vector3_0[num7] = vector;
				TreePlaneLod.vector3_0[num8] = vector;
				TreePlaneLod.vector3_0[num9] = position;
				TreePlaneLod.CalcBounds(position);
				j++;
			}
			TreePlaneLod.mesh_0 = new Mesh
			{
				vertices = TreePlaneLod.vector3_0,
				normals = TreePlaneLod.vector3_1,
				tangents = TreePlaneLod.vector4_0,
				uv = TreePlaneLod.vector2_0,
				uv2 = TreePlaneLod.vector2_1,
				triangles = TreePlaneLod.int_0,
				name = "TreePlaneLod _mesh"
			};
			TreePlaneLod.mesh_0.MarkDynamic();
			TreePlaneLod.mesh_0.bounds = new Bounds
			{
				min = TreePlaneLod.vector3_2 - new Vector3(50f, 50f, 50f),
				max = TreePlaneLod.vector3_3 + new Vector3(50f, 50f, 50f)
			};
			GameObject gameObject = new GameObject("TreesMesh");
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			Renderer renderer = gameObject.AddComponent<MeshRenderer>();
			meshFilter.mesh = TreePlaneLod.mesh_0;
			renderer.sharedMaterial = this.Mat;
		}

		// Token: 0x0600508D RID: 20621 RVA: 0x003C95AC File Offset: 0x003C77AC
		public static void CalcBounds(Vector3 position)
		{
			if (position.x < TreePlaneLod.vector3_2.x)
			{
				TreePlaneLod.vector3_2.x = position.x;
			}
			if (position.y < TreePlaneLod.vector3_2.y)
			{
				TreePlaneLod.vector3_2.y = position.y;
			}
			if (position.z < TreePlaneLod.vector3_2.z)
			{
				TreePlaneLod.vector3_2.z = position.z;
			}
			if (position.x > TreePlaneLod.vector3_3.x)
			{
				TreePlaneLod.vector3_3.x = position.x;
			}
			if (position.y > TreePlaneLod.vector3_3.y)
			{
				TreePlaneLod.vector3_3.y = position.y;
			}
			if (position.z > TreePlaneLod.vector3_3.z)
			{
				TreePlaneLod.vector3_3.z = position.z;
			}
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x001AD9A0 File Offset: 0x001ABBA0
		public static void UpdateMesh()
		{
			TreePlaneLod.mesh_0.uv2 = TreePlaneLod.vector2_1;
		}

		// Token: 0x0600508F RID: 20623 RVA: 0x003C9688 File Offset: 0x003C7888
		public void OnBecameVisible()
		{
			int num = this.int_1 << 2;
			TreePlaneLod.vector2_1[num++] = new Vector2(-this.Width, 0f);
			TreePlaneLod.vector2_1[num++] = new Vector2(-this.Width, 0f);
			TreePlaneLod.vector2_1[num++] = new Vector2(this.Width, 0f);
			TreePlaneLod.vector2_1[num] = new Vector2(this.Width, 0f);
			TreePlaneLod.UpdateMesh();
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x003C9720 File Offset: 0x003C7920
		public void OnBecameInvisible()
		{
			int num = this.int_1 << 2;
			TreePlaneLod.vector2_1[num++] = new Vector2(-this.Width, 1f);
			TreePlaneLod.vector2_1[num++] = new Vector2(-this.Width, 1f);
			TreePlaneLod.vector2_1[num++] = new Vector2(this.Width, 1f);
			TreePlaneLod.vector2_1[num] = new Vector2(this.Width, 1f);
			TreePlaneLod.UpdateMesh();
		}

		// Token: 0x0400472F RID: 18223
		private static LinkedList<TreePlaneLod> linkedList_0 = new LinkedList<TreePlaneLod>();

		// Token: 0x04004730 RID: 18224
		private static TreePlaneLod[] treePlaneLod_0;

		// Token: 0x04004731 RID: 18225
		private static Vector3[] vector3_0;

		// Token: 0x04004732 RID: 18226
		private static Vector3[] vector3_1;

		// Token: 0x04004733 RID: 18227
		private static Vector4[] vector4_0;

		// Token: 0x04004734 RID: 18228
		private static Vector2[] vector2_0;

		// Token: 0x04004735 RID: 18229
		private static Vector2[] vector2_1;

		// Token: 0x04004736 RID: 18230
		private static int[] int_0;

		// Token: 0x04004737 RID: 18231
		private static Mesh mesh_0;

		// Token: 0x04004738 RID: 18232
		private static Vector3 vector3_2 = Vector3.zero;

		// Token: 0x04004739 RID: 18233
		private static Vector3 vector3_3 = Vector3.zero;

		// Token: 0x0400473A RID: 18234
		private static bool bool_0 = false;

		// Token: 0x0400473B RID: 18235
		public float Height;

		// Token: 0x0400473C RID: 18236
		public float Width;

		// Token: 0x0400473D RID: 18237
		public Material Mat;

		// Token: 0x0400473E RID: 18238
		private int int_1;
	}
}
