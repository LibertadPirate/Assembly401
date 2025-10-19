using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001461 RID: 5217
	public class PosterStashItemModel : StashItemModel
	{
		// Token: 0x0600A72A RID: 42794 RVA: 0x001E707A File Offset: 0x001E527A
		public override Vector3 ConfigureRotationPivotPosition(Vector3 size)
		{
			return new Vector3(0f, 0f, 0f);
		}
	}
}
