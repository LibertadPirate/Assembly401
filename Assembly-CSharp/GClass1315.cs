using System;
using System.Collections.Generic;

// Token: 0x02000CD3 RID: 3283
public abstract class GClass1315 : GClass1313
{
	// Token: 0x060065A3 RID: 26019 RVA: 0x001BC0DB File Offset: 0x001BA2DB
	public GClass1315(string name, int hash, int defaultStateHash) : base(name, hash)
	{
		this.Int_0 = defaultStateHash;
		this.List_1 = new List<CurrentStateAbstractClass>();
		this.List_0 = new List<GClass1315>();
	}

	// Token: 0x060065A4 RID: 26020 RVA: 0x00421294 File Offset: 0x0041F494
	public override void ResetCache()
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].ResetCache();
		}
		for (int j = 0; j < this.List_1.Count; j++)
		{
			this.List_1[j].ResetCache();
		}
		base.ResetCache();
	}

	// Token: 0x17000E34 RID: 3636
	// (get) Token: 0x060065A5 RID: 26021 RVA: 0x001BC102 File Offset: 0x001BA302
	public int StatesCount
	{
		get
		{
			return this.List_1.Count;
		}
	}

	// Token: 0x060065A6 RID: 26022 RVA: 0x001BC10F File Offset: 0x001BA30F
	public CurrentStateAbstractClass GetState(int index)
	{
		return this.List_1[index];
	}

	// Token: 0x17000E35 RID: 3637
	// (get) Token: 0x060065A7 RID: 26023 RVA: 0x001BC11D File Offset: 0x001BA31D
	public int StatesMachinesCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x060065A8 RID: 26024 RVA: 0x001BC12A File Offset: 0x001BA32A
	public GClass1315 GetStateMachine(int index)
	{
		return this.List_0[index];
	}

	// Token: 0x17000E36 RID: 3638
	// (get) Token: 0x060065A9 RID: 26025
	public abstract GClass1313 ParentStateMachine { get; }

	// Token: 0x17000E37 RID: 3639
	// (get) Token: 0x060065AA RID: 26026 RVA: 0x001BC138 File Offset: 0x001BA338
	public int DefaultStateHash
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x060065AB RID: 26027 RVA: 0x001BC140 File Offset: 0x001BA340
	public IEnumerable<GClass1315> GetStateMachinesEnumerator()
	{
		return this.List_0;
	}

	// Token: 0x060065AC RID: 26028 RVA: 0x001BC148 File Offset: 0x001BA348
	public IEnumerable<CurrentStateAbstractClass> GetStatesEnumerator()
	{
		return this.List_1;
	}

	// Token: 0x060065AD RID: 26029 RVA: 0x004212F8 File Offset: 0x0041F4F8
	public CurrentStateAbstractClass FindDefaultState()
	{
		foreach (GClass1315 stateMachine in this.List_0)
		{
			CurrentStateAbstractClass currentStateAbstractClass = this.method_0(stateMachine);
			if (currentStateAbstractClass != null)
			{
				return currentStateAbstractClass;
			}
		}
		foreach (CurrentStateAbstractClass currentStateAbstractClass2 in this.List_1)
		{
			if (currentStateAbstractClass2.Hash == this.DefaultStateHash)
			{
				return currentStateAbstractClass2;
			}
		}
		return null;
	}

	// Token: 0x060065AE RID: 26030 RVA: 0x004213AC File Offset: 0x0041F5AC
	public CurrentStateAbstractClass method_0(GClass1315 stateMachine)
	{
		for (int i = 0; i < stateMachine.List_1.Count; i++)
		{
			if (stateMachine.List_1[i].Hash == this.DefaultStateHash)
			{
				return stateMachine.List_1[i];
			}
		}
		foreach (GClass1315 stateMachine2 in stateMachine.List_0)
		{
			CurrentStateAbstractClass currentStateAbstractClass = this.method_0(stateMachine2);
			if (currentStateAbstractClass != null)
			{
				return currentStateAbstractClass;
			}
		}
		return null;
	}

	// Token: 0x060065AF RID: 26031 RVA: 0x0042144C File Offset: 0x0041F64C
	public override void Dispose(bool disposing)
	{
		foreach (GClass1315 gclass in this.List_0)
		{
			if (gclass != null)
			{
				gclass.Dispose();
			}
		}
		this.List_0.Clear();
		foreach (CurrentStateAbstractClass currentStateAbstractClass in this.List_1)
		{
			if (currentStateAbstractClass != null)
			{
				currentStateAbstractClass.Dispose();
			}
		}
		this.List_1.Clear();
		base.Dispose(disposing);
	}

	// Token: 0x0400597F RID: 22911
	[NonSerialized]
	public List<GClass1315> List_0;

	// Token: 0x04005980 RID: 22912
	[NonSerialized]
	public List<CurrentStateAbstractClass> List_1;

	// Token: 0x04005981 RID: 22913
	[NonSerialized]
	public int Int_0;
}
