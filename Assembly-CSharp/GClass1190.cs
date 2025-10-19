using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.AmbientSubsystem.PathMoverStrategy;
using UnityEngine;

// Token: 0x02000B5E RID: 2910
public abstract class GClass1190 : GInterface106
{
	// Token: 0x06005BE5 RID: 23525 RVA: 0x003F1EC8 File Offset: 0x003F00C8
	public GClass1190(MonoBehaviour behaviour, GInterface110 posTranslator, Vector3[] points, float[] segmentLengths, float totalLength)
	{
		this.MonoBehaviour_0 = behaviour;
		this.Ginterface110_0 = posTranslator;
		this.Vector3_0 = points;
		this.Float_0 = totalLength;
		this.Float_2 = segmentLengths;
	}

	// Token: 0x14000117 RID: 279
	// (add) Token: 0x06005BE6 RID: 23526 RVA: 0x003F1F20 File Offset: 0x003F0120
	// (remove) Token: 0x06005BE7 RID: 23527 RVA: 0x003F1F58 File Offset: 0x003F0158
	public event Action MovementCompleted
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000D44 RID: 3396
	// (get) Token: 0x06005BE8 RID: 23528 RVA: 0x001B5A01 File Offset: 0x001B3C01
	// (set) Token: 0x06005BE9 RID: 23529 RVA: 0x001B5A09 File Offset: 0x001B3C09
	public bool IsCompleted { get; set; } = true;

	// Token: 0x17000D45 RID: 3397
	// (get) Token: 0x06005BEA RID: 23530
	public abstract EMovementStrategy MovementStrategy { get; }

	// Token: 0x06005BEB RID: 23531 RVA: 0x001B5A12 File Offset: 0x001B3C12
	public void SetSpeed(float duration)
	{
		this.Float_1 = duration;
	}

	// Token: 0x06005BEC RID: 23532 RVA: 0x001B5A1B File Offset: 0x001B3C1B
	public void Execute()
	{
		this.IsCompleted = false;
		this.ResetParameters(false);
		this.OnExecute(new Action(this.method_0));
	}

	// Token: 0x06005BED RID: 23533 RVA: 0x001B5A3D File Offset: 0x001B3C3D
	public void method_0()
	{
		if (this.IsCompleted)
		{
			return;
		}
		this.IsCompleted = true;
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06005BEE RID: 23534
	public abstract void OnExecute(Action onDone = null);

	// Token: 0x06005BEF RID: 23535 RVA: 0x001B5A5F File Offset: 0x001B3C5F
	public void Stop(bool resetPosition = false)
	{
		this.ResetParameters(false);
		this.method_0();
	}

	// Token: 0x06005BF0 RID: 23536 RVA: 0x001B5A6E File Offset: 0x001B3C6E
	public virtual void ResetParameters(bool resetPosition = false)
	{
	}

	// Token: 0x06005BF1 RID: 23537 RVA: 0x003F1F90 File Offset: 0x003F0190
	public Vector3 method_1()
	{
		if (this.Int_0 >= this.Vector3_0.Length)
		{
			this.method_3();
		}
		this.Vector3_1 = this.Vector3_0[this.Int_0];
		this.Int_0++;
		return this.Vector3_1;
	}

	// Token: 0x06005BF2 RID: 23538 RVA: 0x003F1FE0 File Offset: 0x003F01E0
	public Vector3 method_2(float arcLength)
	{
		arcLength = Mathf.Clamp(arcLength, 0f, this.Float_0);
		float num = 0f;
		for (int i = 0; i < this.Float_2.Length; i++)
		{
			if (arcLength <= num + this.Float_2[i])
			{
				float t = (arcLength - num) / this.Float_2[i];
				int num2 = i * 3;
				this.Vector3_1 = GClass1280.GetPoint(this.Vector3_0[num2], this.Vector3_0[num2 + 1], this.Vector3_0[num2 + 2], this.Vector3_0[num2 + 3], t);
				return this.Vector3_1;
			}
			num += this.Float_2[i];
		}
		this.Vector3_1 = this.Vector3_0[this.Vector3_0.Length - 1];
		return this.Vector3_1;
	}

	// Token: 0x06005BF3 RID: 23539 RVA: 0x003F20B0 File Offset: 0x003F02B0
	public void method_3()
	{
		for (int i = this.Vector3_0.Length - 1; i > 0; i--)
		{
			int num = UnityEngine.Random.Range(0, i + 1);
			Vector3 vector = this.Vector3_0[i];
			this.Vector3_0[i] = this.Vector3_0[num];
			this.Vector3_0[num] = vector;
		}
		this.Int_0 = 0;
	}

	// Token: 0x0400512D RID: 20781
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x0400512E RID: 20782
	[NonSerialized]
	public GInterface110 Ginterface110_0;

	// Token: 0x0400512F RID: 20783
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x04005130 RID: 20784
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005131 RID: 20785
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x04005132 RID: 20786
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005133 RID: 20787
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;

	// Token: 0x04005134 RID: 20788
	[NonSerialized]
	public float[] Float_2;

	// Token: 0x04005135 RID: 20789
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04005136 RID: 20790
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
