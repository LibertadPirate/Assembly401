using System;
using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Token: 0x02000CE4 RID: 3300
public class LootStateClass
{
	// Token: 0x06006628 RID: 26152 RVA: 0x001BC5C5 File Offset: 0x001BA7C5
	public LootStateClass(GInterface123 animator, GInterface125 layerProcessor, List<AnimationClipPlayable> playables)
	{
		this.Ginterface123_0 = animator;
		this.Ginterface125_0 = layerProcessor;
		this.List_0 = playables;
	}

	// Token: 0x06006629 RID: 26153 RVA: 0x0042280C File Offset: 0x00420A0C
	public void Process(List<GStruct141> activeNodes)
	{
		if (activeNodes.Count == this.List_1.Count)
		{
			bool flag = true;
			int i = 0;
			while (i < activeNodes.Count)
			{
				if (activeNodes[i].ClipIndex != this.List_1[i])
				{
					flag = false;
					IL_46:
					if (flag)
					{
						for (int j = 0; j < activeNodes.Count; j++)
						{
							this.Ginterface125_0.Mixer.SetInputWeight(j, activeNodes[j].Weight);
						}
						return;
					}
					goto IL_78;
				}
				else
				{
					i++;
				}
			}
			goto IL_46;
		}
		IL_78:
		for (int k = 0; k < this.List_1.Count; k++)
		{
			this.Ginterface123_0.Graph.Disconnect<AnimationMixerPlayable>(this.Ginterface125_0.Mixer, k);
		}
		this.List_1.Clear();
		for (int l = 0; l < activeNodes.Count; l++)
		{
			this.Ginterface123_0.Graph.Connect<AnimationClipPlayable, AnimationMixerPlayable>(this.List_0[activeNodes[l].ClipIndex], 0, this.Ginterface125_0.Mixer, l);
			this.Ginterface125_0.Mixer.SetInputWeight(l, activeNodes[l].Weight);
			this.List_1.Add(activeNodes[l].ClipIndex);
		}
	}

	// Token: 0x040059C4 RID: 22980
	[NonSerialized]
	public GInterface123 Ginterface123_0;

	// Token: 0x040059C5 RID: 22981
	[NonSerialized]
	public GInterface125 Ginterface125_0;

	// Token: 0x040059C6 RID: 22982
	[NonSerialized]
	public List<AnimationClipPlayable> List_0;

	// Token: 0x040059C7 RID: 22983
	[NonSerialized]
	public List<int> List_1 = new List<int>(64);
}
