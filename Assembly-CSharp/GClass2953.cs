using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02001789 RID: 6025
public class GClass2953
{
	// Token: 0x0600BD36 RID: 48438 RVA: 0x00530484 File Offset: 0x0052E684
	public GClass2953(IPlayerStateContainerBehaviour[] states)
	{
		this.List_0 = states.Select(new Func<IPlayerStateContainerBehaviour, int>(GClass2953.Class2164.class2164_0.method_0)).ToList<int>();
		this.List_0.Sort();
		this.Dictionary_1 = states.ToDictionary(new Func<IPlayerStateContainerBehaviour, int>(GClass2953.Class2164.class2164_0.method_1), new Func<IPlayerStateContainerBehaviour, EPlayerState>(GClass2953.Class2164.class2164_0.method_2));
		this.Dictionary_0 = new Dictionary<int, int>();
		GClass2953.Dictionary_2.Clear();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.Dictionary_0[this.List_0[i]] = i;
			GClass2953.Dictionary_2[i] = this.Dictionary_1[this.List_0[i]];
		}
	}

	// Token: 0x0600BD37 RID: 48439 RVA: 0x001F55F6 File Offset: 0x001F37F6
	public int Get(int index)
	{
		return this.List_0[index];
	}

	// Token: 0x040096EA RID: 38634
	[NonSerialized]
	public List<int> List_0;

	// Token: 0x040096EB RID: 38635
	[NonSerialized]
	public Dictionary<int, int> Dictionary_0;

	// Token: 0x040096EC RID: 38636
	[NonSerialized]
	public Dictionary<int, EPlayerState> Dictionary_1;

	// Token: 0x040096ED RID: 38637
	[NonSerialized]
	public static Dictionary<int, EPlayerState> Dictionary_2 = new Dictionary<int, EPlayerState>();

	// Token: 0x02002F51 RID: 12113
	[CompilerGenerated]
	[Serializable]
	public class Class2164
	{
		// Token: 0x060138BB RID: 80059 RVA: 0x0024C4A2 File Offset: 0x0024A6A2
		public int method_0(IPlayerStateContainerBehaviour x)
		{
			return x.FullNameHash;
		}

		// Token: 0x060138BC RID: 80060 RVA: 0x0024C4AA File Offset: 0x0024A6AA
		public int method_1(IPlayerStateContainerBehaviour x)
		{
			return x.FullNameHash;
		}

		// Token: 0x060138BD RID: 80061 RVA: 0x0024C4B2 File Offset: 0x0024A6B2
		public EPlayerState method_2(IPlayerStateContainerBehaviour x)
		{
			return x.PlayerStateName;
		}

		// Token: 0x0401050E RID: 66830
		public static readonly GClass2953.Class2164 class2164_0 = new GClass2953.Class2164();

		// Token: 0x0401050F RID: 66831
		public static Func<IPlayerStateContainerBehaviour, int> func_0;

		// Token: 0x04010510 RID: 66832
		public static Func<IPlayerStateContainerBehaviour, int> func_1;

		// Token: 0x04010511 RID: 66833
		public static Func<IPlayerStateContainerBehaviour, EPlayerState> func_2;
	}
}
