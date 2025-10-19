using System;
using Interpolation;
using UnityEngine;

// Token: 0x02000CC3 RID: 3267
public abstract class GClass1311
{
	// Token: 0x06006531 RID: 25905 RVA: 0x001BBA3C File Offset: 0x001B9C3C
	public static EBoundType Next(this EBoundType value)
	{
		if (value <= EBoundType.LessOrEqual)
		{
			if (value == EBoundType.Less)
			{
				return EBoundType.GreaterOrEqual;
			}
			if (value == EBoundType.LessOrEqual)
			{
				return EBoundType.Equals;
			}
		}
		else
		{
			if (value == EBoundType.Equals)
			{
				return EBoundType.GreaterOrEqual;
			}
			if (value == EBoundType.GreaterOrEqual)
			{
				return EBoundType.Greater;
			}
		}
		Debug.LogException(new ArgumentOutOfRangeException("value", value, "To get next value origin must be < Greater"));
		return EBoundType.Unknown;
	}
}
