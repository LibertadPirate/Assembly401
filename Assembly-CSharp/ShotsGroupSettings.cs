using System;
using UnityEngine;

// Token: 0x0200049B RID: 1179
[Serializable]
public class ShotsGroupSettings
{
	// Token: 0x060027DA RID: 10202 RVA: 0x001913C8 File Offset: 0x0018F5C8
	public bool IsShotIndexInRange(int shotIndex)
	{
		return shotIndex >= this.StartShotIndex && shotIndex <= this.EndShotIndex;
	}

	// Token: 0x04001B95 RID: 7061
	public int StartShotIndex;

	// Token: 0x04001B96 RID: 7062
	public int EndShotIndex;

	// Token: 0x04001B97 RID: 7063
	[Tooltip("Разброс силы вращения, который добавляется к общим расчетам")]
	public Vector2 ShotRecoilRotationStrength;

	// Token: 0x04001B98 RID: 7064
	[Tooltip("Разброс смещения позиции, который добавляется к общим расчетам")]
	public Vector2 ShotRecoilPositionStrength;

	// Token: 0x04001B99 RID: 7065
	[Tooltip("Разброс угла вращения, который добавляется к общим расчетам")]
	public Vector2 ShotRecoilRadianRange;
}
