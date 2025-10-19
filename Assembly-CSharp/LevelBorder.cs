using System;
using UnityEngine;

// Token: 0x0200078B RID: 1931
public class LevelBorder : MonoBehaviour
{
	// Token: 0x0600400D RID: 16397 RVA: 0x0036C52C File Offset: 0x0036A72C
	public GClass916 CreateConcaveBorder()
	{
		if (this.Points != null && this.Points.Length >= 2)
		{
			Vector3 position = base.transform.position;
			Vector2[] array = new Vector2[this.Points.Length + 1];
			array[0] = new Vector2(position.x, position.z);
			for (int i = 0; i < this.Points.Length; i++)
			{
				Vector3 vector = this.Points[i];
				array[i + 1] = new Vector2(vector.x, vector.z);
			}
			return GClass916.smethod_0(array);
		}
		return null;
	}

	// Token: 0x0600400E RID: 16398 RVA: 0x0036C5C8 File Offset: 0x0036A7C8
	public int PointIndex(Vector3 position, float precision = 0f)
	{
		if (this.Points != null && this.Points.Length != 0)
		{
			int result = -1;
			float num = float.MaxValue;
			for (int i = 0; i < this.Points.Length; i++)
			{
				float num2 = Vector3.SqrMagnitude(this.Points[i] - position);
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
			if (num > precision)
			{
				result = -1;
			}
			return result;
		}
		return -1;
	}

	// Token: 0x04003426 RID: 13350
	[Space]
	public Vector3[] Points;
}
