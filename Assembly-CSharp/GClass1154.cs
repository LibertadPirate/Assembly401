using System;
using UnityEngine;

// Token: 0x02000AB9 RID: 2745
public class GClass1154
{
	// Token: 0x060058B1 RID: 22705 RVA: 0x003E7BA0 File Offset: 0x003E5DA0
	public float Compute(Vector3 listenerPos, BetterSource source, LoggerClass logger)
	{
		Vector3 position = source.transform.position;
		float maxDistance = source.MaxDistance;
		if (maxDistance <= 0f)
		{
			logger.LogWarn(string.Format("Incorrect MaxDistance ({0}) for source: {1}", maxDistance, source.name), Array.Empty<object>());
			return 0f;
		}
		float num = Vector3.Distance(position, listenerPos) / maxDistance;
		return Mathf.Clamp01(1f - num * num);
	}
}
