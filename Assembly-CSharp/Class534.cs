using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200074D RID: 1869
public class Class534
{
	// Token: 0x170009C7 RID: 2503
	// (get) Token: 0x06003E0F RID: 15887 RVA: 0x001A0C88 File Offset: 0x0019EE88
	public bool WillChange
	{
		get
		{
			return this.AnimationState_0 == null || this.AnimationState_0.time >= this.Float_0;
		}
	}

	// Token: 0x170009C8 RID: 2504
	// (get) Token: 0x06003E10 RID: 15888 RVA: 0x001A0CB0 File Offset: 0x0019EEB0
	public float Delta
	{
		get
		{
			if (this.AnimationState_0 == null)
			{
				return 0f;
			}
			return this.AnimationState_0.time - this.Float_0;
		}
	}

	// Token: 0x06003E11 RID: 15889 RVA: 0x001A0CD8 File Offset: 0x0019EED8
	public Class534(Animation animation)
	{
		this.Animation_0 = animation;
	}

	// Token: 0x06003E12 RID: 15890 RVA: 0x001A0CFD File Offset: 0x0019EEFD
	public void Add(string name, float time = -1f)
	{
		this.Animation_0[name].wrapMode = WrapMode.ClampForever;
		this.LinkedList_0.AddLast(new Class534.Class535(name, time));
	}

	// Token: 0x06003E13 RID: 15891 RVA: 0x001A0D24 File Offset: 0x0019EF24
	public void Reset()
	{
		if (this.AnimationState_0 != null)
		{
			this.Animation_0.Rewind(this.AnimationState_0.name);
			this.AnimationState_0 = null;
		}
	}

	// Token: 0x06003E14 RID: 15892 RVA: 0x003656FC File Offset: 0x003638FC
	public void Update()
	{
		if (this.LinkedList_0.First == null)
		{
			return;
		}
		float num;
		if (this.AnimationState_0 != null && this.AnimationState_0.enabled)
		{
			num = ((this.LinkedList_0.First.Value.Time == -1f) ? (this.AnimationState_0.time - this.Float_0) : (Time.time - this.LinkedList_0.First.Value.Time));
		}
		else
		{
			num = 0f;
		}
		if (num >= 0f)
		{
			this.Class535_0 = this.LinkedList_0.First.Value;
			this.LinkedList_0.RemoveFirst();
			this.AnimationState_0 = this.Animation_0[this.Class535_0.Name];
			this.Animation_0[this.Class535_0.Name].time = num;
			this.Animation_0.CrossFade(this.Class535_0.Name, this.FadeLength, PlayMode.StopSameLayer);
			this.Float_0 = this.AnimationState_0.length;
		}
	}

	// Token: 0x06003E15 RID: 15893 RVA: 0x00365818 File Offset: 0x00363A18
	public void method_0()
	{
		if (this.LinkedList_0.First == null)
		{
			return;
		}
		float num = (!(this.AnimationState_0 != null) || !this.AnimationState_0.enabled) ? 0f : (this.AnimationState_0.time - this.Float_0);
		if (num >= 0f)
		{
			this.Class535_0 = this.LinkedList_0.First.Value;
			this.LinkedList_0.RemoveFirst();
			this.AnimationState_0 = this.Animation_0[this.Class535_0.Name];
			this.Animation_0[this.Class535_0.Name].time = num;
			this.Animation_0.Play(this.Class535_0.Name);
			this.Float_0 = this.AnimationState_0.length;
		}
	}

	// Token: 0x04003284 RID: 12932
	[NonSerialized]
	public Animation Animation_0;

	// Token: 0x04003285 RID: 12933
	[NonSerialized]
	public LinkedList<Class534.Class535> LinkedList_0 = new LinkedList<Class534.Class535>();

	// Token: 0x04003286 RID: 12934
	[NonSerialized]
	public Class534.Class535 Class535_0;

	// Token: 0x04003287 RID: 12935
	[NonSerialized]
	public AnimationState AnimationState_0;

	// Token: 0x04003288 RID: 12936
	[NonSerialized]
	public float Float_0;

	// Token: 0x04003289 RID: 12937
	public float FadeLength = 0.1f;

	// Token: 0x02002499 RID: 9369
	public class Class535
	{
		// Token: 0x060114A6 RID: 70822 RVA: 0x00233AE9 File Offset: 0x00231CE9
		public Class535(string name, float time)
		{
			this.Name = name;
			this.Time = time;
		}

		// Token: 0x0400D89C RID: 55452
		public string Name;

		// Token: 0x0400D89D RID: 55453
		public float Time = -1f;
	}
}
