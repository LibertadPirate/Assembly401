using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200147A RID: 5242
	[Serializable]
	public class QuickTimeEvent
	{
		// Token: 0x0600A7F9 RID: 43001 RVA: 0x001E7AE7 File Offset: 0x001E5CE7
		public QuickTimeEvent(EQteType type, Vector2 position, float speed, float startDelay, float endDelay, Vector2 successRange, KeyCode key)
		{
			this.Type = type;
			this.Position = position;
			this.Speed = speed;
			this.StartDelay = startDelay;
			this.EndDelay = endDelay;
			this.SuccessRange = successRange;
			this.Key = key;
		}

		// Token: 0x040087CA RID: 34762
		public EQteType Type;

		// Token: 0x040087CB RID: 34763
		public Vector2 Position;

		// Token: 0x040087CC RID: 34764
		public float StartDelay;

		// Token: 0x040087CD RID: 34765
		public float EndDelay;

		// Token: 0x040087CE RID: 34766
		public float Speed;

		// Token: 0x040087CF RID: 34767
		public Vector2 SuccessRange;

		// Token: 0x040087D0 RID: 34768
		public KeyCode Key;
	}
}
