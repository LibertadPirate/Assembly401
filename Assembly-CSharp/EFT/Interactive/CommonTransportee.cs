using System;
using System.Runtime.CompilerServices;
using EFT.MovingPlatforms;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC6 RID: 7366
	public class CommonTransportee : MonoBehaviour, MovingPlatform.GInterface459
	{
		// Token: 0x170026CD RID: 9933
		// (get) Token: 0x0600E132 RID: 57650 RVA: 0x0020DD89 File Offset: 0x0020BF89
		// (set) Token: 0x0600E133 RID: 57651 RVA: 0x0020DD91 File Offset: 0x0020BF91
		public MovingPlatform Platform { get; set; }

		// Token: 0x170026CE RID: 9934
		// (get) Token: 0x0600E134 RID: 57652 RVA: 0x0020DD9A File Offset: 0x0020BF9A
		// (set) Token: 0x0600E135 RID: 57653 RVA: 0x0020DDB7 File Offset: 0x0020BFB7
		public Transform ParentTransform
		{
			get
			{
				if (!(this.transform_0 == null))
				{
					return this.transform_0;
				}
				return base.transform;
			}
			set
			{
				this.transform_0 = value;
			}
		}

		// Token: 0x0600E136 RID: 57654 RVA: 0x0020DDC0 File Offset: 0x0020BFC0
		public void Board(MovingPlatform platform)
		{
			this.Platform = platform;
			this.ParentTransform.parent = platform.transform;
		}

		// Token: 0x0600E137 RID: 57655 RVA: 0x0020DDDA File Offset: 0x0020BFDA
		public void GetOff(MovingPlatform platform)
		{
			if (this.Platform != platform)
			{
				return;
			}
			this.Platform = null;
			this.ParentTransform.parent = null;
		}

		// Token: 0x0400AA10 RID: 43536
		private Transform transform_0;

		// Token: 0x0400AA11 RID: 43537
		[CompilerGenerated]
		private MovingPlatform movingPlatform_0;
	}
}
