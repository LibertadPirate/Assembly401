using System;
using System.Collections;
using Audio.AmbientSubsystem.PathMoverStrategy;
using UnityEngine;

// Token: 0x02000B5C RID: 2908
public class GClass1192 : GClass1190
{
	// Token: 0x06005BDB RID: 23515 RVA: 0x001B596B File Offset: 0x001B3B6B
	public GClass1192(MonoBehaviour behaviour, GInterface110 posTranslator, Vector3[] points, float[] segmentLengths, float totalLength) : base(behaviour, posTranslator, points, segmentLengths, totalLength)
	{
		this.Float_3 = 0f;
	}

	// Token: 0x17000D42 RID: 3394
	// (get) Token: 0x06005BDC RID: 23516 RVA: 0x001B5985 File Offset: 0x001B3B85
	public override EMovementStrategy MovementStrategy
	{
		get
		{
			return EMovementStrategy.Forward;
		}
	}

	// Token: 0x06005BDD RID: 23517 RVA: 0x001B5988 File Offset: 0x001B3B88
	public override void OnExecute(Action onDone = null)
	{
		this.method_5();
		this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.method_4(onDone));
	}

	// Token: 0x06005BDE RID: 23518 RVA: 0x001B59A8 File Offset: 0x001B3BA8
	public IEnumerator method_4(Action onDone = null)
	{
		GClass1192.Class821 @class = new GClass1192.Class821(0);
		@class.gclass1192_0 = this;
		@class.onDone = onDone;
		return @class;
	}

	// Token: 0x06005BDF RID: 23519 RVA: 0x003F1E38 File Offset: 0x003F0038
	public override void ResetParameters(bool resetPosition = false)
	{
		this.method_5();
		this.Float_3 = 0f;
		if (resetPosition)
		{
			Vector3 position = this.Vector3_0[0];
			this.Ginterface110_0.Translate(position);
		}
	}

	// Token: 0x06005BE0 RID: 23520 RVA: 0x001B59BE File Offset: 0x001B3BBE
	public void method_5()
	{
		if (this.Coroutine_0 != null && !(this.MonoBehaviour_0 == null))
		{
			this.MonoBehaviour_0.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
			return;
		}
	}

	// Token: 0x0400512A RID: 20778
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400512B RID: 20779
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x0400512C RID: 20780
	[NonSerialized]
	public float Float_4;
}
