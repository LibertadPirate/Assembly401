using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000666 RID: 1638
public class TagBank : ScriptableObject
{
	// Token: 0x06003702 RID: 14082 RVA: 0x0019B537 File Offset: 0x00199737
	public TaggedClip Match(ETagStatus combat = ETagStatus.Unaware | ETagStatus.Aware | ETagStatus.Combat, ETagStatus speakerGroup = ETagStatus.Solo | ETagStatus.Coop, ETagStatus targetGroup = ETagStatus.TargetSolo | ETagStatus.TargetMultiple, ETagStatus health = ETagStatus.Healthy | ETagStatus.Injured | ETagStatus.BadlyInjured | ETagStatus.Dying, ETagStatus side = ETagStatus.Bear | ETagStatus.Usec | ETagStatus.Scav, ETagStatus exUsecBoss = ETagStatus.Birdeye | ETagStatus.Knight | ETagStatus.BigPipe)
	{
		return this.Match((int)(combat | speakerGroup | targetGroup | health | side | exUsecBoss));
	}

	// Token: 0x06003703 RID: 14083 RVA: 0x00347BFC File Offset: 0x00345DFC
	public TaggedClip Match(int mask)
	{
		if (this.list_1 == null)
		{
			this.list_1 = new List<TaggedClip>(this.Clips.Length);
			this.list_0 = new List<TaggedClip>(this.Clips.Length);
		}
		else
		{
			this.list_1.Clear();
			this.list_0.Clear();
		}
		List<TaggedClip> list = this.list_1;
		List<TaggedClip> list2 = this.list_0;
		for (int i = 0; i < this.Clips.Length; i++)
		{
			TaggedClip taggedClip = this.Clips[i];
			if (this.IgnoreTags || TagBank.Compare(taggedClip.Mask, mask))
			{
				if (taggedClip.Exclude)
				{
					list2.Add(taggedClip);
				}
				else
				{
					list.Add(taggedClip);
				}
			}
		}
		if (list.Count == 1)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				list2[j].Exclude = false;
			}
		}
		else if (list.Count == 0)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				list2[k].Exclude = false;
			}
			list = list2;
		}
		if (list.Count == 0)
		{
			return null;
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		TaggedClip taggedClip2 = list[index];
		taggedClip2.Exclude = true;
		this.list_0.Clear();
		this.list_1.Clear();
		return taggedClip2;
	}

	// Token: 0x06003704 RID: 14084 RVA: 0x00347D44 File Offset: 0x00345F44
	public void OnValidate()
	{
		this.Clips = this.SpreadGroups.SelectMany(new Func<SpreadGroup, IEnumerable<TaggedClip>>(TagBank.Class458.class458_0.method_0)).ToArray<TaggedClip>();
		for (int i = 0; i < this.Clips.Length; i++)
		{
			this.Clips[i].NetId = i;
			if (this.Clips[i].Clip != null)
			{
				this.Clips[i].Length = this.Clips[i].Clip.length;
			}
		}
		this.method_0();
	}

	// Token: 0x06003705 RID: 14085 RVA: 0x00347DE4 File Offset: 0x00345FE4
	public void method_0()
	{
		for (int i = 0; i < this.SpreadGroups.Length; i++)
		{
			SpreadGroup spreadGroup = this.SpreadGroups[i];
			for (int j = 0; j < spreadGroup.Clips.Length; j++)
			{
				TaggedClip taggedClip = spreadGroup.Clips[j];
				if (taggedClip != null)
				{
					taggedClip.Volume = spreadGroup.Volume;
					taggedClip.Falloff = spreadGroup.Falloff;
				}
			}
		}
	}

	// Token: 0x06003706 RID: 14086 RVA: 0x00347E44 File Offset: 0x00346044
	public static bool Compare(int mask1, int @event)
	{
		int num = 0;
		for (int i = 0; i < TagBank.Sizes.Length; i++)
		{
			int width = TagBank.Sizes[i];
			if (i > 0)
			{
				num += TagBank.Sizes[i - 1];
			}
			int bits = TagBank.GetBits(mask1, num, width);
			int bits2 = TagBank.GetBits(@event, num, width);
			if (bits != 0 && bits2 != 0 && (bits & bits2) == 0)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003707 RID: 14087 RVA: 0x0019B54D File Offset: 0x0019974D
	public static int GetBits(int mask, int offset, int width)
	{
		return (1 << width) - 1 << offset & mask;
	}

	// Token: 0x04002B8D RID: 11149
	public EPhraseTrigger Trigger;

	// Token: 0x04002B8E RID: 11150
	public SpreadGroup[] SpreadGroups = Array.Empty<SpreadGroup>();

	// Token: 0x04002B8F RID: 11151
	public TaggedClip[] Clips;

	// Token: 0x04002B90 RID: 11152
	public Chain ChainEvent;

	// Token: 0x04002B91 RID: 11153
	public static int[] Sizes = new int[]
	{
		3,
		2,
		3,
		2,
		4,
		3
	};

	// Token: 0x04002B92 RID: 11154
	public int Importance;

	// Token: 0x04002B93 RID: 11155
	public float Blocker;

	// Token: 0x04002B94 RID: 11156
	public bool IgnoreTags;

	// Token: 0x04002B95 RID: 11157
	private List<TaggedClip> list_0;

	// Token: 0x04002B96 RID: 11158
	private List<TaggedClip> list_1;

	// Token: 0x02002404 RID: 9220
	[CompilerGenerated]
	[Serializable]
	public class Class458
	{
		// Token: 0x06011307 RID: 70407 RVA: 0x00232C26 File Offset: 0x00230E26
		public IEnumerable<TaggedClip> method_0(SpreadGroup g)
		{
			return g.Clips;
		}

		// Token: 0x0400D634 RID: 54836
		public static readonly TagBank.Class458 class458_0 = new TagBank.Class458();

		// Token: 0x0400D635 RID: 54837
		public static Func<SpreadGroup, IEnumerable<TaggedClip>> func_0;
	}
}
