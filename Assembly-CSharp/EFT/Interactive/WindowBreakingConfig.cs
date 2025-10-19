using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D26 RID: 7462
	public class WindowBreakingConfig : ScriptableObject
	{
		// Token: 0x0600E47D RID: 58493 RVA: 0x0020FEDA File Offset: 0x0020E0DA
		public void OnValidate()
		{
		}

		// Token: 0x0600E47E RID: 58494 RVA: 0x005A4E90 File Offset: 0x005A3090
		public static Mesh GenerateMesh(Vector2[] points, Vector2 center, float halfWith)
		{
			if (points != null && points.Length >= 3)
			{
				int num = points.Length - 2;
				int num2 = points.Length << 1;
				int[] array = new int[(num2 + (num << 1)) * 3];
				Vector3[] array2 = new Vector3[num2];
				Vector3[] array3 = new Vector3[array2.Length];
				int num3 = num * 3;
				int num4 = points.Length;
				int i = 2;
				int num5 = 0;
				while (i < num4)
				{
					int num6 = num5++;
					int num7 = num5++;
					int num8 = num5++;
					array[num6] = 0;
					array[num8] = i - 1;
					array[num7] = i;
					array[num6 + num3] = num4;
					array[num7 + num3] = i - 1 + num4;
					array[num8 + num3] = i + num4;
					i++;
				}
				int num9 = num4 - 1;
				int j = 0;
				int num10 = num3 << 1;
				while (j < num4)
				{
					int num11 = j;
					int num12 = j + 1;
					int num13 = j + num4;
					int num14 = num13 + 1;
					if (j == num9)
					{
						num12 -= num4;
						num14 -= num4;
					}
					array[num10++] = num11;
					array[num10++] = num12;
					array[num10++] = num14;
					array[num10++] = num14;
					array[num10++] = num13;
					array[num10++] = num11;
					j++;
				}
				for (int k = 0; k < num4; k++)
				{
					Vector2 vector = points[k] - center;
					array2[k] = new Vector3(vector.x, vector.y, halfWith);
					array2[k + num4] = new Vector3(vector.x, vector.y, -halfWith);
					array3[k] = new Vector3(0f, 0f, 1f);
					array3[k + num4] = new Vector3(0f, 0f, -1f);
				}
				return new Mesh
				{
					vertices = array2,
					triangles = array,
					normals = array3,
					name = "WindowBreakingConfig GenerateMesh"
				};
			}
			return null;
		}

		// Token: 0x0600E47F RID: 58495 RVA: 0x005A5094 File Offset: 0x005A3294
		public static Mesh GenerateMesh(Vector2[] points, Vector2 center, bool swap, Vector2 uvMult, Vector2 uvAdd, Vector2 zSurfs)
		{
			if (points != null && points.Length >= 3)
			{
				int num = points.Length - 2;
				int num2 = points.Length << 1;
				int[] array = new int[(num2 + (num << 1)) * 3];
				Vector3[] array2 = new Vector3[num2];
				Vector3[] array3 = new Vector3[array2.Length];
				Vector2[] array4 = new Vector2[array2.Length];
				int num3 = num * 3;
				int num4 = points.Length;
				int i = 2;
				int num5 = 0;
				while (i < num4)
				{
					int num6 = num5++;
					int num7 = num5++;
					int num8 = num5++;
					array[num6] = 0;
					array[num8] = i - 1;
					array[num7] = i;
					array[num6 + num3] = num4;
					array[num7 + num3] = i - 1 + num4;
					array[num8 + num3] = i + num4;
					i++;
				}
				int num9 = num4 - 1;
				int j = 0;
				int num10 = num3 << 1;
				while (j < num4)
				{
					int num11 = j;
					int num12 = j + 1;
					int num13 = j + num4;
					int num14 = num13 + 1;
					if (j == num9)
					{
						num12 -= num4;
						num14 -= num4;
					}
					array[num10++] = num11;
					array[num10++] = num12;
					array[num10++] = num14;
					array[num10++] = num14;
					array[num10++] = num13;
					array[num10++] = num11;
					j++;
				}
				for (int k = 0; k < num4; k++)
				{
					int num15 = k + num4;
					Vector2 vector = points[k] - center;
					array2[k] = new Vector3(vector.x, vector.y, zSurfs.x);
					array2[num15] = new Vector3(vector.x, vector.y, zSurfs.y);
					array3[k] = new Vector3(0f, 0f, 1f);
					array3[num15] = new Vector3(0f, 0f, -1f);
					vector = points[k];
					array4[k] = Vector2.Scale(vector, uvMult) + uvAdd;
					array4[num15] = array4[k];
				}
				return new Mesh
				{
					vertices = array2,
					triangles = array,
					normals = array3,
					uv = array4,
					name = "WindowBreakingConfig GenerateMesh"
				};
			}
			return null;
		}

		// Token: 0x0600E480 RID: 58496 RVA: 0x005A52E8 File Offset: 0x005A34E8
		public static WindowBreakingConfig.GClass3720 GenerateMeshPice(Vector2[] points, bool swap, Vector2 uvMult, Vector2 uvAdd, Vector2 zSurfs, float edgesWidth)
		{
			if (points != null && points.Length >= 3)
			{
				if (WindowBreakingConfig.vector2_0 == null)
				{
					WindowBreakingConfig.vector2_0 = WindowBreakingConfig.smethod_11(128);
				}
				int num = points.Length - 2;
				int num2 = points.Length << 1;
				int[] array = new int[(num2 + (num << 1)) * 3];
				Vector3[] array2 = new Vector3[num2];
				Vector3[] array3 = new Vector3[array2.Length];
				Vector2[] array4 = new Vector2[array2.Length];
				int num3 = num * 3;
				int num4 = points.Length;
				int i = 2;
				int num5 = 0;
				while (i < num4)
				{
					int num6 = num5++;
					int num7 = num5++;
					int num8 = num5++;
					array[num6] = 0;
					array[num8] = i - 1;
					array[num7] = i;
					array[num6 + num3] = num4;
					array[num7 + num3] = i - 1 + num4;
					array[num8 + num3] = i + num4;
					i++;
				}
				int num9 = num4 - 1;
				int j = 0;
				int num10 = num3 << 1;
				while (j < num4)
				{
					int num11 = j;
					int num12 = j + 1;
					int num13 = j + num4;
					int num14 = num13 + 1;
					if (j == num9)
					{
						num12 -= num4;
						num14 -= num4;
					}
					array[num10++] = num11;
					array[num10++] = num12;
					array[num10++] = num14;
					array[num10++] = num14;
					array[num10++] = num13;
					array[num10++] = num11;
					j++;
				}
				for (int k = 0; k < num4; k++)
				{
					int num15 = k + num4;
					Vector2 vector = points[k];
					float num16 = Math.Max(0f, edgesWidth - Math.Abs(vector.x) * edgesWidth);
					float num17 = Math.Max(0f, edgesWidth - Math.Abs(vector.y) * edgesWidth);
					Vector2 vector2 = WindowBreakingConfig.vector2_0[WindowBreakingConfig.int_1++ % 128];
					array2[k] = new Vector3(vector.x, vector.y, zSurfs.x);
					array2[num15] = new Vector3(vector.x + vector2.x * num16, vector.y + vector2.y * num17, zSurfs.y);
					array3[k] = new Vector3(0f, 0f, -1f);
					array3[num15] = new Vector3(0f, 0f, 1f);
					array4[k] = Vector2.Scale(vector, uvMult) + uvAdd;
					array4[num15] = array4[k];
				}
				return new WindowBreakingConfig.GClass3720
				{
					Vertices = array2,
					Triangles = array,
					Normals = array3,
					Uv = array4
				};
			}
			return null;
		}

		// Token: 0x0600E481 RID: 58497 RVA: 0x005A55A8 File Offset: 0x005A37A8
		public static Mesh CombineMeshPieces(WindowBreakingConfig.GClass3720[] pieces)
		{
			int num = 0;
			int num2 = 0;
			foreach (WindowBreakingConfig.GClass3720 gclass in pieces)
			{
				num += gclass.Vertices.Length;
				num2 += gclass.Triangles.Length;
			}
			int[] array = new int[num2];
			Vector3[] array2 = new Vector3[num];
			Vector3[] array3 = new Vector3[num];
			Vector2[] array4 = new Vector2[num];
			int num3 = 0;
			int num4 = 0;
			foreach (WindowBreakingConfig.GClass3720 gclass2 in pieces)
			{
				gclass2.Vertices.CopyTo(array2, num3);
				gclass2.Normals.CopyTo(array3, num3);
				gclass2.Uv.CopyTo(array4, num3);
				for (int k = 0; k < gclass2.Triangles.Length; k++)
				{
					array[num4++] = gclass2.Triangles[k] + num3;
				}
				num3 += gclass2.Vertices.Length;
			}
			return new Mesh
			{
				vertices = array2,
				triangles = array,
				normals = array3,
				uv = array4,
				name = "WindowBreakingConfig CombineMeshPieces"
			};
		}

		// Token: 0x0600E482 RID: 58498 RVA: 0x005A56C0 File Offset: 0x005A38C0
		public static WindowBreakingConfig.Polygon GetPolygonFormMesh(Mesh mesh, float scale)
		{
			Vector3[] vertices = mesh.vertices;
			int[] triangles = mesh.triangles;
			int index;
			int index2;
			WindowBreakingConfig.smethod_10(vertices, out index, out index2);
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] *= scale;
			}
			HashSet<int>[] array = new HashSet<int>[vertices.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new HashSet<int>();
			}
			int num = triangles.Length / 3;
			int k = 0;
			int num2 = 0;
			while (k < num)
			{
				int num3 = triangles[num2++];
				int num4 = triangles[num2++];
				int num5 = triangles[num2++];
				if (!array[num3].Add(num4))
				{
					array[num3].Remove(num4);
				}
				if (!array[num3].Add(num5))
				{
					array[num3].Remove(num5);
				}
				if (!array[num4].Add(num3))
				{
					array[num4].Remove(num3);
				}
				if (!array[num4].Add(num5))
				{
					array[num4].Remove(num5);
				}
				if (!array[num5].Add(num3))
				{
					array[num5].Remove(num3);
				}
				if (!array[num5].Add(num4))
				{
					array[num5].Remove(num4);
				}
				k++;
			}
			Vector2 a = Vector3.zero;
			foreach (Vector3 vector in vertices)
			{
				a += new Vector2(vector[index], vector[index2]);
			}
			a /= (float)vertices.Length;
			int[] array3 = new int[vertices.Length];
			array3[0] = 0;
			int[] array4 = new int[2];
			array[0].CopyTo(array4);
			array3[1] = array4[0];
			Vector2 b = new Vector2(vertices[0][index], vertices[0][index2]);
			Vector2 vector2 = new Vector2(vertices[array4[0]][index], vertices[array4[0]][index2]) - b;
			vector2 = new Vector2(vector2.y, -vector2.x);
			Vector2 rhs = a - b;
			if (Vector2.Dot(vector2, rhs) < 0f)
			{
				array3[1] = array4[0];
			}
			else
			{
				array3[1] = array4[1];
			}
			for (int m = 2; m < array3.Length; m++)
			{
				int num6 = array3[m - 1];
				int num7 = array3[m - 2];
				int[] array5 = new int[2];
				array[num6].CopyTo(array5);
				if (array5[0] == num7)
				{
					array3[m] = array5[1];
				}
				else if (array5[1] == num7)
				{
					array3[m] = array5[0];
				}
				else
				{
					Debug.Log("Error");
				}
			}
			Vector2[] array6 = new Vector2[vertices.Length];
			for (int n = 0; n < array6.Length; n++)
			{
				Vector3 vector3 = vertices[array3[n]];
				array6[n] = new Vector2(vector3[index], vector3[index2]);
			}
			return new WindowBreakingConfig.Polygon(array6, WindowBreakingConfig.smethod_9(array6));
		}

		// Token: 0x0600E483 RID: 58499 RVA: 0x005A59F0 File Offset: 0x005A3BF0
		public static int smethod_0(ref Vector2 p0, ref Vector2 p1, Vector4 box)
		{
			Vector2 vector = p1 - p0;
			bool flag = true;
			if (p0.x < box.x)
			{
				if (p1.x < box.x)
				{
					return -1;
				}
				p0 = new Vector2(box.x, p0.y + vector.y * (box.x - p0.x) / vector.x);
				flag = false;
			}
			if (p0.x > box.z)
			{
				if (p1.x > box.z)
				{
					return -1;
				}
				p0 = new Vector2(box.z, p0.y + vector.y * (box.z - p0.x) / vector.x);
				flag = false;
			}
			if (p0.y < box.y)
			{
				if (p1.y < box.y)
				{
					return -1;
				}
				p0 = new Vector2(p0.x + vector.x * (box.y - p0.y) / vector.y, box.y);
				flag = false;
			}
			if (p0.y > box.w)
			{
				if (p1.y > box.w)
				{
					return -1;
				}
				p0 = new Vector2(p0.x + vector.x * (box.w - p0.y) / vector.y, box.w);
				flag = false;
			}
			if (p1.x < box.x)
			{
				p1 = new Vector2(box.x, p1.y + vector.y * (box.x - p1.x) / vector.x);
				flag = false;
			}
			if (p1.x > box.z)
			{
				p1 = new Vector2(box.z, p1.y + vector.y * (box.z - p1.x) / vector.x);
				flag = false;
			}
			if (p1.y < box.y)
			{
				p1 = new Vector2(p1.x + vector.x * (box.y - p1.y) / vector.y, box.y);
				flag = false;
			}
			if (p1.y > box.w)
			{
				p1 = new Vector2(p1.x + vector.x * (box.w - p1.y) / vector.y, box.w);
				flag = false;
			}
			if (!flag)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0600E484 RID: 58500 RVA: 0x005A5C70 File Offset: 0x005A3E70
		public static int smethod_1(ref Vector2 p0, ref Vector2 p1, bool xAxis, bool positive, float value)
		{
			Vector2 vector = p1 - p0;
			int index = xAxis ? 0 : 1;
			int index2 = xAxis ? 1 : 0;
			bool flag = positive ? (p0[index] < value) : (p0[index] > value);
			bool flag2 = positive ? (p1[index] < value) : (p1[index] > value);
			if (flag)
			{
				if (flag2)
				{
					return -1;
				}
				p0[index2] += vector[index2] * (value - p0[index]) / vector[index];
				p0[index] = value;
				return 0;
			}
			else
			{
				if (flag2)
				{
					p1[index2] += vector[index2] * (value - p1[index]) / vector[index];
					p1[index] = value;
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x0600E485 RID: 58501 RVA: 0x005A5D50 File Offset: 0x005A3F50
		public static Vector2 smethod_2(Vector2 pIn, Vector2 pOut, bool xAxis, float value)
		{
			Vector2 vector = pOut - pIn;
			if (xAxis)
			{
				pOut.y += vector.y * (value - pOut.x) / vector.x;
				pOut.x = value;
			}
			else
			{
				pOut.x += vector.x * (value - pOut.y) / vector.y;
				pOut.y = value;
			}
			return pOut;
		}

		// Token: 0x0600E486 RID: 58502 RVA: 0x005A5DC4 File Offset: 0x005A3FC4
		public static void smethod_3(List<Vector2> newList, List<Vector2> points, bool xAxis, bool positive, float value)
		{
			int count = points.Count;
			Vector2 vector = points[count - 1];
			int index = xAxis ? 0 : 1;
			bool flag = positive == vector[index] < value;
			for (int i = 0; i < count; i++)
			{
				Vector2 vector2 = points[i];
				bool flag2 = positive == vector2[index] < value;
				if (flag == flag2)
				{
					if (!flag2)
					{
						newList.Add(vector2);
					}
				}
				else if (flag2)
				{
					newList.Add(WindowBreakingConfig.smethod_2(vector, vector2, xAxis, value));
				}
				else
				{
					newList.Add(WindowBreakingConfig.smethod_2(vector2, vector, xAxis, value));
					newList.Add(vector2);
				}
				vector = vector2;
				flag = flag2;
			}
		}

		// Token: 0x0600E487 RID: 58503 RVA: 0x005A5E70 File Offset: 0x005A4070
		public static Vector2 GetXAxis(float angle)
		{
			float f = angle * 6.2831855f;
			float y = Mathf.Sin(f);
			return new Vector2(Mathf.Cos(f), y);
		}

		// Token: 0x0600E488 RID: 58504 RVA: 0x005A5E98 File Offset: 0x005A4098
		public static Vector2[] smethod_4(Vector2[] points, Vector2 xAxis)
		{
			Vector2[] array = new Vector2[points.Length];
			float x = xAxis.x;
			float y = xAxis.y;
			float num = -y;
			for (int i = 0; i < points.Length; i++)
			{
				float x2 = points[i].x;
				float y2 = points[i].y;
				array[i].x = x2 * x + y2 * num;
				array[i].y = x2 * y + y2 * x;
			}
			return array;
		}

		// Token: 0x0600E489 RID: 58505 RVA: 0x005A5F1C File Offset: 0x005A411C
		public static Vector2[] smethod_5(Vector2[] points, Vector4 box, out bool noIntersects)
		{
			List<Vector2> list = points.ToList<Vector2>();
			noIntersects = true;
			bool flag = true;
			int num = WindowBreakingConfig.smethod_7(list, true, true, box.x);
			if (num == 0)
			{
				List<Vector2> list2 = WindowBreakingConfig.list_0;
				list2.Clear();
				WindowBreakingConfig.smethod_3(list2, list, true, true, box.x);
				list = list2;
				flag = false;
				noIntersects = false;
			}
			else if (num == -1)
			{
				return null;
			}
			num = WindowBreakingConfig.smethod_7(list, true, false, box.z);
			if (num == 0)
			{
				List<Vector2> list3 = flag ? WindowBreakingConfig.list_0 : WindowBreakingConfig.list_1;
				list3.Clear();
				WindowBreakingConfig.smethod_3(list3, list, true, false, box.z);
				list = list3;
				flag = !flag;
				noIntersects = false;
			}
			else if (num == -1)
			{
				return null;
			}
			num = WindowBreakingConfig.smethod_7(list, false, true, box.y);
			if (num == 0)
			{
				List<Vector2> list4 = flag ? WindowBreakingConfig.list_0 : WindowBreakingConfig.list_1;
				list4.Clear();
				WindowBreakingConfig.smethod_3(list4, list, false, true, box.y);
				list = list4;
				flag = !flag;
				noIntersects = false;
			}
			else if (num == -1)
			{
				return null;
			}
			num = WindowBreakingConfig.smethod_7(list, false, false, box.w);
			if (num == 0)
			{
				List<Vector2> list5 = flag ? WindowBreakingConfig.list_0 : WindowBreakingConfig.list_1;
				list5.Clear();
				WindowBreakingConfig.smethod_3(list5, list, false, false, box.w);
				list = list5;
				noIntersects = false;
			}
			else if (num == -1)
			{
				return null;
			}
			if (!noIntersects)
			{
				points = new Vector2[list.Count];
				list.CopyTo(points, 0);
			}
			return points;
		}

		// Token: 0x0600E48A RID: 58506 RVA: 0x005A605C File Offset: 0x005A425C
		public static int smethod_6(Vector2[] points, Vector4 box)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (Vector2 vector in points)
			{
				if (vector.x < box.x)
				{
					flag = true;
				}
				else if (vector.x > box.z)
				{
					flag = true;
				}
				else if (vector.y < box.y)
				{
					flag = true;
				}
				else if (vector.y > box.w)
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
			}
			if (!flag)
			{
				return 1;
			}
			if (!flag2)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0600E48B RID: 58507 RVA: 0x005A60D8 File Offset: 0x005A42D8
		public static int smethod_7(List<Vector2> points, bool xAxis, bool positive, float value)
		{
			bool flag = false;
			bool flag2 = false;
			if (xAxis)
			{
				for (int i = 0; i < points.Count; i++)
				{
					if (points[i].x < value)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			else
			{
				for (int j = 0; j < points.Count; j++)
				{
					if (points[j].y < value)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			if (positive)
			{
				bool flag3 = flag2;
				flag2 = flag;
				flag = flag3;
			}
			if (!flag2)
			{
				return 1;
			}
			if (!flag)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0600E48C RID: 58508 RVA: 0x005A614C File Offset: 0x005A434C
		public static int[] smethod_8(Vector2[] points)
		{
			int num = points.Length - 2;
			int[] array = new int[num + (num << 1)];
			int i = 2;
			int num2 = 0;
			while (i < points.Length)
			{
				array[num2++] = 0;
				array[num2++] = i - 1;
				array[num2++] = i;
				i++;
			}
			return array;
		}

		// Token: 0x0600E48D RID: 58509 RVA: 0x005A6194 File Offset: 0x005A4394
		public static float smethod_9(Vector2[] points)
		{
			float num = 0f;
			for (int i = 0; i < points.Length; i++)
			{
				Vector2 vector = points[i];
				Vector2 vector2 = points[(i + 1) % points.Length];
				float num2 = vector2.x - vector.x;
				float num3 = (vector2.y + vector.y) * 0.5f;
				num += num2 * num3;
			}
			return num;
		}

		// Token: 0x0600E48E RID: 58510 RVA: 0x005A61F4 File Offset: 0x005A43F4
		public static void smethod_10(Vector3[] points, out int axisX, out int axisY)
		{
			Vector3 vector = points[0];
			Vector3 vector2 = points[0];
			foreach (Vector3 rhs in points)
			{
				vector = Vector3.Min(vector, rhs);
				vector2 = Vector3.Max(vector2, rhs);
			}
			WindowBreakingConfig.DetectPlane(vector2 - vector, out axisX, out axisY);
		}

		// Token: 0x0600E48F RID: 58511 RVA: 0x005A624C File Offset: 0x005A444C
		public static void DetectPlane(Vector3 size, out int axisX, out int axisY)
		{
			int num = 0;
			WindowBreakingConfig.DetectPlane(size, out axisX, out axisY, out num);
		}

		// Token: 0x0600E490 RID: 58512 RVA: 0x005A6268 File Offset: 0x005A4468
		public static void DetectPlane(Vector3 size, out int axisX, out int axisY, out int axisZ)
		{
			int num = 0;
			float num2 = size[0];
			for (int i = 1; i < 3; i++)
			{
				if (size[i] < num2)
				{
					num = i;
					num2 = size[i];
				}
			}
			axisZ = num;
			if (axisZ == 0)
			{
				axisX = 1;
				axisY = 2;
				return;
			}
			if (axisZ == 1)
			{
				axisX = 0;
				axisY = 2;
				return;
			}
			axisX = 0;
			axisY = 1;
		}

		// Token: 0x0600E491 RID: 58513 RVA: 0x005A62C4 File Offset: 0x005A44C4
		public static Vector2[] smethod_11(int count)
		{
			Vector2[] array = new Vector2[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = UnityEngine.Random.insideUnitCircle.normalized;
			}
			return array;
		}

		// Token: 0x0400ACA7 RID: 44199
		private static readonly List<Vector2> list_0 = new List<Vector2>(512);

		// Token: 0x0400ACA8 RID: 44200
		private static readonly List<Vector2> list_1 = new List<Vector2>(512);

		// Token: 0x0400ACA9 RID: 44201
		public WindowBreakingConfig.Crack[] Cracks;

		// Token: 0x0400ACAA RID: 44202
		private const int int_0 = 128;

		// Token: 0x0400ACAB RID: 44203
		private static Vector2[] vector2_0;

		// Token: 0x0400ACAC RID: 44204
		private static int int_1;

		// Token: 0x02003392 RID: 13202
		[Serializable]
		public class Polygon
		{
			// Token: 0x060148AF RID: 84143 RVA: 0x00257021 File Offset: 0x00255221
			public Polygon(Vector2[] points, float mass)
			{
				this.Points = points;
				this.Mass = mass;
			}

			// Token: 0x060148B0 RID: 84144 RVA: 0x006F1868 File Offset: 0x006EFA68
			public WindowBreakingConfig.Polygon CutPolygon(Vector4 box)
			{
				bool flag;
				return new WindowBreakingConfig.Polygon(WindowBreakingConfig.smethod_5(this.Points, box, out flag), this.Mass)
				{
					Intersects = !flag
				};
			}

			// Token: 0x060148B1 RID: 84145 RVA: 0x006F1898 File Offset: 0x006EFA98
			public WindowBreakingConfig.Polygon CutPolygon(Vector4 box, Vector2 xAxis)
			{
				bool flag;
				return new WindowBreakingConfig.Polygon(WindowBreakingConfig.smethod_5(WindowBreakingConfig.smethod_4(this.Points, xAxis), box, out flag), this.Mass)
				{
					Intersects = !flag
				};
			}

			// Token: 0x060148B2 RID: 84146 RVA: 0x006F18D0 File Offset: 0x006EFAD0
			public void DebugDraw(Color color)
			{
				if (this.Points != null && this.Points.Length >= 3)
				{
					Vector2 v = this.Points[this.Points.Length - 1];
					for (int i = 0; i < this.Points.Length; i++)
					{
						Debug.DrawLine(v, this.Points[i], color);
						v = this.Points[i];
					}
					return;
				}
			}

			// Token: 0x0401134D RID: 70477
			public Vector2[] Points;

			// Token: 0x0401134E RID: 70478
			public float[] Distances;

			// Token: 0x0401134F RID: 70479
			public float[] RandomRanges;

			// Token: 0x04011350 RID: 70480
			public float Mass;

			// Token: 0x04011351 RID: 70481
			public bool Intersects;
		}

		// Token: 0x02003393 RID: 13203
		[Serializable]
		public class Crack
		{
			// Token: 0x04011352 RID: 70482
			public WindowBreakingConfig.Polygon[] Polygons;

			// Token: 0x04011353 RID: 70483
			public bool GetFromSelectedMeshes;

			// Token: 0x04011354 RID: 70484
			public float Scale = 1f;

			// Token: 0x04011355 RID: 70485
			public GameObject Glass;
		}

		// Token: 0x02003394 RID: 13204
		public class GClass3720
		{
			// Token: 0x060148B4 RID: 84148 RVA: 0x006F1944 File Offset: 0x006EFB44
			public Mesh GetMesh(Vector2 center)
			{
				Vector3[] array = new Vector3[this.Vertices.Length];
				for (int i = 0; i < array.Length; i++)
				{
					Vector3 vector = this.Vertices[i];
					array[i] = new Vector3(vector.x - center.x, vector.y - center.y, vector.z);
				}
				return new Mesh
				{
					vertices = array,
					triangles = this.Triangles,
					normals = this.Normals,
					uv = this.Uv,
					name = "WindowBreakingConfig GetMesh"
				};
			}

			// Token: 0x04011356 RID: 70486
			public int[] Triangles;

			// Token: 0x04011357 RID: 70487
			public Vector3[] Vertices;

			// Token: 0x04011358 RID: 70488
			public Vector3[] Normals;

			// Token: 0x04011359 RID: 70489
			public Vector2[] Uv;
		}
	}
}
