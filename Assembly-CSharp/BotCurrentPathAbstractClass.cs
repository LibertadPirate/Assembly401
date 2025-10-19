using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003EF RID: 1007
public abstract class BotCurrentPathAbstractClass
{
	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x060020BF RID: 8383 RVA: 0x0018CB15 File Offset: 0x0018AD15
	// (set) Token: 0x060020C0 RID: 8384 RVA: 0x0018CB1D File Offset: 0x0018AD1D
	public float ReachDist { get; set; } = 0.5f;

	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x060020C1 RID: 8385
	public abstract GInterface9 TargetPoint { get; }

	// Token: 0x17000573 RID: 1395
	// (get) Token: 0x060020C2 RID: 8386 RVA: 0x0018CB26 File Offset: 0x0018AD26
	public int Length
	{
		get
		{
			return this.Vector3_0.Length;
		}
	}

	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x060020C3 RID: 8387 RVA: 0x0018CB30 File Offset: 0x0018AD30
	public int CurIndex
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0018CB38 File Offset: 0x0018AD38
	public string DebugInfo
	{
		get
		{
			return "TODO. Not implemented";
		}
	}

	// Token: 0x060020C5 RID: 8389 RVA: 0x0018CB3F File Offset: 0x0018AD3F
	public BotCurrentPathAbstractClass(Vector3[] path)
	{
		this.Vector3_1 = path[0];
		this.Vector3_0 = path;
	}

	// Token: 0x060020C6 RID: 8390 RVA: 0x0018CB66 File Offset: 0x0018AD66
	public void SetReachDist(float reachDist)
	{
		this.ReachDist = reachDist;
	}

	// Token: 0x060020C7 RID: 8391 RVA: 0x002F9474 File Offset: 0x002F7674
	public Vector3 GetReturnPoint()
	{
		if (this.Vector3_0.Length > this.Int_0)
		{
			return this.Vector3_0[this.Int_0];
		}
		if (this.Vector3_0.Length != 0)
		{
			return this.Vector3_0[this.Vector3_0.Length - 1];
		}
		return default(Vector3);
	}

	// Token: 0x060020C8 RID: 8392 RVA: 0x0018CB6F File Offset: 0x0018AD6F
	public Vector3 GetPoint(int index)
	{
		return this.Vector3_0[index];
	}

	// Token: 0x060020C9 RID: 8393
	public abstract void DrawSelectedGizmosWay(float upCoef, Color color);

	// Token: 0x060020CA RID: 8394
	public abstract void DrawDebugWay(float upCoef);

	// Token: 0x060020CB RID: 8395 RVA: 0x0018CB7D File Offset: 0x0018AD7D
	public Vector3 CurrentCorner()
	{
		return this.Vector3_0[this.Int_0];
	}

	// Token: 0x060020CC RID: 8396 RVA: 0x0018CB90 File Offset: 0x0018AD90
	public Vector3 LastCorner()
	{
		return this.Vector3_0[this.Vector3_0.Length - 1];
	}

	// Token: 0x060020CD RID: 8397 RVA: 0x0018CBA7 File Offset: 0x0018ADA7
	public bool IsLast()
	{
		return this.Int_0 >= this.Length;
	}

	// Token: 0x060020CE RID: 8398
	public abstract void Complete();

	// Token: 0x060020CF RID: 8399 RVA: 0x0018CBBA File Offset: 0x0018ADBA
	public void IncCornerIndex()
	{
		this.Int_0++;
		Action<int, Vector3[]> action = this.onPathCornerChanged;
		if (action != null)
		{
			action(this.Int_0, this.Vector3_0);
		}
		if (this.IsLast())
		{
			this.Complete();
		}
	}

	// Token: 0x060020D0 RID: 8400 RVA: 0x0018CBF5 File Offset: 0x0018ADF5
	public void CurPathChanged()
	{
		Action<int, Vector3[]> action = this.onPathCornerChanged;
		if (action == null)
		{
			return;
		}
		action(this.Int_0, this.Vector3_0);
	}

	// Token: 0x060020D1 RID: 8401 RVA: 0x002F94CC File Offset: 0x002F76CC
	public void CheckIsFinished(BotOwner bot)
	{
		Vector3 vector = bot.Position - this.TargetPoint.Position;
		float sqrMagnitude = vector.sqrMagnitude;
		if (vector.y > 0.4f)
		{
			return;
		}
		if (sqrMagnitude > this.ReachDist * this.ReachDist)
		{
			return;
		}
		this.Complete();
	}

	// Token: 0x060020D2 RID: 8402
	public abstract bool IsSame(Vector3 target, Vector3 ownerPosition);

	// Token: 0x060020D3 RID: 8403
	public abstract bool IsSame(IAICorePointLink target, Vector3 ownerPosition);

	// Token: 0x060020D4 RID: 8404 RVA: 0x0018CC13 File Offset: 0x0018AE13
	public bool IsPointOnWay(Vector3 p, float distToBeClose)
	{
		return GClass369.IsPointOnWay(this.Vector3_0, p, distToBeClose, this.CurIndex, 5);
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x002F9520 File Offset: 0x002F7720
	public List<Vector3> GetCornersFromIndex(int startIndex)
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = startIndex; i < this.Vector3_0.Length; i++)
		{
			list.Add(this.Vector3_0[i]);
		}
		return list;
	}

	// Token: 0x0400175D RID: 5981
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400175E RID: 5982
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x0400175F RID: 5983
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001760 RID: 5984
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001761 RID: 5985
	public Action<int, Vector3[]> onPathCornerChanged;
}
