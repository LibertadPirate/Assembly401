using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000D8E RID: 3470
public class GClass1455
{
	// Token: 0x17000F1E RID: 3870
	// (get) Token: 0x06006A91 RID: 27281 RVA: 0x001BF0DE File Offset: 0x001BD2DE
	// (set) Token: 0x06006A92 RID: 27282 RVA: 0x001BF0E6 File Offset: 0x001BD2E6
	public GClass1455.State SwitchState { get; set; }

	// Token: 0x17000F1F RID: 3871
	// (get) Token: 0x06006A93 RID: 27283 RVA: 0x001BF0EF File Offset: 0x001BD2EF
	// (set) Token: 0x06006A94 RID: 27284 RVA: 0x001BF0F7 File Offset: 0x001BD2F7
	public bool On { get; set; }

	// Token: 0x17000F20 RID: 3872
	// (get) Token: 0x06006A95 RID: 27285 RVA: 0x001BF100 File Offset: 0x001BD300
	// (set) Token: 0x06006A96 RID: 27286 RVA: 0x001BF108 File Offset: 0x001BD308
	public bool InProcess { get; set; }

	// Token: 0x17000F21 RID: 3873
	// (get) Token: 0x06006A97 RID: 27287 RVA: 0x001BF111 File Offset: 0x001BD311
	// (set) Token: 0x06006A98 RID: 27288 RVA: 0x001BF119 File Offset: 0x001BD319
	public float Value { get; set; }

	// Token: 0x17000F22 RID: 3874
	// (get) Token: 0x06006A99 RID: 27289 RVA: 0x001BF122 File Offset: 0x001BD322
	// (set) Token: 0x06006A9A RID: 27290 RVA: 0x0042E33C File Offset: 0x0042C53C
	public AnimationCurve SwitchingOn
	{
		get
		{
			return this.AnimationCurve_0;
		}
		set
		{
			if (value == this.AnimationCurve_0)
			{
				return;
			}
			this.AnimationCurve_0 = value;
			this.Float_1 = this.AnimationCurve_0[this.AnimationCurve_0.length - 1].time;
		}
	}

	// Token: 0x17000F23 RID: 3875
	// (get) Token: 0x06006A9B RID: 27291 RVA: 0x001BF12A File Offset: 0x001BD32A
	// (set) Token: 0x06006A9C RID: 27292 RVA: 0x0042E380 File Offset: 0x0042C580
	public AnimationCurve SwitchingOff
	{
		get
		{
			return this.AnimationCurve_1;
		}
		set
		{
			if (value == this.AnimationCurve_1)
			{
				return;
			}
			this.AnimationCurve_1 = value;
			this.Float_2 = this.AnimationCurve_1[this.AnimationCurve_1.length - 1].time;
		}
	}

	// Token: 0x06006A9D RID: 27293 RVA: 0x0042E3C4 File Offset: 0x0042C5C4
	public void Process(float deltaTime)
	{
		if (!this.InProcess)
		{
			return;
		}
		this.Float_3 += deltaTime;
		if (this.SwitchState == GClass1455.State.switchingOn)
		{
			this.Value = this.SwitchingOn.Evaluate(this.Float_3);
			this.method_1();
			if (this.Float_3 >= this.Float_1)
			{
				this.SwitchState = GClass1455.State.on;
				this.On = true;
				this.InProcess = false;
				return;
			}
		}
		else
		{
			this.Value = this.SwitchingOff.Evaluate(this.Float_3);
			this.method_1();
			if (this.Float_3 >= this.Float_2)
			{
				this.SwitchState = GClass1455.State.off;
				this.On = false;
				this.InProcess = false;
			}
		}
	}

	// Token: 0x06006A9E RID: 27294 RVA: 0x0042E474 File Offset: 0x0042C674
	public bool Switch(bool on)
	{
		if (on == (this.InProcess ? (!this.On) : this.On))
		{
			return false;
		}
		this.Float_3 = 0f;
		this.SwitchState = (on ? GClass1455.State.switchingOn : GClass1455.State.switchingOff);
		this.InProcess = true;
		if (this.method_0(on) != null)
		{
			this.Ienumerator_0 = this.method_0(on).GetEnumerator();
			this.Ienumerator_0.MoveNext();
			KeyValuePair<float, Action> keyValuePair = this.Ienumerator_0.Current;
			this.Float_4 = keyValuePair.Key;
		}
		return true;
	}

	// Token: 0x06006A9F RID: 27295 RVA: 0x001BF132 File Offset: 0x001BD332
	public void ForceSwitch(bool on)
	{
		this.Float_3 = 0f;
		this.SwitchState = (on ? GClass1455.State.on : GClass1455.State.off);
		this.On = on;
		this.InProcess = false;
	}

	// Token: 0x06006AA0 RID: 27296 RVA: 0x001BF15A File Offset: 0x001BD35A
	public void AddCase(float time, Action Func, bool switchingOn)
	{
		if (this.method_0(switchingOn) == null)
		{
			if (switchingOn)
			{
				this.SortedList_0 = new SortedList<float, Action>();
			}
			else
			{
				this.SortedList_1 = new SortedList<float, Action>();
			}
		}
		this.method_0(switchingOn).Add(time, Func);
	}

	// Token: 0x06006AA1 RID: 27297 RVA: 0x001BF18E File Offset: 0x001BD38E
	public SortedList<float, Action> method_0(bool on)
	{
		if (!on)
		{
			return this.SortedList_1;
		}
		return this.SortedList_0;
	}

	// Token: 0x06006AA2 RID: 27298 RVA: 0x0042E500 File Offset: 0x0042C700
	public void method_1()
	{
		if (this.Ienumerator_0 != null && this.Float_4 < this.Float_3)
		{
			KeyValuePair<float, Action> keyValuePair = this.Ienumerator_0.Current;
			keyValuePair.Value();
			if (this.Ienumerator_0.MoveNext())
			{
				keyValuePair = this.Ienumerator_0.Current;
				this.Float_4 = keyValuePair.Key;
				return;
			}
			this.Ienumerator_0 = null;
		}
	}

	// Token: 0x04005D94 RID: 23956
	[CompilerGenerated]
	[NonSerialized]
	public GClass1455.State State_0;

	// Token: 0x04005D95 RID: 23957
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005D96 RID: 23958
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04005D97 RID: 23959
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005D98 RID: 23960
	[NonSerialized]
	public AnimationCurve AnimationCurve_0;

	// Token: 0x04005D99 RID: 23961
	[NonSerialized]
	public AnimationCurve AnimationCurve_1;

	// Token: 0x04005D9A RID: 23962
	[NonSerialized]
	public float Float_1;

	// Token: 0x04005D9B RID: 23963
	[NonSerialized]
	public float Float_2;

	// Token: 0x04005D9C RID: 23964
	[NonSerialized]
	public float Float_3;

	// Token: 0x04005D9D RID: 23965
	[NonSerialized]
	public SortedList<float, Action> SortedList_0;

	// Token: 0x04005D9E RID: 23966
	[NonSerialized]
	public SortedList<float, Action> SortedList_1;

	// Token: 0x04005D9F RID: 23967
	[NonSerialized]
	public IEnumerator<KeyValuePair<float, Action>> Ienumerator_0;

	// Token: 0x04005DA0 RID: 23968
	[NonSerialized]
	public float Float_4;

	// Token: 0x02002795 RID: 10133
	public enum State
	{
		// Token: 0x0400E5B4 RID: 58804
		off,
		// Token: 0x0400E5B5 RID: 58805
		on,
		// Token: 0x0400E5B6 RID: 58806
		switchingOff = 3,
		// Token: 0x0400E5B7 RID: 58807
		switchingOn = 2
	}
}
