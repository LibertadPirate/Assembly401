using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CF3 RID: 7411
	public class SlidingDoor : Door
	{
		// Token: 0x17002700 RID: 9984
		// (get) Token: 0x0600E29D RID: 58013 RVA: 0x0020EB9E File Offset: 0x0020CD9E
		// (set) Token: 0x0600E29E RID: 58014 RVA: 0x0020EBA6 File Offset: 0x0020CDA6
		public override float CurrentAngle
		{
			get
			{
				return base.CurrentAngle;
			}
			set
			{
				this.method_8(value);
			}
		}

		// Token: 0x0600E29F RID: 58015 RVA: 0x0020EBAF File Offset: 0x0020CDAF
		public void method_8(float value)
		{
			base.transform.localPosition = Vector3.Lerp(this.ShutPosition, this.OpenPosition, value / this.OpenAngle);
		}

		// Token: 0x17002701 RID: 9985
		// (get) Token: 0x0600E2A0 RID: 58016 RVA: 0x0020EBD5 File Offset: 0x0020CDD5
		public override AnimationCurve ProgressCurve
		{
			get
			{
				return this.CustomProgressCurve;
			}
		}

		// Token: 0x0400AB35 RID: 43829
		public AnimationCurve CustomProgressCurve;

		// Token: 0x0400AB36 RID: 43830
		public Vector3 ShutPosition;

		// Token: 0x0400AB37 RID: 43831
		public Vector3 OpenPosition;
	}
}
