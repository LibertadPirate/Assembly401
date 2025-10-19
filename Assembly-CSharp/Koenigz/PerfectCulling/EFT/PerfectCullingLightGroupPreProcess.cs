using System;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C02 RID: 3074
	public class PerfectCullingLightGroupPreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x06005F32 RID: 24370 RVA: 0x003FC218 File Offset: 0x003FA418
		public override int GetBakeHash()
		{
			PerfectCullingBakeGroup[] bakeGroups = base.Group.bakeGroups;
			int num = 221 + bakeGroups.Length;
			for (int i = 0; i < bakeGroups.Length; i++)
			{
				num = (int)(num * 53 + bakeGroups[i].groupType);
				if (bakeGroups[i].cullingLightObjects != null)
				{
					num = num * 23 + bakeGroups[i].cullingLightObjects.Length;
				}
			}
			return num + GClass1228.HashStringInt32(base.gameObject.scene.name + base.gameObject.name);
		}
	}
}
