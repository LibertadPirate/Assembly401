using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A8F RID: 2703
public class GClass1132 : GClass1130
{
	// Token: 0x060056DC RID: 22236 RVA: 0x001B239D File Offset: 0x001B059D
	public GClass1132(SpatialAudioSystem audioSystem) : base(audioSystem)
	{
	}

	// Token: 0x060056DD RID: 22237 RVA: 0x001B23A6 File Offset: 0x001B05A6
	public override float GetScore()
	{
		return this.Float_2;
	}

	// Token: 0x060056DE RID: 22238 RVA: 0x003E0D1C File Offset: 0x003DEF1C
	public override float CalculateScore(Vector3 listenerPosition, SourceContainerClass sourceContainer)
	{
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		if (Vector3.SqrMagnitude(currentPosition - listenerPosition) > sourceContainer.SqrMaxDistance)
		{
			return 1f;
		}
		this.Float_2 = 0f;
		Vector3 end = GClass1130.smethod_0(listenerPosition, currentPosition, 1f, true);
		Vector3 end2 = GClass1130.smethod_0(listenerPosition, currentPosition, 1f, false);
		Vector3 end3 = GClass1130.smethod_0(currentPosition, listenerPosition, 1f, true);
		Vector3 end4 = GClass1130.smethod_0(currentPosition, listenerPosition, 1f, false);
		this.Float_2 += this.method_1(currentPosition, listenerPosition);
		this.Float_2 += this.method_1(currentPosition, end);
		this.Float_2 += this.method_1(currentPosition, end2);
		this.Float_2 += this.method_1(listenerPosition, end3);
		this.Float_2 += this.method_1(listenerPosition, end4);
		base.method_0(0.5f);
		return this.Float_2 / 5f;
	}

	// Token: 0x060056DF RID: 22239 RVA: 0x001B23AE File Offset: 0x001B05AE
	public float method_1(Vector3 origin, Vector3 end)
	{
		if (!GClass1162.SimpleOcclusionTest(origin, end, GClass1130.Int32_0))
		{
			return 0f;
		}
		return 1f;
	}

	// Token: 0x060056E0 RID: 22240 RVA: 0x001B23C9 File Offset: 0x001B05C9
	public override void OnDispose()
	{
		this.Float_2 = 0f;
		base.OnDispose();
	}

	// Token: 0x04004C65 RID: 19557
	[NonSerialized]
	public float Float_2;
}
