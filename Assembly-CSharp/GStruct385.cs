using System;
using UnityEngine;

// Token: 0x02001801 RID: 6145
public struct GStruct385
{
	// Token: 0x0600C1C3 RID: 49603 RVA: 0x0053FF74 File Offset: 0x0053E174
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}, {10}: {11}, {12}: {13}", new object[]
		{
			"StartPosition",
			this.StartPosition,
			"StartVelocity",
			this.StartVelocity,
			"BulletMassGram",
			this.BulletMassGram,
			"BulletDiameterMilimeters",
			this.BulletDiameterMilimeters,
			"BallisticCoefficient",
			this.BallisticCoefficient,
			"Duration",
			this.Duration,
			"HitObstacleAtTheEnd",
			this.HitObstacleAtTheEnd
		});
	}

	// Token: 0x040099A1 RID: 39329
	public Vector3 StartPosition;

	// Token: 0x040099A2 RID: 39330
	public Vector3 StartVelocity;

	// Token: 0x040099A3 RID: 39331
	public float BulletMassGram;

	// Token: 0x040099A4 RID: 39332
	public float BulletDiameterMilimeters;

	// Token: 0x040099A5 RID: 39333
	public float BallisticCoefficient;

	// Token: 0x040099A6 RID: 39334
	public float Duration;

	// Token: 0x040099A7 RID: 39335
	public bool HitObstacleAtTheEnd;
}
