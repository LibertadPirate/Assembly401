using System;
using EFT.Game.Spawning;

// Token: 0x02001BDB RID: 7131
public abstract class GClass3587
{
	// Token: 0x0600D842 RID: 55362 RVA: 0x005795BC File Offset: 0x005777BC
	public static bool IsEqual(ISpawnColliderParams source, ISpawnColliderParams destination)
	{
		if (source == null && destination == null)
		{
			return true;
		}
		if (source == null || destination == null)
		{
			return false;
		}
		if (source.GetType() != destination.GetType())
		{
			return false;
		}
		if (source is SpawnBoxParams)
		{
			SpawnBoxParams source2 = (SpawnBoxParams)source;
			return GClass3587.IsEqual(source2, (SpawnBoxParams)destination);
		}
		if (source is SpawnSphereParams)
		{
			SpawnSphereParams source3 = (SpawnSphereParams)source;
			return GClass3587.IsEqual(source3, (SpawnSphereParams)destination);
		}
		return false;
	}

	// Token: 0x0600D843 RID: 55363 RVA: 0x00579628 File Offset: 0x00577828
	public static bool IsEqual(SpawnBoxParams source, SpawnBoxParams destination)
	{
		return (source.Center - destination.Center).magnitude <= 0.001f && (source.Size - destination.Size).magnitude <= 0.001f;
	}

	// Token: 0x0600D844 RID: 55364 RVA: 0x0057967C File Offset: 0x0057787C
	public static bool IsEqual(SpawnSphereParams source, SpawnSphereParams destination)
	{
		return (source.Center - destination.Center).magnitude <= 0.001f && Math.Abs(source.Radius - destination.Radius) <= 0.001f;
	}

	// Token: 0x0400A5DD RID: 42461
	public const float TOLERANCE = 0.001f;
}
