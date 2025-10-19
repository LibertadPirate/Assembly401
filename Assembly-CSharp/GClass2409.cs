using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;

// Token: 0x0200137A RID: 4986
public class GClass2409 : GClass2408
{
	// Token: 0x06009F7C RID: 40828 RVA: 0x004DED28 File Offset: 0x004DCF28
	public void UpdateInput(GInterface240[] positiveAxis, GInterface240[] negativeAxis, List<GInterface240> keys, List<GInterface240> modificator)
	{
		this.Int_1 = ((positiveAxis.Length >= negativeAxis.Length) ? 0 : 1);
		this.KeyValuePair_0[this.Int_1] = new KeyValuePair<GClass2409.EUseSide, GInterface240[]>(GClass2409.EUseSide.Positive, positiveAxis);
		this.KeyValuePair_0[(this.Int_1 + 1) % 2] = new KeyValuePair<GClass2409.EUseSide, GInterface240[]>(GClass2409.EUseSide.Negative, negativeAxis);
		this.Ginterface240_1 = keys.ToArray();
		this.Ginterface240_0 = modificator.ToArray();
		if (this.Ginterface240_1.Length == 0 && this.Ginterface240_0.Length == 0)
		{
			this.method_0(GClass2409.EAxisState.JustAxis);
			return;
		}
		this.method_0(GClass2409.EAxisState.WithKeysIdling);
	}

	// Token: 0x06009F7D RID: 40829 RVA: 0x001E2099 File Offset: 0x001E0299
	public override int GetInputCount()
	{
		return this.Ginterface240_0.Length + this.Ginterface240_1.Length + 1;
	}

	// Token: 0x06009F7E RID: 40830 RVA: 0x001E20AE File Offset: 0x001E02AE
	public override ECommand UpdateCommand(float deltaTime)
	{
		this.Class1862_1.Update();
		return ECommand.None;
	}

	// Token: 0x06009F7F RID: 40831 RVA: 0x004DEDB8 File Offset: 0x004DCFB8
	public override bool IsLowerPriority(GClass2408 combination)
	{
		if (combination == this)
		{
			return false;
		}
		KeyBindingClass keyBindingClass = combination as KeyBindingClass;
		return (keyBindingClass == null || (keyBindingClass.GameKey != this.Modificator && keyBindingClass.GameKey != EGameKey.BlindShootAbove && keyBindingClass.GameKey != EGameKey.BlindShootRight)) && base.IsLowerPriority(combination);
	}

	// Token: 0x06009F80 RID: 40832 RVA: 0x001E20BC File Offset: 0x001E02BC
	public float GetValue()
	{
		return this.Class1862_1.Value;
	}

	// Token: 0x06009F81 RID: 40833 RVA: 0x001E20C9 File Offset: 0x001E02C9
	public GClass2409 Clone()
	{
		return new GClass2409(this.GameAxis, this.Modificator);
	}

	// Token: 0x06009F82 RID: 40834 RVA: 0x004DEE00 File Offset: 0x004DD000
	public GClass2409(EAxis gameAxis)
	{
		GInterface240[] array = new GClass2412[0];
		this.Ginterface240_0 = array;
		array = new GClass2412[0];
		this.Ginterface240_1 = array;
		this.KeyValuePair_0 = new KeyValuePair<GClass2409.EUseSide, GInterface240[]>[2];
		base..ctor();
		this.GameAxis = gameAxis;
		this.IntAxis = (int)this.GameAxis;
		this.Class1862_0 = new GClass2409.Class1862[Enum.GetValues(typeof(GClass2409.EAxisState)).Length];
		this.Class1862_0[0] = new GClass2409.Class1863(this);
		this.Class1862_0[1] = new GClass2409.Class1865(this);
		this.Class1862_0[2] = new GClass2409.Class1866(this);
		this.Class1862_1 = this.Class1862_0[0];
	}

	// Token: 0x06009F83 RID: 40835 RVA: 0x001E20DC File Offset: 0x001E02DC
	public GClass2409(EAxis gameAxis, EGameKey modificator) : this(gameAxis)
	{
		this.Modificator = modificator;
	}

	// Token: 0x06009F84 RID: 40836 RVA: 0x001E20EC File Offset: 0x001E02EC
	public void method_0(GClass2409.EAxisState state)
	{
		this.Class1862_1 = this.Class1862_0[(int)state];
	}

	// Token: 0x04008275 RID: 33397
	public readonly EAxis GameAxis;

	// Token: 0x04008276 RID: 33398
	public readonly int IntAxis;

	// Token: 0x04008277 RID: 33399
	public readonly EGameKey Modificator;

	// Token: 0x04008278 RID: 33400
	[NonSerialized]
	public GInterface240[] Ginterface240_0;

	// Token: 0x04008279 RID: 33401
	[NonSerialized]
	public GInterface240[] Ginterface240_1;

	// Token: 0x0400827A RID: 33402
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400827B RID: 33403
	[NonSerialized]
	public KeyValuePair<GClass2409.EUseSide, GInterface240[]>[] KeyValuePair_0;

	// Token: 0x0400827C RID: 33404
	[NonSerialized]
	public GClass2409.Class1862[] Class1862_0;

	// Token: 0x0400827D RID: 33405
	[NonSerialized]
	public GClass2409.Class1862 Class1862_1;

	// Token: 0x02002D06 RID: 11526
	[Flags]
	public enum EUseSide
	{
		// Token: 0x0400FC79 RID: 64633
		None = 0,
		// Token: 0x0400FC7A RID: 64634
		Positive = 1,
		// Token: 0x0400FC7B RID: 64635
		Negative = 2
	}

	// Token: 0x02002D07 RID: 11527
	public enum EAxisState
	{
		// Token: 0x0400FC7D RID: 64637
		JustAxis,
		// Token: 0x0400FC7E RID: 64638
		WithKeysIdling,
		// Token: 0x0400FC7F RID: 64639
		WithKeysPressed
	}

	// Token: 0x02002D08 RID: 11528
	public abstract class Class1862
	{
		// Token: 0x0601327E RID: 78462
		public abstract void Update();

		// Token: 0x17003094 RID: 12436
		// (get) Token: 0x0601327F RID: 78463 RVA: 0x002480A0 File Offset: 0x002462A0
		// (set) Token: 0x06013280 RID: 78464 RVA: 0x002480A8 File Offset: 0x002462A8
		public float Value { get; set; }

		// Token: 0x06013281 RID: 78465 RVA: 0x006B6504 File Offset: 0x006B4704
		public virtual GClass2409.EUseSide vmethod_0(out EKeyPress keysStatus)
		{
			keysStatus = EKeyPress.Hold;
			for (int i = 0; i < this.AxisCombination.KeyValuePair_0.Length; i++)
			{
				keysStatus = EKeyPress.Hold;
				if (this.AxisCombination.KeyValuePair_0[i].Value != null && this.AxisCombination.KeyValuePair_0[i].Value.Length != 0)
				{
					int j = 0;
					while (j < this.AxisCombination.KeyValuePair_0[i].Value.Length)
					{
						if ((this.AxisCombination.KeyValuePair_0[i].Value[j].InUseBy == null || !this.AxisCombination.IsLowerPriority(this.AxisCombination.KeyValuePair_0[i].Value[j].InUseBy)) && keysStatus != EKeyPress.None)
						{
							EKeyPress ekeyPress;
							if (!this.AxisCombination.KeyValuePair_0[i].Value[j].IsAxis)
							{
								ekeyPress = this.AxisCombination.KeyValuePair_0[i].Value[j].Press;
							}
							else
							{
								ekeyPress = ((this.AxisCombination.KeyValuePair_0[i].Value[j].GetValue() > 0f) ? EKeyPress.Hold : EKeyPress.None);
							}
							keysStatus = GClass2408.MergeMatrix[(int)ekeyPress, (int)keysStatus];
							j++;
						}
						else
						{
							keysStatus = EKeyPress.None;
							IL_13E:
							if (keysStatus == EKeyPress.None)
							{
								goto IL_142;
							}
							return this.AxisCombination.KeyValuePair_0[i].Key;
						}
					}
					goto IL_13E;
				}
				IL_142:;
			}
			return GClass2409.EUseSide.None;
		}

		// Token: 0x06013282 RID: 78466 RVA: 0x006B6684 File Offset: 0x006B4884
		public float method_0(GClass2409.EUseSide side)
		{
			if (side == GClass2409.EUseSide.None)
			{
				return 0f;
			}
			float num = 1000f;
			this.method_1((side == GClass2409.EUseSide.Positive) ? this.AxisCombination.KeyValuePair_0[this.AxisCombination.Int_1].Value : this.AxisCombination.KeyValuePair_0[(this.AxisCombination.Int_1 + 1) % 2].Value, ref num);
			if (num == 0f)
			{
				return 0f;
			}
			this.method_1(this.AxisCombination.Ginterface240_1, ref num);
			if (side != GClass2409.EUseSide.Positive)
			{
				return -num;
			}
			return num;
		}

		// Token: 0x06013283 RID: 78467 RVA: 0x006B671C File Offset: 0x006B491C
		public void method_1(GInterface240[] axisGroup, ref float calculationValue)
		{
			bool flag = false;
			for (int i = 0; i < axisGroup.Length; i++)
			{
				if (axisGroup[i].IsAxis)
				{
					calculationValue = axisGroup[i].GetValue();
					if (calculationValue == 0f)
					{
						return;
					}
					flag = true;
				}
				else
				{
					float value = axisGroup[i].GetValue();
					if (value == 0f)
					{
						calculationValue = 0f;
					}
					else if (!flag && calculationValue > value)
					{
						calculationValue = value;
					}
				}
			}
		}

		// Token: 0x06013284 RID: 78468 RVA: 0x002480B1 File Offset: 0x002462B1
		public Class1862(GClass2409 axisCombination)
		{
			this.AxisCombination = axisCombination;
		}

		// Token: 0x0400FC80 RID: 64640
		[NonSerialized]
		public const float Float_0 = 1000f;

		// Token: 0x0400FC81 RID: 64641
		public readonly GClass2409 AxisCombination;

		// Token: 0x0400FC82 RID: 64642
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;
	}

	// Token: 0x02002D09 RID: 11529
	public class Class1863 : GClass2409.Class1862
	{
		// Token: 0x06013285 RID: 78469 RVA: 0x006B6788 File Offset: 0x006B4988
		public override void Update()
		{
			EKeyPress ekeyPress;
			GClass2409.EUseSide euseSide = this.vmethod_0(out ekeyPress);
			if (euseSide == GClass2409.EUseSide.None)
			{
				base.Value = 0f;
				return;
			}
			base.Value = base.method_0(euseSide);
		}

		// Token: 0x06013286 RID: 78470 RVA: 0x002480C0 File Offset: 0x002462C0
		public Class1863(GClass2409 axisCombination) : base(axisCombination)
		{
		}
	}

	// Token: 0x02002D0A RID: 11530
	public abstract class Class1864 : GClass2409.Class1862
	{
		// Token: 0x06013287 RID: 78471 RVA: 0x002480C9 File Offset: 0x002462C9
		public Class1864(GClass2409 axisCombination) : base(axisCombination)
		{
		}

		// Token: 0x06013288 RID: 78472 RVA: 0x006B67BC File Offset: 0x006B49BC
		public override GClass2409.EUseSide vmethod_0(out EKeyPress keysStatus)
		{
			GClass2409.EUseSide euseSide = base.vmethod_0(out keysStatus);
			if (euseSide == GClass2409.EUseSide.None)
			{
				return euseSide;
			}
			for (int i = 0; i < this.AxisCombination.Ginterface240_1.Length; i++)
			{
				if (this.AxisCombination.Ginterface240_1[i].InUseBy != null && this.AxisCombination.IsLowerPriority(this.AxisCombination.Ginterface240_1[i].InUseBy))
				{
					keysStatus = EKeyPress.None;
					return GClass2409.EUseSide.None;
				}
				keysStatus = GClass2408.MergeMatrix[(int)keysStatus, (int)this.AxisCombination.Ginterface240_1[i].Press];
			}
			for (int j = 0; j < this.AxisCombination.Ginterface240_0.Length; j++)
			{
				if (this.AxisCombination.Ginterface240_0[j].InUseBy != null && this.AxisCombination.IsLowerPriority(this.AxisCombination.Ginterface240_0[j].InUseBy))
				{
					keysStatus = EKeyPress.None;
					return GClass2409.EUseSide.None;
				}
				keysStatus = GClass2408.MergeMatrix[(int)keysStatus, (int)this.AxisCombination.Ginterface240_0[j].Press];
			}
			return euseSide;
		}

		// Token: 0x06013289 RID: 78473 RVA: 0x006B68BC File Offset: 0x006B4ABC
		public void method_2(GClass2409.EUseSide useSide)
		{
			for (int i = 0; i < this.AxisCombination.Ginterface240_1.Length; i++)
			{
				this.AxisCombination.Ginterface240_1[i].InUseBy = this.AxisCombination;
			}
			GInterface240[] array = (useSide == GClass2409.EUseSide.Positive) ? this.AxisCombination.KeyValuePair_0[this.AxisCombination.Int_1].Value : this.AxisCombination.KeyValuePair_0[(this.AxisCombination.Int_1 + 1) % 2].Value;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].InUseBy = this.AxisCombination;
			}
		}

		// Token: 0x0601328A RID: 78474 RVA: 0x006B6960 File Offset: 0x006B4B60
		public void method_3()
		{
			for (int i = 0; i < this.AxisCombination.Ginterface240_1.Length; i++)
			{
				if (this.AxisCombination.Ginterface240_1[i].InUseBy == this.AxisCombination)
				{
					this.AxisCombination.Ginterface240_1[i].InUseBy = null;
				}
			}
			for (int j = 0; j < this.AxisCombination.KeyValuePair_0.Length; j++)
			{
				for (int k = 0; k < this.AxisCombination.KeyValuePair_0[j].Value.Length; k++)
				{
					if (this.AxisCombination.KeyValuePair_0[j].Value[k].InUseBy == this.AxisCombination)
					{
						this.AxisCombination.KeyValuePair_0[j].Value[k].InUseBy = null;
					}
				}
			}
		}
	}

	// Token: 0x02002D0B RID: 11531
	public class Class1865 : GClass2409.Class1864
	{
		// Token: 0x0601328B RID: 78475 RVA: 0x006B6A30 File Offset: 0x006B4C30
		public override void Update()
		{
			EKeyPress ekeyPress;
			GClass2409.EUseSide euseSide = this.vmethod_0(out ekeyPress);
			if (euseSide != GClass2409.EUseSide.None && (ekeyPress == EKeyPress.Down || ekeyPress == EKeyPress.Hold))
			{
				base.method_2(euseSide);
				this.AxisCombination.method_0(GClass2409.EAxisState.WithKeysPressed);
			}
			base.Value = 0f;
		}

		// Token: 0x0601328C RID: 78476 RVA: 0x002480D2 File Offset: 0x002462D2
		public Class1865(GClass2409 axisCombination) : base(axisCombination)
		{
		}
	}

	// Token: 0x02002D0C RID: 11532
	public class Class1866 : GClass2409.Class1864
	{
		// Token: 0x0601328D RID: 78477 RVA: 0x006B6A70 File Offset: 0x006B4C70
		public override void Update()
		{
			EKeyPress ekeyPress;
			GClass2409.EUseSide euseSide = this.vmethod_0(out ekeyPress);
			if (euseSide != GClass2409.EUseSide.None && ekeyPress != EKeyPress.Up && ekeyPress != EKeyPress.None)
			{
				base.method_2(euseSide);
				base.Value = base.method_0(euseSide);
				return;
			}
			base.method_3();
			this.AxisCombination.method_0(GClass2409.EAxisState.WithKeysIdling);
			base.Value = 0f;
		}

		// Token: 0x0601328E RID: 78478 RVA: 0x002480DB File Offset: 0x002462DB
		public Class1866(GClass2409 axisCombination) : base(axisCombination)
		{
		}
	}
}
