using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000906 RID: 2310
public class ConvexHull : MonoBehaviour
{
	// Token: 0x06004AC9 RID: 19145 RVA: 0x003AAAE8 File Offset: 0x003A8CE8
	public static int[] ComputeIncremental(Vector3[] points)
	{
		if (points.Length < 3)
		{
			return null;
		}
		GClass982.Points = points;
		GClass982 gclass = new GClass982(0, 1, 2);
		Vector3 p = ConvexHull.smethod_0(points, 3, gclass);
		if (gclass.IsVisible(p))
		{
			gclass.Flip();
		}
		GClass982 gclass2 = new GClass982(3, gclass.I0, gclass.I1);
		if (gclass2.IsVisible(p))
		{
			gclass2.Flip();
		}
		GClass982 gclass3 = new GClass982(3, gclass.I1, gclass.I2);
		if (gclass3.IsVisible(p))
		{
			gclass3.Flip();
		}
		GClass982 gclass4 = new GClass982(3, gclass.I2, gclass.I0);
		if (gclass4.IsVisible(p))
		{
			gclass4.Flip();
		}
		ConvexHull.list_0 = new List<GClass982>
		{
			gclass,
			gclass2,
			gclass3,
			gclass4
		};
		ConvexHull.list_1 = new List<GClass982>(points.Length);
		ConvexHull.list_2 = new List<GClass982>(points.Length);
		for (int i = 4; i < points.Length; i++)
		{
			Vector3 p2 = points[i];
			ConvexHull.list_1.Clear();
			for (int j = 0; j < ConvexHull.list_0.Count; j++)
			{
				if (ConvexHull.list_0[j].IsVisible(p2))
				{
					ConvexHull.list_1.Add(ConvexHull.list_0[j]);
				}
			}
			if (ConvexHull.list_1.Count != 0)
			{
				for (int k = 0; k < ConvexHull.list_1.Count; k++)
				{
					ConvexHull.list_0.Remove(ConvexHull.list_1[k]);
				}
				if (ConvexHull.list_1.Count == 1)
				{
					GClass982 gclass5 = ConvexHull.list_1[0];
					ConvexHull.list_0.Add(new GClass982(i, gclass5.I0, gclass5.I1));
					ConvexHull.list_0.Add(new GClass982(i, gclass5.I1, gclass5.I2));
					ConvexHull.list_0.Add(new GClass982(i, gclass5.I2, gclass5.I0));
				}
				else
				{
					if (ConvexHull.list_1.Count > 2000)
					{
						Debug.LogWarning("Visible faces is too big, " + ConvexHull.list_1.Count.ToString() + " cancelling operation.");
						return new int[0];
					}
					ConvexHull.list_2.Clear();
					for (int l = 0; l < ConvexHull.list_1.Count; l++)
					{
						ConvexHull.list_2.Add(new GClass982(i, ConvexHull.list_1[l].I0, ConvexHull.list_1[l].I1));
						ConvexHull.list_2.Add(new GClass982(i, ConvexHull.list_1[l].I1, ConvexHull.list_1[l].I2));
						ConvexHull.list_2.Add(new GClass982(i, ConvexHull.list_1[l].I2, ConvexHull.list_1[l].I0));
					}
					if (ConvexHull.list_2.Count > 8000)
					{
						Debug.LogWarning("Temp faces is too big, " + ConvexHull.list_2.Count.ToString() + " cancelling operation.");
						return new int[0];
					}
					int m = 0;
					IL_34F:
					while (m < ConvexHull.list_2.Count)
					{
						GClass982 gclass6 = ConvexHull.list_2[m];
						for (int n = 0; n < ConvexHull.list_2.Count; n++)
						{
							if (gclass6 != ConvexHull.list_2[n] && gclass6.IsVisible(ConvexHull.list_2[n].Centroid))
							{
								gclass6 = null;
								IL_339:
								if (gclass6 != null)
								{
									ConvexHull.list_0.Add(gclass6);
								}
								m++;
								goto IL_34F;
							}
						}
						goto IL_339;
					}
				}
			}
		}
		int[] array = new int[ConvexHull.list_0.Count * 3];
		int num = 0;
		for (int num2 = 0; num2 < ConvexHull.list_0.Count; num2++)
		{
			int[] array2 = array;
			int num3 = num;
			int num4 = num3 + 1;
			int i2 = ConvexHull.list_0[num2].I0;
			array2[num3] = i2;
			int[] array3 = array;
			int num5 = num4;
			int num6 = num5 + 1;
			int i3 = ConvexHull.list_0[num2].I1;
			array3[num5] = i3;
			int[] array4 = array;
			int num7 = num6;
			num = num7 + 1;
			int i4 = ConvexHull.list_0[num2].I2;
			array4[num7] = i4;
		}
		return array;
	}

	// Token: 0x06004ACA RID: 19146 RVA: 0x003AAF64 File Offset: 0x003A9164
	public static Vector3 smethod_0(Vector3[] points, int index, GClass982 face)
	{
		return (points[index] + points[face.I0] + points[face.I1] + points[face.I2]) / 4f;
	}

	// Token: 0x04004167 RID: 16743
	private static List<GClass982> list_0;

	// Token: 0x04004168 RID: 16744
	private static List<GClass982> list_1;

	// Token: 0x04004169 RID: 16745
	private static List<GClass982> list_2;
}
