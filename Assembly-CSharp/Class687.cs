using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200093F RID: 2367
public class Class687
{
	// Token: 0x17000B3D RID: 2877
	// (get) Token: 0x06004C9E RID: 19614 RVA: 0x001AB008 File Offset: 0x001A9208
	// (set) Token: 0x06004C9F RID: 19615 RVA: 0x001AB010 File Offset: 0x001A9210
	public bool On { get; set; }

	// Token: 0x17000B3E RID: 2878
	// (get) Token: 0x06004CA0 RID: 19616 RVA: 0x001AB019 File Offset: 0x001A9219
	// (set) Token: 0x06004CA1 RID: 19617 RVA: 0x001AB021 File Offset: 0x001A9221
	public bool InProcess { get; set; }

	// Token: 0x17000B3F RID: 2879
	// (get) Token: 0x06004CA2 RID: 19618 RVA: 0x001AB02A File Offset: 0x001A922A
	// (set) Token: 0x06004CA3 RID: 19619 RVA: 0x001AB032 File Offset: 0x001A9232
	public float Value { get; set; }

	// Token: 0x17000B40 RID: 2880
	// (get) Token: 0x06004CA4 RID: 19620 RVA: 0x001AB03B File Offset: 0x001A923B
	// (set) Token: 0x06004CA5 RID: 19621 RVA: 0x003B2310 File Offset: 0x003B0510
	public AnimationCurve SwitchingOn
	{
		get
		{
			return this.AnimationCurve_0;
		}
		set
		{
			if (value.Equals(this.AnimationCurve_0))
			{
				return;
			}
			this.AnimationCurve_0 = value;
			this.Float_0 = this.AnimationCurve_0[this.AnimationCurve_0.length - 1].time;
		}
	}

	// Token: 0x17000B41 RID: 2881
	// (get) Token: 0x06004CA6 RID: 19622 RVA: 0x001AB043 File Offset: 0x001A9243
	// (set) Token: 0x06004CA7 RID: 19623 RVA: 0x003B235C File Offset: 0x003B055C
	public AnimationCurve SwitchingOff
	{
		get
		{
			return this.AnimationCurve_1;
		}
		set
		{
			if (value.Equals(this.AnimationCurve_1))
			{
				return;
			}
			this.AnimationCurve_1 = value;
			this.Float_1 = this.AnimationCurve_1[this.AnimationCurve_1.length - 1].time;
		}
	}

	// Token: 0x06004CA8 RID: 19624 RVA: 0x003B23A8 File Offset: 0x003B05A8
	public void Process(float deltaTime)
	{
		if (!this.InProcess)
		{
			return;
		}
		this.Float_2 += deltaTime;
		if (this.Estate_0 == Class687.EState.SwitchingOn)
		{
			this.Value = this.SwitchingOn.Evaluate(this.Float_2);
			this.method_1();
			if (this.Float_2 >= this.Float_0)
			{
				this.Estate_0 = Class687.EState.On;
				this.On = true;
				this.InProcess = false;
				return;
			}
		}
		else
		{
			this.Value = this.SwitchingOff.Evaluate(this.Float_2);
			this.method_1();
			if (this.Float_2 >= this.Float_1)
			{
				this.Estate_0 = Class687.EState.Off;
				this.On = false;
				this.InProcess = false;
			}
		}
	}

	// Token: 0x06004CA9 RID: 19625 RVA: 0x003B2458 File Offset: 0x003B0658
	public bool Switch(bool on)
	{
		if (on == (this.InProcess ? (!this.On) : this.On))
		{
			return false;
		}
		this.Float_2 = 0f;
		this.Estate_0 = (on ? Class687.EState.SwitchingOn : Class687.EState.SwitchingOff);
		this.InProcess = true;
		if (this.method_0(on) == null)
		{
			return true;
		}
		this.Ienumerator_0 = this.method_0(on).GetEnumerator();
		this.Ienumerator_0.MoveNext();
		KeyValuePair<float, Action> keyValuePair = this.Ienumerator_0.Current;
		this.Float_3 = keyValuePair.Key;
		return true;
	}

	// Token: 0x06004CAA RID: 19626 RVA: 0x001AB04B File Offset: 0x001A924B
	public void ForceSwitch(bool on)
	{
		this.Float_2 = 0f;
		this.Estate_0 = (on ? Class687.EState.On : Class687.EState.Off);
		this.On = on;
		this.InProcess = false;
	}

	// Token: 0x06004CAB RID: 19627 RVA: 0x001AB073 File Offset: 0x001A9273
	public void AddCase(float time, Action stateChangedCallback, bool switchingOn)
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
		this.method_0(switchingOn).Add(time, stateChangedCallback);
	}

	// Token: 0x06004CAC RID: 19628 RVA: 0x001AB0A7 File Offset: 0x001A92A7
	public SortedList<float, Action> method_0(bool on)
	{
		if (!on)
		{
			return this.SortedList_1;
		}
		return this.SortedList_0;
	}

	// Token: 0x06004CAD RID: 19629 RVA: 0x003B24E8 File Offset: 0x003B06E8
	public void method_1()
	{
		if (this.Ienumerator_0 == null || this.Float_3 >= this.Float_2)
		{
			return;
		}
		KeyValuePair<float, Action> keyValuePair = this.Ienumerator_0.Current;
		keyValuePair.Value();
		if (this.Ienumerator_0.MoveNext())
		{
			keyValuePair = this.Ienumerator_0.Current;
			this.Float_3 = keyValuePair.Key;
			return;
		}
		this.Ienumerator_0 = null;
	}

	// Token: 0x040043E6 RID: 17382
	[NonSerialized]
	public AnimationCurve AnimationCurve_0;

	// Token: 0x040043E7 RID: 17383
	[NonSerialized]
	public AnimationCurve AnimationCurve_1;

	// Token: 0x040043E8 RID: 17384
	[NonSerialized]
	public float Float_0;

	// Token: 0x040043E9 RID: 17385
	[NonSerialized]
	public float Float_1;

	// Token: 0x040043EA RID: 17386
	[NonSerialized]
	public float Float_2;

	// Token: 0x040043EB RID: 17387
	[NonSerialized]
	public SortedList<float, Action> SortedList_0;

	// Token: 0x040043EC RID: 17388
	[NonSerialized]
	public SortedList<float, Action> SortedList_1;

	// Token: 0x040043ED RID: 17389
	[NonSerialized]
	public IEnumerator<KeyValuePair<float, Action>> Ienumerator_0;

	// Token: 0x040043EE RID: 17390
	[NonSerialized]
	public float Float_3;

	// Token: 0x040043EF RID: 17391
	[NonSerialized]
	public Class687.EState Estate_0;

	// Token: 0x040043F0 RID: 17392
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040043F1 RID: 17393
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040043F2 RID: 17394
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x020025CA RID: 9674
	public enum EState
	{
		// Token: 0x0400DE02 RID: 56834
		Off,
		// Token: 0x0400DE03 RID: 56835
		On,
		// Token: 0x0400DE04 RID: 56836
		SwitchingOff = 3,
		// Token: 0x0400DE05 RID: 56837
		SwitchingOn = 2
	}
}
