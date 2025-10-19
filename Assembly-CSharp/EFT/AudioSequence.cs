using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001238 RID: 4664
	public class AudioSequence : ScriptableObject
	{
		// Token: 0x06009328 RID: 37672 RVA: 0x004B6D78 File Offset: 0x004B4F78
		public AudioSequence.GStruct283 GetSequenceSettings(EAudioSequenceType sequenceType)
		{
			double initialLength = 0.0;
			double num = 0.0;
			double loopStartTime = 0.0;
			double loopLength = 0.0;
			double skipTime = -1.0;
			double num2 = -1.0;
			switch (sequenceType)
			{
			case EAudioSequenceType.Working:
				num = this.OnTime;
				loopStartTime = num;
				initialLength = this.WorkingTime;
				loopLength = this.WorkingTime;
				break;
			case EAudioSequenceType.Disabled:
				num = this.OnTime + this.WorkingTime + this.OverlapTime + this.OffTime;
				loopStartTime = num;
				initialLength = this.DisabledTime;
				loopLength = this.DisabledTime;
				break;
			case EAudioSequenceType.OnWorking:
				num = 0.0;
				loopStartTime = this.OnTime;
				initialLength = this.OnTime + this.WorkingTime;
				loopLength = this.WorkingTime;
				break;
			case EAudioSequenceType.OffDisabled:
				num = this.OnTime + this.WorkingTime + this.OverlapTime;
				loopStartTime = num + this.OffTime;
				initialLength = this.OffTime + this.DisabledTime;
				loopLength = this.DisabledTime;
				break;
			case EAudioSequenceType.OnOffDisabled:
				num = 0.0;
				initialLength = this.OffTime + this.DisabledTime;
				loopLength = this.DisabledTime;
				skipTime = this.OnTime;
				num2 = this.OnTime + this.WorkingTime + this.OverlapTime;
				loopStartTime = num2 + this.OffTime;
				break;
			}
			return new AudioSequence.GStruct283(num, loopStartTime, initialLength, loopLength, skipTime, num2);
		}

		// Token: 0x04007AA1 RID: 31393
		public AudioClip SequenceClip;

		// Token: 0x04007AA2 RID: 31394
		public double OnTime;

		// Token: 0x04007AA3 RID: 31395
		public double WorkingTime;

		// Token: 0x04007AA4 RID: 31396
		public double OffTime;

		// Token: 0x04007AA5 RID: 31397
		public double DisabledTime;

		// Token: 0x04007AA6 RID: 31398
		public double OverlapTime;

		// Token: 0x04007AA7 RID: 31399
		[HideInInspector]
		public AudioClip OnSource;

		// Token: 0x04007AA8 RID: 31400
		[HideInInspector]
		public AudioClip WorkingSource;

		// Token: 0x04007AA9 RID: 31401
		[HideInInspector]
		public AudioClip OffSource;

		// Token: 0x04007AAA RID: 31402
		[HideInInspector]
		public AudioClip DisabledSource;

		// Token: 0x02002B30 RID: 11056
		public struct GStruct283
		{
			// Token: 0x06012C00 RID: 76800 RVA: 0x0069FED8 File Offset: 0x0069E0D8
			public GStruct283(double startTime = 0.0, double loopStartTime = 0.0, double initialLength = 0.0, double loopLength = 0.0, double skipTime = -1.0, double jumpTime = -1.0)
			{
				this.InitialLength = initialLength;
				this.StartTime = startTime;
				this.LoopLength = loopLength;
				this.SkipTime = skipTime;
				this.JumpTime = ((jumpTime >= double.Epsilon) ? jumpTime : this.StartTime);
				this.LoopStartTime = loopStartTime;
				this.Delay = 0f;
			}

			// Token: 0x0400F52A RID: 62762
			public double StartTime;

			// Token: 0x0400F52B RID: 62763
			public double LoopLength;

			// Token: 0x0400F52C RID: 62764
			public double SkipTime;

			// Token: 0x0400F52D RID: 62765
			public double JumpTime;

			// Token: 0x0400F52E RID: 62766
			public double InitialLength;

			// Token: 0x0400F52F RID: 62767
			public double LoopStartTime;

			// Token: 0x0400F530 RID: 62768
			public float Delay;
		}
	}
}
