using System;
using UnityEngine;

// Token: 0x020009EE RID: 2542
public class GClass1044
{
	// Token: 0x060052E0 RID: 21216 RVA: 0x001AF4AF File Offset: 0x001AD6AF
	public void ReadState(int state)
	{
		this.method_0(false, ref state);
	}

	// Token: 0x060052E1 RID: 21217 RVA: 0x003D6774 File Offset: 0x003D4974
	public int WriteState()
	{
		int result = 0;
		this.method_0(true, ref result);
		return result;
	}

	// Token: 0x060052E2 RID: 21218 RVA: 0x003D6790 File Offset: 0x003D4990
	public void method_0(bool write, ref int state)
	{
		int num = 0;
		int action = (int)this.Action;
		int pose = (int)this.Pose;
		int speed = (int)this.Speed;
		this.Ammo = Mathf.Clamp(this.Ammo, 0, 255);
		GClass1044.smethod_1(write, ref state, ref num, ref action, 2);
		GClass1044.smethod_0(write, ref state, ref num, ref this.Aim);
		GClass1044.smethod_1(write, ref state, ref num, ref this.EquipedItem, 4);
		GClass1044.smethod_1(write, ref state, ref num, ref this.Ammo, 8);
		GClass1044.smethod_0(write, ref state, ref num, ref this.Forvard);
		GClass1044.smethod_0(write, ref state, ref num, ref this.Backward);
		GClass1044.smethod_0(write, ref state, ref num, ref this.Right);
		GClass1044.smethod_0(write, ref state, ref num, ref this.Left);
		GClass1044.smethod_1(write, ref state, ref num, ref pose, 2);
		GClass1044.smethod_1(write, ref state, ref num, ref speed, 2);
		GClass1044.smethod_0(write, ref state, ref num, ref this.IsHit);
		this.Action = (GClass1044.ActionState)action;
		this.Pose = (GClass1044.PoseState)pose;
		this.Speed = (GClass1044.SpeedState)speed;
	}

	// Token: 0x060052E3 RID: 21219 RVA: 0x001AF4BA File Offset: 0x001AD6BA
	public static void smethod_0(bool write, ref int state, ref int position, ref bool value)
	{
		if (write)
		{
			if (value)
			{
				state |= 1 << position;
			}
		}
		else
		{
			value = ((state & 1 << position) != 0);
		}
		position++;
	}

	// Token: 0x060052E4 RID: 21220 RVA: 0x003D6880 File Offset: 0x003D4A80
	public static void smethod_1(bool write, ref int state, ref int position, ref int value, int length)
	{
		int num = (1 << length) - 1;
		if (write)
		{
			state |= (value & num) << position;
		}
		else
		{
			int num2 = state >> position;
			value = (num2 & num);
		}
		position += length;
	}

	// Token: 0x04004970 RID: 18800
	public GClass1044.ActionState Action;

	// Token: 0x04004971 RID: 18801
	public bool Aim;

	// Token: 0x04004972 RID: 18802
	public int EquipedItem;

	// Token: 0x04004973 RID: 18803
	public int Ammo;

	// Token: 0x04004974 RID: 18804
	public bool Forvard;

	// Token: 0x04004975 RID: 18805
	public bool Backward;

	// Token: 0x04004976 RID: 18806
	public bool Right;

	// Token: 0x04004977 RID: 18807
	public bool Left;

	// Token: 0x04004978 RID: 18808
	public GClass1044.PoseState Pose;

	// Token: 0x04004979 RID: 18809
	public GClass1044.SpeedState Speed;

	// Token: 0x0400497A RID: 18810
	public bool IsHit;

	// Token: 0x0200263E RID: 9790
	public enum ActionState
	{
		// Token: 0x0400DFD9 RID: 57305
		Idle,
		// Token: 0x0400DFDA RID: 57306
		Fire,
		// Token: 0x0400DFDB RID: 57307
		Reload,
		// Token: 0x0400DFDC RID: 57308
		GetPistol,
		// Token: 0x0400DFDD RID: 57309
		GetRifle,
		// Token: 0x0400DFDE RID: 57310
		Misfire
	}

	// Token: 0x0200263F RID: 9791
	public enum PoseState
	{
		// Token: 0x0400DFE0 RID: 57312
		Stay,
		// Token: 0x0400DFE1 RID: 57313
		Sit,
		// Token: 0x0400DFE2 RID: 57314
		Lay,
		// Token: 0x0400DFE3 RID: 57315
		Jump
	}

	// Token: 0x02002640 RID: 9792
	public enum SpeedState
	{
		// Token: 0x0400DFE5 RID: 57317
		Walk,
		// Token: 0x0400DFE6 RID: 57318
		Run,
		// Token: 0x0400DFE7 RID: 57319
		Sprint
	}
}
