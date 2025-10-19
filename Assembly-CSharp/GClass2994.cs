using System;
using BitPacking;

// Token: 0x02001811 RID: 6161
public abstract class GClass2994
{
	// Token: 0x0600C1D1 RID: 49617 RVA: 0x00540990 File Offset: 0x0053EB90
	public static void Serialize(this ISerializer stream, ref GStruct385 shotTrajectoryPart)
	{
		stream.Serialize(ref shotTrajectoryPart.StartPosition);
		stream.Serialize(ref shotTrajectoryPart.StartVelocity);
		stream.Serialize(ref shotTrajectoryPart.BulletMassGram, GClass2994.BulletMassGramSettings);
		stream.Serialize(ref shotTrajectoryPart.BulletDiameterMilimeters, GClass2994.BulletDiameterMillimetersSettings);
		stream.Serialize(ref shotTrajectoryPart.BallisticCoefficient, GClass2994.BallisticCoefficientSettings);
		stream.Serialize(ref shotTrajectoryPart.Duration, GClass2994.DurationSettings);
		stream.Serialize(ref shotTrajectoryPart.HitObstacleAtTheEnd);
	}

	// Token: 0x040099CC RID: 39372
	public static readonly GStruct136 BulletMassGramSettings = new GStruct136(0f, 1000f, 0.001f, BitPackingTag.BulletMassGram);

	// Token: 0x040099CD RID: 39373
	public static readonly GStruct136 BulletDiameterMillimetersSettings = new GStruct136(0f, 1000f, 0.001f, BitPackingTag.BulletDiameterMilimeters);

	// Token: 0x040099CE RID: 39374
	public static readonly GStruct136 BallisticCoefficientSettings = new GStruct136(0f, 1f, 0.001f, BitPackingTag.BallisticCoefficient);

	// Token: 0x040099CF RID: 39375
	public static readonly GStruct136 DurationSettings = new GStruct136(0f, 13f, 1E-05f, BitPackingTag.DurationSettings);
}
