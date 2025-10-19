using System;

namespace EFT
{
	// Token: 0x02001245 RID: 4677
	[Serializable]
	public class EnvironmentVariety
	{
		// Token: 0x1700163A RID: 5690
		public DistanceVarity this[int i]
		{
			get
			{
				return this.Clips[i];
			}
			set
			{
				this.Clips[i] = value;
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06009376 RID: 37750 RVA: 0x001DACDB File Offset: 0x001D8EDB
		public int Length
		{
			get
			{
				return this.Clips.Length;
			}
		}

		// Token: 0x04007B24 RID: 31524
		public DistanceVarity[] Clips = new DistanceVarity[]
		{
			new DistanceVarity(),
			new DistanceVarity(),
			new DistanceVarity()
		};
	}
}
