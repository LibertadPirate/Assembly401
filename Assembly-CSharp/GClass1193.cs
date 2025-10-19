using System;
using Audio.AmbientSubsystem.PathMoverStrategy;
using UnityEngine;

// Token: 0x02000B5D RID: 2909
public class GClass1193 : GClass1190
{
	// Token: 0x06005BE1 RID: 23521 RVA: 0x001B59EF File Offset: 0x001B3BEF
	public GClass1193(MonoBehaviour behaviour, GInterface110 posTranslator, Vector3[] points, float[] segmentLengths, float totalLength) : base(behaviour, posTranslator, points, segmentLengths, totalLength)
	{
	}

	// Token: 0x17000D43 RID: 3395
	// (get) Token: 0x06005BE2 RID: 23522 RVA: 0x001B59FE File Offset: 0x001B3BFE
	public override EMovementStrategy MovementStrategy
	{
		get
		{
			return EMovementStrategy.Random;
		}
	}

	// Token: 0x06005BE3 RID: 23523 RVA: 0x003F1E74 File Offset: 0x003F0074
	public override void OnExecute(Action onDone = null)
	{
		Vector3 position = base.method_1();
		this.Ginterface110_0.Translate(position);
		if (onDone != null)
		{
			onDone();
		}
	}

	// Token: 0x06005BE4 RID: 23524 RVA: 0x003F1EA0 File Offset: 0x003F00A0
	public override void ResetParameters(bool resetPosition = false)
	{
		Vector3 position = this.Vector3_0[0];
		this.Ginterface110_0.Translate(position);
	}
}
