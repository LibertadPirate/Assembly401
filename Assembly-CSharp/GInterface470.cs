using System;
using UnityEngine;

// Token: 0x02001D2D RID: 7469
public interface GInterface470
{
	// Token: 0x0600E4C8 RID: 58568
	Quaternion GetRandomRotation(int random);

	// Token: 0x0600E4C9 RID: 58569
	float GetRandomFloat(int random);

	// Token: 0x0600E4CA RID: 58570
	Vector3 GetRandomDirection(int random);

	// Token: 0x0600E4CB RID: 58571
	float GetNormalDistributedRandomFloat(int random, float mean, float stdDiviation);
}
