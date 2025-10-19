using System;
using System.Collections;
using Audio.AmbientSubsystem.PathMoverStrategy;
using UnityEngine;

// Token: 0x02000B5B RID: 2907
public class GClass1191 : GClass1190
{
	// Token: 0x06005BD5 RID: 23509 RVA: 0x001B58E7 File Offset: 0x001B3AE7
	public GClass1191(MonoBehaviour behaviour, GInterface110 posTranslator, Vector3[] points, float[] segmentLengths, float totalLength) : base(behaviour, posTranslator, points, segmentLengths, totalLength)
	{
		this.Float_3 = 1f;
	}

	// Token: 0x17000D41 RID: 3393
	// (get) Token: 0x06005BD6 RID: 23510 RVA: 0x001B5901 File Offset: 0x001B3B01
	public override EMovementStrategy MovementStrategy
	{
		get
		{
			return EMovementStrategy.Backward;
		}
	}

	// Token: 0x06005BD7 RID: 23511 RVA: 0x001B5904 File Offset: 0x001B3B04
	public override void OnExecute(Action onDone = null)
	{
		this.method_5();
		this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.method_4(onDone));
	}

	// Token: 0x06005BD8 RID: 23512 RVA: 0x001B5924 File Offset: 0x001B3B24
	public IEnumerator method_4(Action onDone = null)
	{
		GClass1191.Class820 @class = new GClass1191.Class820(0);
		@class.gclass1191_0 = this;
		@class.onDone = onDone;
		return @class;
	}

	// Token: 0x06005BD9 RID: 23513 RVA: 0x003F1DF4 File Offset: 0x003EFFF4
	public override void ResetParameters(bool resetPosition = false)
	{
		this.method_5();
		this.Float_3 = 1f;
		if (resetPosition)
		{
			Vector3 position = this.Vector3_0[this.Vector3_0.Length - 1];
			this.Ginterface110_0.Translate(position);
		}
	}

	// Token: 0x06005BDA RID: 23514 RVA: 0x001B593A File Offset: 0x001B3B3A
	public void method_5()
	{
		if (this.Coroutine_0 != null && !(this.MonoBehaviour_0 == null))
		{
			this.MonoBehaviour_0.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
			return;
		}
	}

	// Token: 0x04005127 RID: 20775
	[NonSerialized]
	public float Float_3;

	// Token: 0x04005128 RID: 20776
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x04005129 RID: 20777
	[NonSerialized]
	public float Float_4;
}
