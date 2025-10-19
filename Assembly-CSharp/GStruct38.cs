using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x02000607 RID: 1543
public struct GStruct38
{
	// Token: 0x060033E6 RID: 13286 RVA: 0x0033D994 File Offset: 0x0033BB94
	public int WriteToBuffer(byte[] buffer, int offset = 0)
	{
		int num = offset;
		offset += buffer.Write(this.hash, offset);
		offset += buffer.Write((int)this.type, offset);
		if (this.type != AnimatorControllerParameterType.Bool)
		{
			if (this.type != AnimatorControllerParameterType.Trigger)
			{
				if (this.type == AnimatorControllerParameterType.Int)
				{
					offset += buffer.Write(this.@int, offset);
					goto IL_89;
				}
				offset += buffer.Write(this.@float, offset);
				goto IL_89;
			}
		}
		offset += buffer.Write(this.@bool ? 1 : 0, offset);
		IL_89:
		return offset - num;
	}

	// Token: 0x060033E7 RID: 13287 RVA: 0x0033DA30 File Offset: 0x0033BC30
	public void ReadFromBuffer(byte[] buffer, ref int offset)
	{
		this.hash = buffer.ReadInt32(ref offset);
		this.type = (AnimatorControllerParameterType)buffer.ReadInt32(ref offset);
		if (this.type != AnimatorControllerParameterType.Bool)
		{
			if (this.type != AnimatorControllerParameterType.Trigger)
			{
				if (this.type == AnimatorControllerParameterType.Int)
				{
					this.@int = buffer.ReadInt32(ref offset);
					return;
				}
				this.@float = buffer.ReadSingle(ref offset);
				return;
			}
		}
		this.@bool = (buffer.ReadByte(ref offset) == 1);
	}

	// Token: 0x060033E8 RID: 13288 RVA: 0x0033DAA4 File Offset: 0x0033BCA4
	public static GStruct38[] GetAnimatorParams(IAnimator animator)
	{
		int parameterCount = animator.parameterCount;
		GStruct38[] array = new GStruct38[parameterCount];
		for (int i = 0; i < parameterCount; i++)
		{
			array[i].method_0(animator, i);
		}
		return array;
	}

	// Token: 0x060033E9 RID: 13289 RVA: 0x0033DADC File Offset: 0x0033BCDC
	public void method_0(IAnimator animator, int paramIndex)
	{
		AnimatorParameterInfo parameter = animator.GetParameter(paramIndex);
		this.hash = parameter.nameHash;
		this.type = parameter.type;
		if (this.type != AnimatorControllerParameterType.Bool)
		{
			if (this.type != AnimatorControllerParameterType.Trigger)
			{
				if (this.type == AnimatorControllerParameterType.Int)
				{
					this.@int = animator.GetInteger(this.hash);
					return;
				}
				this.@float = animator.GetFloat(this.hash);
				return;
			}
		}
		this.@bool = animator.GetBool(this.hash);
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x0033DB60 File Offset: 0x0033BD60
	public void Apply(IAnimator animator)
	{
		if (this.type == AnimatorControllerParameterType.Bool)
		{
			animator.SetBool(this.hash, this.@bool);
			return;
		}
		if (this.type == AnimatorControllerParameterType.Trigger)
		{
			if (this.@bool)
			{
				animator.SetTrigger(this.hash);
				return;
			}
		}
		else
		{
			if (this.type == AnimatorControllerParameterType.Int)
			{
				animator.SetInteger(this.hash, this.@int);
				return;
			}
			animator.SetFloat(this.hash, this.@float);
		}
	}

	// Token: 0x04002846 RID: 10310
	public int hash;

	// Token: 0x04002847 RID: 10311
	public AnimatorControllerParameterType type;

	// Token: 0x04002848 RID: 10312
	public bool @bool;

	// Token: 0x04002849 RID: 10313
	public int @int;

	// Token: 0x0400284A RID: 10314
	public float @float;
}
