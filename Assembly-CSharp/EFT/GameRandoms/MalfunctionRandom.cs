using System;
using UnityEngine;

namespace EFT.GameRandoms
{
	// Token: 0x02001D2E RID: 7470
	public class MalfunctionRandom
	{
		// Token: 0x0600E4CC RID: 58572 RVA: 0x0021017B File Offset: 0x0020E37B
		public MalfunctionRandom(int seed)
		{
			this.Seed = seed;
		}

		// Token: 0x0600E4CD RID: 58573 RVA: 0x0021018A File Offset: 0x0020E38A
		public float GetRandomFloat()
		{
			UnityEngine.Random.InitState(this.Seed + this.NextSeed);
			this.NextSeed++;
			return UnityEngine.Random.value;
		}

		// Token: 0x0600E4CE RID: 58574 RVA: 0x002101B1 File Offset: 0x0020E3B1
		public float GetNextRandom()
		{
			UnityEngine.Random.InitState(this.Seed + this.NextSeed);
			return UnityEngine.Random.value;
		}

		// Token: 0x0600E4CF RID: 58575 RVA: 0x002101CA File Offset: 0x0020E3CA
		public void Serialize(EFTWriterClass writer)
		{
			writer.WriteInt(this.Seed);
			writer.WriteInt(this.NextSeed);
		}

		// Token: 0x0600E4D0 RID: 58576 RVA: 0x002101E4 File Offset: 0x0020E3E4
		public void Deserialize(EFTReaderClass reader)
		{
			this.Seed = reader.ReadInt();
			this.NextSeed = reader.ReadInt();
		}

		// Token: 0x0400ACC1 RID: 44225
		[NonSerialized]
		public int Seed;

		// Token: 0x0400ACC2 RID: 44226
		[NonSerialized]
		public int NextSeed;
	}
}
