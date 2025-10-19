using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200178B RID: 6027
public class GClass2955
{
	// Token: 0x17001E24 RID: 7716
	// (get) Token: 0x0600BD74 RID: 48500 RVA: 0x001F58BD File Offset: 0x001F3ABD
	public Dictionary<MongoID, GClass2903> ObservedPlayerArmors { get; } = new Dictionary<MongoID, GClass2903>();

	// Token: 0x0600BD75 RID: 48501 RVA: 0x00531CC0 File Offset: 0x0052FEC0
	public void Initialize(GStruct330 spawnMessage)
	{
		foreach (GClass2903 gclass in spawnMessage.ArmorsInfo)
		{
			this.ObservedPlayerArmors[gclass.itemID] = gclass;
		}
	}

	// Token: 0x0600BD76 RID: 48502 RVA: 0x00531D20 File Offset: 0x0052FF20
	public void Execute(ICommandMessage command)
	{
		CommandMessageType type = command.Type;
		if (type == CommandMessageType.ArmorChangedInfo)
		{
			this.method_0(command as GClass2800);
			return;
		}
		if (type != CommandMessageType.ArmorDurabilityChanged)
		{
			return;
		}
		this.method_1(command as GClass2799);
	}

	// Token: 0x0600BD77 RID: 48503 RVA: 0x00531D58 File Offset: 0x0052FF58
	public void method_0(GClass2800 armorInfoCommandMessage)
	{
		if (armorInfoCommandMessage.Added)
		{
			if (armorInfoCommandMessage.ArmorInfos == null)
			{
				return;
			}
			using (IEnumerator<GClass2903> enumerator = armorInfoCommandMessage.ArmorInfos.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass2903 gclass = enumerator.Current;
					this.ObservedPlayerArmors[gclass.itemID] = gclass;
				}
				return;
			}
		}
		foreach (MongoID key in armorInfoCommandMessage.RemoveItemIDs)
		{
			this.ObservedPlayerArmors.Remove(key);
		}
	}

	// Token: 0x0600BD78 RID: 48504 RVA: 0x00531E08 File Offset: 0x00530008
	public void method_1(GClass2799 armorDurabilityChangedCommandMessage)
	{
		GClass2903 gclass;
		if (this.ObservedPlayerArmors.TryGetValue(armorDurabilityChangedCommandMessage.ArmorItemID, out gclass))
		{
			gclass.durability = armorDurabilityChangedCommandMessage.Durability;
		}
	}

	// Token: 0x04009722 RID: 38690
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<MongoID, GClass2903> Dictionary_0;
}
