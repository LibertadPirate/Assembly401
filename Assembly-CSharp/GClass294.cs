using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020001AC RID: 428
public class GClass294 : GClass177<GClass26>
{
	// Token: 0x060009FC RID: 2556 RVA: 0x0017C30A File Offset: 0x0017A50A
	public GClass294(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x0028F14C File Offset: 0x0028D34C
	public override void Awake()
	{
		foreach (object obj in Enum.GetValues(typeof(EInteraction)))
		{
			EInteraction item = (EInteraction)obj;
			this.List_0.Add(item);
		}
		base.Awake();
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x0017C31E File Offset: 0x0017A51E
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 2f;
			this.BotOwner_0.GetPlayer.HandsController.ShowGesture(this.List_0.RandomElement<EInteraction>());
		}
	}

	// Token: 0x04000844 RID: 2116
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000845 RID: 2117
	[NonSerialized]
	public List<EInteraction> List_0 = new List<EInteraction>();
}
