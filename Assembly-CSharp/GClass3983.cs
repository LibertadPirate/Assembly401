using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.RocketLauncher.Explosion;
using UnityEngine;

// Token: 0x02002105 RID: 8453
public class GClass3983 : GInterface507
{
	// Token: 0x1400045D RID: 1117
	// (add) Token: 0x0601085C RID: 67676 RVA: 0x006301D8 File Offset: 0x0062E3D8
	// (remove) Token: 0x0601085D RID: 67677 RVA: 0x00630210 File Offset: 0x0062E410
	public event GInterface507.GDelegate89 OnColliderDetectedEvent
	{
		[CompilerGenerated]
		add
		{
			GInterface507.GDelegate89 gdelegate = this.gdelegate89_0;
			GInterface507.GDelegate89 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GInterface507.GDelegate89 value2 = (GInterface507.GDelegate89)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GInterface507.GDelegate89>(ref this.gdelegate89_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			GInterface507.GDelegate89 gdelegate = this.gdelegate89_0;
			GInterface507.GDelegate89 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				GInterface507.GDelegate89 value2 = (GInterface507.GDelegate89)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<GInterface507.GDelegate89>(ref this.gdelegate89_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x1400045E RID: 1118
	// (add) Token: 0x0601085E RID: 67678 RVA: 0x00630248 File Offset: 0x0062E448
	// (remove) Token: 0x0601085F RID: 67679 RVA: 0x00630280 File Offset: 0x0062E480
	public event Action<IEnumerable<GStruct455>> OnNewCalcalateIterationEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<GStruct455>> action = this.action_0;
			Action<IEnumerable<GStruct455>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GStruct455>> value2 = (Action<IEnumerable<GStruct455>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GStruct455>>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<GStruct455>> action = this.action_0;
			Action<IEnumerable<GStruct455>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GStruct455>> value2 = (Action<IEnumerable<GStruct455>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GStruct455>>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400045F RID: 1119
	// (add) Token: 0x06010860 RID: 67680 RVA: 0x006302B8 File Offset: 0x0062E4B8
	// (remove) Token: 0x06010861 RID: 67681 RVA: 0x006302F0 File Offset: 0x0062E4F0
	public event Action<IEnumerable<GStruct455>> CollectionUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<GStruct455>> action = this.action_1;
			Action<IEnumerable<GStruct455>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GStruct455>> value2 = (Action<IEnumerable<GStruct455>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GStruct455>>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<GStruct455>> action = this.action_1;
			Action<IEnumerable<GStruct455>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GStruct455>> value2 = (Action<IEnumerable<GStruct455>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GStruct455>>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000460 RID: 1120
	// (add) Token: 0x06010862 RID: 67682 RVA: 0x00630328 File Offset: 0x0062E528
	// (remove) Token: 0x06010863 RID: 67683 RVA: 0x00630360 File Offset: 0x0062E560
	public event Action OnExplosionEndedEvent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002BA2 RID: 11170
	// (get) Token: 0x06010864 RID: 67684 RVA: 0x0022C083 File Offset: 0x0022A283
	public float Single_0
	{
		get
		{
			return (float)this.Int_4 / (float)this.Int_2;
		}
	}

	// Token: 0x17002BA3 RID: 11171
	// (get) Token: 0x06010865 RID: 67685 RVA: 0x0022C094 File Offset: 0x0022A294
	public IEnumerable<GStruct455> ComputableUnits
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17002BA4 RID: 11172
	// (get) Token: 0x06010866 RID: 67686 RVA: 0x0022C09C File Offset: 0x0022A29C
	public IEnumerable<GStruct455> ComputableUnitsFull
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x17002BA5 RID: 11173
	// (get) Token: 0x06010867 RID: 67687 RVA: 0x0022C0A4 File Offset: 0x0022A2A4
	public IEnumerable<GStruct455> RandomInnerGrid
	{
		get
		{
			return this.Gstruct455_0;
		}
	}

	// Token: 0x06010868 RID: 67688 RVA: 0x00630398 File Offset: 0x0062E598
	public GClass3983()
	{
		this.Int_1 = 100;
		this.Bool_0 = new bool[this.Int_1 * 2, this.Int_1 * 2, this.Int_1 * 2];
		this.List_0 = new List<GStruct455>(4500);
		this.List_1 = new List<GStruct455>(10000);
		this.Gstruct455_0 = new GStruct455[100];
		this.Int_0 = 10;
		this.Collider_0 = new Collider[this.Int_0];
	}

	// Token: 0x06010869 RID: 67689 RVA: 0x0022C0AC File Offset: 0x0022A2AC
	public void Initialize(Func<float> explosionRadiusGetter, Func<float> explosionPropagationSpeed, Func<float> unitSize, Func<ComputableUnitType> unitType)
	{
		this.Func_0 = explosionRadiusGetter;
		this.Func_1 = explosionPropagationSpeed;
		this.Func_2 = unitSize;
		this.Func_3 = unitType;
	}

	// Token: 0x0601086A RID: 67690 RVA: 0x00630644 File Offset: 0x0062E844
	public void method_0(GStruct455 epicenterUnit)
	{
		foreach (Vector3Int vector3Int in this.Vector3Int_0)
		{
			GStruct455 item = new GStruct455
			{
				WorldPosition = epicenterUnit.WorldPosition + this.Func_2() * vector3Int,
				NormalizedGripPosition = epicenterUnit.NormalizedGripPosition + vector3Int,
				Direction = vector3Int,
				Weight = this.Single_0
			};
			bool? flag;
			this.method_10(ref item, out flag);
			if (flag.Value)
			{
				this.List_0.Add(item);
				this.List_1.Add(item);
				this.Int_4--;
			}
			this.method_1(epicenterUnit.NormalizedGripPosition + vector3Int);
		}
	}

	// Token: 0x0601086B RID: 67691 RVA: 0x0022C0CB File Offset: 0x0022A2CB
	public IEnumerator StartPropagation(Vector3 epicenter)
	{
		this.Int_2 = this.method_6();
		this.Int_3 = this.method_7();
		this.Int_6 = this.Int_2 / this.Int_3;
		this.Int_7 = this.Int_6;
		this.Int_4 = this.Int_2;
		this.Int_5 = 0;
		GStruct455 gstruct = new GStruct455
		{
			WorldPosition = new Vector3(epicenter.x, epicenter.y, epicenter.z),
			NormalizedGripPosition = new Vector3Int(0, 0, 0),
			Weight = 1f
		};
		this.List_0.Add(gstruct);
		this.List_1.Add(gstruct);
		this.Int_4--;
		this.method_0(gstruct);
		IL_29C:
		while (this.Int_4 > 0)
		{
			int num;
			for (int i = this.List_0.Count - 1; i >= 0; i = num - 1)
			{
				GStruct455 gstruct2 = this.List_0[i];
				Vector3Int vector3Int;
				if (this.method_8(ref gstruct2, out vector3Int))
				{
					Vector3Int vector3Int2 = new Vector3Int(gstruct2.NormalizedGripPosition.x + vector3Int.x, gstruct2.NormalizedGripPosition.y + vector3Int.y, gstruct2.NormalizedGripPosition.z + vector3Int.z);
					GStruct455 item = new GStruct455
					{
						WorldPosition = gstruct2.WorldPosition + this.Func_2() * vector3Int,
						NormalizedGripPosition = vector3Int2,
						Direction = vector3Int,
						Weight = this.Single_0
					};
					bool? flag;
					this.method_10(ref item, out flag);
					if (flag.Value)
					{
						this.List_0.Add(item);
						this.List_1.Add(item);
						this.Int_4--;
						this.Int_7--;
					}
					this.method_1(vector3Int2);
					if (!this.method_5())
					{
						if (!this.method_4())
						{
							goto IL_23D;
						}
						this.Int_7 = this.Int_6;
						this.Int_5++;
						if (!this.method_3())
						{
							Action<IEnumerable<GStruct455>> action = this.action_1;
							if (action != null)
							{
								action(this.List_0);
							}
							yield return null;
							goto IL_23D;
						}
					}
					IL_27F:
					if (this.List_0.Count != 0 && !this.method_3() && !this.method_5())
					{
						goto IL_29C;
					}
					goto IL_2D1;
				}
				else
				{
					this.List_0.RemoveAt(i);
				}
				IL_23D:
				num = i;
			}
			goto Block_5;
			IL_2D1:
			this.method_9();
			Action action2 = this.action_2;
			if (action2 != null)
			{
				action2();
			}
			yield break;
			Block_5:
			goto IL_27F;
		}
		goto IL_2D1;
	}

	// Token: 0x0601086C RID: 67692 RVA: 0x0022C0E1 File Offset: 0x0022A2E1
	public void method_1(Vector3Int normalizePos)
	{
		this.Bool_0[normalizePos.x + this.Int_1, normalizePos.y + this.Int_1, normalizePos.z + this.Int_1] = true;
	}

	// Token: 0x0601086D RID: 67693 RVA: 0x0022C119 File Offset: 0x0022A319
	public bool method_2(Vector3Int normalizePos)
	{
		return this.Bool_0[normalizePos.x + this.Int_1, normalizePos.y + this.Int_1, normalizePos.z + this.Int_1];
	}

	// Token: 0x0601086E RID: 67694 RVA: 0x0022C150 File Offset: 0x0022A350
	public bool method_3()
	{
		return this.Int_5 > this.Int_3;
	}

	// Token: 0x0601086F RID: 67695 RVA: 0x0022C163 File Offset: 0x0022A363
	public bool method_4()
	{
		return this.Int_7 <= 0;
	}

	// Token: 0x06010870 RID: 67696 RVA: 0x0022C171 File Offset: 0x0022A371
	public bool method_5()
	{
		return this.Int_2 <= 0;
	}

	// Token: 0x06010871 RID: 67697 RVA: 0x0063071C File Offset: 0x0062E91C
	public int method_6()
	{
		float num = 12.566371f * Mathf.Abs(Mathf.Pow(this.Func_0(), 3f)) / 3f;
		float num2 = Mathf.Pow(this.Func_2(), 3f);
		return Mathf.CeilToInt(num / num2);
	}

	// Token: 0x06010872 RID: 67698 RVA: 0x0063076C File Offset: 0x0062E96C
	public int method_7()
	{
		float num = 12.566371f * Mathf.Abs(Mathf.Pow(this.Func_0(), 3f)) / 3f;
		float num2 = this.Func_1();
		return Mathf.CeilToInt(num / num2);
	}

	// Token: 0x06010873 RID: 67699 RVA: 0x006307B4 File Offset: 0x0062E9B4
	public bool method_8(ref GStruct455 unit, out Vector3Int direction)
	{
		int x = unit.Direction.x;
		int y = unit.Direction.y;
		int z = unit.Direction.z;
		int x2 = unit.NormalizedGripPosition.x;
		int y2 = unit.NormalizedGripPosition.y;
		int z2 = unit.NormalizedGripPosition.z;
		if (unit.Weight < 0.2f)
		{
			foreach (Vector3Int vector3Int in this.Vector3Int_1)
			{
				int x3 = vector3Int.x;
				int y3 = vector3Int.y;
				int z3 = vector3Int.z;
				if (x * x3 + y * y3 + z * z3 >= 0)
				{
					Vector3Int normalizePos = new Vector3Int(x2 + x3, y2 + y3, z2 + z3);
					if (!this.method_2(normalizePos))
					{
						direction = vector3Int;
						return true;
					}
				}
			}
		}
		else
		{
			foreach (Vector3Int vector3Int2 in this.Vector3Int_0)
			{
				int x4 = vector3Int2.x;
				int y4 = vector3Int2.y;
				int z4 = vector3Int2.z;
				if (x * x4 + y * y4 + z * z4 > 0)
				{
					Vector3Int normalizePos2 = new Vector3Int(x2 + x4, y2 + y4, z2 + z4);
					if (!this.method_2(normalizePos2))
					{
						direction = vector3Int2;
						return true;
					}
				}
			}
		}
		direction = Vector3Int.zero;
		return false;
	}

	// Token: 0x06010874 RID: 67700 RVA: 0x0063091C File Offset: 0x0062EB1C
	public void method_9()
	{
		for (int i = 0; i < 100; i++)
		{
			this.Gstruct455_0[i] = this.List_1[UnityEngine.Random.Range(0, this.List_1.Count)];
		}
	}

	// Token: 0x06010875 RID: 67701 RVA: 0x00630960 File Offset: 0x0062EB60
	public void method_10(ref GStruct455 unit, out bool? canExpand)
	{
		canExpand = new bool?(true);
		this.method_11();
		Physics.OverlapBoxNonAlloc(unit.WorldPosition, this.Func_2() * 0.5f * Vector3.one, this.Collider_0, Quaternion.identity, LayerMaskClass.PlayerCollisionsMask);
		foreach (Collider collider in this.Collider_0)
		{
			if (collider == null)
			{
				return;
			}
			bool? flag = canExpand;
			GInterface507.GDelegate89 gdelegate = this.gdelegate89_0;
			canExpand = (flag & ((gdelegate != null) ? new bool?(gdelegate(collider, unit)) : null));
		}
	}

	// Token: 0x06010876 RID: 67702 RVA: 0x0022C17F File Offset: 0x0022A37F
	public void method_11()
	{
		Array.Clear(this.Collider_0, 0, this.Int_0);
	}

	// Token: 0x0400CB86 RID: 52102
	[CompilerGenerated]
	private GInterface507.GDelegate89 gdelegate89_0;

	// Token: 0x0400CB87 RID: 52103
	[CompilerGenerated]
	private Action<IEnumerable<GStruct455>> action_0;

	// Token: 0x0400CB88 RID: 52104
	[CompilerGenerated]
	private Action<IEnumerable<GStruct455>> action_1;

	// Token: 0x0400CB89 RID: 52105
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400CB8A RID: 52106
	[NonSerialized]
	public bool[,,] Bool_0;

	// Token: 0x0400CB8B RID: 52107
	[NonSerialized]
	public List<GStruct455> List_0;

	// Token: 0x0400CB8C RID: 52108
	[NonSerialized]
	public List<GStruct455> List_1;

	// Token: 0x0400CB8D RID: 52109
	[NonSerialized]
	public GStruct455[] Gstruct455_0;

	// Token: 0x0400CB8E RID: 52110
	[NonSerialized]
	public Func<float> Func_0;

	// Token: 0x0400CB8F RID: 52111
	[NonSerialized]
	public Func<float> Func_1;

	// Token: 0x0400CB90 RID: 52112
	[NonSerialized]
	public Func<float> Func_2;

	// Token: 0x0400CB91 RID: 52113
	[NonSerialized]
	public Func<ComputableUnitType> Func_3;

	// Token: 0x0400CB92 RID: 52114
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CB93 RID: 52115
	[NonSerialized]
	public Collider[] Collider_0;

	// Token: 0x0400CB94 RID: 52116
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400CB95 RID: 52117
	[NonSerialized]
	public int Int_2;

	// Token: 0x0400CB96 RID: 52118
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400CB97 RID: 52119
	[NonSerialized]
	public int Int_4;

	// Token: 0x0400CB98 RID: 52120
	[NonSerialized]
	public int Int_5;

	// Token: 0x0400CB99 RID: 52121
	[NonSerialized]
	public int Int_6;

	// Token: 0x0400CB9A RID: 52122
	[NonSerialized]
	public int Int_7;

	// Token: 0x0400CB9B RID: 52123
	[NonSerialized]
	public Vector3Int[] Vector3Int_0 = new Vector3Int[]
	{
		new Vector3Int(1, 0, 0),
		new Vector3Int(-1, 0, 0),
		new Vector3Int(0, 1, 0),
		new Vector3Int(0, -1, 0),
		new Vector3Int(0, 0, 1),
		new Vector3Int(0, 0, -1),
		new Vector3Int(1, 1, 0),
		new Vector3Int(1, -1, 0),
		new Vector3Int(-1, 1, 0),
		new Vector3Int(-1, -1, 0),
		new Vector3Int(1, 0, 1),
		new Vector3Int(1, 0, -1),
		new Vector3Int(-1, 0, 1),
		new Vector3Int(-1, 0, -1),
		new Vector3Int(0, 1, 1),
		new Vector3Int(0, 1, -1),
		new Vector3Int(0, -1, 1),
		new Vector3Int(0, -1, -1),
		new Vector3Int(1, 1, 1),
		new Vector3Int(1, 1, -1),
		new Vector3Int(1, -1, 1),
		new Vector3Int(1, -1, -1),
		new Vector3Int(-1, 1, 1),
		new Vector3Int(-1, 1, -1),
		new Vector3Int(-1, -1, 1),
		new Vector3Int(-1, -1, -1)
	};

	// Token: 0x0400CB9C RID: 52124
	[NonSerialized]
	public Vector3Int[] Vector3Int_1 = new Vector3Int[]
	{
		new Vector3Int(1, 0, 0),
		new Vector3Int(-1, 0, 0),
		new Vector3Int(0, 0, 1),
		new Vector3Int(0, 0, -1),
		new Vector3Int(1, 0, 1),
		new Vector3Int(1, 0, -1),
		new Vector3Int(-1, 0, 1),
		new Vector3Int(-1, 0, -1)
	};

	// Token: 0x0200387D RID: 14461
	// (Invoke) Token: 0x06015824 RID: 88100
	public delegate bool GDelegate88(Collider collider, GStruct455 unit);
}
