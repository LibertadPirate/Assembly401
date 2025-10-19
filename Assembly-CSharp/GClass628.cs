using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;

// Token: 0x020004D3 RID: 1235
public abstract class GClass628
{
	// Token: 0x06002959 RID: 10585 RVA: 0x001920FE File Offset: 0x001902FE
	public static void Enable(bool val = true)
	{
		GClass628.Bool_0 = val;
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x00192106 File Offset: 0x00190306
	public static void AddPlayer()
	{
		if (GClass628.Gclass626_0 != null)
		{
			GClass628.Gclass626_0.PlayersCount++;
		}
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x00192121 File Offset: 0x00190321
	public static void DeadPlayer()
	{
		if (GClass628.Gclass626_0 != null)
		{
			GClass628.Gclass626_0.PlayersDead++;
		}
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x0019213C File Offset: 0x0019033C
	public static void WritetoFile()
	{
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x0019213E File Offset: 0x0019033E
	public static void AddBot(BotPersonalStats stat)
	{
		stat.Enable(GClass628.Bool_0);
		GClass628.List_0.Add(stat);
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x00192156 File Offset: 0x00190356
	public static void SendCurrentStats(bool withDispose)
	{
		GClass628.Gclass629_0.DoTotalLog();
	}

	// Token: 0x0600295F RID: 10591 RVA: 0x0031C534 File Offset: 0x0031A734
	public static List<string> smethod_0()
	{
		List<string> list = new List<string>();
		foreach (BotPersonalStats obj in GClass628.List_0)
		{
			list.Add(obj.ToPrettyJson(Array.Empty<JsonConverter>()));
		}
		return list;
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x00192162 File Offset: 0x00190362
	public static void AskBackendBotProfiles(List<WaveInfoClass> data, EProfilesAskingStat onStart)
	{
		GClass628.Gclass629_0.AddProfileExteranl(data, onStart);
	}

	// Token: 0x06002961 RID: 10593 RVA: 0x00192170 File Offset: 0x00190370
	public static void smethod_1(Profile profile)
	{
		GClass628.Gclass629_0.UseProfile(profile);
	}

	// Token: 0x040020CE RID: 8398
	[NonSerialized]
	public static List<BotPersonalStats> List_0 = new List<BotPersonalStats>();

	// Token: 0x040020CF RID: 8399
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x040020D0 RID: 8400
	[NonSerialized]
	public static GClass626 Gclass626_0 = new GClass626();

	// Token: 0x040020D1 RID: 8401
	[NonSerialized]
	public static GClass629 Gclass629_0 = new GClass629();
}
