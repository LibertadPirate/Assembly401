using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020010D1 RID: 4305
public abstract class GClass2076
{
	// Token: 0x06008694 RID: 34452 RVA: 0x0048C014 File Offset: 0x0048A214
	public static EMovementDirection ConvertToMovementDirection(Vector2 movementDirection)
	{
		float x = movementDirection.x;
		float y = movementDirection.y;
		if (Math.Abs(x) < 1E-45f)
		{
			if (y >= 1E-45f)
			{
				return EMovementDirection.Front;
			}
			if (y <= -1E-45f)
			{
				return EMovementDirection.Back;
			}
			return EMovementDirection.None;
		}
		else
		{
			float num = Math.Abs(y / x);
			if (num > 2f)
			{
				if (y <= 0f)
				{
					return EMovementDirection.Back;
				}
				return EMovementDirection.Front;
			}
			else if (num < 0.5f)
			{
				if (x <= 0f)
				{
					return EMovementDirection.Left;
				}
				return EMovementDirection.Right;
			}
			else if (x > 0f)
			{
				if (y <= 0f)
				{
					return EMovementDirection.BackRight;
				}
				return EMovementDirection.FrontRight;
			}
			else
			{
				if (y <= 0f)
				{
					return EMovementDirection.BackLeft;
				}
				return EMovementDirection.FrontLeft;
			}
		}
	}

	// Token: 0x06008695 RID: 34453 RVA: 0x001D16A6 File Offset: 0x001CF8A6
	public static float InvertDirection(this EMovementDirection direction)
	{
		return GClass2076.Dictionary_1[direction];
	}

	// Token: 0x06008696 RID: 34454 RVA: 0x001D16B3 File Offset: 0x001CF8B3
	public static Vector2 ToVector2(this EMovementDirection direction)
	{
		return GClass2076.Dictionary_0[(byte)direction];
	}

	// Token: 0x06008697 RID: 34455 RVA: 0x001D16C0 File Offset: 0x001CF8C0
	public static bool IsDiagonal(this EMovementDirection direction)
	{
		return direction == EMovementDirection.BackLeft || direction == EMovementDirection.BackRight || direction == EMovementDirection.FrontLeft || direction == EMovementDirection.FrontRight;
	}

	// Token: 0x04006FF1 RID: 28657
	[NonSerialized]
	public static Dictionary<byte, Vector2> Dictionary_0 = new Dictionary<byte, Vector2>
	{
		{
			0,
			new Vector2(0f, 0f)
		},
		{
			1,
			new Vector2(1f, 0f)
		},
		{
			2,
			new Vector2(1f, 1f)
		},
		{
			3,
			new Vector2(0f, 1f)
		},
		{
			4,
			new Vector2(-1f, 1f)
		},
		{
			5,
			new Vector2(-1f, 0f)
		},
		{
			6,
			new Vector2(-1f, -1f)
		},
		{
			7,
			new Vector2(0f, -1f)
		},
		{
			8,
			new Vector2(1f, -1f)
		}
	};

	// Token: 0x04006FF2 RID: 28658
	[NonSerialized]
	public static Dictionary<EMovementDirection, float> Dictionary_1 = new Dictionary<EMovementDirection, float>(GClass866<EMovementDirection>.Count, GClass866<EMovementDirection>.EqualityComparer)
	{
		{
			EMovementDirection.None,
			-1f
		},
		{
			EMovementDirection.Right,
			2f
		},
		{
			EMovementDirection.FrontRight,
			1.5f
		},
		{
			EMovementDirection.Front,
			1f
		},
		{
			EMovementDirection.FrontLeft,
			0.5f
		},
		{
			EMovementDirection.Left,
			0f
		},
		{
			EMovementDirection.BackLeft,
			3.5f
		},
		{
			EMovementDirection.Back,
			3f
		},
		{
			EMovementDirection.BackRight,
			2.5f
		}
	};
}
