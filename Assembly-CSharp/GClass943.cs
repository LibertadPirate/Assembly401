using System;
using UnityEngine;

// Token: 0x02000837 RID: 2103
public abstract class GClass943
{
	// Token: 0x06004451 RID: 17489 RVA: 0x0037C59C File Offset: 0x0037A79C
	public static bool GetNearestHit(Vector3 startPos, Vector3 endPos, out RaycastHit hitInfo, int layerMask)
	{
		float maxDistance = Vector3.Distance(endPos, startPos);
		return GClass943.GetNearestHit(startPos, endPos, out hitInfo, maxDistance, layerMask);
	}

	// Token: 0x06004452 RID: 17490 RVA: 0x0037C5BC File Offset: 0x0037A7BC
	public static bool GetNearestHit(Vector3 startPos, Vector3 endPos, out RaycastHit hitInfo, float maxDistance, int layerMask)
	{
		hitInfo = default(RaycastHit);
		int num = Physics.RaycastNonAlloc(startPos, endPos - startPos, GClass943.RaycastHit_1, maxDistance, layerMask);
		if (num == 0)
		{
			return false;
		}
		float num2 = maxDistance;
		for (int i = 0; i < num; i++)
		{
			if (GClass943.RaycastHit_1[i].distance < num2)
			{
				hitInfo = GClass943.RaycastHit_1[i];
				num2 = hitInfo.distance;
			}
		}
		return true;
	}

	// Token: 0x06004453 RID: 17491 RVA: 0x0037C628 File Offset: 0x0037A828
	public static RaycastHit[] GetAllHits(Vector3 startPos, Vector3 endPos, int layerMask, int maxHits = 5)
	{
		float maxDistance = Vector3.Distance(endPos, startPos);
		if (GClass943.RaycastHit_2.Length < maxHits)
		{
			Array.Resize<RaycastHit>(ref GClass943.RaycastHit_2, maxHits);
		}
		Physics.RaycastNonAlloc(startPos, endPos - startPos, GClass943.RaycastHit_2, maxDistance, layerMask);
		return GClass943.RaycastHit_2;
	}

	// Token: 0x06004454 RID: 17492 RVA: 0x0037C66C File Offset: 0x0037A86C
	public static bool TryGetComponentFromRaycast<T>(Vector3 startPos, Vector3 endPos, float maxDistance, int layerMask, out T component) where T : MonoBehaviour
	{
		component = default(T);
		RaycastHit raycastHit;
		if (!GClass943.GetNearestHit(startPos, endPos, out raycastHit, maxDistance, layerMask))
		{
			return false;
		}
		if (raycastHit.collider == null)
		{
			return false;
		}
		component = raycastHit.collider.GetComponent<T>();
		return component != null;
	}

	// Token: 0x04003811 RID: 14353
	[NonSerialized]
	public const int Int_0 = 3;

	// Token: 0x04003812 RID: 14354
	[NonSerialized]
	public static RaycastHit RaycastHit_0;

	// Token: 0x04003813 RID: 14355
	[NonSerialized]
	public static RaycastHit[] RaycastHit_1 = new RaycastHit[3];

	// Token: 0x04003814 RID: 14356
	[NonSerialized]
	public static RaycastHit[] RaycastHit_2 = new RaycastHit[3];
}
