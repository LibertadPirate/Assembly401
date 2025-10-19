using System;

namespace Cutscene
{
	// Token: 0x020009F4 RID: 2548
	[Serializable]
	public class AnimationEvent
	{
		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06005306 RID: 21254 RVA: 0x001AF66C File Offset: 0x001AD86C
		public float duration
		{
			get
			{
				AnimationTrack animationTrack = this.fire;
				if (animationTrack == null)
				{
					return 0f;
				}
				return animationTrack.duration;
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06005307 RID: 21255 RVA: 0x001AF683 File Offset: 0x001AD883
		public string hint
		{
			get
			{
				AnimationTrack animationTrack = this.fire;
				string result;
				if (animationTrack != null)
				{
					if ((result = animationTrack.hint) != null)
					{
						return result;
					}
				}
				result = "(null)";
				return result;
			}
		}

		// Token: 0x04004998 RID: 18840
		public int stateHash;

		// Token: 0x04004999 RID: 18841
		public float time;

		// Token: 0x0400499A RID: 18842
		public AnimationTrack fire;
	}
}
