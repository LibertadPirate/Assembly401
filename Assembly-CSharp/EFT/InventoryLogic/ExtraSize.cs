using System;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A70 RID: 6768
	public struct ExtraSize
	{
		// Token: 0x0600CE37 RID: 52791 RVA: 0x00560318 File Offset: 0x0055E518
		public static ExtraSize Merge(ExtraSize op1, ExtraSize op2)
		{
			return new ExtraSize
			{
				Left = Mathf.Max(op1.Left, op2.Left),
				Right = Mathf.Max(op1.Right, op2.Right),
				Up = Mathf.Max(op1.Up, op2.Up),
				Down = Mathf.Max(op1.Down, op2.Down),
				ForcedLeft = op1.ForcedLeft + op2.ForcedLeft,
				ForcedRight = op1.ForcedRight + op2.ForcedRight,
				ForcedUp = op1.ForcedUp + op2.ForcedUp,
				ForcedDown = op1.ForcedDown + op2.ForcedDown
			};
		}

		// Token: 0x0600CE38 RID: 52792 RVA: 0x005603E0 File Offset: 0x0055E5E0
		public XYCellSizeStruct Apply(int width, int height)
		{
			return new XYCellSizeStruct(width + this.Left + this.Right + this.ForcedLeft + this.ForcedRight, height + this.Up + this.Down + this.ForcedUp + this.ForcedDown);
		}

		// Token: 0x0600CE39 RID: 52793 RVA: 0x0056042C File Offset: 0x0055E62C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Left: ",
				this.Left.ToString(),
				"\nRight: ",
				this.Right.ToString(),
				"\nUp: ",
				this.Up.ToString(),
				"\nDown: ",
				this.Down.ToString(),
				"\nForcedLeft: ",
				this.ForcedLeft.ToString(),
				"\nForcedRight: ",
				this.ForcedRight.ToString(),
				"\nForcedUp: ",
				this.ForcedUp.ToString(),
				"\nForcedDown: ",
				this.ForcedDown.ToString()
			});
		}

		// Token: 0x0400A10B RID: 41227
		public int Left;

		// Token: 0x0400A10C RID: 41228
		public int Right;

		// Token: 0x0400A10D RID: 41229
		public int Up;

		// Token: 0x0400A10E RID: 41230
		public int Down;

		// Token: 0x0400A10F RID: 41231
		public int ForcedLeft;

		// Token: 0x0400A110 RID: 41232
		public int ForcedRight;

		// Token: 0x0400A111 RID: 41233
		public int ForcedUp;

		// Token: 0x0400A112 RID: 41234
		public int ForcedDown;
	}
}
