using System;
using System.Collections.Generic;
using Cutscene;
using EFT.GlobalEvents;

// Token: 0x02001366 RID: 4966
public class GClass2400
{
	// Token: 0x17001772 RID: 6002
	// (get) Token: 0x06009F21 RID: 40737 RVA: 0x001E1C4C File Offset: 0x001DFE4C
	public List<string> AnimationBoolNames
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x17001773 RID: 6003
	// (get) Token: 0x06009F22 RID: 40738 RVA: 0x001E1C54 File Offset: 0x001DFE54
	public List<string> AnimationTriggerNames
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x17001774 RID: 6004
	// (get) Token: 0x06009F23 RID: 40739 RVA: 0x001E1C5C File Offset: 0x001DFE5C
	public NPCGlobalEventsReacting.AnimationInt AnimationInt
	{
		get
		{
			return this.AnimationInt_0;
		}
	}

	// Token: 0x17001775 RID: 6005
	// (get) Token: 0x06009F24 RID: 40740 RVA: 0x001E1C64 File Offset: 0x001DFE64
	public AnimationTrack LipSyncData
	{
		get
		{
			return this.AnimationTrack_0;
		}
	}

	// Token: 0x17001776 RID: 6006
	// (get) Token: 0x06009F25 RID: 40741 RVA: 0x001E1C6C File Offset: 0x001DFE6C
	public bool AnimReactionEnded
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17001777 RID: 6007
	// (get) Token: 0x06009F26 RID: 40742 RVA: 0x001E1C74 File Offset: 0x001DFE74
	public bool AudioReactionEnded
	{
		get
		{
			return this.Bool_1;
		}
	}

	// Token: 0x17001778 RID: 6008
	// (get) Token: 0x06009F27 RID: 40743 RVA: 0x001E1C7C File Offset: 0x001DFE7C
	public bool ClearReactionQueue
	{
		get
		{
			return this.Bool_2;
		}
	}

	// Token: 0x17001779 RID: 6009
	// (get) Token: 0x06009F28 RID: 40744 RVA: 0x001E1C84 File Offset: 0x001DFE84
	public bool HaveAnyData
	{
		get
		{
			return this.List_0.Count > 0 || this.List_1.Count > 0 || this.AnimationTrack_0.HaveData;
		}
	}

	// Token: 0x06009F29 RID: 40745 RVA: 0x004DE3D8 File Offset: 0x004DC5D8
	public void SetUp(Action<string> actionOnEndAnimation, List<string> boolNames, List<string> triggerNames, NPCGlobalEventsReacting.AnimationInt animationInt, AnimationTrack data, bool clearReactionQueue)
	{
		this.Bool_2 = clearReactionQueue;
		this.Bool_1 = false;
		this.Bool_0 = false;
		this.AnimationTrack_0 = data;
		this.List_0.Clear();
		this.List_1.Clear();
		this.AudioReactionName = "";
		this.AnimationInt_0 = animationInt;
		for (int i = 0; i < boolNames.Count; i++)
		{
			this.List_0.Add(boolNames[i]);
		}
		for (int j = 0; j < triggerNames.Count; j++)
		{
			this.List_1.Add(triggerNames[j]);
		}
		if (!data.HaveData)
		{
			this.Bool_1 = true;
		}
		if (boolNames.Count == 0 && triggerNames.Count == 0)
		{
			this.Bool_0 = true;
		}
		this.Action_0 = actionOnEndAnimation;
	}

	// Token: 0x06009F2A RID: 40746 RVA: 0x001E1CAF File Offset: 0x001DFEAF
	public bool OnEndAnimReaction()
	{
		this.Bool_0 = true;
		return this.method_0();
	}

	// Token: 0x06009F2B RID: 40747 RVA: 0x001E1CBE File Offset: 0x001DFEBE
	public bool OnEndAudioReaction()
	{
		this.Bool_1 = true;
		return this.method_0();
	}

	// Token: 0x06009F2C RID: 40748 RVA: 0x001E1CCD File Offset: 0x001DFECD
	public bool method_0()
	{
		if (this.Bool_1 && this.Bool_0)
		{
			Action<string> action_ = this.Action_0;
			if (action_ != null)
			{
				action_(this.AudioReactionName);
			}
			return true;
		}
		return false;
	}

	// Token: 0x04008115 RID: 33045
	public string AudioReactionName;

	// Token: 0x04008116 RID: 33046
	[NonSerialized]
	public List<string> List_0 = new List<string>();

	// Token: 0x04008117 RID: 33047
	[NonSerialized]
	public List<string> List_1 = new List<string>();

	// Token: 0x04008118 RID: 33048
	[NonSerialized]
	public NPCGlobalEventsReacting.AnimationInt AnimationInt_0;

	// Token: 0x04008119 RID: 33049
	[NonSerialized]
	public AnimationTrack AnimationTrack_0;

	// Token: 0x0400811A RID: 33050
	[NonSerialized]
	public Action<string> Action_0;

	// Token: 0x0400811B RID: 33051
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400811C RID: 33052
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400811D RID: 33053
	[NonSerialized]
	public bool Bool_2;
}
