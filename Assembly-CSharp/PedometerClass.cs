using System;
using System.Collections;
using EFT;
using UnityEngine;

// Token: 0x020010D2 RID: 4306
public class PedometerClass
{
	// Token: 0x06008699 RID: 34457 RVA: 0x0048C204 File Offset: 0x0048A404
	public PedometerClass(Player player)
	{
		this.Player_0 = player;
		Array values = Enum.GetValues(typeof(EPlayerState));
		this.Float_1 = new float[values.Length];
		this.Float_2 = new float[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			this.Float_1[i] = 0f;
			this.Float_2[i] = 0f;
		}
	}

	// Token: 0x0600869A RID: 34458 RVA: 0x001D16D4 File Offset: 0x001CF8D4
	public IEnumerator method_0()
	{
		PedometerClass.Class1378 @class = new PedometerClass.Class1378(0);
		@class.PedometerClass = this;
		return @class;
	}

	// Token: 0x0600869B RID: 34459 RVA: 0x0048C284 File Offset: 0x0048A484
	public void Start()
	{
		for (int i = 0; i < this.Float_1.Length; i++)
		{
			this.Float_1[i] = 0f;
		}
		for (int j = 0; j < this.Float_2.Length; j++)
		{
			this.Float_2[j] = 0f;
		}
		this.Vector3_0 = Vector3.zero;
		if (this.Ienumerator_0 != null)
		{
			this.Stop();
		}
		this.Ienumerator_0 = this.method_0();
		this.Player_0.StartCoroutine(this.Ienumerator_0);
	}

	// Token: 0x0600869C RID: 34460 RVA: 0x001D16E3 File Offset: 0x001CF8E3
	public void Stop()
	{
		this.Player_0.StopCoroutine(this.Ienumerator_0);
	}

	// Token: 0x0600869D RID: 34461 RVA: 0x0048C308 File Offset: 0x0048A508
	public float GetDistance()
	{
		float num = 0f;
		for (int i = 0; i < this.Float_1.Length; i++)
		{
			num += this.Float_1[i];
		}
		return num;
	}

	// Token: 0x0600869E RID: 34462 RVA: 0x001D16F6 File Offset: 0x001CF8F6
	public void MakeMark(EPlayerState state)
	{
		this.Float_2[(int)state] = this.Float_1[(int)state];
	}

	// Token: 0x0600869F RID: 34463 RVA: 0x0048C33C File Offset: 0x0048A53C
	public float GetDistanceFromMark(EPlayerState state)
	{
		float num = this.Float_2[(int)state];
		return this.Float_1[(int)state] - num;
	}

	// Token: 0x04006FF3 RID: 28659
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04006FF4 RID: 28660
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04006FF5 RID: 28661
	[NonSerialized]
	public float[] Float_1;

	// Token: 0x04006FF6 RID: 28662
	[NonSerialized]
	public float[] Float_2;

	// Token: 0x04006FF7 RID: 28663
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04006FF8 RID: 28664
	[NonSerialized]
	public IEnumerator Ienumerator_0;

	// Token: 0x04006FF9 RID: 28665
	public EPlayerState CurrentState = EPlayerState.Idle;
}
