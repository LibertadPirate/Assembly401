using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02001BC9 RID: 7113
public abstract class GClass3583
{
	// Token: 0x0600D7C1 RID: 55233 RVA: 0x00577AC0 File Offset: 0x00575CC0
	public static void Ground(this Transform transform, bool useNavMesh = true, float maxDistance = 10f)
	{
		Vector3 position = transform.position;
		Vector3 eulerAngles = transform.eulerAngles;
		if (GClass3583.Ground(ref position, ref eulerAngles))
		{
			transform.position = position;
			transform.eulerAngles = eulerAngles;
		}
		NavMeshHit navMeshHit;
		if (useNavMesh && NavMesh.SamplePosition(transform.position, out navMeshHit, maxDistance, -1))
		{
			transform.position = navMeshHit.position;
		}
	}

	// Token: 0x0600D7C2 RID: 55234 RVA: 0x00577B18 File Offset: 0x00575D18
	public static bool Ground(ref Vector3 position, ref Vector3 rotation)
	{
		bool flag = GClass3583.smethod_0(ref rotation.y);
		if (Math.Abs(rotation.x) > 0.0001f || Math.Abs(rotation.z) > 0.0001f)
		{
			rotation.x = 0f;
			rotation.z = 0f;
			flag = true;
		}
		bool flag2 = GClass3583.smethod_0(ref position.x) | GClass3583.smethod_0(ref position.y) | GClass3583.smethod_0(ref position.z);
		bool flag3 = GClass3583.Ground(ref position);
		return flag || flag2 || flag3;
	}

	// Token: 0x0600D7C3 RID: 55235 RVA: 0x00577BA4 File Offset: 0x00575DA4
	public static bool Ground(ref Vector3 position)
	{
		RaycastHit raycastHit;
		if (!Physics.Raycast(position, Vector3.down, out raycastHit, 10f, LayerMaskClass.PlayerStaticCollisionsMask))
		{
			Vector3 origin = position;
			bool flag = false;
			int num = 0;
			while (!flag && num < 10)
			{
				origin.y += 1f;
				if (Physics.Raycast(origin, Vector3.down, out raycastHit, 10f, LayerMaskClass.PlayerStaticCollisionsMask))
				{
					flag = true;
				}
				else
				{
					num++;
				}
			}
			if (!flag)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Very strange spawn area position x:",
					position.x.ToString(),
					" y:",
					position.y.ToString(),
					" z:",
					position.z.ToString()
				}));
				return false;
			}
		}
		float num2 = position.y - raycastHit.point.y;
		if (0.01f <= num2 && num2 <= 0.11f)
		{
			return false;
		}
		position.y = (float)Math.Round((double)(raycastHit.point.y + 0.1f), 2);
		return true;
	}

	// Token: 0x0600D7C4 RID: 55236 RVA: 0x00577CC4 File Offset: 0x00575EC4
	public static bool smethod_0(ref float v)
	{
		float num = (float)Math.Round((double)v, 2);
		bool result = Math.Abs(num - v) > 0.0001f;
		v = num;
		return result;
	}

	// Token: 0x0400A5B0 RID: 42416
	[NonSerialized]
	public const float Float_0 = 0.0001f;
}
