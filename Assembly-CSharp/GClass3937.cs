using System;
using System.Collections.Generic;
using EFT.InputSystem;

// Token: 0x0200206E RID: 8302
public class GClass3937 : Dictionary<ECommand, int>
{
	// Token: 0x06010254 RID: 66132 RVA: 0x0022790C File Offset: 0x00225B0C
	public GClass3937() : base(GClass866<ECommand>.Count, GClass866<ECommand>.EqualityComparer)
	{
	}

	// Token: 0x06010255 RID: 66133 RVA: 0x00616150 File Offset: 0x00614350
	public IReadOnlyDictionary<ECommand, string> GetCommandNames()
	{
		this.Dictionary_0.Clear();
		foreach (KeyValuePair<ECommand, int> keyValuePair in this)
		{
			ECommand ecommand;
			int num;
			keyValuePair.Deconstruct(out ecommand, out num);
			ECommand key = ecommand;
			int index = num;
			this.Dictionary_0.Add(key, GClass3937.GetCommandName(index));
		}
		return this.Dictionary_0;
	}

	// Token: 0x06010256 RID: 66134 RVA: 0x006161CC File Offset: 0x006143CC
	public static bool IsPlayerGesture(int index)
	{
		EInteraction item = (EInteraction)index;
		return GClass3937.HashSet_0.Contains(item);
	}

	// Token: 0x06010257 RID: 66135 RVA: 0x00227929 File Offset: 0x00225B29
	public static bool IsPlayerGesture(EInteraction gesture)
	{
		return GClass3937.HashSet_0.Contains(gesture);
	}

	// Token: 0x06010258 RID: 66136 RVA: 0x006161E8 File Offset: 0x006143E8
	public static string GetCommandName(int index)
	{
		if (!GClass3937.IsPlayerGesture(index))
		{
			return GClass866<EPhraseTrigger>.GetName((EPhraseTrigger)index);
		}
		EInteraction einteraction = (EInteraction)index;
		if (einteraction <= EInteraction.None)
		{
			return string.Empty;
		}
		return GClass866<EInteraction>.GetName(einteraction);
	}

	// Token: 0x06010259 RID: 66137 RVA: 0x00616218 File Offset: 0x00614418
	public bool Equals(GClass3937 another)
	{
		if (another != null)
		{
			if (base.Count == another.Count)
			{
				foreach (KeyValuePair<ECommand, int> keyValuePair in this)
				{
					ECommand ecommand;
					int num;
					keyValuePair.Deconstruct(out ecommand, out num);
					ECommand key = ecommand;
					int num2 = num;
					int num3;
					if (another.TryGetValue(key, out num3))
					{
						if (num3 == num2)
						{
							continue;
						}
					}
					return false;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x0601025A RID: 66138 RVA: 0x006162A4 File Offset: 0x006144A4
	public GClass3937 Clone()
	{
		GClass3937 gclass = new GClass3937();
		foreach (KeyValuePair<ECommand, int> keyValuePair in this)
		{
			ECommand ecommand;
			int num;
			keyValuePair.Deconstruct(out ecommand, out num);
			ECommand key = ecommand;
			int value = num;
			gclass[key] = value;
		}
		return gclass;
	}

	// Token: 0x0400C673 RID: 50803
	[NonSerialized]
	public Dictionary<ECommand, string> Dictionary_0 = GClass866<ECommand>.GetDictWith<string>();

	// Token: 0x0400C674 RID: 50804
	[NonSerialized]
	public static HashSet<EInteraction> HashSet_0 = new HashSet<EInteraction>
	{
		EInteraction.ThereGesture,
		EInteraction.HoldGesture,
		EInteraction.FriendlyGesture,
		EInteraction.GetOffGesture,
		EInteraction.OkGesture,
		EInteraction.NoGesture,
		EInteraction.ComeWithMeGesture,
		EInteraction.RockGesture,
		EInteraction.ScissorGesture,
		EInteraction.PaperGesture,
		EInteraction.AllRightGesture
	};
}
