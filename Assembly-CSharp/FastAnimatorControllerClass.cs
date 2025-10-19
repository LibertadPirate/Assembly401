using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02000CCD RID: 3277
public class FastAnimatorControllerClass : GClass1313
{
	// Token: 0x17000E2C RID: 3628
	// (get) Token: 0x06006571 RID: 25969 RVA: 0x001BBEC2 File Offset: 0x001BA0C2
	// (set) Token: 0x06006572 RID: 25970 RVA: 0x001BBECA File Offset: 0x001BA0CA
	public List<GClass1312> AllStates { get; set; }

	// Token: 0x17000E2D RID: 3629
	// (get) Token: 0x06006573 RID: 25971 RVA: 0x001BBED3 File Offset: 0x001BA0D3
	public int LayersCount
	{
		get
		{
			return this.List_1.Count;
		}
	}

	// Token: 0x17000E2E RID: 3630
	// (get) Token: 0x06006574 RID: 25972 RVA: 0x001BBEE0 File Offset: 0x001BA0E0
	public int ParametersCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x17000E2F RID: 3631
	// (get) Token: 0x06006575 RID: 25973 RVA: 0x001BBEED File Offset: 0x001BA0ED
	public string UnityAnimatorControllerObjectHash
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x06006576 RID: 25974 RVA: 0x001BBEF5 File Offset: 0x001BA0F5
	public FastAnimatorControllerClass(string name, int hash, string unityAnimatorControllerObjectHash) : base(name, hash)
	{
		this.String_0 = unityAnimatorControllerObjectHash;
		this.List_1 = new List<GClass1316>();
		this.List_0 = new List<SpeedAnimParamClass>();
		this.RefreshAllStates();
	}

	// Token: 0x06006577 RID: 25975 RVA: 0x00420D00 File Offset: 0x0041EF00
	public void RefreshAllStates()
	{
		int num = 0;
		foreach (GClass1316 stateMachine in this.List_1)
		{
			num += this.method_1(stateMachine);
		}
		this.AllStates = new List<GClass1312>(num);
		foreach (GClass1316 stateMachine2 in this.List_1)
		{
			this.method_0(stateMachine2);
		}
	}

	// Token: 0x06006578 RID: 25976 RVA: 0x001BBF22 File Offset: 0x001BA122
	public GClass1316 GetLayerStateMachine(int layerIndex)
	{
		return this.List_1[layerIndex];
	}

	// Token: 0x06006579 RID: 25977 RVA: 0x001BBF30 File Offset: 0x001BA130
	public SpeedAnimParamClass GetParameter(int parameterIndex)
	{
		return this.List_0[parameterIndex];
	}

	// Token: 0x0600657A RID: 25978 RVA: 0x00420DA8 File Offset: 0x0041EFA8
	public SpeedAnimParamClass FindParameter(string name)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (string.Equals(this.List_0[i].Name, name, StringComparison.Ordinal))
			{
				return this.List_0[i];
			}
		}
		return null;
	}

	// Token: 0x0600657B RID: 25979 RVA: 0x00420DF4 File Offset: 0x0041EFF4
	public SpeedAnimParamClass FindParameter(int nameHash)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (this.List_0[i].NameHash == nameHash)
			{
				return this.List_0[i];
			}
		}
		return null;
	}

	// Token: 0x0600657C RID: 25980 RVA: 0x001BBF3E File Offset: 0x001BA13E
	public IEnumerable<GClass1316> GetLayerStateMachinesEnumerator()
	{
		return this.List_1;
	}

	// Token: 0x0600657D RID: 25981 RVA: 0x001BBF46 File Offset: 0x001BA146
	public IEnumerable<SpeedAnimParamClass> GetParameters()
	{
		return this.List_0;
	}

	// Token: 0x0600657E RID: 25982 RVA: 0x001BBF4E File Offset: 0x001BA14E
	public T[] GetBehaviors<T>()
	{
		return this.AllStates.SelectMany(new Func<GClass1312, IEnumerable<GClass1328>>(FastAnimatorControllerClass.Class906<T>.class906_0.method_0)).OfType<T>().ToArray<T>();
	}

	// Token: 0x0600657F RID: 25983 RVA: 0x00420E3C File Offset: 0x0041F03C
	public override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (this.List_0 != null)
			{
				for (int i = 0; i < this.List_0.Count; i++)
				{
					ThresholdClass thresholdClass = this.List_0[i];
					this.List_0[i] = null;
					thresholdClass.Dispose();
				}
				this.List_0 = null;
			}
			if (this.List_1 != null)
			{
				for (int j = 0; j < this.List_1.Count; j++)
				{
					GClass1312 gclass = this.List_1[j];
					this.List_1[j] = null;
					gclass.Dispose();
				}
				this.List_1 = null;
			}
		}
		base.Dispose(disposing);
	}

	// Token: 0x06006580 RID: 25984 RVA: 0x00420EDC File Offset: 0x0041F0DC
	public override void ResetCache()
	{
		for (int i = 0; i < this.List_1.Count; i++)
		{
			this.List_1[i].ResetCache();
		}
	}

	// Token: 0x06006581 RID: 25985 RVA: 0x00420F10 File Offset: 0x0041F110
	public void method_0(GClass1315 stateMachine)
	{
		this.AllStates.AddRange(stateMachine.List_1);
		foreach (GClass1315 stateMachine2 in stateMachine.List_0)
		{
			this.method_0(stateMachine2);
		}
	}

	// Token: 0x06006582 RID: 25986 RVA: 0x00420F78 File Offset: 0x0041F178
	public int method_1(GClass1315 stateMachine)
	{
		int num = stateMachine.List_1.Count;
		foreach (GClass1315 stateMachine2 in stateMachine.List_0)
		{
			num += this.method_1(stateMachine2);
		}
		return num;
	}

	// Token: 0x04005961 RID: 22881
	[NonSerialized]
	public string String_0;

	// Token: 0x04005962 RID: 22882
	[NonSerialized]
	public List<SpeedAnimParamClass> List_0;

	// Token: 0x04005963 RID: 22883
	[NonSerialized]
	public List<GClass1316> List_1;

	// Token: 0x04005964 RID: 22884
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass1312> List_2;

	// Token: 0x02002765 RID: 10085
	[CompilerGenerated]
	[Serializable]
	public class Class906<T>
	{
		// Token: 0x06011C39 RID: 72761 RVA: 0x00238DC5 File Offset: 0x00236FC5
		public IEnumerable<GClass1328> method_0(GClass1312 s)
		{
			return s.Gclass1328_0;
		}

		// Token: 0x0400E48B RID: 58507
		public static readonly FastAnimatorControllerClass.Class906<T> class906_0 = new FastAnimatorControllerClass.Class906<T>();

		// Token: 0x0400E48C RID: 58508
		public static Func<GClass1312, IEnumerable<GClass1328>> func_0;
	}
}
