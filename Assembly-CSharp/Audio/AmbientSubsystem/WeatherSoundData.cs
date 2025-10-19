using System;
using EFT.Weather;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B35 RID: 2869
	[Serializable]
	public class WeatherSoundData<T> : IEquatable<WeatherSoundData<T>> where T : UnityEngine.Object
	{
		// Token: 0x06005B0A RID: 23306 RVA: 0x003EFAC8 File Offset: 0x003EDCC8
		public bool Equals(WeatherSoundData<T> other)
		{
			return other != null && (this == other || (this.windSpeed == other.windSpeed && this.includeWindSpeed == other.includeWindSpeed && this.rainIntensity == other.rainIntensity && this.includeRainIntensity == other.includeRainIntensity));
		}

		// Token: 0x06005B0B RID: 23307 RVA: 0x001B4F2C File Offset: 0x001B312C
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((WeatherSoundData<T>)obj)));
		}

		// Token: 0x06005B0C RID: 23308 RVA: 0x001B4F5A File Offset: 0x001B315A
		public override int GetHashCode()
		{
			return HashCode.Combine<int, int>((int)this.windSpeed, (int)this.rainIntensity);
		}

		// Token: 0x0400505F RID: 20575
		public bool includeWindSpeed;

		// Token: 0x04005060 RID: 20576
		public EWindSpeed windSpeed;

		// Token: 0x04005061 RID: 20577
		public bool includeRainIntensity = true;

		// Token: 0x04005062 RID: 20578
		public RainController.ERainIntensity rainIntensity;

		// Token: 0x04005063 RID: 20579
		public Vector2 randomDelayRange;

		// Token: 0x04005064 RID: 20580
		public T soundContent;
	}
}
