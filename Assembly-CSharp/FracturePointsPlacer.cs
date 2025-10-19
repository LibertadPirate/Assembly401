using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000909 RID: 2313
public class FracturePointsPlacer : MonoBehaviour
{
	// Token: 0x06004AD7 RID: 19159 RVA: 0x003AB474 File Offset: 0x003A9674
	public static void PlacePoints(Transform hitTransform, Vector3 hitPoint, Vector3[] verts)
	{
		Vector3 vector = hitTransform.InverseTransformPoint(hitPoint);
		float num = 0.5f;
		float num2 = 0.02f;
		verts[0] = vector;
		verts[1] = new Vector3(-0.5f, -0.5f);
		verts[2] = new Vector3(-0.5f, num);
		verts[3] = new Vector3(num, -0.5f);
		verts[4] = new Vector3(num, num);
		for (int i = 5; i < verts.Length; i++)
		{
			Vector3 vector2 = UnityEngine.Random.insideUnitCircle;
			vector2 *= num2;
			vector2.x += UnityEngine.Random.value * num2 * 0.001f;
			vector2.y += UnityEngine.Random.value * num2 * 0.001f;
			vector2 += vector;
			if (Mathf.Abs(vector2.x) > num)
			{
				vector2.x %= num;
			}
			if (Mathf.Abs(vector2.y) > num)
			{
				vector2.y %= num;
			}
			if (Mathf.Abs(vector2.z) > num)
			{
				vector2.z %= num;
			}
			if (i % UnityEngine.Random.Range(3, 5) == 0)
			{
				num2 *= 2f;
			}
			verts[i] = vector2;
		}
		Array.Sort<Vector3>(verts, new Comparison<Vector3>(FracturePointsPlacer.Class661.class661_0.method_0));
		for (int j = 0; j < verts.Length; j++)
		{
			verts[j] = hitTransform.TransformPoint(verts[j]);
		}
	}

	// Token: 0x020025AB RID: 9643
	[CompilerGenerated]
	[Serializable]
	public class Class661
	{
		// Token: 0x0601178F RID: 71567 RVA: 0x00235938 File Offset: 0x00233B38
		public int method_0(Vector3 a, Vector3 b)
		{
			return a.y.CompareTo(b.y);
		}

		// Token: 0x0400DDB3 RID: 56755
		public static readonly FracturePointsPlacer.Class661 class661_0 = new FracturePointsPlacer.Class661();

		// Token: 0x0400DDB4 RID: 56756
		public static Comparison<Vector3> comparison_0;
	}
}
